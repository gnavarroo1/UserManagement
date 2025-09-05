using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services.Providers
{
    public class SqliteDatabaseService : BaseDatabaseService
    {
        public SqliteDatabaseService(UserManagementDbContext context, ILogger<SqliteDatabaseService> logger)
            : base(context, logger)
        {
        }

        public override async Task<User> CreateUserAsync(User user)
        {
            _logger.LogInformation("Creating user in SQLite database: {Email}", user.Email);
            return await base.CreateUserAsync(user);
        }

        public override async Task<User> UpdateUserAsync(User user)
        {
            _logger.LogInformation("Updating user in SQLite database: {UserId}", user.Id);
            return await base.UpdateUserAsync(user);
        }

        public override async Task<bool> DeleteUserAsync(int id)
        {
            _logger.LogInformation("Deleting user from SQLite database: {UserId}", id);
            return await base.DeleteUserAsync(id);
        }

        public override async Task<bool> UserExistsAsync(int id)
        {
            _logger.LogInformation("Checking if user exists in SQLite database: {UserId}", id);
            return await base.UserExistsAsync(id);
        }
    }
}