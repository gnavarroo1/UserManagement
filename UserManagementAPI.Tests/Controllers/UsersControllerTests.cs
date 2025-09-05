using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using UserManagementAPI.Controllers;
using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Tests.Controllers
{
    public class UsersControllerTests
    {
        private readonly UsersController _controller;
        private readonly UserManagementDbContext _context;
        private readonly Mock<ILogger<UsersController>> _loggerMock;

        public UsersControllerTests()
        {
            // Configurar el contexto de base de datos en memoria
            var options = new DbContextOptionsBuilder<UserManagementDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new UserManagementDbContext(options);
            _loggerMock = new Mock<ILogger<UsersController>>();
            _controller = new UsersController(_context, _loggerMock.Object);

            // Agregar datos de prueba
            SeedDatabase();
        }

        private void SeedDatabase()
        {
            _context.Users.AddRange(
                new User
                {
                    Id = 1,
                    FirstName = "Juan",
                    LastName = "Pérez",
                    Email = "juan.perez@email.com",
                    PhoneNumber = "+1234567890",
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5)
                },
                new User
                {
                    Id = 2,
                    FirstName = "María",
                    LastName = "González",
                    Email = "maria.gonzalez@email.com",
                    PhoneNumber = "+0987654321",
                    CreatedAt = DateTime.UtcNow.AddDays(-8),
                    UpdatedAt = DateTime.UtcNow.AddDays(-3)
                },
                new User
                {
                    Id = 3,
                    FirstName = "Carlos",
                    LastName = "Rodríguez",
                    Email = "carlos.rodriguez@email.com",
                    PhoneNumber = "+1122334455",
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1)
                }
            );

            _context.SaveChanges();
        }

        [Fact]
        public async Task GetUsers_ReturnsAllUsers()
        {
            // Act
            var result = await _controller.GetUsers();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            // Convertir a diccionario para acceder a las propiedades
            var properties = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(System.Text.Json.JsonSerializer.Serialize(okResult.Value));
            Assert.True(properties.ContainsKey("Users"));
            // Verificar que hay usuarios
            var usersJson = System.Text.Json.JsonSerializer.Serialize(properties["Users"]);
            var users = System.Text.Json.JsonSerializer.Deserialize<List<User>>(usersJson);
            Assert.Equal(3, users.Count);
        }

        [Fact]
        public async Task GetUser_WithValidId_ReturnsUser()
        {
            // Act
            var result = await _controller.GetUser(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var user = Assert.IsType<User>(okResult.Value);
            Assert.Equal(1, user.Id);
            Assert.Equal("Juan", user.FirstName);
            Assert.Equal("Pérez", user.LastName);
        }

        [Fact]
        public async Task GetUser_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var result = await _controller.GetUser(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateUser_WithValidData_ReturnsCreatedUser()
        {
            // Arrange
            var newUser = new User
            {
                FirstName = "Ana",
                LastName = "Martínez",
                Email = "ana.martinez@email.com",
                PhoneNumber = "+5544332211"
            };

            // Act
            var result = await _controller.CreateUser(newUser);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var user = Assert.IsType<User>(createdResult.Value);
            Assert.Equal("Ana", user.FirstName);
            Assert.Equal("Martínez", user.LastName);
            Assert.Equal("ana.martinez@email.com", user.Email);
            Assert.NotEqual(default, user.Id);
            Assert.NotEqual(default, user.CreatedAt);
            // La propiedad UpdatedAt puede ser null en la creación
            // Assert.NotEqual(default, user.UpdatedAt);
        }

        [Fact]
        public async Task CreateUser_WithDuplicateEmail_ReturnsBadRequest()
        {
            // Arrange
            var newUser = new User
            {
                FirstName = "Duplicado",
                LastName = "Email",
                Email = "juan.perez@email.com", // Email ya existente
                PhoneNumber = "+9988776655"
            };

            // Act
            var result = await _controller.CreateUser(newUser);

            // Assert
            var conflictResult = Assert.IsType<ConflictObjectResult>(result.Result);
            Assert.Contains("A user with this email already exists", conflictResult.Value.ToString());
        }

        [Fact]
        public async Task UpdateUser_WithValidData_ReturnsNoContent()
        {
            // Arrange
            var updatedUser = new User
            {
                Id = 2,
                FirstName = "María Actualizada",
                LastName = "González Actualizada",
                Email = "maria.gonzalez@email.com",
                PhoneNumber = "+0987654321"
            };

            // Act
            var result = await _controller.UpdateUser(2, updatedUser);

            // Assert
            Assert.IsType<NoContentResult>(result);

            // Verificar que el usuario se actualizó en la base de datos
            var userInDb = await _context.Users.FindAsync(2);
            Assert.Equal("María Actualizada", userInDb!.FirstName);
            Assert.Equal("González Actualizada", userInDb.LastName);
        }

        [Fact]
        public async Task UpdateUser_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var updatedUser = new User
            {
                Id = 999,
                FirstName = "No Existe",
                LastName = "Usuario",
                Email = "no.existe@email.com",
                PhoneNumber = "+1231231234"
            };

            // Act
            var result = await _controller.UpdateUser(999, updatedUser);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task UpdateUser_WithMismatchedId_ReturnsBadRequest()
        {
            // Arrange
            var updatedUser = new User
            {
                Id = 3, // ID diferente al de la ruta
                FirstName = "Mismatch",
                LastName = "ID",
                Email = "mismatch.id@email.com",
                PhoneNumber = "+9876543210"
            };

            // Act
            var result = await _controller.UpdateUser(2, updatedUser);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task DeleteUser_WithValidId_ReturnsNoContent()
        {
            // Act
            var result = await _controller.DeleteUser(3);

            // Assert
            Assert.IsType<NoContentResult>(result);

            // Verificar que el usuario se eliminó de la base de datos
            var userInDb = await _context.Users.FindAsync(3);
            Assert.Null(userInDb);
        }

        [Fact]
        public async Task DeleteUser_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var result = await _controller.DeleteUser(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}