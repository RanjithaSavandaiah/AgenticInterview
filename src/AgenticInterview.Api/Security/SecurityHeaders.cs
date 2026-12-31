namespace AgenticInterview.Api.Security;

public static class SecurityHeaders
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) => app.Use((context, next) =>
    {
        var headers = context.Response.Headers;
        headers.XContentTypeOptions = "nosniff";
        headers.XFrameOptions = "DENY";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        headers["Permissions-Policy"] = "camera=(self), microphone=(self), geolocation=()";

        // Script sources are left open because AdSense loads from a changing set of hosts.
        headers.ContentSecurityPolicy = "base-uri 'self'; object-src 'none'; frame-ancestors 'none'; form-action 'self'";
        return next(context);
    });
}
