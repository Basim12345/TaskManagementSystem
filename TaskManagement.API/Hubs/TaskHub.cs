using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace TaskManagement.API.Hubs
{
    [Authorize]
    public class TaskHub : Hub
    {
        private readonly ILogger<TaskHub> _logger;

        public TaskHub(ILogger<TaskHub> logger)
        {
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            _logger.LogInformation("Client connected: {ConnectionId}", Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation("Client disconnected: {ConnectionId}", Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendTaskUpdate(string message)
        {
            await Clients.All.SendAsync("ReceiveTaskUpdate", message);
        }

        public async Task NotifyTaskCreated(object task)
        {
            _logger.LogInformation("Broadcasting task created");
            await Clients.All.SendAsync("TaskCreated", task);
        }

        public async Task NotifyTaskUpdated(object task)
        {
            _logger.LogInformation("Broadcasting task updated");
            await Clients.All.SendAsync("TaskUpdated", task);
        }

        public async Task NotifyTaskDeleted(int taskId)
        {
            _logger.LogInformation("Broadcasting task deleted: {TaskId}", taskId);
            await Clients.All.SendAsync("TaskDeleted", taskId);
        }
    }
}