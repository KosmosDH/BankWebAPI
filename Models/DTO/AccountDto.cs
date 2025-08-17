using System.ComponentModel.DataAnnotations;

namespace BankWebAPI.Models.DTO
{
    public class AccountDto
    {
        [Required(ErrorMessage = "User id is required")]
        public int? UserId { get; set; }
    }
}
