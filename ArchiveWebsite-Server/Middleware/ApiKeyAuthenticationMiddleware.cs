using System.Security.Cryptography;
using ArchiveWebsite_Server.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace ArchiveWebsite_Server.Middleware;

public class ApiKeyAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ApiKeyOptions _apiKeyOptions;

    public ApiKeyAuthenticationMiddleware(RequestDelegate next, IOptions<ApiKeyOptions> apiKeyOptions)
    {
        _next = next;
        _apiKeyOptions = apiKeyOptions.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            if (context.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            {
                await _next(context);
                return;
            }

            if (_apiKeyOptions.Key == Guid.Empty
                || !context.Request.Headers.TryGetValue("API-Key", out var apiKeyHeader)
                || apiKeyHeader.Count != 1
                || !Guid.TryParse(apiKeyHeader[0], out var providedGuid)
                || !CryptographicOperations.FixedTimeEquals(
                    providedGuid.ToByteArray(),
                    _apiKeyOptions.Key.ToByteArray()))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { error = "Authentication is required." });
                return;
            }

            await _next(context);
        }
        else {
            await _next(context);
            return;
        }
    }
}