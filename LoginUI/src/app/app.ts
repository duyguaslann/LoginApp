import { Component, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-root',
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  email = '';
  password = '';
  message = signal('');
  success = signal(false);

  constructor(private http: HttpClient) {}

  login() {
    this.http.post<any>('http://localhost:5065/api/login', {
      email: this.email,
      password: this.password
    }).subscribe({
      next: (res) => {
        this.message.set(res.message);
        this.success.set(true);
      },
      error: (err) => {
        this.message.set(err.error.message);
        this.success.set(false);
      }
    });
  }
}
