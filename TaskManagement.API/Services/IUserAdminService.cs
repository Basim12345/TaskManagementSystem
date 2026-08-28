using TaskManagement.API.Models.DTOs;

namespace TaskManagement.API.Services
{
    public interface IUserAdminService
    {
        Task<List<ManagedUserDto>> GetAllUsersAsync();
        Task<DeleteUserResultDto> DeleteUserAsync(string targetUserId, string currentAdminId);
    }
}
