using System.Text.Json;

namespace UserManagementAPI.Middleware
{
    public class TokenAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TokenAuthenticationMiddleware> _logger;
        private readonly IConfiguration _configuration;

        public TokenAuthenticationMiddleware(
            RequestDelegate next, 
            ILogger<TokenAuthenticationMiddleware> logger,
            IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (IsPublicEndpoint(context.Request.Path))
            {
                await _next(context);
                return;
            }

            var token = ExtractToken(context.Request);
            
            if (string.IsNullOrEmpty(token))
            {
                _logger.LogWarning("Missing authorization token for {Path}", context.Request.Path);
                await WriteUnauthorizedResponse(context, "Authorization token is required");
                return;
            }

            if (!IsValidToken(token))
            {
                _logger.LogWarning("Invalid authorization token for {Path}", context.Request.Path);
                await WriteUnauthorizedResponse(context, "Invalid authorization token");
                return;
            }

            _logger.LogInformation("Token validation successful for {Path}", context.Request.Path);
            await _next(context);
        }

        private static bool IsPublicEndpoint(string path)
        {
            var publicEndpoints = new[]
            {
                "/swagger",
                "/health",
                "/api/auth/login",
                "/api/auth/register"
            };

            return publicEndpoints.Any(endpoint => 
                path.StartsWith(endpoint, StringComparison.OrdinalIgnoreCase));
        }

        private static string? ExtractToken(HttpRequest request)
        {
            var authHeader = request.Headers.Authorization.FirstOrDefault();
            
            if (string.IsNullOrEmpty(authHeader))
                return null;

            if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return authHeader[7..]; // Remove "Bearer " prefix
            }

            return authHeader;
        }

        private bool IsValidToken(string token)
        {
            var validTokens = _configuration.GetSection("Authentication:ValidTokens").Get<string[]>() 
                             ?? new[] { "valid-token-123", "admin-token-456" };

            return validTokens.Contains(token);
        }

        private static async Task WriteUnauthorizedResponse(HttpContext context, string message)
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";

            var response = new
            {
                StatusCode = 401,
                Message = "Unauthorized",
                Details = message,
                Timestamp = DateTime.UtcNow
            };

            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(jsonResponse);
        }
    }

    public static class TokenAuthenticationMiddlewareExtensions
    {
        public static IApplicationBuilder UseTokenAuthentication(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<TokenAuthenticationMiddleware>();
        }
    }
}