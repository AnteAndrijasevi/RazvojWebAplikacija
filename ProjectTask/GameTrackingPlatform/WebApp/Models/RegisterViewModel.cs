using System.ComponentModel.DataAnnotations;

namespace GameTrackerWeb.Models
{
   public class RegisterViewModel
    {
        [Required(ErrorMessage = "Korisničko ime je obavezno")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Korisničko ime mora biti između 3 i 50 znakova")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Neispravan email format")]
        [StringLength(100, ErrorMessage = "Email ne može biti duži od 100 znakova")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Lozinka mora biti između 6 i 100 znakova")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Potvrda lozinke je obavezna")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Lozinke se ne podudaraju")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Ime ne može biti duže od 50 znakova")]
        public string? FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Prezime ne može biti duže od 50 znakova")]
        public string? LastName { get; set; }

        [StringLength(20, ErrorMessage = "Broj telefona ne može biti duži od 20 znakova")]
        public string? PhoneNumber { get; set; }
    }
}