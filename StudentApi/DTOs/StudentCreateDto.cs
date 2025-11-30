using System.ComponentModel.DataAnnotations;
using StudentApi.Validations;

namespace StudentApi.DTOs
{
    public class CreateStudentDto
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "First name should contain only alphabets and spaces")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Last name should contain only alphabets and spaces")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        [RegularExpression(@"^[0-9+\-\s\(\)]{10,15}$", ErrorMessage = "Phone number must be 10-15 digits and can contain +, -, (, )")]
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [AgeValidation(13, ErrorMessage = "Student must be at least 13 years old")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Country is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid country")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "State is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid state")]
        public int StateId { get; set; }

        [Required(ErrorMessage = "City is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid city")]
        public int CityId { get; set; }

        [FileValidation(new string[] { ".jpg", ".jpeg", ".png", ".gif" }, 5 * 1024 * 1024, ErrorMessage = "Photo must be JPG, JPEG, PNG or GIF and less than 5MB")]
        public IFormFile? Photo { get; set; }

        [FileValidation(new string[] { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" }, 10 * 1024 * 1024, ErrorMessage = "Certificate must be PDF, DOC, DOCX, JPG, JPEG, PNG and less than 10MB")]
        public IFormFile? Certificate { get; set; }
    }
}