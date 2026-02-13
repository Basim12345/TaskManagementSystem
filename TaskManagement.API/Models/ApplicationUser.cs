using Microsoft.AspNetCore.Identity;

namespace TaskManagement.API.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}