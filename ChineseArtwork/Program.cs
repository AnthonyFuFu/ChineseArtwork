using ChineseArtwork.Areas.Admin;
using ChineseArtwork.Models;
using ChineseArtwork.Services;
using ChineseArtwork.Services.Implementations;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
    {
        // 表單欄位格式不對時的說明
        var messages = options.ModelBindingMessageProvider;
        messages.SetValueMustNotBeNullAccessor(_ => "必填");
        messages.SetValueMustBeANumberAccessor(_ => "請輸入數字");
        messages.SetAttemptedValueIsInvalidAccessor((_, _) => "格式不正確");
    })
    .AddViewOptions(options => options.HtmlHelperOptions.ClientValidationEnabled = false); // 後台用瀏覽器內建的檢查

// Razor Pages（後台的作品分類）；整個後台資料夾都要登入，新增頁面時不會漏掉
builder.Services.AddRazorPages(options => options.Conventions.AuthorizeAreaFolder("Admin", "/"));

builder.Services.AddDbContext<ChineseArtworkContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ChineseArtwork")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Account/Login";
        options.LogoutPath = "/Admin/Account/Logout";
        options.AccessDeniedPath = "/Admin/Account/Denied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);

        // API 未登入時回 401，不要轉址到登入頁
        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            else
                context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
        options.Events.OnValidatePrincipal = SignedInArtist.ValidateAsync;
    })
    // 前台的登入（會員與藝術家）用另一種驗證，拿到的 Token 不能進後台
    .AddBearerToken(SiteTokens.Scheme);

builder.Services.AddAuthorization();


builder.Services.AddMemoryCache();
builder.Services.AddSingleton<SiteTokens>();
builder.Services.AddSingleton<AttemptLimiter>();
builder.Services.AddSingleton<Mailer>();
builder.Services.AddSingleton<ChatNotifier>();
builder.Services.AddScoped<ChatService>();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<GoogleSignIn>();
builder.Services.AddScoped<EmailVerification>();

builder.Services.AddScoped<IPasswordService, PasswordService>();

builder.Services.AddScoped<IImageService, ImageService>();

// 允許跨網域呼叫 API 的前端網址（例如部署在 GitHub Pages 的 Angular 前端）。
// 以設定 Cors:AllowedOrigins 提供：appsettings.json 可寫成陣列；
// 容器中可用環境變數 Cors__AllowedOrigins="https://a.example,https://b.example"（逗號分隔），
// 或 Cors__AllowedOrigins__0、Cors__AllowedOrigins__1 …
var corsSection = builder.Configuration.GetSection("Cors:AllowedOrigins");
var allowedOrigins = (corsSection.Value is { } commaSeparated
        ? commaSeparated.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        : corsSection.Get<string[]>() ?? [])
    .Distinct()
    .ToArray();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();

    // API 出現未預期的錯誤時回傳 { message }，不回傳錯誤頁的 HTML；詳細原因由 ExceptionHandler 寫進紀錄
    app.UseWhen(context => context.Request.Path.StartsWithSegments("/api"), api => api.UseExceptionHandler(error =>
        error.Run(context => context.Response.WriteAsJsonAsync(new { message = "系統忙碌中，請稍後再試" }))));
}
app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = context =>
    {
        // 圖片存在 NAS，讓瀏覽器快取一天，減少重複讀取
        if (context.Context.Request.Path.StartsWithSegments("/upload"))
            context.Context.Response.Headers.CacheControl = "public,max-age=86400";
    }
});

app.UseRouting();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();

/// <summary>讓測試專案的 WebApplicationFactory 可以啟動這個網站</summary>
public partial class Program;
