using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Models;
using StudentApi.DTOs;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendancesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AttendancesController> _logger;

        public AttendancesController(ApplicationDbContext context, ILogger<AttendancesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Attendances
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetAttendances()
        {
            try
            {
                var attendances = await _context.Attendances
                    .Include(a => a.Student)
                    .Select(a => new AttendanceDto
                    {
                        AttendanceId = a.AttendanceId,
                        StudentId = a.StudentId,
                        AttendanceDate = a.AttendanceDate,
                        IsPresent = a.IsPresent,
                        Remarks = a.Remarks,
                        CreatedDate = a.CreatedDate,
                        StudentName = $"{a.Student.FirstName} {a.Student.LastName}",
                        StudentEmail = a.Student.Email
                    })
                    .ToListAsync();

                return Ok(attendances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting attendances");
                return StatusCode(500, "An error occurred while retrieving attendances");
            }
        }

        // GET: api/Attendances/student/5
        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetStudentAttendances(int studentId)
        {
            try
            {
                var attendances = await _context.Attendances
                    .Where(a => a.StudentId == studentId)
                    .Include(a => a.Student)
                    .Select(a => new AttendanceDto
                    {
                        AttendanceId = a.AttendanceId,
                        StudentId = a.StudentId,
                        AttendanceDate = a.AttendanceDate,
                        IsPresent = a.IsPresent,
                        Remarks = a.Remarks,
                        CreatedDate = a.CreatedDate,
                        StudentName = $"{a.Student.FirstName} {a.Student.LastName}",
                        StudentEmail = a.Student.Email
                    })
                    .ToListAsync();

                return Ok(attendances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting attendances for student {StudentId}", studentId);
                return StatusCode(500, "An error occurred while retrieving student attendances");
            }
        }

        // POST: api/Attendances
        [HttpPost]
        public async Task<ActionResult<AttendanceDto>> CreateAttendance([FromBody] CreateAttendanceDto attendanceDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if student exists
                var student = await _context.Students.FindAsync(attendanceDto.StudentId);
                if (student == null)
                {
                    return BadRequest("Student not found");
                }

                // Check for duplicate attendance (same student, same date)
                var existingAttendance = await _context.Attendances
                    .Where(a => a.StudentId == attendanceDto.StudentId &&
                               a.AttendanceDate.Date == attendanceDto.AttendanceDate.Date)
                    .FirstOrDefaultAsync();

                if (existingAttendance != null)
                {
                    return BadRequest($"Attendance already marked for this student on {attendanceDto.AttendanceDate:yyyy-MM-dd}");
                }

                var attendance = new Attendance
                {
                    StudentId = attendanceDto.StudentId,
                    AttendanceDate = attendanceDto.AttendanceDate,
                    IsPresent = attendanceDto.IsPresent,
                    Remarks = attendanceDto.Remarks,
                    CreatedDate = DateTime.UtcNow
                };

                _context.Attendances.Add(attendance);
                await _context.SaveChangesAsync();

                // Return DTO instead of entity to avoid circular reference
                var result = new AttendanceDto
                {
                    AttendanceId = attendance.AttendanceId,
                    StudentId = attendance.StudentId,
                    AttendanceDate = attendance.AttendanceDate,
                    IsPresent = attendance.IsPresent,
                    Remarks = attendance.Remarks,
                    CreatedDate = attendance.CreatedDate,
                    StudentName = $"{student.FirstName} {student.LastName}",
                    StudentEmail = student.Email
                };

                return CreatedAtAction(nameof(GetStudentAttendances), new { studentId = attendance.StudentId }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating attendance");
                return StatusCode(500, "An error occurred while creating attendance");
            }
        }
        // PUT: api/Attendances/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAttendance(int id, [FromBody] UpdateAttendanceDto attendanceDto)
        {
            try
            {
                var attendance = await _context.Attendances.FindAsync(id);
                if (attendance == null)
                {
                    return NotFound();
                }

                // Check for duplicate attendance (same student, same date, excluding current record)
                var existingAttendance = await _context.Attendances
                    .Where(a => a.StudentId == attendance.StudentId &&
                               a.AttendanceDate.Date == attendanceDto.AttendanceDate.Date &&
                               a.AttendanceId != id)
                    .FirstOrDefaultAsync();

                if (existingAttendance != null)
                {
                    return BadRequest($"Attendance already marked for this student on {attendanceDto.AttendanceDate:yyyy-MM-dd}");
                }

                attendance.IsPresent = attendanceDto.IsPresent;
                attendance.Remarks = attendanceDto.Remarks;
                attendance.AttendanceDate = attendanceDto.AttendanceDate;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating attendance with ID {AttendanceId}", id);
                return StatusCode(500, "An error occurred while updating attendance");
            }
        }
        // DELETE: api/Attendances/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendance(int id)
        {
            try
            {
                var attendance = await _context.Attendances.FindAsync(id);
                if (attendance == null)
                {
                    return NotFound();
                }

                _context.Attendances.Remove(attendance);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting attendance with ID {AttendanceId}", id);
                return StatusCode(500, "An error occurred while deleting attendance");
            }
        }
    }
}