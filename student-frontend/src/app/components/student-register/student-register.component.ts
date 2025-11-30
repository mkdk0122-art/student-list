import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { StudentService } from '../../services/student.service';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-student-register',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './student-register.component.html',
  styleUrls: ['./student-register.component.scss']
})
export class StudentRegisterComponent implements OnInit {

  countries: any[] = [];
  states: any[] = [];
  cities: any[] = [];

  studentForm: FormGroup;
  photoFile: File | null = null;
  certificateFile: File | null = null;

  constructor(
    private fb: FormBuilder,
    private studentService: StudentService,
    private authService: AuthService,
    @Inject(MAT_DIALOG_DATA) public data: any,
    private dialogRef: MatDialogRef<StudentRegisterComponent>
  ) {
    this.studentForm = this.fb.group({
      firstName: [''],
      lastName: [''],
      email: [''],
      mobileNumber: [''],
      countryId: [''],
      stateId: [''],
      cityId: ['']
    });
  }

  ngOnInit(): void {
    
  }

 
  onFileSelect(event: any, type: string) {
    const file = event.target.files[0];
    if (type === 'photo') this.photoFile = file;
    if (type === 'certificate') this.certificateFile = file;
  }

  onSubmit() {
    if (this.studentForm.invalid) return;

    const loggedUser = JSON.parse(localStorage.getItem("loggedUser") || '{}');

    if (!loggedUser || !loggedUser.userId) {
      alert("User not logged in properly. Please login again.");
      return;
    }

    const formData = new FormData();
    formData.append("UserId", loggedUser.userId.toString());
    formData.append("FirstName", this.studentForm.value.firstName);
    formData.append("LastName", this.studentForm.value.lastName);
    formData.append("Email", this.studentForm.value.email);
    formData.append("MobileNumber", this.studentForm.value.mobileNumber);
    formData.append("CountryId", this.studentForm.value.countryId);
    formData.append("StateId", this.studentForm.value.stateId);
    formData.append("CityId", this.studentForm.value.cityId);

    if (this.photoFile) formData.append("Photo", this.photoFile);
    if (this.certificateFile) formData.append("Certificate", this.certificateFile);

  }
}
