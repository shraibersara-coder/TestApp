import { ChangeDetectorRef, Component } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { EmailService } from './services/email';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  emailControl = new FormControl('', [Validators.required, Validators.email]);

  serverTime: Date | null = null;  // Changed to Date | null
  error: string | null = null;

  constructor(private emailService: EmailService, private cdr: ChangeDetectorRef) {}

  send() {

    if (this.emailControl.invalid) return;

    this.error = null;
    this.serverTime = null;
    this.emailService.sendEmail(this.emailControl.value!)
      .subscribe({
        next: res => {
          this.serverTime = new Date(res.receivedAtUtc);  // Parse as Date
          this.cdr.detectChanges(); 
        },
        error: err => {
          if (err.status === 429) {
            this.error = "Too many requests. Wait 3 seconds.";
          } else {
            this.error = "Server error";
          }
          this.cdr.detectChanges(); 

        }
      });
  }
}
