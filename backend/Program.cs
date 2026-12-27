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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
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

app.MapControllers();
app.Run();
