import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CreateStudent, StudentService } from '../../services/student.service';
import { City, Country, LocationService, State } from '../../services/location.service';

@Component({
  selector: 'app-student-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './student-form.component.html',
  styleUrl: './student-form.component.scss'
})
export class StudentFormComponent implements OnInit {
  studentData: CreateStudent = {
    firstName: '',
    lastName: '',
    email: '',
    password: '',
    phoneNumber: '',
    dateOfBirth: '',
    address: '',
    countryId: 0,
    stateId: 0,
    cityId: 0,
    photo: null,
    certificate: null
  };

  countries: Country[] = [];
  states: State[] = [];
  cities: City[] = [];
  
  isEdit = false;
  studentId?: number;
  loading = false;
  error = '';
  success = false;

  constructor(
    private studentService: StudentService,
    private locationService: LocationService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadCountries();
    
    this.studentId = this.route.snapshot.params['id'];
    this.isEdit = !!this.studentId;
    
    if (this.isEdit && this.studentId) {
      this.loadStudent(this.studentId);
    }
  }

  loadCountries(): void {
    this.locationService.getCountries().subscribe({
      next: (countries) => {
        this.countries = countries;
      },
      error: (error) => {
        console.error('Error loading countries:', error);
        this.error = 'Failed to load countries';
      }
    });
  }

  onCountryChange(): void {
    if (this.studentData.countryId) {
      this.locationService.getStates(this.studentData.countryId).subscribe({
        next: (states) => {
          this.states = states;
          this.cities = []; // Reset cities when country changes
          this.studentData.stateId = 0;
          this.studentData.cityId = 0;
        },
        error: (error) => {
          console.error('Error loading states:', error);
          this.error = 'Failed to load states';
        }
      });
    } else {
      this.states = [];
      this.cities = [];
      this.studentData.stateId = 0;
      this.studentData.cityId = 0;
    }
  }

  onStateChange(): void {
    if (this.studentData.stateId) {
      this.locationService.getCities(this.studentData.stateId).subscribe({
        next: (cities) => {
          this.cities = cities;
          this.studentData.cityId = 0;
        },
        error: (error) => {
          console.error('Error loading cities:', error);
          this.error = 'Failed to load cities';
        }
      });
    } else {
      this.cities = [];
      this.studentData.cityId = 0;
    }
  }

  loadStudent(id: number): void {
    this.loading = true;
    this.studentService.getStudent(id).subscribe({
      next: (student) => {
        this.studentData = {
          firstName: student.firstName,
          lastName: student.lastName,
          email: student.email,
          password: '', // Password not needed for edit
          phoneNumber: student.phoneNumber,
          dateOfBirth: student.dateOfBirth.split('T')[0], // Format for date input
          address: student.address,
          countryId: student.countryId,
          stateId: student.stateId,
          cityId: student.cityId,
          photo: null,
          certificate: null
        };
        
        // Load states and cities based on student's location
        if (student.countryId) {
          this.onCountryChange();
          // Set state after states are loaded
          setTimeout(() => {
            this.studentData.stateId = student.stateId;
            this.onStateChange();
            // Set city after cities are loaded
            setTimeout(() => {
              this.studentData.cityId = student.cityId;
            }, 500);
          }, 500);
        }
        
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading student:', error);
        this.error = error.message || 'Failed to load student';
        this.loading = false;
      }
    });
  }

  onFileSelected(event: any, type: 'photo' | 'certificate'): void {
    const file = event.target.files[0];
    if (file) {
      // Validate file types
      if (type === 'photo' && !file.type.startsWith('image/')) {
        this.error = 'Please select an image file for photo (JPG, PNG, GIF)';
        return;
      }
      if (type === 'certificate' && file.type !== 'application/pdf' && 
          !file.type.includes('image/') && !file.type.includes('document')) {
        this.error = 'Please select a PDF, DOC, or image file for certificate';
        return;
      }
      
      // Validate file sizes
      if (type === 'photo' && file.size > 5 * 1024 * 1024) { // 5MB
        this.error = 'Photo file size must be less than 5MB';
        return;
      }
      if (type === 'certificate' && file.size > 10 * 1024 * 1024) { // 10MB
        this.error = 'Certificate file size must be less than 10MB';
        return;
      }
      
      this.studentData[type] = file;
      this.error = '';
    }
  }

  onSubmit(): void {
    this.loading = true;
    this.error = '';
    this.success = false;

    if (this.isEdit && this.studentId) {
      this.studentService.updateStudent(this.studentId, this.studentData).subscribe({
        next: () => {
          this.success = true;
          this.loading = false;
          setTimeout(() => this.router.navigate(['/students']), 2000);
        },
        error: (error) => {
          this.error = error.message || 'Error updating student';
          this.loading = false;
        }
      });
    } else {
      this.studentService.createStudent(this.studentData).subscribe({
        next: () => {
          this.success = true;
          this.loading = false;
          setTimeout(() => this.router.navigate(['/students']), 2000);
        },
        error: (error) => {
          this.error = error.message || 'Error creating student';
          this.loading = false;
        }
      });
    }
  }

  // Helper method to check if form is valid
  isFormValid(): boolean {
    const requiredFields = ['firstName', 'lastName', 'email', 'dateOfBirth', 'countryId', 'stateId', 'cityId'];
    
    if (!this.isEdit) {
      requiredFields.push('password');
    }

    for (const field of requiredFields) {
      const value = (this.studentData as any)[field];
      if (!value || value === 0) {
        return false;
      }
    }

    return true;
  }
}