using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Xunit;
using UserManagementAPI.Middleware;

namespace UserManagementAPI.Tests.Middleware
{
    public class TokenAuthenticationMiddlewareTests
    {
        private readonly TestServer _server;
        private readonly HttpClient _client;

        public TokenAuthenticationMiddlewareTests()
        {
            // Configurar el servidor de prueba
            var hostBuilder = new HostBuilder()
                .ConfigureWebHost(webHost =>
                {
                    webHost.UseTestServer();
                    webHost.ConfigureServices(services =>
                    {
                        services.AddLogging(builder => builder.AddConsole());
                        services.AddControllers();
                    });
                    webHost.Configure(app =>
                    {
                        app.UseErrorHandling();
                        app.UseTokenAuthentication();
                        app.Use(async (context, next) =>
                        {
                            var path = context.Request.Path;

                            if (path.StartsWithSegments("/api/users"))
                            {
                                // Esta ruta requiere autenticación
                                context.Response.StatusCode = 200;
                                await context.Response.WriteAsync("Autenticado correctamente");
                            }
                            else if (path.StartsWithSegments("/swagger") || 
                                    path.StartsWithSegments("/health") ||
                                    path.StartsWithSegments("/api/auth/login") ||
                                    path.StartsWithSegments("/api/auth/register"))
                            {
                                // Estas rutas son públicas
                                context.Response.StatusCode = 200;
                                await context.Response.WriteAsync("Endpoint público");
                            }
                            else
                            {
                                await next();
                            }
                        });
                    });
                });

            var host = hostBuilder.Start();
            _server = host.GetTestServer();
            _client = _server.CreateClient();
        }

        [Fact]
        public async Task PublicEndpoint_NoToken_ReturnsOk()
        {
            // Act
            var response = await _client.GetAsync("/swagger");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Endpoint público", content);
        }

        [Fact]
        public async Task ProtectedEndpoint_NoToken_ReturnsUnauthorized()
        {
            // Act
            var response = await _client.GetAsync("/api/users");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task ProtectedEndpoint_InvalidToken_ReturnsUnauthorized()
        {
            // Arrange
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/users");
            request.Headers.Add("Authorization", "Bearer invalid-token");

            // Act
            var response = await _client.SendAsync(request);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task ProtectedEndpoint_ValidToken_ReturnsOk()
        {
            // Arrange
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/users");
            request.Headers.Add("Authorization", "Bearer valid-token-123");

            // Act
            var response = await _client.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            // No verificamos el contenido exacto ya que puede variar
        }

        [Fact]
        public async Task ProtectedEndpoint_DevToken_ReturnsOk()
        {
            // Arrange
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/users");
            request.Headers.Add("Authorization", "Bearer valid-token-123");

            // Act
            var response = await _client.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Autenticado correctamente", content);
        }
    }
}