using System.ComponentModel.DataAnnotations;

namespace UserApp.ViewModels
{
    public class VerifyViewModel
    {
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }
    }
}
