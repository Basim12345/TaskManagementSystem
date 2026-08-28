namespace TaskManagement.API.Models.DTOs
{
    public class AnalyticsChartsDto
    {
        public List<ChartCountDto> CategoryCounts { get; set; } = new();
        public List<HistogramBucketDto> AgeHistogram { get; set; } = new();
        public List<ScatterPointDto> ScatterPoints { get; set; } = new();
        public HeatmapDto Heatmap { get; set; } = new();
    }

    public class ChartCountDto
    {
        public string Name { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class HistogramBucketDto
    {
        public string Bucket { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class ScatterPointDto
    {
        public int AgeDays { get; set; }
        public int PriorityValue { get; set; }
        public string Priority { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class HeatmapDto
    {
        public List<string> Rows { get; set; } = new();
        public List<string> Columns { get; set; } = new();
        public List<HeatmapCellDto> Cells { get; set; } = new();
    }

    public class HeatmapCellDto
    {
        public string Row { get; set; } = string.Empty;
        public string Column { get; set; } = string.Empty;
        public int Value { get; set; }
    }
}
