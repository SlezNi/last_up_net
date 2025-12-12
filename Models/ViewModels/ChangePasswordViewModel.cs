using System.ComponentModel.DataAnnotations;

namespace CombinedProject.Models.ViewModels
{
    public class ChangePasswordViewModel
    {
        public int UserId { get; set; }
        public string Email { get; set; }

        [Required, DataType(DataType.Password), MinLength(6)]
        public string NewPassword { get; set; }

        [Required, DataType(DataType.Password), Compare("NewPassword")]
        public string ConfirmPassword { get; set; }
    }
}
