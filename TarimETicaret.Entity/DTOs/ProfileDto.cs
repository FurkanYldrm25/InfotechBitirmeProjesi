using System.ComponentModel.DataAnnotations;

namespace TarimETicaret.Entity.DTOs
{
    public class ProfileDto
    {
        [Required(ErrorMessage = "Ad Alanı Zorunludur.")]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Soyad Alanı Zorunludur.")]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "E-Posta Alanı Zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçersiz Bir E-Posta Adresi Girdiniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = null!;

        [Display(Name = "Adres")]
        public string? Address { get; set; }

        // Sayfada okunabilir göstermek için (form'dan gelmez)
        [Display(Name = "Üyelik Tarihi")]
        public DateTime CreatedAt { get; set; }
    }
}