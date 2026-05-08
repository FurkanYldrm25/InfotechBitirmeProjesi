using Microsoft.AspNetCore.Identity;

namespace TarimETicaret.Web
{
    public class TurkceIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError DuplicateEmail(string email)
        {
            return new IdentityError { Code = nameof(DuplicateEmail), Description = $"'{email}' E-Posta Adresi Kayıtlıdır. Lütfen Farklı Bir E-Posta Girin." };
        }

        public override IdentityError DuplicateUserName(string userName)
        {
            return new IdentityError { Code = nameof(DuplicateUserName), Description = $"'{userName}' Kullanıcı Adı Kayıtlıdır. Lütfen Başka Bir Kullanıcı Adı Girin." };
        }

        public override IdentityError PasswordTooShort(int length)
        {
            return new IdentityError { Code = nameof(PasswordTooShort), Description = $"Şifre En Az {length} Karakter Olmalıdır." };
        }
        public override IdentityError PasswordRequiresDigit()
        {
            return new IdentityError { Code = nameof(PasswordRequiresDigit), Description = $"Şifre En Az Bir Rakam İçermelidir" };
        }
        public override IdentityError PasswordRequiresLower()
        {
            return new IdentityError { Code = nameof(PasswordRequiresLower), Description = "Şifre En Az Bir Küçük Harf İçermelidir" };
        }
        public override IdentityError PasswordRequiresUpper()
        {
            return new IdentityError { Code = nameof(PasswordRequiresUpper), Description = "Şifre En Az Bir Büyük Harf İçermelidir" };
        }
        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars)
        {
            return new IdentityError { Code = nameof(PasswordRequiresUniqueChars), Description = $"Şifre En Az {uniqueChars} Farklı Karakter İçermelidir." };
        }

        public override IdentityError InvalidEmail(string? email)
        {
            return new IdentityError { Code = nameof(InvalidEmail), Description = "Geçersiz E-Posta Adresi." };
        }

        public override IdentityError InvalidUserName(string? userName)
        {
            return new IdentityError { Code = nameof(InvalidUserName), Description = "Geçersiz Kullanıcı Adı." };
        }

    }
}
