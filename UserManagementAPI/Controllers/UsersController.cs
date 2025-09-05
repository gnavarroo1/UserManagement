using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserManagementDbContext _context;
        private readonly ILogger<UsersController> _logger;

        public UsersController(UserManagementDbContext context, ILogger<UsersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<object>> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                if (page <= 0)
                {
                    return BadRequest("Page number must be greater than 0");
                }
                
                if (pageSize <= 0 || pageSize > 100)
                {
                    return BadRequest("Page size must be between 1 and 100");
                }
                
                _logger.LogInformation("Retrieving users - Page: {Page}, PageSize: {PageSize}", page, pageSize);
                
                var totalUsers = await _context.Users.CountAsync();
                var users = await _context.Users
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
                
                var result = new
                {
                    Users = users,
                    TotalCount = totalUsers,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalUsers / pageSize)
                };
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid user ID provided: {UserId}", id);
                    return BadRequest("User ID must be a positive number");
                }
                
                _logger.LogInformation("Retrieving user with ID: {UserId}", id);
                var user = await _context.Users.FindAsync(id);

                if (user == null)
                {
                    _logger.LogWarning("User with ID {UserId} not found", id);
                    return NotFound($"User with ID {id} not found");
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user with ID: {UserId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<User>> CreateUser(User user)
        {
            try
            {
                if (user == null)
                {
                    return BadRequest("User data is required");
                }
                
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .Select(x => new { Field = x.Key, Errors = x.Value?.Errors.Select(e => e.ErrorMessage) ?? Enumerable.Empty<string>() })
                        .ToList();
                    return BadRequest(new { Message = "Validation failed", Errors = errors });
                }

                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == user.Email!);
                
                if (existingUser != null)
                {
                    return Conflict("A user with this email already exists");
                }

                user.CreatedAt = DateTime.UtcNow;
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation("User created with ID: {UserId}", user.Id);
                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, User user)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid user ID provided: {UserId}", id);
                    return BadRequest("User ID must be a positive number");
                }
                
                if (id != user.Id)
                {
                    return BadRequest("ID mismatch");
                }

                if (user == null)
                {
                    return BadRequest("User data is required");
                }
                
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                         .Where(x => x.Value?.Errors.Count > 0)
                         .Select(x => new { Field = x.Key, Errors = x.Value?.Errors.Select(e => e.ErrorMessage) ?? Enumerable.Empty<string>() })
                         .ToList();
                    return BadRequest(new { Message = "Validation failed", Errors = errors });
                }

                var existingUser = await _context.Users.FindAsync(id);
                if (existingUser == null)
                {
                    _logger.LogWarning("User with ID {UserId} not found for update", id);
                    return NotFound($"User with ID {id} not found");
                }

                var emailExists = await _context.Users
                    .AnyAsync(u => u.Email == user.Email! && u.Id != id);
                
                if (emailExists)
                {
                    return Conflict("A user with this email already exists");
                }
                existingUser.FirstName = user.FirstName;
                existingUser.LastName = user.LastName;
                existingUser.Email = user.Email;
                existingUser.PhoneNumber = user.PhoneNumber;
                existingUser.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                
                _logger.LogInformation("User with ID {UserId} updated successfully", id);
                return NoContent();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex, "Concurrency conflict when updating user with ID: {UserId}", id);
                
                var userExists = await _context.Users.AnyAsync(u => u.Id == id);
                if (!userExists)
                {
                    return NotFound($"User with ID {id} no longer exists");
                }
                
                return Conflict("The user was modified by another process. Please refresh and try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user with ID: {UserId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid user ID provided: {UserId}", id);
                    return BadRequest("User ID must be a positive number");
                }
                
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    _logger.LogWarning("User with ID {UserId} not found for deletion", id);
                    return NotFound($"User with ID {id} not found");
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation("User with ID {UserId} deleted successfully", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user with ID: {UserId}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}