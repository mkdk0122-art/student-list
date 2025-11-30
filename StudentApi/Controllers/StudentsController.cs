using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Models;
using StudentApi.Services;
using StudentApi.Data;
using StudentApi.DTOs;
using StudentApi.Validations;
using BCryptNet = BCrypt.Net.BCrypt;
using System.Text.RegularExpressions;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(
            ApplicationDbContext context,
            IFileService fileService,
            ILogger<StudentsController> logger)
        {
            _context = context;
            _fileService = fileService;
            _logger = logger;
        }

        /// <summary>
        /// Get all students with pagination and filtering
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<StudentDto>>>> GetStudents(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string search = "",
            [FromQuery] string sortBy = "FirstName",
            [FromQuery] bool ascending = true)
        {
            try
            {
                _logger.LogInformation("Getting students - Page: {Page}, PageSize: {PageSize}, Search: {Search}",
                    page, pageSize, search);

                // Base query
                var query = _context.Students
                    .Include(s => s.Country)
                    .Include(s => s.State)
                    .Include(s => s.City)
                    .AsQueryable();

                // Apply search filter
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(s =>
                        s.FirstName.Contains(search) ||
                        s.LastName.Contains(search) ||
                        s.Email.Contains(search) ||
                        s.PhoneNumber.Contains(search));
                }

                // Apply sorting
                query = sortBy.ToLower() switch
                {
                    "lastname" => ascending ? query.OrderBy(s => s.LastName) : query.OrderByDescending(s => s.LastName),
                    "email" => ascending ? query.OrderBy(s => s.Email) : query.OrderByDescending(s => s.Email),
                    "createddate" => ascending ? query.OrderBy(s => s.CreatedDate) : query.OrderByDescending(s => s.CreatedDate),
                    _ => ascending ? query.OrderBy(s => s.FirstName) : query.OrderByDescending(s => s.FirstName)
                };

                // Get total count for pagination
                var totalCount = await query.CountAsync();

                // Apply pagination
                var students = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(s => new StudentDto
                    {
                        StudentId = s.StudentId,
                        FirstName = s.FirstName,
                        LastName = s.LastName,
                        Email = s.Email,
                        PhoneNumber = s.PhoneNumber,
                        DateOfBirth = s.DateOfBirth,
                        Address = s.Address,
                        CountryId = s.CountryId,
                        StateId = s.StateId,
                        CityId = s.CityId,
                        PhotoPath = s.PhotoPath,
                        CertificatePath = s.CertificatePath,
                        CountryName = s.Country.CountryName,
                        StateName = s.State.StateName,
                        CityName = s.City.CityName,
                        CreatedDate = s.CreatedDate
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<StudentDto>
                {
                    Items = students,
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                };

                return Ok(new ApiResponse<PagedResult<StudentDto>>
                {
                    Success = true,
                    Data = pagedResult,
                    Message = "Students retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting students");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving students"
                });
            }
        }

        /// <summary>
        /// Get student by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<StudentDto>>> GetStudent(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Invalid student ID"
                    });
                }

                var student = await _context.Students
                    .Include(s => s.Country)
                    .Include(s => s.State)
                    .Include(s => s.City)
                    .FirstOrDefaultAsync(s => s.StudentId == id);

                if (student == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = $"Student with ID {id} not found"
                    });
                }

                var studentDto = MapToStudentDto(student);

                return Ok(new ApiResponse<StudentDto>
                {
                    Success = true,
                    Data = studentDto,
                    Message = "Student retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting student with ID {StudentId}", id);
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the student"
                });
            }
        }

        /// <summary>
        /// Get student by email
        /// </summary>
        [HttpGet("by-email/{email}")]
        public async Task<ActionResult<ApiResponse<StudentDto>>> GetStudentByEmail(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Invalid email format"
                    });
                }

                var student = await _context.Students
                    .Include(s => s.Country)
                    .Include(s => s.State)
                    .Include(s => s.City)
                    .FirstOrDefaultAsync(s => s.Email == email);

                if (student == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = $"Student with email {email} not found"
                    });
                }

                var studentDto = MapToStudentDto(student);

                return Ok(new ApiResponse<StudentDto>
                {
                    Success = true,
                    Data = studentDto,
                    Message = "Student retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting student with email {Email}", email);
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the student"
                });
            }
        }

        /// <summary>
        /// Create a new student
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<StudentDto>>> CreateStudent([FromForm] CreateStudentDto createStudentDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = errors
                    });
                }

                // Additional server-side validation
                var validationResult = await ValidateCreateStudentAsync(createStudentDto);
                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = validationResult.Errors
                    });
                }

                // Check if email already exists
                if (await _context.Students.AnyAsync(s => s.Email == createStudentDto.Email))
                {
                    return Conflict(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Email already exists"
                    });
                }

                var student = new Student
                {
                    FirstName = createStudentDto.FirstName.Trim(),
                    LastName = createStudentDto.LastName.Trim(),
                    Email = createStudentDto.Email.Trim().ToLower(),
                    PasswordHash = BCryptNet.HashPassword(createStudentDto.Password),
                    PhoneNumber = createStudentDto.PhoneNumber.Trim(),
                    DateOfBirth = createStudentDto.DateOfBirth,
                    Address = createStudentDto.Address.Trim(),
                    CountryId = createStudentDto.CountryId,
                    StateId = createStudentDto.StateId,
                    CityId = createStudentDto.CityId,
                    CreatedDate = DateTime.UtcNow
                };

                // Handle file uploads
                if (createStudentDto.Photo != null)
                {
                    student.PhotoPath = await _fileService.SaveFileAsync(createStudentDto.Photo, "photos");
                }

                if (createStudentDto.Certificate != null)
                {
                    student.CertificatePath = await _fileService.SaveFileAsync(createStudentDto.Certificate, "certificates");
                }

                await _context.Students.AddAsync(student);
                await _context.SaveChangesAsync();

                // Create user for authentication
                var user = new User
                {
                    Email = student.Email,
                    PasswordHash = student.PasswordHash,
                    Role = "Student",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                };

                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                var studentDto = MapToStudentDto(student);

                _logger.LogInformation("Student created successfully with ID {StudentId}", student.StudentId);

                return CreatedAtAction(
                    nameof(GetStudent),
                    new { id = student.StudentId },
                    new ApiResponse<StudentDto>
                    {
                        Success = true,
                        Data = studentDto,
                        Message = "Student created successfully"
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating student");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while creating the student"
                });
            }
        }

        /// <summary>
        /// Update an existing student
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> UpdateStudent(int id, [FromForm] UpdateStudentDto updateStudentDto)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Invalid student ID"
                    });
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = errors
                    });
                }

                var student = await _context.Students.FindAsync(id);
                if (student == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = $"Student with ID {id} not found"
                    });
                }

                // Additional validation for update
                var validationResult = await ValidateUpdateStudentAsync(id, updateStudentDto);
                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = validationResult.Errors
                    });
                }

                // Update only provided fields
                if (!string.IsNullOrWhiteSpace(updateStudentDto.FirstName))
                    student.FirstName = updateStudentDto.FirstName.Trim();

                if (!string.IsNullOrWhiteSpace(updateStudentDto.LastName))
                    student.LastName = updateStudentDto.LastName.Trim();

                if (!string.IsNullOrWhiteSpace(updateStudentDto.PhoneNumber))
                    student.PhoneNumber = updateStudentDto.PhoneNumber.Trim();

                if (updateStudentDto.DateOfBirth.HasValue)
                    student.DateOfBirth = updateStudentDto.DateOfBirth.Value;

                if (!string.IsNullOrWhiteSpace(updateStudentDto.Address))
                    student.Address = updateStudentDto.Address.Trim();

                if (updateStudentDto.CountryId.HasValue)
                    student.CountryId = updateStudentDto.CountryId.Value;

                if (updateStudentDto.StateId.HasValue)
                    student.StateId = updateStudentDto.StateId.Value;

                if (updateStudentDto.CityId.HasValue)
                    student.CityId = updateStudentDto.CityId.Value;

                student.UpdatedDate = DateTime.UtcNow;

                // Handle password update
                if (!string.IsNullOrEmpty(updateStudentDto.Password))
                {
                    student.PasswordHash = BCryptNet.HashPassword(updateStudentDto.Password);

                    // Also update user password
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == student.Email);
                    if (user != null)
                    {
                        user.PasswordHash = student.PasswordHash;
                        user.UpdatedDate = DateTime.UtcNow;
                    }
                }

                // Handle file uploads
                if (updateStudentDto.Photo != null)
                {
                    if (!string.IsNullOrEmpty(student.PhotoPath))
                        _fileService.DeleteFile(student.PhotoPath);

                    student.PhotoPath = await _fileService.SaveFileAsync(updateStudentDto.Photo, "photos");
                }

                if (updateStudentDto.Certificate != null)
                {
                    if (!string.IsNullOrEmpty(student.CertificatePath))
                        _fileService.DeleteFile(student.CertificatePath);

                    student.CertificatePath = await _fileService.SaveFileAsync(updateStudentDto.Certificate, "certificates");
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Student with ID {StudentId} updated successfully", id);

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Student updated successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating student with ID {StudentId}", id);
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while updating the student"
                });
            }
        }

        /// <summary>
        /// Delete a student
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteStudent(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Invalid student ID"
                    });
                }

                var student = await _context.Students
                    .Include(s => s.Attendances)
                    .FirstOrDefaultAsync(s => s.StudentId == id);

                if (student == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = $"Student with ID {id} not found"
                    });
                }

                // Delete associated files
                if (!string.IsNullOrEmpty(student.PhotoPath))
                    _fileService.DeleteFile(student.PhotoPath);

                if (!string.IsNullOrEmpty(student.CertificatePath))
                    _fileService.DeleteFile(student.CertificatePath);

                // Delete user
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == student.Email);
                if (user != null)
                    _context.Users.Remove(user);

                // Delete attendances
                if (student.Attendances?.Any() == true)
                    _context.Attendances.RemoveRange(student.Attendances);

                _context.Students.Remove(student);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Student with ID {StudentId} deleted successfully", id);

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Student deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting student with ID {StudentId}", id);
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while deleting the student"
                });
            }
        }

        #region Private Methods

        private StudentDto MapToStudentDto(Student student)
        {
            return new StudentDto
            {
                StudentId = student.StudentId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                DateOfBirth = student.DateOfBirth,
                Address = student.Address,
                CountryId = student.CountryId,
                StateId = student.StateId,
                CityId = student.CityId,
                PhotoPath = student.PhotoPath,
                CertificatePath = student.CertificatePath,
                CountryName = student.Country?.CountryName,
                StateName = student.State?.StateName,
                CityName = student.City?.CityName,
                CreatedDate = student.CreatedDate,
                UpdatedDate = student.UpdatedDate
            };
        }

        private async Task<ValidationResult> ValidateCreateStudentAsync(CreateStudentDto dto)
        {
            var errors = new List<string>();

            // Name validation
            if (!IsValidName(dto.FirstName))
                errors.Add("First name should contain only alphabets and spaces");

            if (!IsValidName(dto.LastName))
                errors.Add("Last name should contain only alphabets and spaces");

            // Phone validation
            if (!IsValidPhoneNumber(dto.PhoneNumber))
                errors.Add("Invalid phone number format");

            // Age validation
            if (!IsValidAge(dto.DateOfBirth, 13))
                errors.Add("Student must be at least 13 years old");

            // Location validation
            if (!await _context.Countries.AnyAsync(c => c.CountryId == dto.CountryId))
                errors.Add("Invalid country selected");

            if (!await _context.States.AnyAsync(s => s.StateId == dto.StateId && s.CountryId == dto.CountryId))
                errors.Add("Invalid state selected for the country");

            if (!await _context.Cities.AnyAsync(c => c.CityId == dto.CityId && c.StateId == dto.StateId))
                errors.Add("Invalid city selected for the state");

            return new ValidationResult
            {
                IsValid = !errors.Any(),
                Errors = errors
            };
        }

        private async Task<ValidationResult> ValidateUpdateStudentAsync(int studentId, UpdateStudentDto dto)
        {
            var errors = new List<string>();

            // Name validation
            if (!string.IsNullOrWhiteSpace(dto.FirstName) && !IsValidName(dto.FirstName))
                errors.Add("First name should contain only alphabets and spaces");

            if (!string.IsNullOrWhiteSpace(dto.LastName) && !IsValidName(dto.LastName))
                errors.Add("Last name should contain only alphabets and spaces");

            // Phone validation
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber) && !IsValidPhoneNumber(dto.PhoneNumber))
                errors.Add("Invalid phone number format");

            // Age validation
            if (dto.DateOfBirth.HasValue && !IsValidAge(dto.DateOfBirth.Value, 13))
                errors.Add("Student must be at least 13 years old");

            // Location validation
            if (dto.CountryId.HasValue && !await _context.Countries.AnyAsync(c => c.CountryId == dto.CountryId))
                errors.Add("Invalid country selected");

            if (dto.StateId.HasValue && dto.CountryId.HasValue &&
                !await _context.States.AnyAsync(s => s.StateId == dto.StateId && s.CountryId == dto.CountryId))
                errors.Add("Invalid state selected for the country");

            if (dto.CityId.HasValue && dto.StateId.HasValue &&
                !await _context.Cities.AnyAsync(c => c.CityId == dto.CityId && c.StateId == dto.StateId))
                errors.Add("Invalid city selected for the state");

            return new ValidationResult
            {
                IsValid = !errors.Any(),
                Errors = errors
            };
        }

        private bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   Regex.IsMatch(name, @"^[A-Za-z\s]+$");
        }

        private bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            var cleanNumber = Regex.Replace(phoneNumber, @"[+\-\s\(\)]", "");
            return Regex.IsMatch(cleanNumber, @"^\d+$") &&
                   cleanNumber.Length >= 10;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidAge(DateTime dateOfBirth, int minimumAge)
        {
            var age = DateTime.Today.Year - dateOfBirth.Year;
            if (dateOfBirth > DateTime.Today.AddYears(-age))
                age--;

            return age >= minimumAge;
        }

        #endregion
    }

    #region Supporting Classes

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }

    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }

    #endregion
}