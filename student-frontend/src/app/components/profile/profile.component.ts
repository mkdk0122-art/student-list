import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { StudentService, Student } from '../../services/student.service';
import { AuthService } from '../../services/auth.service';
import { AttendanceService } from '../../services/attendance.service';
import { environment } from '../../../environments/environments';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.scss']
})
export class ProfileComponent implements OnInit {
  student: Student | null = null;
  recentAttendance: any[] = [];
  loading = false;
  
  studentStats = {
    attendancePercentage: 0,
    presentDays: 0,
    totalDays: 0
  };

  constructor(
    private studentService: StudentService,
    private attendanceService: AttendanceService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadStudentProfile();
  }

  loadStudentProfile(): void {
    this.loading = true;
    
    this.authService.currentUser$.subscribe({
      next: (user) => {
        if (user && user.email) {
          this.studentService.getStudentByEmail(user.email).subscribe({
            next: (student) => {
              this.student = student;
              this.loadStudentAttendance(student.studentId);
            },
            error: (error) => {
              console.error('Error loading student profile:', error);
              this.loading = false;
            }
          });
        } else {
          console.error('No user found or email missing');
          this.loading = false;
        }
      },
      error: (error) => {
        console.error('Error getting current user:', error);
        this.loading = false;
      }
    });
  }

  loadStudentAttendance(studentId: number): void {
    this.attendanceService.getStudentAttendances(studentId).subscribe({
      next: (attendances) => {
        // Sort by date descending and take latest 10
        this.recentAttendance = attendances
          .sort((a, b) => new Date(b.attendanceDate).getTime() - new Date(a.attendanceDate).getTime())
          .slice(0, 10);
        
        // Calculate attendance stats
        const total = attendances.length;
        const present = attendances.filter(a => a.isPresent).length;
        
        this.studentStats.totalDays = total;
        this.studentStats.presentDays = present;
        this.studentStats.attendancePercentage = total > 0 ? Math.round((present / total) * 100) : 0;
        
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading student attendance:', error);
        this.loading = false;
      }
    });
  }

  requestProfileUpdate(): void {
    alert('Students cannot edit their profile directly. Please contact administration for profile updates.');
  }

  downloadCertificate(): void {
    if (this.student?.certificatePath) {
      const certificateUrl = this.getCertificateUrl(this.student.certificatePath);
      window.open(certificateUrl, '_blank');
    } else {
      alert('No certificate available for download.');
    }
  }

  getImageUrl(photoPath: string): string {
    if (!photoPath) {
      return '/avatars/avatar.png';
    }
    
    if (photoPath.startsWith('http')) {
      return photoPath;
    }
    
    const backendBaseUrl = environment.apiUrl.replace('/api', '');
    
    if (photoPath.startsWith('/StudentFiles/')) {
      return `${backendBaseUrl}${photoPath}`;
    }
    else if (photoPath.startsWith('/studentFiles/')) {
      return `${backendBaseUrl}${photoPath.replace('/studentFiles/', '/StudentFiles/')}`;
    }
    else {
      return `${backendBaseUrl}/StudentFiles/photos/${photoPath}`;
    }
  }

  getCertificateUrl(certificatePath: string): string {
    if (!certificatePath) {
      return '';
    }
    
    if (certificatePath.startsWith('http')) {
      return certificatePath;
    }
    
    const backendBaseUrl = environment.apiUrl.replace('/api', '');
    
    if (certificatePath.startsWith('/StudentFiles/')) {
      return `${backendBaseUrl}${certificatePath}`;
    }
    else {
      return `${backendBaseUrl}/StudentFiles/certificates/${certificatePath}`;
    }
  }

  handleImageError(event: any): void {
    event.target.src = '/public/avatars/avatar.png';
  }
}