using System.ComponentModel.DataAnnotations;

namespace BankWebAPI.Models.DTO
{
    public class UserDto
    {
        [Required(ErrorMessage = "First name is required")]
        [MinLength(2, ErrorMessage = "Minimum first name length is {1} characters")]
        [MaxLength(64, ErrorMessage = "Maximum first name length is {1} characters")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Last name is not specified")]
        [MinLength(2, ErrorMessage = "Minimum last name length is {1} characters")]
        [MaxLength(128, ErrorMessage = "Maximum last name length is {1} characters")]
        public string? LastName { get; set; }
    }
}
