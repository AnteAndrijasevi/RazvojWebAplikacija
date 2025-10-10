using System.ComponentModel.DataAnnotations;

namespace GameTrackerWeb.Models
{
    public class UserProfileViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Korisničko ime")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Neispravan email format")]
        [StringLength(100, ErrorMessage = "Email ne može biti duži od 100 znakova")]
        [Display(Name = "Email adresa")]
        public string Email { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Ime ne može biti duže od 50 znakova")]
        [Display(Name = "Ime")]
        public string? FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Prezime ne može biti duže od 50 znakova")]
        [Display(Name = "Prezime")]
        public string? LastName { get; set; }

        [StringLength(20, ErrorMessage = "Broj telefona ne može biti duži od 20 znakova")]
        [Display(Name = "Broj telefona")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Datum registracije")]
        public DateTime CreatedDate { get; set; }
    }

    public class UpdateProfileDto
    {
        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Neispravan email format")]
        [StringLength(100, ErrorMessage = "Email ne može biti duži od 100 znakova")]
        public string Email { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Ime ne može biti duže od 50 znakova")]
        public string? FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Prezime ne može biti duže od 50 znakova")]
        public string? LastName { get; set; }

        [StringLength(20, ErrorMessage = "Broj telefona ne može biti duži od 20 znakova")]
        public string? PhoneNumber { get; set; }
    }
}