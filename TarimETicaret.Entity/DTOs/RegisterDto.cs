using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TarimETicaret.Entity.DTOs
{
    public class RegisterDto
    {
        //Data Anotasyonlarıyla Geçerlilik Denetimi Yapılır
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

        [Required(ErrorMessage = "Şifre Alanı Zorunludur.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Şifre En Az 6 Karakter Olmalıdır.")]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Şifre Tekrar Alanı Zorunludur.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Girdiğiniz Şifreler Eşleşmiyor.")]
        [Display(Name = "Şifre Tekrar")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
