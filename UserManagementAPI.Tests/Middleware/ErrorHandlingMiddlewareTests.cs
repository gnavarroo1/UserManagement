using System;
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
    public class ErrorHandlingMiddlewareTests
    {
        private readonly TestServer _server;
        private readonly HttpClient _client;

        public ErrorHandlingMiddlewareTests()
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
                        app.Use((HttpContext context, RequestDelegate next) =>
                        {
                            var path = context.Request.Path;

                            if (path.StartsWithSegments("/api/test/notfound"))
                            {
                                throw new KeyNotFoundException("Recurso no encontrado");
                            }
                            else if (path.StartsWithSegments("/api/test/badrequest"))
                            {
                                throw new ArgumentException("Solicitud inválida");
                            }
                            else if (path.StartsWithSegments("/api/test/unauthorized"))
                            {
                                throw new UnauthorizedAccessException("No autorizado");
                            }
                            else if (path.StartsWithSegments("/api/test/error"))
                            {
                                throw new Exception("Error interno del servidor");
                            }
                            else
                            {
                                context.Response.StatusCode = 200;
                                return context.Response.WriteAsync("OK");
                            }
                        });
                    });
                });

            var host = hostBuilder.Start();
            _server = host.GetTestServer();
            _client = _server.CreateClient();
        }

        [Fact]
        public async Task NotFound_ReturnsNotFoundStatusCode()
        {
            // Act
            var response = await _client.GetAsync("/api/test/notfound");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Contains("Recurso no encontrado", content);
        }

        [Fact]
        public async Task BadRequest_ReturnsBadRequestStatusCode()
        {
            // Act
            var response = await _client.GetAsync("/api/test/badrequest");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Contains("Invalid request", content);
        }

        [Fact]
        public async Task Unauthorized_ReturnsUnauthorizedStatusCode()
        {
            // Act
            var response = await _client.GetAsync("/api/test/unauthorized");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Contains("No autorizado", content);
        }

        [Fact]
        public async Task InternalError_ReturnsInternalServerErrorStatusCode()
        {
            // Act
            var response = await _client.GetAsync("/api/test/error");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Contains("An internal", content);
        }

        [Fact]
        public async Task NoError_ReturnsOkStatusCode()
        {
            // Act
            var response = await _client.GetAsync("/api/test/ok");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("OK", content);
        }
    }
}