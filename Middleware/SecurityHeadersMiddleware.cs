using Task3_SecureApi.Config;

namespace Task3_SecureApi.Middleware;

public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;
    private readonly AppSettings _settings;

    public SecurityHeadersMiddleware(RequestDelegate next, AppSettings settings)
    {
        _next = next;
        _settings = settings;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (_settings.SecurityHeaders.EnableXContentTypeOptions)
            context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
        
        if (_settings.SecurityHeaders.EnableXFrameOptions)
            context.Response.Headers.Append("X-Frame-Options", "DENY");
        
        if (_settings.SecurityHeaders.EnableReferrerPolicy)
            context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
        
        // Дополнительные заголовки (можно добавить)
        context.Response.Headers.Append("X-Permitted-Cross-Domain-Policies", "none");
        context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");

        await _next(context);
    }
}