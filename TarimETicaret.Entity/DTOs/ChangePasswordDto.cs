using System.ComponentModel.DataAnnotations;

namespace TarimETicaret.Entity.DTOs
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Mevcut Şifre Alanı Zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mevcut Şifre")]
        public string CurrentPassword { get; set; } = null!;

        [Required(ErrorMessage = "Yeni Şifre Alanı Zorunludur.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Şifre En Az 6 Karakter Olmalıdır.")]
        [Display(Name = "Yeni Şifre")]
        public string NewPassword { get; set; } = null!;

        [Required(ErrorMessage = "Şifre Tekrar Alanı Zorunludur.")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Girdiğiniz Şifreler Eşleşmiyor.")]
        [Display(Name = "Yeni Şifre Tekrar")]
        public string ConfirmPassword { get; set; } = null!;
    }
}