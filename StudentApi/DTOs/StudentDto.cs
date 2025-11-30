using System;
using System.ComponentModel.DataAnnotations;

namespace StudentApi.DTOs
{
    public class StudentDto
    {
        public int StudentId { get; set; }

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [Required]
        public int CountryId { get; set; }

        [Required]
        public int StateId { get; set; }

        [Required]
        public int CityId { get; set; }

        public string PhotoPath { get; set; }
        public string CertificatePath { get; set; }

        // Display names for related entities
        public string CountryName { get; set; }
        public string StateName { get; set; }
        public string CityName { get; set; }

        // Additional properties for display
        public string FullName => $"{FirstName} {LastName}";
        public int Age => DateTime.Today.Year - DateOfBirth.Year -
                         (DateTime.Today < DateOfBirth.AddYears(DateTime.Today.Year - DateOfBirth.Year) ? 1 : 0);

        public DateTime CreatedDate { get; internal set; }
        public DateTime? UpdatedDate { get; internal set; }
    }
}