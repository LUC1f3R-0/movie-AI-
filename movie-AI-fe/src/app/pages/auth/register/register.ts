import { Component, inject } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../services/auth-service';

@Component({
  imports: [RouterLink, ReactiveFormsModule],
  selector: 'app-register',
  styleUrl: './register.css',
  templateUrl: './register.html',
})
export class Register
{
  private fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);

  private passwordMatchValidator: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
    const password = control.get('password')?.value;
    const confirmPassword = control.get('confirmPassword')?.value;

    if (password !== confirmPassword) {
      return { passwordMismatch: true };
    }
    return null;
  };
  
  registerForm = this.fb.nonNullable.group(
    {
      name: this.fb.control<string | null>(null, [
        Validators.maxLength(10)
      ]),

      email: ['', [
        Validators.required,
        Validators.email,
        Validators.maxLength(100)
      ]],

      password: ['', [
        Validators.required,
        Validators.minLength(8)
      ]],

      confirmPassword: ['', [
        Validators.required
      ]]
    },
    {
      validators: this.passwordMatchValidator
    }
  );
  
  onRegister() {
    if (this.registerForm.invalid)
    {
      this.registerForm.markAllAsTouched();
      return
    }    
    this.authService.register(this.registerForm.getRawValue()).subscribe({
      next: (response) => {
        const { success, message, data } = response; 
        console.log(response);
      },
      error: (err) => {
        const { success, message } = err.error
        console.log(message);
      }
    })
  }
}
