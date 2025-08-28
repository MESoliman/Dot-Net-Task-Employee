import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Employee } from '../../models/employee';
import { EmployeeService } from '../../services/employee';

@Component({
  selector: 'app-employee-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './employee-form.html',
  styleUrl: './employee-form.css'
})
export class EmployeeFormComponent implements OnInit {
  @Input() employee: Employee | null = null;
  @Output() formClose = new EventEmitter<void>();

  formData = {
    id: 0,
    firstName: '',
    lastName: '',
    email: '',
    department: '',
    position: '',
    hireDate: '',
    createdAt: '',
    updatedAt: '' as string | undefined
  };

  isEditing = false;
  loading = false;
  error: string | null = null;

  constructor(private employeeService: EmployeeService) {}

  ngOnInit() {
    if (this.employee) {
      this.isEditing = true;
      this.formData = { 
        ...this.employee,
        updatedAt: this.employee.updatedAt || ''
      };
      if (this.formData.hireDate) {
        this.formData.hireDate = new Date(this.formData.hireDate).toISOString().split('T')[0];
      }
    } else {
      this.formData.hireDate = new Date().toISOString().split('T')[0];
    }
  }

  onSubmit() {
    if (this.validateForm()) {
      this.loading = true;
      this.error = null;

      const employeeData = {
        ...this.formData,
        hireDate: new Date(this.formData.hireDate).toISOString()
      };

      const operation = this.isEditing 
        ? this.employeeService.updateEmployee(this.formData.id, employeeData)
        : this.employeeService.createEmployee(employeeData);

      operation.subscribe({
        next: () => {
          this.loading = false;
          this.formClose.emit();
        },
        error: (err) => {
          this.error = 'Failed to save employee';
          this.loading = false;
          console.error('Error saving employee:', err);
        }
      });
    }
  }

  validateForm(): boolean {
    if (!this.formData.firstName || !this.formData.lastName || !this.formData.email) {
      this.error = 'First name, last name, and email are required';
      return false;
    }
    
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(this.formData.email)) {
      this.error = 'Please enter a valid email address';
      return false;
    }

    return true;
  }

  onCancel() {
    this.formClose.emit();
  }
}