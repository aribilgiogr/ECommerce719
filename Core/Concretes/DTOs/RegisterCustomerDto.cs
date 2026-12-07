using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.DTOs
{
    public class RegisterCustomerDto
    {
        [Required(ErrorMessage = "İsim alanı zorunludur!")]
        [Display(Name = "Adınız", Prompt = "Adınız")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Soyisim alanı zorunludur!")]
        [Display(Name = "Soyadınız", Prompt = "Soyadınız")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "E-posta adresi zorunludur!")]
        [EmailAddress(ErrorMessage = "E-posta adresinizin formatı yanlış!")]
        [Display(Name = "E-posta Adresiniz", Prompt = "isim.soyisim@ornek.com")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Parola zorunludur!")]
        [DataType(DataType.Password)]
        [Display(Name = "Parola", Prompt = "Parola")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Parola onayı zorunludur!")]
        [DataType(DataType.Password)]
        [Display(Name = "Parola Onayla", Prompt = "Parola Onayla")]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = null!;
    }
}
