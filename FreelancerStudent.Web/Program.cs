
using FreelancerStudent.Web.Services;
using FreelancerStudent.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình Data Protection lưu key cố định vào thư mục temp-keys (tránh lỗi HTTP 400 Antiforgery khi dotnet watch restart)
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "temp-keys")))
    .SetApplicationName("FreelancerStudentApp");

// Add services to the container with KiemTraNienKhoaWebFilter
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<FreelancerStudent.Web.Filters.KiemTraNienKhoaWebFilter>();
});

//Cấu hình cho HttpClient gọi sang FreelancerStudent.API
builder.Services.AddHttpClient("ApiClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5152/");
});

// 2. CẤU HÌNH SESSION (Lưu biến tạm trong bộ nhớ)
builder.Services.AddDistributedMemoryCache(); // Lưu Session trong RAM
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Hết hạn sau 30 phút không hoạt động
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

//2. Cấu hình Cookie Authentication để quản lý đăng nhập 
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
.AddCookie(options =>
{
    options.Cookie.Name = "FreelancerStudent.Cookie";
    options.LoginPath = "/Account/DangNhap"; //Chưa đăng nhập thì chuyển về đây
    options.AccessDeniedPath = "/Account/DangNhap";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
});

builder.Services.AddHttpContextAccessor();
//Đăng ký web service
builder.Services.AddScoped<IAuthWebService, AuthWebService>();
builder.Services.AddScoped<INhaTuyenDungWebService, NhaTuyenDungWebService>();
builder.Services.AddScoped<IJobPostWebService, JobPostWebService>();
builder.Services.AddScoped<IFreelancerStudentWebService, FreelancerStudentWebService>();
builder.Services.AddScoped<IBaiDangTimViecWebService, BaiDangTimViecWebService>();
builder.Services.AddScoped<IChatWebService, ChatWebService>();
builder.Services.AddScoped<IUngThueWebService, UngThueWebService>();
builder.Services.AddScoped<IWalletWebService, WalletWebService>();
builder.Services.AddScoped<IGiaoDichNapTienWebService, GiaoDichNapTienWebService>();
builder.Services.AddScoped<IHopDongWebService, HopDongWebService>();
builder.Services.AddScoped<ITaskCongViecWebService, TaskCongViecWebService>();
builder.Services.AddScoped<IBanGiaoSanPhamWebService,BanGiaoSanPhamWebService>();
builder.Services.AddScoped<IAdminWebService, AdminWebService>();
builder.Services.AddScoped<IThongBaoWebService, ThongBaoWebService>();
builder.Services.AddScoped<IDanhGiaWebService, DanhGiaWebService>();
builder.Services.AddScoped<IMinhChungWebService, MinhChungWebService>();
builder.Services.AddScoped<IYeuThichWebService, YeuThichWebService>();
builder.Services.AddScoped<IBaoCaoViPhamWebService, BaoCaoViPhamWebService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseWhen(context => !context.Request.Path.StartsWithSegments("/uploads/baocao-vi-pham"),
    branch => branch.UseStaticFiles());
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
