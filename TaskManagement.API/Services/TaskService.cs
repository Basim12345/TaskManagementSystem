//using Microsoft.AspNetCore.SignalR;
//using Microsoft.EntityFrameworkCore;
//using TaskManagement.API.Data;
//using TaskManagement.API.Hubs;
//using TaskManagement.API.Models;

//namespace TaskManagement.API.Services
//{
//    public class TaskService
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly ILogger<TaskService> _logger;
//        private readonly IHubContext<TaskHub> _hubContext;

//        public TaskService(
//            ApplicationDbContext context,
//            ILogger<TaskService> logger,
//            IHubContext<TaskHub> hubContext)
//        {
//            _context = context;
//            _logger = logger;
//            _hubContext = hubContext;
//        }

//        public async Task<List<TaskDto>> GetUserTasksAsync(string userId, bool isAdmin)
//        {
//            try
//            {
//                var query = _context.Tasks.Include(t => t.AssignedToUser).AsQueryable();

//                if (!isAdmin)
//                    query = query.Where(t => t.AssignedToUserId == userId);

//                var tasks = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
//                return tasks.Select(MapToDto).ToList();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting tasks");
//                return new List<TaskDto>();
//            }
//        }

//        public async Task<TaskDto?> GetTaskByIdAsync(int id, string userId, bool isAdmin)
//        {
//            try
//            {
//                var task = await _context.Tasks
//                    .Include(t => t.AssignedToUser)
//                    .FirstOrDefaultAsync(t => t.Id == id);

//                if (task == null || (!isAdmin && task.AssignedToUserId != userId))
//                    return null;

//                return MapToDto(task);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting task {TaskId}", id);
//                return null;
//            }
//        }

//        public async Task<TaskDto?> CreateTaskAsync(CreateTaskDto createTaskDto, string userId)
//        {
//            try
//            {
//                var task = new TaskItem
//                {
//                    Title = createTaskDto.Title,
//                    Description = createTaskDto.Description,
//                    Status = Enum.Parse<TaskStatus>(createTaskDto.Status),
//                    Priority = Enum.Parse<TaskPriority>(createTaskDto.Priority),
//                    Category = createTaskDto.Category,
//                    DueDate = createTaskDto.DueDate,
//                    AssignedToUserId = string.IsNullOrEmpty(createTaskDto.AssignedToUserId)
//                        ? userId
//                        : createTaskDto.AssignedToUserId,
//                    CreatedAt = DateTime.UtcNow
//                };

//                _context.Tasks.Add(task);
//                await _context.SaveChangesAsync();

//                var created = await _context.Tasks
//                    .Include(t => t.AssignedToUser)
//                    .FirstOrDefaultAsync(t => t.Id == task.Id);

//                if (created != null)
//                {
//                    var taskDto = MapToDto(created);

//                    // Send SignalR notification
//                    await _hubContext.Clients.All.SendAsync("TaskCreated", taskDto);

//                    _logger.LogInformation("Task created and broadcasted: {TaskId}", task.Id);
//                    return taskDto;
//                }

//                return null;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error creating task");
//                return null;
//            }
//        }

//        public async Task<TaskDto?> UpdateTaskAsync(int id, CreateTaskDto updateTaskDto, string userId, bool isAdmin)
//        {
//            try
//            {
//                var task = await _context.Tasks.FindAsync(id);

//                if (task == null || (!isAdmin && task.AssignedToUserId != userId))
//                    return null;

//                task.Title = updateTaskDto.Title;
//                task.Description = updateTaskDto.Description;
//                task.Status = Enum.Parse<TaskStatus>(updateTaskDto.Status);
//                task.Priority = Enum.Parse<TaskPriority>(updateTaskDto.Priority);
//                task.Category = updateTaskDto.Category;
//                task.DueDate = updateTaskDto.DueDate;
//                task.UpdatedAt = DateTime.UtcNow;

//                if (isAdmin && !string.IsNullOrEmpty(updateTaskDto.AssignedToUserId))
//                    task.AssignedToUserId = updateTaskDto.AssignedToUserId;

//                await _context.SaveChangesAsync();

//                var updated = await _context.Tasks
//                    .Include(t => t.AssignedToUser)
//                    .FirstOrDefaultAsync(t => t.Id == id);

//                if (updated != null)
//                {
//                    var taskDto = MapToDto(updated);

//                    // Send SignalR notification
//                    await _hubContext.Clients.All.SendAsync("TaskUpdated", taskDto);

//                    _logger.LogInformation("Task updated and broadcasted: {TaskId}", id);
//                    return taskDto;
//                }

//                return null;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error updating task {TaskId}", id);
//                return null;
//            }
//        }

//        public async Task<bool> DeleteTaskAsync(int id, string userId, bool isAdmin)
//        {
//            try
//            {
//                var task = await _context.Tasks.FindAsync(id);

//                if (task == null || (!isAdmin && task.AssignedToUserId != userId))
//                    return false;

//                _context.Tasks.Remove(task);
//                await _context.SaveChangesAsync();

//                // Send SignalR notification
//                await _hubContext.Clients.All.SendAsync("TaskDeleted", id);

//                _logger.LogInformation("Task deleted and broadcasted: {TaskId}", id);
//                return true;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting task {TaskId}", id);
//                return false;
//            }
//        }

//        public async Task<TaskStatisticsDto> GetTaskStatisticsAsync(string userId, bool isAdmin)
//        {
//            try
//            {
//                var query = _context.Tasks.AsQueryable();

//                if (!isAdmin)
//                    query = query.Where(t => t.AssignedToUserId == userId);

//                return new TaskStatisticsDto
//                {
//                    CompletedCount = await query.CountAsync(t => t.Status == TaskStatus.Completed),
//                    InProgressCount = await query.CountAsync(t => t.Status == TaskStatus.InProgress),
//                    PendingCount = await query.CountAsync(t => t.Status == TaskStatus.Pending),
//                    TotalCount = await query.CountAsync()
//                };
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting statistics");
//                return new TaskStatisticsDto();
//            }
//        }

//        public async Task<List<TaskDto>> SearchAndFilterTasksAsync(
//            string userId,
//            bool isAdmin,
//            string? searchTerm,
//            string? status,
//            string? priority,
//            string? category)
//        {
//            try
//            {
//                var query = _context.Tasks.Include(t => t.AssignedToUser).AsQueryable();

//                if (!isAdmin)
//                    query = query.Where(t => t.AssignedToUserId == userId);

//                if (!string.IsNullOrEmpty(searchTerm))
//                {
//                    query = query.Where(t =>
//                        t.Title.Contains(searchTerm) ||
//                        t.Description.Contains(searchTerm) ||
//                        t.Category.Contains(searchTerm));
//                }

//                if (!string.IsNullOrEmpty(status) && Enum.TryParse<TaskStatus>(status, out var taskStatus))
//                {
//                    query = query.Where(t => t.Status == taskStatus);
//                }

//                if (!string.IsNullOrEmpty(priority) && Enum.TryParse<TaskPriority>(priority, out var taskPriority))
//                {
//                    query = query.Where(t => t.Priority == taskPriority);
//                }

//                if (!string.IsNullOrEmpty(category))
//                {
//                    query = query.Where(t => t.Category == category);
//                }

//                var tasks = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
//                return tasks.Select(MapToDto).ToList();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error in search and filter");
//                return new List<TaskDto>();
//            }
//        }

//        private static TaskDto MapToDto(TaskItem task) => new()
//        {
//            Id = task.Id,
//            Title = task.Title,
//            Description = task.Description,
//            Status = task.Status.ToString(),
//            Priority = task.Priority.ToString(),
//            Category = task.Category,
//            DueDate = task.DueDate,
//            AssignedToUserId = task.AssignedToUserId,
//            AssignedToUserName = $"{task.AssignedToUser.FirstName} {task.AssignedToUser.LastName}",
//            CreatedAt = task.CreatedAt,
//            UpdatedAt = task.UpdatedAt
//        };
//    }

//    // DTOs
//    public class TaskDto
//    {
//        public int Id { get; set; }
//        public string Title { get; set; } = string.Empty;
//        public string Description { get; set; } = string.Empty;
//        public string Status { get; set; } = string.Empty;
//        public string Priority { get; set; } = string.Empty;
//        public string Category { get; set; } = string.Empty;
//        public DateTime? DueDate { get; set; }
//        public string AssignedToUserId { get; set; } = string.Empty;
//        public string AssignedToUserName { get; set; } = string.Empty;
//        public DateTime CreatedAt { get; set; }
//        public DateTime? UpdatedAt { get; set; }
//    }

//    public class CreateTaskDto
//    {
//        public string Title { get; set; } = string.Empty;
//        public string Description { get; set; } = string.Empty;
//        public string Status { get; set; } = "Pending";
//        public string Priority { get; set; } = "Medium";
//        public string Category { get; set; } = string.Empty;
//        public DateTime? DueDate { get; set; }
//        public string? AssignedToUserId { get; set; }
//    }

//    public class TaskStatisticsDto
//    {
//        public int TotalCount { get; set; }
//        public int CompletedCount { get; set; }
//        public int InProgressCount { get; set; }
//        public int PendingCount { get; set; }
//    }
//}



using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Data;
using TaskManagement.API.Hubs;
using TaskManagement.API.Models;
using TaskManagement.API.Models.DTOs;

namespace TaskManagement.API.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TaskService> _logger;
        private readonly IHubContext<TaskHub> _hubContext;

        public TaskService(
            ApplicationDbContext context,
            ILogger<TaskService> logger,
            IHubContext<TaskHub> hubContext)
        {
            _context = context;
            _logger = logger;
            _hubContext = hubContext;
        }

        public async Task<List<TaskDto>> GetUserTasksAsync(string userId, bool isAdmin)
        {
            try
            {
                _logger.LogInformation("Getting tasks for user: {UserId}, IsAdmin: {IsAdmin}", userId, isAdmin);

                var query = _context.Tasks
                    .Include(t => t.AssignedToUser)
                    .AsNoTracking()
                    .AsQueryable();

                if (!isAdmin)
                    query = query.Where(t => t.AssignedToUserId == userId);

                var tasks = await query
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();

                var taskDtos = tasks.Select(MapToDto).ToList();

                _logger.LogInformation("Retrieved {Count} tasks", taskDtos.Count);

                return taskDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting tasks for user: {UserId}", userId);
                return new List<TaskDto>();
            }
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int id, string userId, bool isAdmin)
        {
            try
            {
                _logger.LogInformation("Getting task {TaskId} for user {UserId}", id, userId);

                var task = await _context.Tasks
                    .Include(t => t.AssignedToUser)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == id);

                if (task == null)
                {
                    _logger.LogWarning("Task {TaskId} not found", id);
                    return null;
                }

                if (!isAdmin && task.AssignedToUserId != userId)
                {
                    _logger.LogWarning("User {UserId} not authorized to access task {TaskId}", userId, id);
                    return null;
                }

                return MapToDto(task);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting task {TaskId}", id);
                return null;
            }
        }

        public async Task<TaskDto?> CreateTaskAsync(CreateTaskDto createTaskDto, string userId)
        {
            try
            {
                _logger.LogInformation("Creating task: {Title} for user {UserId}", createTaskDto.Title, userId);

                // Determine assigned user
                var assignedUserId = string.IsNullOrEmpty(createTaskDto.AssignedToUserId)
                    ? userId
                    : createTaskDto.AssignedToUserId;

                // Validate user exists
                var assignedUser = await _context.Users.FindAsync(assignedUserId);
                if (assignedUser == null)
                {
                    _logger.LogError("User {UserId} not found for task assignment", assignedUserId);
                    assignedUserId = userId; // Fallback to current user
                }

                var task = new TaskItem
                {
                    Title = createTaskDto.Title,
                    Description = createTaskDto.Description ?? string.Empty,
                    Status = Enum.Parse<TaskStatus>(createTaskDto.Status),
                    Priority = Enum.Parse<TaskPriority>(createTaskDto.Priority),
                    Category = createTaskDto.Category ?? string.Empty,
                    DueDate = createTaskDto.DueDate,
                    AssignedToUserId = assignedUserId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Tasks.Add(task);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Task {TaskId} created successfully", task.Id);

                // Reload with user info
                var createdTask = await _context.Tasks
                    .Include(t => t.AssignedToUser)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == task.Id);

                if (createdTask != null)
                {
                    var taskDto = MapToDto(createdTask);

                    // Send SignalR notification
                    try
                    {
                        await _hubContext.Clients.All.SendAsync("TaskCreated", taskDto);
                        _logger.LogInformation("SignalR notification sent for task {TaskId}", task.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to send SignalR notification");
                    }

                    return taskDto;
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating task");
                return null;
            }
        }

        public async Task<TaskDto?> UpdateTaskAsync(int id, CreateTaskDto updateTaskDto, string userId, bool isAdmin)
        {
            try
            {
                _logger.LogInformation("Updating task {TaskId}", id);

                var task = await _context.Tasks
                    .Include(t => t.AssignedToUser)
                    .FirstOrDefaultAsync(t => t.Id == id);

                if (task == null)
                {
                    _logger.LogWarning("Task {TaskId} not found", id);
                    return null;
                }

                if (!isAdmin && task.AssignedToUserId != userId)
                {
                    _logger.LogWarning("User {UserId} not authorized to update task {TaskId}", userId, id);
                    return null;
                }

                task.Title = updateTaskDto.Title;
                task.Description = updateTaskDto.Description ?? string.Empty;
                task.Status = Enum.Parse<TaskStatus>(updateTaskDto.Status);
                task.Priority = Enum.Parse<TaskPriority>(updateTaskDto.Priority);
                task.Category = updateTaskDto.Category ?? string.Empty;
                task.DueDate = updateTaskDto.DueDate;
                task.UpdatedAt = DateTime.UtcNow;

                if (isAdmin && !string.IsNullOrEmpty(updateTaskDto.AssignedToUserId))
                {
                    var userExists = await _context.Users.AnyAsync(u => u.Id == updateTaskDto.AssignedToUserId);
                    if (userExists)
                    {
                        task.AssignedToUserId = updateTaskDto.AssignedToUserId;
                    }
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Task {TaskId} updated successfully", id);

                // Reload with fresh data
                await _context.Entry(task).ReloadAsync();
                await _context.Entry(task).Reference(t => t.AssignedToUser).LoadAsync();

                var taskDto = MapToDto(task);

                // Send SignalR notification
                try
                {
                    await _hubContext.Clients.All.SendAsync("TaskUpdated", taskDto);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to send SignalR notification");
                }

                return taskDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating task {TaskId}", id);
                return null;
            }
        }

        public async Task<bool> DeleteTaskAsync(int id, string userId, bool isAdmin)
        {
            try
            {
                _logger.LogInformation("Deleting task {TaskId}", id);

                var task = await _context.Tasks.FindAsync(id);

                if (task == null)
                {
                    _logger.LogWarning("Task {TaskId} not found", id);
                    return false;
                }

                if (!isAdmin && task.AssignedToUserId != userId)
                {
                    _logger.LogWarning("User {UserId} not authorized to delete task {TaskId}", userId, id);
                    return false;
                }

                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Task {TaskId} deleted successfully", id);

                // Send SignalR notification
                try
                {
                    await _hubContext.Clients.All.SendAsync("TaskDeleted", id);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to send SignalR notification");
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting task {TaskId}", id);
                return false;
            }
        }

        public async Task<TaskStatisticsDto> GetTaskStatisticsAsync(string userId, bool isAdmin)
        {
            try
            {
                var query = _context.Tasks.AsNoTracking().AsQueryable();

                if (!isAdmin)
                    query = query.Where(t => t.AssignedToUserId == userId);

                var stats = new TaskStatisticsDto
                {
                    CompletedCount = await query.CountAsync(t => t.Status == TaskStatus.Completed),
                    InProgressCount = await query.CountAsync(t => t.Status == TaskStatus.InProgress),
                    PendingCount = await query.CountAsync(t => t.Status == TaskStatus.Pending),
                    TotalCount = await query.CountAsync()
                };

                _logger.LogInformation("Statistics retrieved: Total={Total}, Completed={Completed}",
                    stats.TotalCount, stats.CompletedCount);

                return stats;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting statistics");
                return new TaskStatisticsDto();
            }
        }

        public async Task<List<TaskDto>> SearchAndFilterTasksAsync(
            string userId,
            bool isAdmin,
            string? searchTerm,
            string? status,
            string? priority,
            string? category)
        {
            try
            {
                var query = _context.Tasks
                    .Include(t => t.AssignedToUser)
                    .AsNoTracking()
                    .AsQueryable();

                if (!isAdmin)
                    query = query.Where(t => t.AssignedToUserId == userId);

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(t =>
                        t.Title.Contains(searchTerm) ||
                        t.Description.Contains(searchTerm) ||
                        t.Category.Contains(searchTerm));
                }

                if (!string.IsNullOrEmpty(status) && Enum.TryParse<TaskStatus>(status, out var taskStatus))
                {
                    query = query.Where(t => t.Status == taskStatus);
                }

                if (!string.IsNullOrEmpty(priority) && Enum.TryParse<TaskPriority>(priority, out var taskPriority))
                {
                    query = query.Where(t => t.Priority == taskPriority);
                }

                if (!string.IsNullOrEmpty(category))
                {
                    query = query.Where(t => t.Category == category);
                }

                var tasks = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
                return tasks.Select(MapToDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in search and filter");
                return new List<TaskDto>();
            }
        }

        private static TaskDto MapToDto(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title ?? string.Empty,
                Description = task.Description ?? string.Empty,
                Status = task.Status.ToString(),
                Priority = task.Priority.ToString(),
                Category = task.Category ?? string.Empty,
                DueDate = task.DueDate,
                AssignedToUserId = task.AssignedToUserId,
                AssignedToUserName = task.AssignedToUser != null
                    ? $"{task.AssignedToUser.FirstName} {task.AssignedToUser.LastName}"
                    : "Unknown User",
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt
            };
        }
    }
}




//Old Version of the code

//using Microsoft.AspNetCore.SignalR;
//using Microsoft.EntityFrameworkCore;
//using TaskManagement.API.Data;
//using TaskManagement.API.Hubs;
//using TaskManagement.API.Models;
//using TaskManagement.API.Models.DTOs;
//using TaskStatusEnum = TaskManagement.API.Models.TaskStatus;

//namespace TaskManagement.API.Services
//{
//    public class TaskService : ITaskService
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly ILogger<TaskService> _logger;
//        private readonly IHubContext<TaskHub> _hubContext;

//        public TaskService(
//            ApplicationDbContext context,
//            ILogger<TaskService> logger,
//            IHubContext<TaskHub> hubContext)
//        {
//            _context = context;
//            _logger = logger;
//            _hubContext = hubContext;
//        }

//        public async Task<List<TaskDto>> GetUserTasksAsync(string userId, bool isAdmin)
//        {
//            try
//            {
//                var query = _context.Tasks.Include(t => t.AssignedToUser).AsQueryable();

//                if (!isAdmin)
//                    query = query.Where(t => t.AssignedToUserId == userId);

//                var tasks = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
//                return tasks.Select(MapToDto).ToList();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting tasks");
//                return new List<TaskDto>();
//            }
//        }

//        public async Task<TaskDto?> GetTaskByIdAsync(int id, string userId, bool isAdmin)
//        {
//            try
//            {
//                var task = await _context.Tasks
//                    .Include(t => t.AssignedToUser)
//                    .FirstOrDefaultAsync(t => t.Id == id);

//                if (task == null || (!isAdmin && task.AssignedToUserId != userId))
//                    return null;

//                return MapToDto(task);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting task {TaskId}", id);
//                return null;
//            }
//        }

//        public async Task<TaskDto?> CreateTaskAsync(CreateTaskDto createTaskDto, string userId)
//        {
//            try
//            {
//                var task = new TaskItem
//                {
//                    Title = createTaskDto.Title,
//                    Description = createTaskDto.Description,
//                    Status = Enum.Parse<TaskStatusEnum>(createTaskDto.Status),
//                    Priority = Enum.Parse<TaskPriority>(createTaskDto.Priority),
//                    Category = createTaskDto.Category,
//                    DueDate = createTaskDto.DueDate,
//                    AssignedToUserId = string.IsNullOrEmpty(createTaskDto.AssignedToUserId)
//                        ? userId
//                        : createTaskDto.AssignedToUserId,
//                    CreatedAt = DateTime.UtcNow
//                };

//                _context.Tasks.Add(task);
//                await _context.SaveChangesAsync();

//                var created = await _context.Tasks
//                    .Include(t => t.AssignedToUser)
//                    .FirstOrDefaultAsync(t => t.Id == task.Id);

//                if (created != null)
//                {
//                    var taskDto = MapToDto(created);

//                    // Send SignalR notification
//                    await _hubContext.Clients.All.SendAsync("TaskCreated", taskDto);

//                    _logger.LogInformation("Task created and broadcasted: {TaskId}", task.Id);
//                    return taskDto;
//                }

//                return null;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error creating task");
//                return null;
//            }
//        }

//        public async Task<TaskDto?> UpdateTaskAsync(int id, CreateTaskDto updateTaskDto, string userId, bool isAdmin)
//        {
//            try
//            {
//                var task = await _context.Tasks.FindAsync(id);

//                if (task == null || (!isAdmin && task.AssignedToUserId != userId))
//                    return null;

//                task.Title = updateTaskDto.Title;
//                task.Description = updateTaskDto.Description;
//                task.Status = Enum.Parse<TaskStatusEnum>(updateTaskDto.Status);
//                task.Priority = Enum.Parse<TaskPriority>(updateTaskDto.Priority);
//                task.Category = updateTaskDto.Category;
//                task.DueDate = updateTaskDto.DueDate;
//                task.UpdatedAt = DateTime.UtcNow;

//                if (isAdmin && !string.IsNullOrEmpty(updateTaskDto.AssignedToUserId))
//                    task.AssignedToUserId = updateTaskDto.AssignedToUserId;

//                await _context.SaveChangesAsync();

//                var updated = await _context.Tasks
//                    .Include(t => t.AssignedToUser)
//                    .FirstOrDefaultAsync(t => t.Id == id);

//                if (updated != null)
//                {
//                    var taskDto = MapToDto(updated);

//                    // Send SignalR notification
//                    await _hubContext.Clients.All.SendAsync("TaskUpdated", taskDto);

//                    _logger.LogInformation("Task updated and broadcasted: {TaskId}", id);
//                    return taskDto;
//                }

//                return null;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error updating task {TaskId}", id);
//                return null;
//            }
//        }

//        public async Task<bool> DeleteTaskAsync(int id, string userId, bool isAdmin)
//        {
//            try
//            {
//                var task = await _context.Tasks.FindAsync(id);

//                if (task == null || (!isAdmin && task.AssignedToUserId != userId))
//                    return false;

//                _context.Tasks.Remove(task);
//                await _context.SaveChangesAsync();

//                // Send SignalR notification
//                await _hubContext.Clients.All.SendAsync("TaskDeleted", id);

//                _logger.LogInformation("Task deleted and broadcasted: {TaskId}", id);
//                return true;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting task {TaskId}", id);
//                return false;
//            }
//        }

//        public async Task<TaskStatisticsDto> GetTaskStatisticsAsync(string userId, bool isAdmin)
//        {
//            try
//            {
//                var query = _context.Tasks.AsQueryable();

//                if (!isAdmin)
//                    query = query.Where(t => t.AssignedToUserId == userId);

//                return new TaskStatisticsDto
//                {
//                    CompletedCount = await query.CountAsync(t => t.Status == TaskStatusEnum.Completed),
//                    InProgressCount = await query.CountAsync(t => t.Status == TaskStatusEnum.InProgress),
//                    PendingCount = await query.CountAsync(t => t.Status == TaskStatusEnum.Pending),
//                    TotalCount = await query.CountAsync()
//                };
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting statistics");
//                return new TaskStatisticsDto();
//            }
//        }

//        public async Task<List<TaskDto>> SearchAndFilterTasksAsync(
//            string userId,
//            bool isAdmin,
//            string? searchTerm,
//            string? status,
//            string? priority,
//            string? category)
//        {
//            try
//            {
//                var query = _context.Tasks.Include(t => t.AssignedToUser).AsQueryable();

//                if (!isAdmin)
//                    query = query.Where(t => t.AssignedToUserId == userId);

//                if (!string.IsNullOrEmpty(searchTerm))
//                {
//                    query = query.Where(t =>
//                        t.Title.Contains(searchTerm) ||
//                        t.Description.Contains(searchTerm) ||
//                        t.Category.Contains(searchTerm));
//                }

//                if (!string.IsNullOrEmpty(status) && Enum.TryParse<TaskStatusEnum>(status, out var taskStatus))
//                {
//                    query = query.Where(t => t.Status == taskStatus);
//                }

//                if (!string.IsNullOrEmpty(priority) && Enum.TryParse<TaskPriority>(priority, out var taskPriority))
//                {
//                    query = query.Where(t => t.Priority == taskPriority);
//                }

//                if (!string.IsNullOrEmpty(category))
//                {
//                    query = query.Where(t => t.Category == category);
//                }

//                var tasks = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
//                return tasks.Select(MapToDto).ToList();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error in search and filter");
//                return new List<TaskDto>();
//            }
//        }

//        private static TaskDto MapToDto(TaskItem task) => new()
//        {
//            Id = task.Id,
//            Title = task.Title,
//            Description = task.Description,
//            Status = task.Status.ToString(),
//            Priority = task.Priority.ToString(),
//            Category = task.Category,
//            DueDate = task.DueDate,
//            AssignedToUserId = task.AssignedToUserId,
//            AssignedToUserName = $"{task.AssignedToUser.FirstName} {task.AssignedToUser.LastName}",
//            CreatedAt = task.CreatedAt,
//            UpdatedAt = task.UpdatedAt
//        };
//    }
//}













//using Microsoft.AspNetCore.SignalR;
//using Microsoft.EntityFrameworkCore;
//using TaskManagement.API.Data;
//using TaskManagement.API.Hubs;
//using TaskManagement.API.Models;
//using TaskManagement.API.Models.DTOs;

//namespace TaskManagement.API.Services
//{
//    public class TaskService : ITaskService
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly ILogger<TaskService> _logger;
//        private readonly IHubContext<TaskHub> _hubContext;

//        public TaskService(
//            ApplicationDbContext context,
//            ILogger<TaskService> logger,
//            IHubContext<TaskHub> hubContext)
//        {
//            _context = context;
//            _logger = logger;
//            _hubContext = hubContext;
//        }

//        public async Task<List<TaskDto>> GetUserTasksAsync(string userId, bool isAdmin)
//        {
//            try
//            {
//                var query = _context.Tasks.Include(t => t.AssignedToUser).AsQueryable();

//                if (!isAdmin)
//                    query = query.Where(t => t.AssignedToUserId == userId);

//                var tasks = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
//                return tasks.Select(MapToDto).ToList();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting tasks");
//                return new List<TaskDto>();
//            }
//        }

//        public async Task<TaskDto?> GetTaskByIdAsync(int id, string userId, bool isAdmin)
//        {
//            try
//            {
//                var task = await _context.Tasks
//                    .Include(t => t.AssignedToUser)
//                    .FirstOrDefaultAsync(t => t.Id == id);

//                if (task == null || (!isAdmin && task.AssignedToUserId != userId))
//                    return null;

//                return MapToDto(task);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting task {TaskId}", id);
//                return null;
//            }
//        }

//        public async Task<TaskDto?> CreateTaskAsync(CreateTaskDto createTaskDto, string userId)
//        {
//            try
//            {
//                var task = new TaskItem
//                {
//                    Title = createTaskDto.Title,
//                    Description = createTaskDto.Description,
//                    Status = Enum.Parse<TaskStatus>(createTaskDto.Status),
//                    Priority = Enum.Parse<TaskPriority>(createTaskDto.Priority),
//                    Category = createTaskDto.Category,
//                    DueDate = createTaskDto.DueDate,
//                    AssignedToUserId = string.IsNullOrEmpty(createTaskDto.AssignedToUserId)
//                        ? userId
//                        : createTaskDto.AssignedToUserId,
//                    CreatedAt = DateTime.UtcNow
//                };

//                _context.Tasks.Add(task);
//                await _context.SaveChangesAsync();

//                var created = await _context.Tasks
//                    .Include(t => t.AssignedToUser)
//                    .FirstOrDefaultAsync(t => t.Id == task.Id);

//                if (created != null)
//                {
//                    var taskDto = MapToDto(created);

//                    // Send SignalR notification
//                    await _hubContext.Clients.All.SendAsync("TaskCreated", taskDto);

//                    _logger.LogInformation("Task created and broadcasted: {TaskId}", task.Id);
//                    return taskDto;
//                }

//                return null;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error creating task");
//                return null;
//            }
//        }

//        public async Task<TaskDto?> UpdateTaskAsync(int id, CreateTaskDto updateTaskDto, string userId, bool isAdmin)
//        {
//            try
//            {
//                var task = await _context.Tasks.FindAsync(id);

//                if (task == null || (!isAdmin && task.AssignedToUserId != userId))
//                    return null;

//                task.Title = updateTaskDto.Title;
//                task.Description = updateTaskDto.Description;
//                task.Status = Enum.Parse<TaskStatus>(updateTaskDto.Status);
//                task.Priority = Enum.Parse<TaskPriority>(updateTaskDto.Priority);
//                task.Category = updateTaskDto.Category;
//                task.DueDate = updateTaskDto.DueDate;
//                task.UpdatedAt = DateTime.UtcNow;

//                if (isAdmin && !string.IsNullOrEmpty(updateTaskDto.AssignedToUserId))
//                    task.AssignedToUserId = updateTaskDto.AssignedToUserId;

//                await _context.SaveChangesAsync();

//                var updated = await _context.Tasks
//                    .Include(t => t.AssignedToUser)
//                    .FirstOrDefaultAsync(t => t.Id == id);

//                if (updated != null)
//                {
//                    var taskDto = MapToDto(updated);

//                    // Send SignalR notification
//                    await _hubContext.Clients.All.SendAsync("TaskUpdated", taskDto);

//                    _logger.LogInformation("Task updated and broadcasted: {TaskId}", id);
//                    return taskDto;
//                }

//                return null;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error updating task {TaskId}", id);
//                return null;
//            }
//        }

//        public async Task<bool> DeleteTaskAsync(int id, string userId, bool isAdmin)
//        {
//            try
//            {
//                var task = await _context.Tasks.FindAsync(id);

//                if (task == null || (!isAdmin && task.AssignedToUserId != userId))
//                    return false;

//                _context.Tasks.Remove(task);
//                await _context.SaveChangesAsync();

//                // Send SignalR notification
//                await _hubContext.Clients.All.SendAsync("TaskDeleted", id);

//                _logger.LogInformation("Task deleted and broadcasted: {TaskId}", id);
//                return true;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting task {TaskId}", id);
//                return false;
//            }
//        }

//        public async Task<TaskStatisticsDto> GetTaskStatisticsAsync(string userId, bool isAdmin)
//        {
//            try
//            {
//                var query = _context.Tasks.AsQueryable();

//                if (!isAdmin)
//                    query = query.Where(t => t.AssignedToUserId == userId);

//                return new TaskStatisticsDto
//                {
//                    CompletedCount = await query.CountAsync(t => t.Status == TaskStatus.Completed),
//                    InProgressCount = await query.CountAsync(t => t.Status == TaskStatus.InProgress),
//                    PendingCount = await query.CountAsync(t => t.Status == TaskStatus.Pending),
//                    TotalCount = await query.CountAsync()
//                };
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting statistics");
//                return new TaskStatisticsDto();
//            }
//        }

//        public async Task<List<TaskDto>> SearchAndFilterTasksAsync(
//            string userId,
//            bool isAdmin,
//            string? searchTerm,
//            string? status,
//            string? priority,
//            string? category)
//        {
//            try
//            {
//                var query = _context.Tasks.Include(t => t.AssignedToUser).AsQueryable();

//                if (!isAdmin)
//                    query = query.Where(t => t.AssignedToUserId == userId);

//                if (!string.IsNullOrEmpty(searchTerm))
//                {
//                    query = query.Where(t =>
//                        t.Title.Contains(searchTerm) ||
//                        t.Description.Contains(searchTerm) ||
//                        t.Category.Contains(searchTerm));
//                }

//                if (!string.IsNullOrEmpty(status) && Enum.TryParse<TaskStatus>(status, out var taskStatus))
//                {
//                    query = query.Where(t => t.Status == taskStatus);
//                }

//                if (!string.IsNullOrEmpty(priority) && Enum.TryParse<TaskPriority>(priority, out var taskPriority))
//                {
//                    query = query.Where(t => t.Priority == taskPriority);
//                }

//                if (!string.IsNullOrEmpty(category))
//                {
//                    query = query.Where(t => t.Category == category);
//                }

//                var tasks = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
//                return tasks.Select(MapToDto).ToList();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error in search and filter");
//                return new List<TaskDto>();
//            }
//        }

//        private static TaskDto MapToDto(TaskItem task) => new()
//        {
//            Id = task.Id,
//            Title = task.Title,
//            Description = task.Description,
//            Status = task.Status.ToString(),
//            Priority = task.Priority.ToString(),
//            Category = task.Category,
//            DueDate = task.DueDate,
//            AssignedToUserId = task.AssignedToUserId,
//            AssignedToUserName = $"{task.AssignedToUser.FirstName} {task.AssignedToUser.LastName}",
//            CreatedAt = task.CreatedAt,
//            UpdatedAt = task.UpdatedAt
//        };
//    }
//}