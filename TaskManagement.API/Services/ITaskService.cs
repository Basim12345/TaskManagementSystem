using TaskManagement.API.Models.DTOs;

namespace TaskManagement.API.Services
{
    public interface ITaskService
    {
        Task<List<TaskDto>> GetUserTasksAsync(string userId, bool isAdmin);
        Task<TaskDto?> GetTaskByIdAsync(int id, string userId, bool isAdmin);
        Task<TaskDto?> CreateTaskAsync(CreateTaskDto createTaskDto, string userId);
        Task<TaskDto?> UpdateTaskAsync(int id, CreateTaskDto updateTaskDto, string userId, bool isAdmin);
        Task<bool> DeleteTaskAsync(int id, string userId, bool isAdmin);
        Task<TaskStatisticsDto> GetTaskStatisticsAsync(string userId, bool isAdmin);
        Task<List<TaskDto>> SearchAndFilterTasksAsync(string userId, bool isAdmin, string? searchTerm, string? status, string? priority, string? category);
    }
}