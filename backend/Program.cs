using Backend.Auth;
using Backend.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Backend.Data;
using Microsoft.EntityFrameworkCore;
using Backend.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.Strict);
var connection = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connection))
    throw new InvalidOperationException("Задайте ConnectionStrings:Default перед запуском API.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connection));
builder.Services.AddScoped<RepairRequestService>();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IAppInfoService, AppInfoService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CurrentUser>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "PumpStation.Session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = false;
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();
const string vueOrigin = "http://localhost:5173";
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(vueOrigin).WithMethods("GET", "POST", "PATCH")
    .WithHeaders("Content-Type").AllowCredentials()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    if (app.Configuration["Lab11:Password"] is { Length: > 0 } password)
        await TrainingAccounts.InitializeAsync(app.Services, password);

    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "Казань-1 · Web API v1"));
}

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (RequestRuleException error) when (!context.Response.HasStarted)
    {
        await Results.Problem(statusCode: error.Status, detail: error.Message).ExecuteAsync(context);
    }
    catch (Exception error) when (!context.Response.HasStarted)
    {
        if (context.Items.TryGetValue("siteId", out var siteId))
            app.Logger.LogError("CreateRepairRequest failed; siteId={SiteId}; error={Error}",
                siteId, error.GetType().Name);
        else
            app.Logger.LogError("{Action} failed; error={Error}",
                context.Request.RouteValues["action"], error.GetType().Name);

        context.Response.Clear();
        await Results.Problem(statusCode: 500, title: "Сервер не смог обработать запрос.")
            .ExecuteAsync(context);
    }
});

if (app.Environment.IsDevelopment()) app.UseCors();

// Разрешаем браузерные изменения с собственного адреса и локального Vue.
app.Use(async (context, next) =>
{
    var req = context.Request;
    if ((HttpMethods.IsPost(req.Method) || HttpMethods.IsPatch(req.Method)) &&
        req.Headers.TryGetValue("Origin", out var origin) &&
        origin != $"{req.Scheme}://{req.Host}" &&
        !(app.Environment.IsDevelopment() && origin == vueOrigin))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;
    }
    await next();
});
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
