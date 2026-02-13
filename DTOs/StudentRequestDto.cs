using System.ComponentModel.DataAnnotations;

namespace ApplicationConnectSql.DTOs
{
    public class StudentRequestDto
    {
        [Required(ErrorMessage ="Name is required")]
        [StringLength(50,ErrorMessage ="Name cannot exceed 50 character")]
        public string? Name { get; set; }
        [Range(1,151,ErrorMessage ="Age must be between 1-150")]
        public int Age { get; set; }
        [Required(ErrorMessage= "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string? Email { get; set; }
    }
}
