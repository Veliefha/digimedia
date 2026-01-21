using System.ComponentModel.DataAnnotations;

namespace Digimedia.Models
{
    public class RegisterVm
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage ="Passwords dont match")]
        public string ConfirmPassword {  get; set; }    
        public string Role {  get; set; }

    }
}
