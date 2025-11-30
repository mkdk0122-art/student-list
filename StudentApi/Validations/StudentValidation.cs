using System.ComponentModel.DataAnnotations;

namespace StudentApi.Validations
{
    public static class StudentValidation
    {
        public static ValidationResult ValidateDateOfBirth(DateTime dateOfBirth, ValidationContext context)
        {
            if (dateOfBirth > DateTime.Now)
            {
                return new ValidationResult("Date of birth cannot be in the future");
            }

            if (DateTime.Now.Year - dateOfBirth.Year < 5)
            {
                return new ValidationResult("Student must be at least 5 years old");
            }

            if (DateTime.Now.Year - dateOfBirth.Year > 100)
            {
                return new ValidationResult("Please enter a valid date of birth");
            }

            return ValidationResult.Success;
        }
    }
}