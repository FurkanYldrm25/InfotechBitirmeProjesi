using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Text;

namespace TarimETicaret.Entity.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "E-Posta Alanı Zorunludur.")]
        [EmailAddress(ErrorMessage = "Lütfen Geçerli Bir E-Posta Adresi Girin.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Şifre Alanı Zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = null!;

        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }
    }
}
