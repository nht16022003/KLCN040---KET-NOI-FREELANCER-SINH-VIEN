using Microsoft.EntityFrameworkCore;
using FreelancerStudent.API.Data;
using FreelancerStudent.API.Repositories;
using FreelancerStudent.API.Repositories.Interfaces;
using FreelancerStudent.API.Services.Interfaces;
using FreelancerStudent.API.Services;
using FreelancerStudent.API.Hubs;
using FreelancerStudent.API.Options;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình Data Protection dùng chung key với FreelancerStudent.Web để giải mã Cookie
var sharedKeysPath = Path.GetFullPath(
    Path.Combine(
        builder.Environment.ContentRootPath,
        "..",
        "FreelancerStudent.Web",
        "temp-keys"));

if (!Directory.Exists(sharedKeysPath))
{
    Directory.CreateDirectory(sharedKeysPath);
}

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(sharedKeysPath))
    .SetApplicationName("FreelancerStudentApp");

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "FreelancerStudent.Cookie";

        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = 401;
            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = 403;
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization();

// 1. Đăng ký DbContext kết nối SQL Server
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ĐĂNG KÝ DEPENDENCY INJECTION CHO REPOSITORY TẠI ĐÂY:
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.Configure<PasswordRecoveryOptions>(builder.Configuration.GetSection("PasswordRecovery"));
builder.Services.AddScoped<PasswordRecoveryService>();
builder.Services.AddSingleton<PasswordRecoveryCodes>();
builder.Services.AddSingleton<PasswordRecoveryQueue>();
builder.Services.AddHostedService(provider => provider.GetRequiredService<PasswordRecoveryQueue>());
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("PasswordRecovery", policy =>
    {
        policy.PermitLimit = 60;
        policy.Window = TimeSpan.FromMinutes(1);
    });
});
builder.Services.AddScoped<INhaTuyenDungRepository, NhaTuyenDungRepository>();
builder.Services.AddScoped<INhaTuyenDungService, NhaTuyenDungService>();
builder.Services.AddScoped<IFreelancerStudentRepository, FreelancerStudentRepository>();
builder.Services.AddScoped<IFreelancerStudentService, FreelancerStudentService>();
builder.Services.AddScoped<IJobPostRepository, JobPostRepository>();
builder.Services.AddScoped<IJobPostService, JobPostService>();
builder.Services.AddScoped<IKyNangGoiYService, KyNangGoiYService>();
builder.Services.AddScoped<IWalletRepository, WalletRepository>();
builder.Services.AddScoped<IWalletService, WalletService>();
<<<<<<< HEAD
builder.Services.AddScoped<IBaiDangTimViecRepository, BaiDangTimViecRepository>();
builder.Services.AddScoped<IBaiDangTimViecService, BaiDangTimViecService>();
builder.Services.AddScoped<IChatRepository, ChatRepository>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IUngThueRepository, UngThueRepository>();
builder.Services.AddScoped<IUngThueService, UngThueService>();
builder.Services.AddScoped<IGiaoDichNapTienRepository, GiaoDichNapTienRepository>();
builder.Services.AddScoped<IGiaoDichNapTienService, GiaoDichNapTienService>();
builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();
builder.Services.AddScoped<IPortfolioService, PortfolioService>();
builder.Services.AddScoped<HopDongRepository>();
builder.Services.AddScoped<IHopDongService, HopDongService>();
builder.Services.AddScoped<ITaskCongViecRepository, TaskCongViecRepository>();
builder.Services.AddScoped<ITaskCongViecService, TaskCongViecService>();
builder.Services.AddScoped<BanGiaoSanPhamRepository>();
builder.Services.AddScoped<YeuCauChinhSuaRepository>();
builder.Services.AddScoped<BanGiaoSanPhamService>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IThongBaoRepository, ThongBaoRepository>();
builder.Services.AddScoped<IThongBaoService, ThongBaoService>();
builder.Services.Configure<NghiepVuOptions>(builder.Configuration.GetSection("NghiepVu"));
builder.Services.AddScoped<IDanhGiaRepository, DanhGiaRepository>();
builder.Services.AddScoped<IDanhGiaService, DanhGiaService>();
builder.Services.AddScoped<IMinhChungService, MinhChungService>();
builder.Services.AddScoped<IYeuThichService, YeuThichService>();
builder.Services.AddScoped<DanhGiaPolicy>();
builder.Services.AddSingleton<NoiDungValidator>();
builder.Services.AddHostedService<NghiepVuNenHostedService>();

//  ĐĂNG KÝ SIGNALR VÀ CẤU HÌNH CORS CHO WEB GỌI SANG
builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebClient", policy =>
    {
        policy.SetIsOriginAllowed(origin => true) // Cho phép Web MVC gọi sang
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Bắt buộc bật dòng này cho kết nối WebSocket SignalR
    });
});

=======
builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();
builder.Services.AddScoped<IPortfolioService, PortfolioService>();
>>>>>>> 461ecfc3a270be4a4d6c239efb1e62de57019d5b

// 2. Đăng ký Controllers kèm Filter kiểm tra niên khóa sinh viên tập trung
builder.Services.AddControllers(options =>
{
    options.Filters.Add<FreelancerStudent.API.Filters.KiemTraNienKhoaApiFilter>();
});

// 3. ĐĂNG KÝ SWAGGER
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. BẬT GIAO DIỆN SWAGGER
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "FreelancerStudent API v1");
        c.RoutePrefix = "swagger";
    });
}

// 1. BẬT CORS CHO PHÉP WEB MVC GỌI SANG VÀ KẾT NỐI SIGNALR
app.UseRouting();
app.UseCors("AllowWebClient");

// 1.5. PHỤC VỤ FILE TĨNH (AVATAR, LOGO) TỪ THƯ MỤC WWWROOT CỦA WEB ĐỂ MOBILE TẢI ĐƯỢC ẢNH
app.UseWhen(context => !context.Request.Path.StartsWithSegments("/uploads/baocao-vi-pham"),
    branch => branch.UseStaticFiles());

var webWwwRoot = Path.Combine(builder.Environment.ContentRootPath, "..", "FreelancerStudent.Web", "wwwroot");
if (Directory.Exists(webWwwRoot))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(Path.GetFullPath(webWwwRoot)),
        RequestPath = ""
    });
}

// app.UseHttpsRedirection(); // Bỏ qua HTTPS redirect trong local dev để tránh lỗi 307 cho kết nối SignalR

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


// Endpoint WebSocket để Client kết nối vào
app.MapHub<ChatHub>("/chatHub"); //  Đường dẫn: https://localhost:PORT/chatHub

app.Run();
