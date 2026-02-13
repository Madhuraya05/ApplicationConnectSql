using ApplicationConnectSql.Middlewares;

namespace ApplicationConnectSql.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<RequestLoggingMiddleware> logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            this.next = next;
            this.logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var user = context.User.Identity?.Name ?? "Anonymous";
            var ip = context.Connection.RemoteIpAddress?.ToString();
            logger.LogInformation("Incoming Requerst, {Method} {Path}", context.Request.Method, context.Request.Path);
            logger.LogInformation("About User {user} ip {ip}", user, ip);

            await next(context);

            logger.LogInformation("Outgoing Response, {StatusCode}", context.Response.StatusCode);
        }
    }
}
public static class RequestLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseLogReq(this IApplicationBuilder app)
    {
        return app.UseMiddleware<RequestLoggingMiddleware>();
    }
}
