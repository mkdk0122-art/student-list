import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms'; // Make sure this is imported
import { Student, StudentService } from '../../services/student.service';
import { AuthService } from '../../services/auth.service';
import { environment } from '../../../environments/environments';

@Component({
  selector: 'app-student-list',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule], // Add FormsModule here
  templateUrl: './student-list.component.html',
  styleUrls: ['./student-list.component.scss']
})
export class StudentListComponent implements OnInit {
  students: Student[] = [];
  loading = false;
  error: string | null = null;
  
  // Pagination properties
  currentPage = 1;
  pageSize = 10;
  searchTerm = '';

  constructor(
    private studentService: StudentService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadStudents();
  }

  loadStudents(): void {
    this.loading = true;
    this.error = null;
    
    this.studentService.getStudents(this.currentPage, this.pageSize, this.searchTerm)
      .subscribe({
        next: (students: Student[]) => {
          this.students = students;
          this.loading = false;
          console.log('Loaded students:', students);
          console.log('Search term:', this.searchTerm);
        },
        error: (error) => {
          console.error('Error loading students:', error);
          this.error = error.message;
          this.loading = false;
        }
      });
  }
// Add this method to your component
clearSearch(): void {
  this.searchTerm = '';
  this.currentPage = 1;
  this.loadStudents();
}
  onSearch(): void {
    this.currentPage = 1; // Reset to first page when searching
    this.loadStudents();
  }

  onPageChange(page: number): void {
    this.currentPage = page;
    this.loadStudents();
  }

  onPageSizeChange(event: any): void {
    this.pageSize = Number(event.target.value);
    this.currentPage = 1;
    this.loadStudents();
  }

  // Add this method for real-time search (optional)
  onSearchChange(): void {
    // Debounce the search to avoid too many API calls
    this.currentPage = 1;
    this.loadStudents();
  }

  // Rest of your methods remain the same...
  getImageUrl(photoPath: string): string {
    if (!photoPath) {
      return '/avatars/avatar.png';
    }
    
    if (photoPath.startsWith('http')) {
      return photoPath;
    }
    
    const backendBaseUrl = environment.apiUrl.replace('/api', '');
    let fullUrl = '';
    
    if (photoPath.startsWith('/StudentFiles/')) {
      fullUrl = `${backendBaseUrl}${photoPath}`;
    }
    else if (photoPath.startsWith('/studentFiles/')) {
      fullUrl = `${backendBaseUrl}${photoPath.replace('/studentFiles/', '/StudentFiles/')}`;
    }
    else if (photoPath.startsWith('/uploads/')) {
      fullUrl = `${backendBaseUrl}${photoPath.replace('/uploads/', '/StudentFiles/')}`;
    }
    else {
      fullUrl = `${backendBaseUrl}/StudentFiles/photos/${photoPath}`;
    }
    
    return fullUrl;
  }

  handleImageError(event: any): void {
    event.target.src = '/assets/avatars/avatar.png';
  }

  deleteStudent(student: Student): void {
    if (confirm(`Are you sure you want to delete ${student.firstName} ${student.lastName}?`)) {
      this.studentService.deleteStudent(student.studentId).subscribe({
        next: () => {
          this.students = this.students.filter(s => s.studentId !== student.studentId);
          // Reload to refresh pagination
          this.loadStudents();
        },
        error: (error) => {
          console.error('Error deleting student:', error);
          alert(error.message || 'Error deleting student');
        }
      });
    }
  }

  calculateAge(dateOfBirth: string): number {
    const today = new Date();
    const birthDate = new Date(dateOfBirth);
    let age = today.getFullYear() - birthDate.getFullYear();
    const monthDiff = today.getMonth() - birthDate.getMonth();
    
    if (monthDiff < 0 || (monthDiff === 0 && today.getDate() < birthDate.getDate())) {
      age--;
    }
    
    return age;
  }
}