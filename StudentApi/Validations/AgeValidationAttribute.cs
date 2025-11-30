using System;
using System.ComponentModel.DataAnnotations;

namespace StudentApi.Validations
{
    public class AgeValidationAttribute : ValidationAttribute
    {
        private readonly int _minimumAge;

        public AgeValidationAttribute(int minimumAge)
        {
            _minimumAge = minimumAge;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime dateOfBirth)
            {
                var age = DateTime.Today.Year - dateOfBirth.Year;

                // Adjust age if birthday hasn't occurred this year yet
                if (dateOfBirth.Date > DateTime.Today.AddYears(-age))
                    age--;

                if (age < _minimumAge)
                {
                    return new ValidationResult(ErrorMessage ?? $"Must be at least {_minimumAge} years old");
                }
            }
            else if (value == null)
            {
                // If date of birth is null and it's required, let Required attribute handle it
                return ValidationResult.Success;
            }

            return ValidationResult.Success;
        }
    }
}