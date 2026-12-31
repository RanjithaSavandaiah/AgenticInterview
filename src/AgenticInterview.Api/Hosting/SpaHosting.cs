using System.Text.RegularExpressions;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.FileProviders;
using Microsoft.Net.Http.Headers;

namespace AgenticInterview.Api.Hosting;

/// <summary>
/// Serves the Angular build from wwwroot. Public pages are complete HTML files, so visitors and search engines see
/// content before any script runs. During development, the Angular dev server does this instead.
/// </summary>
public static partial class SpaHosting
{
    private const string NotFoundPage = "not-found/index.html";

    /// <summary>The page without content that Angular fills in the browser.</summary>
    private const string EmptyPage = "index.csr.html";

    // API paths must stay a plain 404 instead of returning a page.
    private const string Pages = "{*path:regex(^(?!(api|hubs|health|openapi)(/|$)).*$):nonfile}";

    /// <summary>Pages behind the login, which are rendered in the browser. app.routes.server.ts has the same list.</summary>
    private static readonly string[] PersonalPages = ["/start", "/interview", "/interviews", "/progress", "/account", "/hr-dashboard"];

    public static IServiceCollection AddSpaHosting(this IServiceCollection services) => services.AddResponseCompression(options =>
    {
        // API responses are excluded: compressing secrets next to user input over HTTPS enables BREACH.
        options.EnableForHttps = true;
        options.MimeTypes = ["text/html", "text/css", "text/javascript", "application/javascript", "image/svg+xml"];
        options.Providers.Add<BrotliCompressionProvider>();
        options.Providers.Add<GzipCompressionProvider>();
    });

    public static IApplicationBuilder UseSpaFiles(this IApplicationBuilder app) => app
        .UseResponseCompression()
        .UseStaticFiles(CachedFiles());

    public static void MapPages(this WebApplication app)
    {
        // The constraints of the second pattern do not match an empty path.
        foreach (var pattern in new[] { "/", Pages })
        {
            app.MapFallback(pattern, (HttpContext context) => FindPage(context, app.Environment.WebRootFileProvider))
                .WithMetadata(new HttpMethodMetadata([HttpMethods.Get, HttpMethods.Head]))
                .AllowAnonymous();
        }
    }

    private static IResult FindPage(HttpContext context, IFileProvider files)
    {
        context.Response.Headers.CacheControl = "no-cache";

        // "/guides" and "/guides/" both mean "/guides/index.html". A redirect would only cost time.
        if (Page($"{context.Request.Path.Value!.TrimEnd('/')}/index.html") is { } page)
        {
            return page;
        }

        if (PersonalPages.Any(path => context.Request.Path.StartsWithSegments(path)) && Page(EmptyPage) is { } emptyPage)
        {
            return emptyPage;
        }

        // A real 404: search engines treat a friendly page with status 200 as a mistake of the site.
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return Page(NotFoundPage) ?? Results.NotFound();

        // The date lets browsers ask whether a page has changed instead of loading it again.
        IResult? Page(string path) => files.GetFileInfo(path) is { Exists: true, PhysicalPath: { } file } info
            ? Results.File(file, "text/html; charset=utf-8", lastModified: info.LastModified)
            : null;
    }

    private static StaticFileOptions CachedFiles() => new()
    {
        OnPrepareResponse = context => context.Context.Response.Headers[HeaderNames.CacheControl] =
            FingerprintedFile().IsMatch(context.File.Name) ? "public, max-age=31536000, immutable" : "no-cache"
    };

    /// <summary>The files written by the Angular build, such as <c>main-ODKQNTDI.js</c> or <c>inter-latin-lvEUoP-V.woff2</c>.</summary>
    [GeneratedRegex(@"^(main|chunk|styles|inter)-[\w-]*[\w-]{8}\.(js|css|woff2)$")]
    private static partial Regex FingerprintedFile();
}
