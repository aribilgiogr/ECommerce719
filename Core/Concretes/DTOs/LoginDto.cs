using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "E-posta adresi zorunludur!")]
        [EmailAddress(ErrorMessage = "E-posta adresinizin formatı yanlış!")]
        [Display(Name = "E-posta Adresiniz", Prompt = "isim.soyisim@ornek.com")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Parola zorunludur!")]
        [DataType(DataType.Password)]
        [Display(Name = "Parola", Prompt = "Parola")]
        public string Password { get; set; } = null!;

        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }
    }
}
