using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Task3_SecureApi.Config;
using Task3_SecureApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 1. Загружаем appsettings.json (обязательный)
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// 2. Добавляем переменные окружения с префиксом SECUREAPI_
builder.Configuration.AddEnvironmentVariables(prefix: "SECUREAPI_");

// 3. Добавляем аргументы командной строки (высший приоритет)
builder.Configuration.AddCommandLine(args);

// Привязываем настройки
var appSettings = new AppSettings();
builder.Configuration.Bind(appSettings);

// Ранняя валидация настроек
if (appSettings.Cors.AllowedOrigins == null || appSettings.Cors.AllowedOrigins.Count == 0)
{
    throw new InvalidOperationException("CORS: AllowedOrigins не могут быть пустыми. Укажите хотя бы один доверенный источник.");
}
if (appSettings.RateLimits.PermitLimit <= 0 || appSettings.RateLimits.WindowSeconds <= 0)
{
    throw new InvalidOperationException("RateLimit: PermitLimit и WindowSeconds должны быть положительными числами.");
}
if (appSettings.Mode != "Development" && appSettings.Mode != "Production")
{
    throw new InvalidOperationException("Mode должен быть Development или Production.");
}

// Регистрируем настройки для DI
builder.Services.Configure<AppSettings>(builder.Configuration);
builder.Services.AddSingleton(appSettings);

// Добавляем контроллеры
builder.Services.AddControllers();

// Настройка CORS на основе доверенных источников
builder.Services.AddCors(options =>
{
    options.AddPolicy("TrustedOrigins", policy =>
    {
        policy.WithOrigins(appSettings.Cors.AllowedOrigins.ToArray())
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Настройка Rate Limiting (разные лимиты для GET и POST)
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
    {
        var user = httpContext.User.Identity?.Name ?? httpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous";
        var method = httpContext.Request.Method;

        if (method == "POST")
        {
            return RateLimitPartition.GetFixedWindowLimiter(user, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = appSettings.RateLimits.PostPermitLimit,
                Window = TimeSpan.FromSeconds(appSettings.RateLimits.WindowSeconds),
                QueueLimit = appSettings.RateLimits.QueueLimit
            });
        }
        else
        {
            return RateLimitPartition.GetFixedWindowLimiter(user, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = appSettings.RateLimits.PermitLimit,
                Window = TimeSpan.FromSeconds(appSettings.RateLimits.WindowSeconds),
                QueueLimit = appSettings.RateLimits.QueueLimit
            });
        }
    });
});

var app = builder.Build();

// Middleware защитных заголовков
app.UseMiddleware<SecurityHeadersMiddleware>();

app.UseCors("TrustedOrigins");
app.UseRateLimiter();

// Условная обработка ошибок в зависимости от режима
if (appSettings.Mode == "Development")
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error");
}

app.MapControllers();

// Эндпоинт для боевого режима
app.MapGet("/error", (HttpContext context) =>
{
    return Results.Problem("Внутренняя ошибка сервера", statusCode: 500);
});

app.Run();