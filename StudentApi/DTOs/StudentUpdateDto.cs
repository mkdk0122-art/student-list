using System.ComponentModel.DataAnnotations;
using StudentApi.Validations;

namespace StudentApi.DTOs
{
    public class UpdateStudentDto
    {
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [RegularExpression(@"^[A-Za-z\s]*$", ErrorMessage = "First name should contain only alphabets and spaces")]
        public string? FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        [RegularExpression(@"^[A-Za-z\s]*$", ErrorMessage = "Last name should contain only alphabets and spaces")]
        public string? LastName { get; set; }

        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        [RegularExpression(@"^[0-9+\-\s\(\)]*$", ErrorMessage = "Phone number should contain only numbers and valid phone characters")]
        public string? PhoneNumber { get; set; }

        [DataType(DataType.Date)]
        [AgeValidation(13, ErrorMessage = "Student must be at least 13 years old")]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string? Address { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid country")]
        public int? CountryId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid state")]
        public int? StateId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid city")]
        public int? CityId { get; set; }

        // Password is OPTIONAL for update
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        public string? Password { get; set; }

        // Photo is OPTIONAL for update
        [FileValidation(new string[] { ".jpg", ".jpeg", ".png", ".gif" }, 5 * 1024 * 1024, ErrorMessage = "Photo must be JPG, JPEG, PNG or GIF and less than 5MB")]
        public IFormFile? Photo { get; set; }

        // Certificate is OPTIONAL for update
        [FileValidation(new string[] { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" }, 10 * 1024 * 1024, ErrorMessage = "Certificate must be PDF, DOC, DOCX, JPG, JPEG, PNG and less than 10MB")]
        public IFormFile? Certificate { get; set; }
    }
}