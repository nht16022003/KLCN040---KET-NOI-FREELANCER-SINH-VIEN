using FreelancerStudent.API.DTOs.RequestDTOs;
using FreelancerStudent.API.Options;
using FreelancerStudent.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace FreelancerStudent.API.Controllers;

[ApiController]
[Route("api/Auth")]
[RequestSizeLimit(8192)]
public sealed class PasswordRecoveryController(
    PasswordRecoveryQueue queue,
    PasswordRecoveryService recovery,
    IOptions<PasswordRecoveryOptions> options,
    IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost("QuenMatKhau")]
    [EnableRateLimiting("PasswordRecovery")]
    public IActionResult QuenMatKhau(ForgotPasswordRequest request)
    {
        if (!options.Value.IsConfigured(environment.IsDevelopment()) || !queue.TryQueue(request.Email))
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                success = false,
                message = "Hiện chưa thể tiếp nhận yêu cầu khôi phục mật khẩu. Vui lòng thử lại sau."
            });
        }

        return Accepted(new
        {
            success = true,
            message = "Yêu cầu đã được tiếp nhận. Nếu email thuộc một tài khoản, hệ thống sẽ thử gửi mã OTP. Nếu chưa nhận được, hãy kiểm tra thư rác hoặc thử lại sau."
        });
    }

    [HttpPost("DatLaiMatKhau")]
    [EnableRateLimiting("PasswordRecovery")]
    public async Task<IActionResult> DatLaiMatKhau(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var error = await recovery.ResetAsync(request, cancellationToken);
        return error == null
            ? Ok(new { success = true, message = "Đã đặt lại mật khẩu. Vui lòng đăng nhập bằng mật khẩu mới." })
            : BadRequest(new { success = false, message = error });
    }
}
