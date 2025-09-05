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
using Moq;
using Xunit;
using UserManagementAPI.Middleware;

namespace UserManagementAPI.Tests.Middleware
{
    public class RequestLoggingMiddlewareTests
    {
        private readonly TestServer _server;
        private readonly HttpClient _client;
        private readonly Mock<ILogger<RequestLoggingMiddleware>> _loggerMock;

        public RequestLoggingMiddlewareTests()
        {
            _loggerMock = new Mock<ILogger<RequestLoggingMiddleware>>();

            // Configurar el servidor de prueba
            var hostBuilder = new HostBuilder()
                .ConfigureWebHost(webHost =>
                {
                    webHost.UseTestServer();
                    webHost.ConfigureServices(services =>
                    {
                        services.AddSingleton(_loggerMock.Object);
                        services.AddControllers();
                    });
                    webHost.Configure(app =>
                    {
                        app.UseRequestLogging();
                        app.Use((HttpContext context, RequestDelegate next) =>
                        {
                            context.Response.StatusCode = 200;
                            return context.Response.WriteAsync("OK");
                        });
                    });
                });

            var host = hostBuilder.Start();
            _server = host.GetTestServer();
            _client = _server.CreateClient();
        }

        [Fact]
        public async Task Request_LogsStartAndEnd()
        {
            // Act
            var response = await _client.GetAsync("/api/test");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            
            // Verificar que se registró el inicio y fin de la solicitud
            // Nota: En un entorno real, verificaríamos los logs directamente
            // Aquí solo podemos verificar que la respuesta fue exitosa
            _loggerMock.Verify(
                x => x.Log(
                    It.IsAny<LogLevel>(),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Request started")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);

            _loggerMock.Verify(
                x => x.Log(
                    It.IsAny<LogLevel>(),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Request completed")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task MultipleRequests_LogsEachRequest()
        {
            // Act
            await _client.GetAsync("/api/test1");
            await _client.GetAsync("/api/test2");
            await _client.GetAsync("/api/test3");

            // Assert
            // Verificar que se registraron múltiples solicitudes
            _loggerMock.Verify(
                x => x.Log(
                    It.IsAny<LogLevel>(),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Request started")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Exactly(3));

            _loggerMock.Verify(
                x => x.Log(
                    It.IsAny<LogLevel>(),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Request completed")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Exactly(3));
        }
    }
}