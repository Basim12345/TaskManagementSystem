using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Data;
using TaskManagement.API.Models;
using TaskManagement.API.Models.DTOs;

namespace TaskManagement.API.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AnalyticsService> _logger;

        public AnalyticsService(ApplicationDbContext context, ILogger<AnalyticsService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<UserPerformanceDto>> GetUserPerformanceAsync()
        {
            var users = await _context.Users
                .Select(u => new { u.Id, u.FirstName, u.LastName, u.Email })
                .ToListAsync();

            var taskCounts = await _context.Tasks
                .GroupBy(t => new { t.AssignedToUserId, t.Status })
                .Select(g => new { g.Key.AssignedToUserId, g.Key.Status, Count = g.Count() })
                .ToListAsync();

            var result = new List<UserPerformanceDto>();
            foreach (var user in users)
            {
                var userId = user.Id;
                var pending = taskCounts.Where(c => c.AssignedToUserId == userId && c.Status == Models.TaskStatus.Pending).Sum(c => c.Count);
                var inProgress = taskCounts.Where(c => c.AssignedToUserId == userId && c.Status == Models.TaskStatus.InProgress).Sum(c => c.Count);
                var completed = taskCounts.Where(c => c.AssignedToUserId == userId && c.Status == Models.TaskStatus.Completed).Sum(c => c.Count);
                var total = pending + inProgress + completed;
                var completionRate = total > 0 ? Math.Round(100.0 * completed / total, 1) : 0;

                result.Add(new UserPerformanceDto
                {
                    UserId = userId,
                    FullName = $"{user.FirstName} {user.LastName}".Trim(),
                    Email = user.Email ?? "",
                    TotalTasks = total,
                    PendingCount = pending,
                    InProgressCount = inProgress,
                    CompletedCount = completed,
                    CompletionRatePercent = completionRate
                });
            }

            return result.OrderByDescending(r => r.TotalTasks).ToList();
        }

        public async Task<List<TaskTrendDto>> GetTaskTrendAsync(DateTime fromDate, DateTime toDate)
        {
            var startDate = fromDate.Date;
            var endDateExclusive = toDate.Date.AddDays(1);
            var dates = Enumerable.Range(0, (toDate.Date - startDate).Days + 1)
                .Select(i => startDate.AddDays(i))
                .Select(d => d.ToString("yyyy-MM-dd"))
                .ToList();

            var createdByDay = await _context.Tasks
                .Where(t => t.CreatedAt >= startDate && t.CreatedAt < endDateExclusive)
                .GroupBy(t => t.CreatedAt.Date)
                .Select(g => new { Date = g.Key.ToString("yyyy-MM-dd"), Count = g.Count() })
                .ToListAsync();

            var completedByDay = await _context.Tasks
                .Where(t => t.Status == Models.TaskStatus.Completed && t.UpdatedAt != null && t.UpdatedAt.Value >= startDate && t.UpdatedAt.Value < endDateExclusive)
                .GroupBy(t => t.UpdatedAt!.Value.Date)
                .Select(g => new { Date = g.Key.ToString("yyyy-MM-dd"), Count = g.Count() })
                .ToListAsync();

            var createdLookup = createdByDay.ToDictionary(x => x.Date, x => x.Count);
            var completedLookup = completedByDay.ToDictionary(x => x.Date, x => x.Count);

            return dates.Select(d => new TaskTrendDto
            {
                Date = d,
                CreatedCount = createdLookup.GetValueOrDefault(d, 0),
                CompletedCount = completedLookup.GetValueOrDefault(d, 0)
            }).ToList();
        }

        public async Task<AnalyticsOverviewDto> GetOverviewAsync()
        {
            var totalTasks = await _context.Tasks.CountAsync();
            var totalUsers = await _context.Users.CountAsync();

            var byStatus = await _context.Tasks
                .GroupBy(t => t.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            var byPriority = await _context.Tasks
                .GroupBy(t => t.Priority)
                .Select(g => new { Priority = g.Key, Count = g.Count() })
                .ToListAsync();

            return new AnalyticsOverviewDto
            {
                TotalTasks = totalTasks,
                TotalUsers = totalUsers,
                PendingCount = byStatus.FirstOrDefault(x => x.Status == Models.TaskStatus.Pending)?.Count ?? 0,
                InProgressCount = byStatus.FirstOrDefault(x => x.Status == Models.TaskStatus.InProgress)?.Count ?? 0,
                CompletedCount = byStatus.FirstOrDefault(x => x.Status == Models.TaskStatus.Completed)?.Count ?? 0,
                LowPriorityCount = byPriority.FirstOrDefault(x => x.Priority == Models.TaskPriority.Low)?.Count ?? 0,
                MediumPriorityCount = byPriority.FirstOrDefault(x => x.Priority == Models.TaskPriority.Medium)?.Count ?? 0,
                HighPriorityCount = byPriority.FirstOrDefault(x => x.Priority == Models.TaskPriority.High)?.Count ?? 0
            };
        }

        public async Task<AnalyticsChartsDto> GetChartsAsync()
        {
            var tasks = await _context.Tasks.AsNoTracking().ToListAsync();
            var today = DateTime.UtcNow.Date;

            var categoryCounts = tasks
                .GroupBy(t => string.IsNullOrWhiteSpace(t.Category) ? "Uncategorized" : t.Category.Trim())
                .Select(g => new ChartCountDto { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            var ageDays = tasks.Select(t =>
            {
                var endDate = t.Status == Models.TaskStatus.Completed && t.UpdatedAt.HasValue
                    ? t.UpdatedAt.Value.Date
                    : today;
                return Math.Max(0, (endDate - t.CreatedAt.Date).Days);
            }).ToList();

            var histogramDefinitions = new (string Label, int Min, int Max)[]
            {
                ("0–1 days", 0, 1),
                ("2–3 days", 2, 3),
                ("4–7 days", 4, 7),
                ("8–14 days", 8, 14),
                ("15–30 days", 15, 30),
                ("31+ days", 31, int.MaxValue)
            };

            var ageHistogram = histogramDefinitions
                .Select(b => new HistogramBucketDto
                {
                    Bucket = b.Label,
                    Count = ageDays.Count(d => d >= b.Min && d <= b.Max)
                })
                .ToList();

            var scatterPoints = tasks
                .Select(t =>
                {
                    var endDate = t.Status == Models.TaskStatus.Completed && t.UpdatedAt.HasValue
                        ? t.UpdatedAt.Value.Date
                        : today;
                    return new ScatterPointDto
                    {
                        AgeDays = Math.Max(0, (endDate - t.CreatedAt.Date).Days),
                        PriorityValue = (int)t.Priority + 1,
                        Priority = t.Priority.ToString(),
                        Title = t.Title,
                        Status = t.Status.ToString()
                    };
                })
                .ToList();

            var statusColumns = new[] { "Pending", "InProgress", "Completed" };
            var heatmapRows = categoryCounts.Select(c => c.Name).ToList();
            if (heatmapRows.Count == 0)
            {
                heatmapRows.Add("Uncategorized");
            }

            var heatmapCells = new List<HeatmapCellDto>();
            foreach (var row in heatmapRows)
            {
                foreach (var column in statusColumns)
                {
                    var status = Enum.Parse<Models.TaskStatus>(column);
                    var value = tasks.Count(t =>
                        (string.IsNullOrWhiteSpace(t.Category) ? "Uncategorized" : t.Category.Trim()) == row
                        && t.Status == status);
                    heatmapCells.Add(new HeatmapCellDto { Row = row, Column = column, Value = value });
                }
            }

            return new AnalyticsChartsDto
            {
                CategoryCounts = categoryCounts,
                AgeHistogram = ageHistogram,
                ScatterPoints = scatterPoints,
                Heatmap = new HeatmapDto
                {
                    Rows = heatmapRows,
                    Columns = statusColumns.ToList(),
                    Cells = heatmapCells
                }
            };
        }
    }
}
