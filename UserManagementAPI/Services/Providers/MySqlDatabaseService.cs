using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services.Providers
{
    public class MySqlDatabaseService : BaseDatabaseService
    {
        public MySqlDatabaseService(UserManagementDbContext context, ILogger<MySqlDatabaseService> logger)
            : base(context, logger)
        {
        }

        public override async Task<User> CreateUserAsync(User user)
        {
            _logger.LogInformation("Creating user in MySQL database: {Email}", user.Email);
            return await base.CreateUserAsync(user);
        }

        public override async Task<User> UpdateUserAsync(User user)
        {
            _logger.LogInformation("Updating user in MySQL database: {UserId}", user.Id);
            return await base.UpdateUserAsync(user);
        }

        public override async Task<bool> DeleteUserAsync(int id)
        {
            _logger.LogInformation("Deleting user from MySQL database: {UserId}", id);
            return await base.DeleteUserAsync(id);
        }

        public override async Task<bool> UserExistsAsync(int id)
        {
            _logger.LogInformation("Checking if user exists in MySQL database: {UserId}", id);
            return await base.UserExistsAsync(id);
        }
    }
}