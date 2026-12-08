using System.Net.Mail;
using System.Threading.Channels;
using Microsoft.Extensions.Caching.Memory;

namespace FreelancerStudent.API.Services;

public sealed class PasswordRecoveryQueue(IServiceScopeFactory scopes, ILogger<PasswordRecoveryQueue> logger)
    : BackgroundService
{
    private readonly Channel<string> _requests = Channel.CreateBounded<string>(
        new BoundedChannelOptions(50) { SingleReader = true });

    public bool TryQueue(string email) => _requests.Writer.TryWrite(email.Trim().ToLowerInvariant());

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var recent = new MemoryCache(new MemoryCacheOptions { SizeLimit = 2000 });
        await foreach (var email in _requests.Reader.ReadAllAsync(stoppingToken))
        {
            if (recent.TryGetValue(email, out _)) continue;
            recent.Set(email, true, new MemoryCacheEntryOptions
            {
                Size = 1,
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
            });

            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var service = scope.ServiceProvider.GetRequiredService<PasswordRecoveryService>();
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
                timeout.CancelAfter(TimeSpan.FromSeconds(20));
                await service.SendCodeAsync(email, timeout.Token);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (SmtpException error)
            {
                logger.LogWarning("Không gửi được email khôi phục. Mã trạng thái SMTP: {StatusCode}.", error.StatusCode);
            }
            catch (Exception error)
            {
                logger.LogError("Xử lý yêu cầu khôi phục mật khẩu thất bại. Loại lỗi: {ErrorType}.", error.GetType().Name);
            }
        }
    }
}
