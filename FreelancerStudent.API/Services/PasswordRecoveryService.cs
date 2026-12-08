using System.Net;
using System.Net.Mail;
using System.Text;
using FreelancerStudent.API.DTOs.RequestDTOs;
using FreelancerStudent.API.Helper;
using FreelancerStudent.API.Options;
using FreelancerStudent.API.Repositories.Interfaces;
using Microsoft.Extensions.Options;

namespace FreelancerStudent.API.Services;

public sealed class PasswordRecoveryService(
    IUserRepository users,
    PasswordRecoveryCodes codes,
    IOptions<PasswordRecoveryOptions> options)
{
    public async Task SendCodeAsync(string email, CancellationToken cancellationToken)
    {
        var user = await users.timUserTheoEmailKhoiPhucAsync(email, cancellationToken);
        if (user == null) return;

        var settings = options.Value;
        var (code, challenge) = codes.Issue(email, user.maUser, user.pashWordHash,
            TimeSpan.FromMinutes(settings.TokenLifetimeMinutes));

        using var mail = new MailMessage
        {
            From = new MailAddress(settings.SenderEmail, settings.SenderName),
            Subject = "Khôi phục mật khẩu tài khoản FreelancerStudent",
            SubjectEncoding = Encoding.UTF8,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = true,
            Body = $"""
                <!doctype html>
                <html lang="vi"><body style="font-family:Arial,sans-serif;color:#17251d">
                <h1 style="font-size:22px;color:#1b5e36">Khôi phục mật khẩu FreelancerStudent</h1>
                <p>Xin chào {WebUtility.HtmlEncode(user.hotenUser)},</p>
                <p>FreelancerStudent đã nhận được yêu cầu đặt lại mật khẩu cho tài khoản của bạn.</p>
                <p>Mã OTP của bạn là <strong style="font-size:24px;letter-spacing:4px">{code}</strong>.</p>
                <p>Nhập mã trên trang Đặt lại mật khẩu. Mã có hiệu lực trong {settings.TokenLifetimeMinutes} phút và chỉ dùng được một lần.</p>
                <p>Nếu bạn không yêu cầu đặt lại mật khẩu, hãy bỏ qua email này.</p>
                </body></html>
                """
        };
        mail.To.Add(new MailAddress(user.emailUser));
        using var smtp = new SmtpClient(settings.Host, settings.Port)
        {
            EnableSsl = settings.EnableStartTls,
            UseDefaultCredentials = false
        };
        if (!string.IsNullOrWhiteSpace(settings.Username))
            smtp.Credentials = new NetworkCredential(settings.Username, settings.Password);

        try
        {
            await smtp.SendMailAsync(mail, cancellationToken);
        }
        catch
        {
            codes.Remove(email, challenge);
            throw;
        }
    }

    public async Task<string?> ResetAsync(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        const string invalidCode = "Mã OTP không hợp lệ, đã hết hạn hoặc không còn sử dụng được.";
        var email = request.Email.Trim().ToLowerInvariant();
        var challenge = codes.Verify(email, request.Code);
        if (challenge == null) return invalidCode;

        var user = await users.timUserTheoMaUserAsync(challenge.UserId);
        if (user == null || user.emailUser.Trim().ToLowerInvariant() != email || !challenge.MatchesPassword(user.pashWordHash))
            return invalidCode;

        if (!request.Password.Any(char.IsLetter) || !request.Password.Any(char.IsDigit) ||
            Encoding.UTF8.GetByteCount(request.Password) > 72)
            return "Mật khẩu mới phải có ít nhất 8 ký tự, gồm chữ cái và chữ số, và tối đa 72 byte UTF-8.";

        if (PasswordHasher.VerifyPassword(request.Password, user.pashWordHash))
            return "Mật khẩu mới phải khác mật khẩu hiện tại.";

        var newHash = PasswordHasher.HashPassword(request.Password);
        cancellationToken.ThrowIfCancellationRequested();
        if (!codes.Remove(email, challenge)) return invalidCode;

        var updated = await users.capNhatMatKhauKhoiPhucAsync(user.maUser, user.emailUser, user.pashWordHash,
            newHash, cancellationToken);
        return updated ? null : invalidCode;
    }
}
