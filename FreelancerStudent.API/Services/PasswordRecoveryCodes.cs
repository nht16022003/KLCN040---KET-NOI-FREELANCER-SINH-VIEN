using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;

namespace FreelancerStudent.API.Services;

public sealed class PasswordRecoveryCodes : IDisposable
{
    private const int MaxAttempts = 5;
    private readonly MemoryCache _codes = new(new MemoryCacheOptions { SizeLimit = 10000 });
    private readonly byte[] _key = RandomNumberGenerator.GetBytes(32);
    private readonly object _gate = new();

    public (string Code, Challenge Challenge) Issue(string email, int userId, string passwordHash, TimeSpan lifetime)
    {
        lock (_gate)
        {
            _codes.TryGetValue<Challenge>(email, out var previous);
            string code;
            byte[] digest;
            do
            {
                code = RandomNumberGenerator.GetInt32(1_000_000).ToString("D6", CultureInfo.InvariantCulture);
                digest = Digest(email, code);
            } while (previous != null && CryptographicOperations.FixedTimeEquals(digest, previous.Digest));

            var challenge = new Challenge(userId, Fingerprint(passwordHash), digest);
            _codes.Set(email, challenge, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = lifetime,
                Size = 1
            });
            return (code, challenge);
        }
    }

    public Challenge? Verify(string email, string code)
    {
        lock (_gate)
        {
            if (!_codes.TryGetValue<Challenge>(email, out var challenge) || challenge == null) return null;
            if (CryptographicOperations.FixedTimeEquals(challenge.Digest, Digest(email, code))) return challenge;
            if (++challenge.FailedAttempts >= MaxAttempts) _codes.Remove(email);
            return null;
        }
    }

    public bool Remove(string email, Challenge challenge)
    {
        lock (_gate)
        {
            if (!_codes.TryGetValue<Challenge>(email, out var current) || !ReferenceEquals(current, challenge)) return false;
            _codes.Remove(email);
            return true;
        }
    }

    public void Dispose()
    {
        _codes.Dispose();
        CryptographicOperations.ZeroMemory(_key);
    }

    private byte[] Digest(string email, string code) =>
        HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(email + "\n" + code));

    private static byte[] Fingerprint(string hash) => SHA256.HashData(Encoding.UTF8.GetBytes(hash));

    public sealed class Challenge(int userId, byte[] passwordFingerprint, byte[] digest)
    {
        public int UserId { get; } = userId;
        internal byte[] Digest { get; } = digest;
        internal int FailedAttempts { get; set; }

        public bool MatchesPassword(string hash) =>
            CryptographicOperations.FixedTimeEquals(passwordFingerprint, Fingerprint(hash));
    }
}
