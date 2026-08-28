using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Data;
using TaskManagement.API.Models;
using TaskManagement.API.Models.DTOs;

namespace TaskManagement.API.Services
{
    public class UserAdminService : IUserAdminService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserAdminService> _logger;

        public UserAdminService(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            ILogger<UserAdminService> logger)
        {
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        public async Task<List<ManagedUserDto>> GetAllUsersAsync()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .ToListAsync();

            var result = new List<ManagedUserDto>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new ManagedUserDto
                {
                    Id = user.Id,
                    Email = user.Email ?? "",
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    FullName = $"{user.FirstName} {user.LastName}".Trim(),
                    Roles = roles.ToList()
                });
            }

            return result;
        }

        public async Task<DeleteUserResultDto> DeleteUserAsync(string targetUserId, string currentAdminId)
        {
            if (string.IsNullOrWhiteSpace(targetUserId))
            {
                return new DeleteUserResultDto { Success = false, StatusCode = 400, Message = "User id is required." };
            }

            if (string.Equals(targetUserId, currentAdminId, StringComparison.Ordinal))
            {
                return new DeleteUserResultDto
                {
                    Success = false,
                    StatusCode = 400,
                    Message = "You cannot delete your own account."
                };
            }

            var user = await _userManager.FindByIdAsync(targetUserId);
            if (user == null)
            {
                return new DeleteUserResultDto { Success = false, StatusCode = 404, Message = "User not found." };
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Any(role => string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)))
            {
                return new DeleteUserResultDto
                {
                    Success = false,
                    StatusCode = 400,
                    Message = "Admin accounts cannot be deleted."
                };
            }

            var assignedTasks = await _context.Tasks
                .Where(t => t.AssignedToUserId == targetUserId)
                .ToListAsync();

            if (assignedTasks.Count > 0)
            {
                _context.Tasks.RemoveRange(assignedTasks);
                await _context.SaveChangesAsync();
            }

            var deleteResult = await _userManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
            {
                _logger.LogWarning("Failed to delete user {UserId}: {Errors}",
                    targetUserId, string.Join("; ", deleteResult.Errors.Select(e => e.Description)));
                return new DeleteUserResultDto
                {
                    Success = false,
                    StatusCode = 400,
                    Message = "Failed to delete user."
                };
            }

            _logger.LogInformation("Admin {AdminId} deleted user {UserId}", currentAdminId, targetUserId);
            return new DeleteUserResultDto
            {
                Success = true,
                StatusCode = 200,
                Message = "User deleted successfully."
            };
        }
    }
}
