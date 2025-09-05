using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services.Providers
{
    public class PostgreSqlDatabaseService : BaseDatabaseService
    {
        public PostgreSqlDatabaseService(UserManagementDbContext context, ILogger<PostgreSqlDatabaseService> logger)
            : base(context, logger)
        {
        }

        public override async Task<User> CreateUserAsync(User user)
        {
            _logger.LogInformation("Creating user in PostgreSQL database: {Email}", user.Email);
            return await base.CreateUserAsync(user);
        }

        public override async Task<User> UpdateUserAsync(User user)
        {
            _logger.LogInformation("Updating user in PostgreSQL database: {UserId}", user.Id);
            return await base.UpdateUserAsync(user);
        }

        public override async Task<bool> DeleteUserAsync(int id)
        {
            _logger.LogInformation("Deleting user from PostgreSQL database: {UserId}", id);
            return await base.DeleteUserAsync(id);
        }

        public override async Task<bool> UserExistsAsync(int id)
        {
            _logger.LogInformation("Checking if user exists in PostgreSQL database: {UserId}", id);
            return await base.UserExistsAsync(id);
        }
    }
}