namespace Task3_SecureApi.Config;

public class AppSettings
{
    public string Mode { get; set; } = "Development"; // Development / Production
    public CorsSettings Cors { get; set; } = new();
    public RateLimitSettings RateLimits { get; set; } = new();
    public SecurityHeadersSettings SecurityHeaders { get; set; } = new();
}

public class CorsSettings
{
    public List<string> AllowedOrigins { get; set; } = new();
}

public class RateLimitSettings
{
    public int PermitLimit { get; set; } = 10;      // общее число запросов
    public int WindowSeconds { get; set; } = 60;    // окно в секундах
    public int QueueLimit { get; set; } = 2;        // очередь при превышении
    // Можно добавить отдельные лимиты для POST
    public int PostPermitLimit { get; set; } = 5;
}

public class SecurityHeadersSettings
{
    public bool EnableXContentTypeOptions { get; set; } = true;
    public bool EnableXFrameOptions { get; set; } = true;
    public bool EnableReferrerPolicy { get; set; } = true;
}