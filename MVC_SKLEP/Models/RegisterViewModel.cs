using System.ComponentModel.DataAnnotations;

namespace MVC_SKLEP.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Podaj login.")]
        public string Login { get; set; }

        [Required(ErrorMessage = "Podaj adres email.")]
        [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Podaj hasło")]
        [MinLength(8,ErrorMessage ="Hasło musi mieć minimum 8 znaków.")]
        [DataType(DataType.Password)]
        public string Password1 { get; set; }

        [Required(ErrorMessage = "Powtórz hasło.")]
        [MinLength(8, ErrorMessage = "Hasło musi mieć minimum 8 znaków.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password1), ErrorMessage ="Hasła muszą być takie same.")]
        public string Password2 { get; set; }

    }
}
