// AttendanceDto.cs
namespace StudentApi.DTOs
{
    public class AttendanceDto
    {
        public int AttendanceId { get; set; }
        public int StudentId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedDate { get; set; }

        // Include student info without circular reference
        public string? StudentName { get; set; }
        public string? StudentEmail { get; set; }
    }

    public class AttendanceWithStudentDto
    {
        public int AttendanceId { get; set; }
        public int StudentId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedDate { get; set; }

        // Simple student DTO without navigation properties
        public StudentSimpleDto? Student { get; set; }
    }

    public class StudentSimpleDto
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        // Don't include Attendances collection
    }
    // Add these to your StudentApi.DTOs namespace
    public class CreateAttendanceDto
    {
        public int StudentId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }
        public string? Remarks { get; set; }
    }

    public class UpdateAttendanceDto
    {
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }
        public string? Remarks { get; set; }
    }
}