namespace UserManagementAPI.Middleware;

public class SimpleTokenAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _token;

    public SimpleTokenAuthMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next = next;
        _token = config["Auth:ApiToken"] ?? "";
    }

    public async Task Invoke(HttpContext context)
    {
        // Swagger ve root endpointleri serbest (istersen kaldır)
        var path = context.Request.Path.Value ?? "";
        if (path.StartsWith("/swagger") || path == "/" || path.StartsWith("/health"))
        {
            await _next(context);
            return;
        }

        // API endpointlerini koru
        if (path.StartsWith("/api", StringComparison.OrdinalIgnoreCase))
        {
            var authHeader = context.Request.Headers.Authorization.ToString();

            // Beklenen: "Bearer <token>"
            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { error = "Unauthorized" });
                return;
            }

            var incomingToken = authHeader["Bearer ".Length..].Trim();

            if (string.IsNullOrWhiteSpace(_token) || !string.Equals(incomingToken, _token, StringComparison.Ordinal))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { error = "Unauthorized" });
                return;
            }
        }

        await _next(context);
    }
}
