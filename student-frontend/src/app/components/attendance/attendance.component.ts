import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { AttendanceService, Attendance, CreateAttendance, UpdateAttendance } from '../../services/attendance.service';
import { Student, StudentService } from '../../services/student.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-attendance',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './attendance.component.html',
  styleUrl: './attendance.component.scss'
})
export class AttendanceComponent implements OnInit {
  attendance: Attendance[] = [];
  filteredAttendance: Attendance[] = [];
  students: Student[] = [];
  
  newAttendance: CreateAttendance = {
    studentId: 0,
    attendanceDate: new Date().toISOString().split('T')[0],
    isPresent: true,
    remarks: ''
  };
  
  editingAttendance: Attendance | null = null;
  showMarkAttendance = false;
  loading = false;
  searchTerm = '';
  filterDate = '';

  constructor(
    private attendanceService: AttendanceService,
    private studentService: StudentService,
    public authService: AuthService,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.loadAttendance();
    if (this.authService.isStaff() || this.authService.isAdmin()) {
      this.loadStudents();
    }
    
    this.route.queryParams.subscribe(params => {
      if (params['studentId']) {
        this.newAttendance.studentId = +params['studentId'];
        this.showMarkAttendance = true;
      }
    });
  }

  loadAttendance(): void {
    this.loading = true;
    
    if (this.authService.isStudent()) {
      // Students can only see their own attendance
      const currentUser = this.authService.getCurrentUser();
      if (currentUser?.userId) {
        this.attendanceService.getStudentAttendances(currentUser.userId).subscribe({
          next: (attendance) => {
            this.attendance = attendance;
            this.filteredAttendance = attendance;
            this.loading = false;
          },
          error: (error) => {
            console.error('Error loading attendance:', error);
            this.loading = false;
          }
        });
      }
    } else {
      // Staff/Admin can see all attendance
      this.attendanceService.getAttendances().subscribe({
        next: (attendance) => {
          this.attendance = attendance;
          this.filteredAttendance = attendance;
          this.loading = false;
        },
        error: (error) => {
          console.error('Error loading attendance:', error);
          this.loading = false;
        }
      });
    }
  }

  loadStudents(): void {
    if (this.authService.isStaff() || this.authService.isAdmin()) {
      this.studentService.getStudents().subscribe({
        next: (students) => {
          this.students = students;
        },
        error: (error) => {
          console.error('Error loading students:', error);
        }
      });
    }
  }

  markAttendance(): void {
    if (!this.canMarkAttendance()) return;
    
    // Frontend validation
    if (!this.validateAttendance()) {
      return;
    }
    
    this.loading = true;
    
    const attendanceData = {
      studentId: this.newAttendance.studentId,
      attendanceDate: this.newAttendance.attendanceDate + 'T00:00:00.000Z',
      isPresent: this.newAttendance.isPresent,
      remarks: this.newAttendance.remarks
    };

    console.log('Sending attendance data:', attendanceData);

    if (this.editingAttendance) {
      // Update existing attendance
      this.attendanceService.updateAttendance(this.editingAttendance.attendanceId, attendanceData).subscribe({
        next: (response) => {
          console.log('Attendance updated successfully:', response);
          this.loadAttendance();
          this.cancelEdit();
          this.loading = false;
        },
        error: (error) => {
          console.error('Error updating attendance:', error);
          this.loading = false;
          this.showError(error, 'updating');
        }
      });
    } else {
      // Create new attendance
      this.attendanceService.createAttendance(attendanceData).subscribe({
        next: (response) => {
          console.log('Attendance created successfully:', response);
          this.loadAttendance();
          this.showMarkAttendance = false;
          this.resetNewAttendance();
          this.loading = false;
        },
        error: (error) => {
          console.error('Error marking attendance:', error);
          this.loading = false;
          this.showError(error, 'creating');
        }
      });
    }
  }

  // Add validation method to prevent duplicate attendance
  validateAttendance(): boolean {
    // Check if student is selected
    if (!this.newAttendance.studentId || this.newAttendance.studentId === 0) {
      alert('Please select a student');
      return false;
    }

    // Check if date is selected
    if (!this.newAttendance.attendanceDate) {
      alert('Please select a date');
      return false;
    }

    // Check if attendance already exists for this student and date (only for new records, not edits)
    if (!this.editingAttendance) {
      const existingAttendance = this.attendance.find(a => 
        a.studentId === this.newAttendance.studentId && 
        a.attendanceDate.startsWith(this.newAttendance.attendanceDate)
      );

      if (existingAttendance) {
        const studentName = existingAttendance.studentName || 'this student';
        alert(`Attendance already marked for ${studentName} on ${this.formatDateForDisplay(this.newAttendance.attendanceDate)}`);
        return false;
      }
    }

    return true;
  }

  // Helper method to format date for display
  private formatDateForDisplay(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  editAttendance(record: Attendance): void {
    if (!this.canEditAttendance()) return;
    
    this.editingAttendance = record;
    this.newAttendance = {
      studentId: record.studentId,
      attendanceDate: record.attendanceDate.split('T')[0],
      isPresent: record.isPresent,
      remarks: record.remarks || ''
    };
    this.showMarkAttendance = true;
  }

  deleteAttendance(id: number): void {
    if (!this.canDeleteAttendance()) return;
    
    if (confirm('Are you sure you want to delete this attendance record?')) {
      this.attendanceService.deleteAttendance(id).subscribe({
        next: () => {
          this.attendance = this.attendance.filter(a => a.attendanceId !== id);
          this.filterAttendance();
        },
        error: (error) => {
          console.error('Error deleting attendance:', error);
          alert('Error deleting attendance record');
        }
      });
    }
  }

  cancelEdit(): void {
    this.editingAttendance = null;
    this.showMarkAttendance = false;
    this.resetNewAttendance();
  }

  filterAttendance(): void {
    this.filteredAttendance = this.attendance.filter(record => {
      const matchesSearch = !this.searchTerm || 
        (record.studentName && 
         record.studentName.toLowerCase().includes(this.searchTerm.toLowerCase()));
      
      const matchesDate = !this.filterDate || 
        record.attendanceDate.startsWith(this.filterDate);
      
      return matchesSearch && matchesDate;
    });
  }

  resetNewAttendance(): void {
    this.newAttendance = {
      studentId: 0,
      attendanceDate: new Date().toISOString().split('T')[0],
      isPresent: true,
      remarks: ''
    };
  }

  // Role-based permission methods
  canMarkAttendance(): boolean {
    return this.authService.isStaff() || this.authService.isAdmin();
  }

  canEditAttendance(): boolean {
    return this.authService.isStaff() || this.authService.isAdmin();
  }

  canDeleteAttendance(): boolean {
    return this.authService.isStaff() || this.authService.isAdmin();
  }

  canViewAllAttendance(): boolean {
    return this.authService.isStaff() || this.authService.isAdmin();
  }

  private showError(error: any, action: string): void {
    let errorMessage = `Error ${action} attendance`;
    
    if (error.message) {
      // Handle the custom error messages from the service
      errorMessage = error.message;
    } else if (error.error) {
      if (typeof error.error === 'string') {
        errorMessage = error.error;
      } else if (error.error.message) {
        errorMessage = error.error.message;
      } else if (error.error.errors) {
        errorMessage = Object.values(error.error.errors).join(', ');
      }
    }
    
    alert(errorMessage);
  }
}