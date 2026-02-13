using System.ComponentModel.DataAnnotations;

namespace TaskManagement.API.Models.DTOs
{
    public class CreateTaskDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";
        public string Priority { get; set; } = "Medium";

        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }
        public string? AssignedToUserId { get; set; }
    }
}