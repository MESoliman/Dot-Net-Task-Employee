using System.ComponentModel.DataAnnotations;

namespace EmployeeManager.Api.DTOs
{
    public class CreateEmployeeRequest
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? Department { get; set; }
        
        [StringLength(100)]
        public string? Position { get; set; }
        
        public DateTime? HireDate { get; set; }
    }
}