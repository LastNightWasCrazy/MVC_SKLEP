using System.ComponentModel.DataAnnotations;

namespace MVC_SKLEP.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Podaj Login ;D")]
        public string Login{ get; set; }

        [Required(ErrorMessage = "Podaj hasło.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
