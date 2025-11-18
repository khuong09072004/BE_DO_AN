using System.ComponentModel.DataAnnotations;

namespace LearningEnglishAPI.Models
{
    public class User
    {
        [Key]
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string? Avatar { get; set; }
        public string Email { get; set; }
        public string? PasswordHash { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? GoogleId { get; set; }
        public string Role { get; set; }
        public bool? IsLocked { get; set; }
    }
}
