namespace ApiManagement.Middleware;

/// <summary>
/// API Versioning Middleware - Requirement 3
/// Handles API version routing via headers and URL path
/// </summary>
public class ApiVersioningMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiVersioningMiddleware> _logger;
    private const string ApiVersionHeader = "X-Api-Version";
    private const string DefaultVersion = "1.0";

    public ApiVersioningMiddleware(RequestDelegate next, ILogger<ApiVersioningMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestedVersion = GetRequestedVersion(context);
        
        // Store version in HttpContext for downstream use
        context.Items["ApiVersion"] = requestedVersion;
        
        // Add version to response headers
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Api-Version"] = requestedVersion;
            context.Response.Headers["X-Api-Supported-Versions"] = "1.0, 2.0";
            context.Response.Headers["X-Api-Deprecated-Versions"] = "";
            return Task.CompletedTask;
        });

        // Validate version
        if (!IsValidVersion(requestedVersion))
        {
            _logger.LogWarning("Invalid API version requested: {Version}", requestedVersion);
            
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";
            
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Invalid API Version",
                message = $"API version '{requestedVersion}' is not supported",
                supportedVersions = new[] { "1.0", "2.0" }
            });
            return;
        }

        // Check for deprecated version warnings
        if (IsDeprecatedVersion(requestedVersion))
        {
            context.Response.Headers["X-Api-Deprecated-Warning"] = 
                $"API version {requestedVersion} is deprecated. Please migrate to a newer version.";
        }

        _logger.LogDebug("Processing request with API version: {Version}", requestedVersion);
        
        await _next(context);
    }

    private string GetRequestedVersion(HttpContext context)
    {
        // Priority: Header > Query > URL Path > Default
        
        // 1. Check header
        if (context.Request.Headers.TryGetValue(ApiVersionHeader, out var headerVersion) 
            && !string.IsNullOrEmpty(headerVersion))
        {
            return headerVersion.ToString();
        }

        // 2. Check query string
        if (context.Request.Query.TryGetValue("api-version", out var queryVersion) 
            && !string.IsNullOrEmpty(queryVersion))
        {
            return queryVersion.ToString();
        }

        // 3. Check URL path (e.g., /api/v1/products or /api/v2/products)
        var path = context.Request.Path.Value ?? "";
        if (path.Contains("/v2/"))
        {
            return "2.0";
        }
        if (path.Contains("/v1/"))
        {
            return "1.0";
        }

        // 4. Default version
        return DefaultVersion;
    }

    private static bool IsValidVersion(string version)
    {
        return version switch
        {
            "1.0" or "1" => true,
            "2.0" or "2" => true,
            _ => false
        };
    }

    private static bool IsDeprecatedVersion(string version)
    {
        // Currently no deprecated versions
        return false;
    }
}

/// <summary>
/// API Version attribute for controllers
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class ApiVersionAttribute : Attribute
{
    public string Version { get; }
    public bool Deprecated { get; set; }

    public ApiVersionAttribute(string version)
    {
        Version = version;
    }
}
