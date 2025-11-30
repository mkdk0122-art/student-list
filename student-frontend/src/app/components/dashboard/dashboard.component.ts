import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { StudentService, Student, PagedResult } from '../../services/student.service';
import { AttendanceService } from '../../services/attendance.service';
import { environment } from '../../../environments/environments';
@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss'] // ✅ should be `styleUrls` (plural) not `styleUrl`
})
export class DashboardComponent implements OnInit {
  stats = {
    totalStudents: 0,
    todayAttendance: 0,
    totalAttendance: 0
  };

  recentStudents: Student[] = [];
  loading = false;
  userRole = '';

  constructor(
    public authService: AuthService,
    private studentService: StudentService,
    private attendanceService: AttendanceService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.authService.currentUser$?.subscribe(user => {
      this.userRole = user?.role || 'Unknown';
    });
    this.loadDashboardData();
  }

  loadDashboardData(): void {
    this.loading = true;

    // ✅ Using paged student data
    this.studentService.getStudentsPaged(1, 1000, '', 'createdDate', false).subscribe({
      next: (pagedResult: PagedResult<Student>) => {
        console.log('Paged students loaded in dashboard:', pagedResult);
        this.stats.totalStudents = pagedResult.totalCount;
        this.recentStudents = pagedResult.items.slice(0, 5);
      },
      error: (error) => {
        console.error('Error loading students:', error);
        this.loadStudentsFallback();
      }
    });

    // ✅ Load attendance
    this.attendanceService.getAttendances().subscribe({
      next: (attendances) => {
        console.log('Attendances loaded:', attendances);
        this.stats.totalAttendance = attendances.length;
        const today = new Date().toDateString();
        this.stats.todayAttendance = attendances.filter(a => {
          const attendanceDate = new Date(a.attendanceDate).toDateString();
          return attendanceDate === today;
        }).length;
      },
      error: (error) => {
        console.error('Error loading attendance:', error);
      },
      complete: () => {
        this.loading = false;
        console.log('Dashboard data loading complete');
      }
    });
  }

  // ✅ Fallback method
  private loadStudentsFallback(): void {
    this.studentService.getStudents(1, 1000).subscribe({
      next: (students: Student[]) => {
        console.log('Fallback students loaded:', students);
        this.stats.totalStudents = students.length;
        this.recentStudents = students
          .sort((a, b) => new Date(b.createdDate || '').getTime() - new Date(a.createdDate || '').getTime())
          .slice(0, 5);
      },
      error: (error) => {
        console.error('Error in fallback student loading:', error);
        this.loading = false;
      }
    });
  }

  // ✅ Fixed string quote issue here
  calculateDaysAgo(dateString: string | undefined | null): string {
    if (!dateString) {
      return 'Unknown';
    }

    try {
      const createdDate = new Date(dateString);
      if (isNaN(createdDate.getTime())) {
        return 'Invalid date';
      }

      const today = new Date();
      const diffTime = Math.abs(today.getTime() - createdDate.getTime());
      const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));

      if (diffDays === 0) return 'Today';
      if (diffDays === 1) return '1 day ago';
      if (diffDays < 7) return `${diffDays} days ago`;
      if (diffDays < 30) return `${Math.floor(diffDays / 7)} weeks ago`;
      return `${Math.floor(diffDays / 30)} months ago`; // ✅ fixed mismatched quote
    } catch (error) {
      console.error('Error calculating days ago:', error);
      return 'Unknown';
    }
  }

  // ✅ Image URL generation
  getImageUrl(photoPath: string | undefined | null): string {
    if (!photoPath) return '/avatars/avatar.png';
    if (photoPath.startsWith('http')) return photoPath;

    const backendBaseUrl = environment.apiUrl.replace('/api', '');

    if (photoPath.startsWith('/StudentFiles/')) {
      return `${backendBaseUrl}${photoPath}`;
    } else if (photoPath.startsWith('/studentFiles/')) {
      return `${backendBaseUrl}${photoPath.replace('/studentFiles/', '/StudentFiles/')}`;
    } else {
      return `${backendBaseUrl}/StudentFiles/photos/${photoPath}`;
    }
  }

  // ✅ Certificate URL
  getCertificateUrl(certificatePath: string | undefined | null): string {
    if (!certificatePath) return '#';
    if (certificatePath.startsWith('http')) return certificatePath;

    const backendBaseUrl = environment.apiUrl.replace('/api', '');

    if (certificatePath.startsWith('/StudentFiles/')) {
      return `${backendBaseUrl}${certificatePath}`;
    } else if (certificatePath.startsWith('/studentFiles/')) {
      return `${backendBaseUrl}${certificatePath.replace('/studentFiles/', '/StudentFiles/')}`;
    } else {
      return `${backendBaseUrl}/StudentFiles/certificates/${certificatePath}`;
    }
  }

  // ✅ File type detection
  getFileType(filePath: string | undefined | null): string {
    if (!filePath) return 'No file';
    const extension = filePath.split('.').pop()?.toLowerCase();

    switch (extension) {
      case 'pdf':
        return 'PDF';
      case 'doc':
      case 'docx':
        return 'Word Document';
      case 'jpg':
      case 'jpeg':
      case 'png':
      case 'gif':
        return 'Image';
      default:
        return 'File';
    }
  }

  handleImageError(event: any): void {
    event.target.src = '/assets/avatars/avatar.png';
  }

  deleteStudent(student: Student): void {
    if (confirm(`Are you sure you want to delete ${student.firstName} ${student.lastName}?`)) {
      this.studentService.deleteStudent(student.studentId).subscribe({
        next: () => {
          this.recentStudents = this.recentStudents.filter(s => s.studentId !== student.studentId);
          this.stats.totalStudents--;
        },
        error: (error) => {
          console.error('Error deleting student:', error);
          alert('Error deleting student: ' + error.message);
        }
      });
    }
  }

  editStudent(studentId: number): void {
    this.router.navigate(['/students/edit', studentId]);
  }
}
