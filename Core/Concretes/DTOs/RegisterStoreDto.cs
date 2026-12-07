using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.DTOs
{
    public class RegisterStoreDto
    {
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

        [Required(ErrorMessage = "Mağaza isim alanı zorunludur!")]
        [Display(Name = "Mağaza Adınız", Prompt = "Mağaza Adınız")]
        public string StoreName { get; set; } = null!;

        [Required(ErrorMessage = "Vergi numarası zorunludur!")]
        [Display(Name = "Vergi Numarası", Prompt = "Vergi Numarası")]
        public string TaxNumber { get; set; } = null!;

        [Required(ErrorMessage = "Vergi dairesi zorunludur!")]
        [Display(Name = "Vergi Dairesi", Prompt = "Vergi Dairesi")]
        public string TaxOffice { get; set; } = null!;

        [Display(Name = "Mersis Kayıt Numarası", Prompt = "Mersis Kayıt Numarası")]
        public string? MersisNumber { get; set; }

        [Required(ErrorMessage = "İletişim telefon numarası zorunludur!")]
        [Display(Name = "İletişim Telefonu", Prompt = "İletişim Telefonu")]
        public string ContactPhone { get; set; } = null!;

        [Required(ErrorMessage = "İletişim epostası zorunludur!")]
        [Display(Name = "İletişim E-posta", Prompt = "İletişim E-posta")]
        public string ContactEmail { get; set; } = null!;
    }
}
