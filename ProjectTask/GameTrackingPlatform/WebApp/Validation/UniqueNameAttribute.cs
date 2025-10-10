using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using GameTracker.DataAccess.Data;
using GameTracker.DataAccess.Models;
using GameTracker.Business.Interfaces;
using GameTrackerWeb.Models;

namespace GameTrackerWeb.Validation
{

    public class UniqueGameNameAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success; 
            }

            var context = validationContext.GetService<GamePlatformContext>();
            if (context == null)
            {
                return new ValidationResult("Database context nije dostupan za validaciju.");
            }

            var name = value.ToString()!.Trim();

            var existingGame = context.Games
                .Where(g => g.Name.ToLower() == name.ToLower())
                .FirstOrDefault();

            var idProperty = validationContext.ObjectType.GetProperty("Id");
            if (idProperty != null)
            {
                var currentId = (int?)idProperty.GetValue(validationContext.ObjectInstance);
                if (existingGame != null && currentId.HasValue)
                {
                    if (existingGame.Id == currentId.Value)
                    {
                        return ValidationResult.Success; 
                    }
                }
            }

            if (existingGame != null)
            {
                return new ValidationResult($"Igra s nazivom '{name}' već postoji. Molimo odaberite drugi naziv.");
            }

            return ValidationResult.Success;
        }
    }


    public class UniqueGameTypeNameAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            var context = validationContext.GetService<GamePlatformContext>();
            if (context == null)
            {
                return new ValidationResult("Database context nije dostupan za validaciju.");
            }

            var name = value.ToString()!.Trim();

            var existingGameType = context.GameTypes
                .Where(gt => gt.Name.ToLower() == name.ToLower())
                .FirstOrDefault();

            var idProperty = validationContext.ObjectType.GetProperty("Id");
            if (idProperty != null)
            {
                var currentId = (int?)idProperty.GetValue(validationContext.ObjectInstance);
                if (existingGameType != null && currentId.HasValue)
                {
                    if (existingGameType.Id == currentId.Value)
                    {
                        return ValidationResult.Success;
                    }
                }
            }

            if (existingGameType != null)
            {
                return new ValidationResult($"Tip igre s nazivom '{name}' već postoji. Molimo odaberite drugi naziv.");
            }

            return ValidationResult.Success;
        }
    }

public class UniqueGenreNameAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return ValidationResult.Success;
        }

        var genreName = value.ToString()!.Trim();
        
        var context = validationContext.GetService<GamePlatformContext>();
        if (context == null)
        {

            return ValidationResult.Success;
        }

        try
        {
            var model = validationContext.ObjectInstance;
            int? currentId = null;

            if (model is GenreEditViewModel editModel)
            {
                currentId = editModel.Id;
            }

            var existingGenre = context.Genres
                .Where(g => g.Name.ToLower() == genreName.ToLower() && 
                           (currentId == null || g.Id != currentId.Value))
                .FirstOrDefault();

            if (existingGenre != null)
            {
                return new ValidationResult($"Žanr s nazivom '{genreName}' već postoji. Molimo odaberite drugi naziv.");
            }

            return ValidationResult.Success;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"UniqueGenreName validation error: {ex.Message}");
            return ValidationResult.Success;
        }
    }
}


    public class UniqueUsernameAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            var context = validationContext.GetService<GamePlatformContext>();
            if (context == null)
            {
                return new ValidationResult("Database context nije dostupan za validaciju.");
            }

            var username = value.ToString()!.Trim();

            var existingUser = context.Users
                .Where(u => u.Username.ToLower() == username.ToLower())
                .FirstOrDefault();

            var idProperty = validationContext.ObjectType.GetProperty("Id");
            if (idProperty != null)
            {
                var currentId = (int?)idProperty.GetValue(validationContext.ObjectInstance);
                if (existingUser != null && currentId.HasValue)
                {
                    if (existingUser.Id == currentId.Value)
                    {
                        return ValidationResult.Success;
                    }
                }
            }

            if (existingUser != null)
            {
                return new ValidationResult($"Korisničko ime '{username}' već postoji. Molimo odaberite drugo korisničko ime.");
            }

            return ValidationResult.Success;
        }
    }
}


