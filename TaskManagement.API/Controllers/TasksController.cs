using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using TaskManagement.API.Models.DTOs;
using TaskManagement.API.Services;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly ILogger<TasksController> _logger;

        public TasksController(ITaskService taskService, ILogger<TasksController> logger)
        {
            _taskService = taskService;
            _logger = logger;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        private bool IsAdmin() => User.IsInRole("Admin");

        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var userId = GetUserId();
            _logger.LogInformation("CRUD GetTasks started. UserId={UserId}, IsAdmin={IsAdmin}", userId, IsAdmin());
            var tasks = await _taskService.GetUserTasksAsync(userId, IsAdmin());
            _logger.LogInformation("CRUD GetTasks completed. Count={Count}", tasks.Count);
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            _logger.LogInformation("CRUD GetTask started. TaskId={TaskId}, UserId={UserId}", id, GetUserId());
            var task = await _taskService.GetTaskByIdAsync(id, GetUserId(), IsAdmin());
            if (task == null)
            {
                _logger.LogWarning("CRUD GetTask not found or denied. TaskId={TaskId}", id);
                return NotFound(new { message = "Task not found" });
            }
            _logger.LogInformation("CRUD GetTask completed. TaskId={TaskId}", id);
            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto createTaskDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _logger.LogInformation("CRUD CreateTask started. Title={Title}, UserId={UserId}", createTaskDto.Title, GetUserId());
            var task = await _taskService.CreateTaskAsync(createTaskDto, GetUserId());
            if (task == null)
            {
                _logger.LogWarning("CRUD CreateTask failed. Title={Title}", createTaskDto.Title);
                return BadRequest(new { message = "Failed to create task" });
            }
            _logger.LogInformation("CRUD CreateTask completed. TaskId={TaskId}", task.Id);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] CreateTaskDto updateTaskDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _logger.LogInformation("CRUD UpdateTask started. TaskId={TaskId}, UserId={UserId}", id, GetUserId());
            var task = await _taskService.UpdateTaskAsync(id, updateTaskDto, GetUserId(), IsAdmin());
            if (task == null)
            {
                _logger.LogWarning("CRUD UpdateTask not found or denied. TaskId={TaskId}", id);
                return NotFound(new { message = "Task not found or access denied" });
            }
            _logger.LogInformation("CRUD UpdateTask completed. TaskId={TaskId}", id);
            return Ok(task);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            _logger.LogInformation("CRUD DeleteTask started. TaskId={TaskId}, UserId={UserId}", id, GetUserId());
            var result = await _taskService.DeleteTaskAsync(id, GetUserId(), IsAdmin());
            if (!result)
            {
                _logger.LogWarning("CRUD DeleteTask not found or denied. TaskId={TaskId}", id);
                return NotFound(new { message = "Task not found or access denied" });
            }
            _logger.LogInformation("CRUD DeleteTask completed. TaskId={TaskId}", id);
            return NoContent();
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var stats = await _taskService.GetTaskStatisticsAsync(GetUserId(), IsAdmin());
            return Ok(stats);
        }

        [HttpGet("search-filter")]
        public async Task<IActionResult> SearchAndFilter(
            [FromQuery] string? searchTerm,
            [FromQuery] string? status,
            [FromQuery] string? priority,
            [FromQuery] string? category)
        {
            var tasks = await _taskService.SearchAndFilterTasksAsync(
                GetUserId(), IsAdmin(), searchTerm, status, priority, category);
            return Ok(tasks);
        }

        // ⭐ EXPORT TO JSON
        [HttpGet("export")]
        public async Task<IActionResult> ExportTasks()
        {
            try
            {
                var tasks = await _taskService.GetUserTasksAsync(GetUserId(), IsAdmin());

                var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                var bytes = Encoding.UTF8.GetBytes(json);
                _logger.LogInformation("Tasks exported by user: {UserId}", GetUserId());

                return File(bytes, "application/json", $"tasks-export-{DateTime.Now:yyyyMMdd-HHmmss}.json");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Export failed");
                return BadRequest(new { message = "Export failed." });
            }
        }

        // ⭐ EXPORT TO CSV
        [HttpGet("export/csv")]
        public async Task<IActionResult> ExportTasksCsv()
        {
            try
            {
                var tasks = await _taskService.GetUserTasksAsync(GetUserId(), IsAdmin());

                var csv = new StringBuilder();
                csv.AppendLine("Id,Title,Description,Status,Priority,Category,DueDate,AssignedTo,CreatedAt");

                foreach (var task in tasks)
                {
                    csv.AppendLine($"{task.Id},\"{EscapeCsv(task.Title)}\",\"{EscapeCsv(task.Description)}\",{task.Status},{task.Priority},\"{EscapeCsv(task.Category)}\",{task.DueDate?.ToString("yyyy-MM-dd") ?? ""},\"{EscapeCsv(task.AssignedToUserName)}\",{task.CreatedAt:yyyy-MM-dd HH:mm:ss}");
                }

                var bytes = Encoding.UTF8.GetBytes(csv.ToString());
                _logger.LogInformation("Tasks exported to CSV by user: {UserId}", GetUserId());

                return File(bytes, "text/csv", $"tasks-export-{DateTime.Now:yyyyMMdd-HHmmss}.csv");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CSV export failed");
                return BadRequest(new { message = "CSV export failed." });
            }
        }

        // ⭐ IMPORT FROM JSON
        [HttpPost("import")]
        public async Task<IActionResult> ImportTasks([FromBody] List<CreateTaskDto> tasks)
        {
            try
            {
                var userId = GetUserId();
                var importedCount = 0;
                var failedCount = 0;

                foreach (var taskDto in tasks)
                {
                    var task = await _taskService.CreateTaskAsync(taskDto, userId);
                    if (task != null)
                        importedCount++;
                    else
                        failedCount++;
                }

                _logger.LogInformation("Import completed: {Imported} succeeded, {Failed} failed",
                    importedCount, failedCount);

                return Ok(new
                {
                    message = $"Import completed: {importedCount} tasks imported, {failedCount} failed",
                    imported = importedCount,
                    failed = failedCount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Import failed");
                return BadRequest(new { message = "Import failed." });
            }
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return value.Replace("\"", "\"\"");
        }
    }
}