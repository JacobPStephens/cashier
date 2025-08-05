import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { HttpParams } from '@angular/common/http';
import { Router } from '@angular/router';
import { inject } from '@angular/core';

import { FormsModule } from '@angular/forms';

@Component({
	selector: 'app-signup',
	imports: [FormsModule],
	templateUrl: './signup.html',
	styleUrl: './signup.css'
})

export class Signup {

	username: string = "";
	password1: string = "";
	password2: string = "";
	statusMsg: string = "";
	statusColor: string = "#4a1831";
  	private router = inject(Router);

	constructor(private http: HttpClient) {};

	onSignupClicked() {


		if (!this.username || !this.password1 || !this.password2) {
			this.statusMsg = "fill all fields";
			return;
		}
		if (this.password1 != this.password2) {
			this.statusMsg = "passwords do not match";
			return;
		}

		const requestBody: SignupRequest = {username: this.username, password: this.password1};
		this.http.post<SignupResponse>("http://localhost:5035/api/signupClicked", requestBody).subscribe(
			resp => {
				this.statusColor = "#20C9B6";
				this.statusMsg = "user account created";
			
			},
			err => {
				this.statusMsg = "username already exists";
			}
		)
	
		//console.log(`signed up with\nusername=${this.username}\npassword1=${this.password1}\npassword2=${this.password2}`)
	};

	onLoginClicked() {
		this.router.navigate(["/login"]);
  	}

}
interface SignupRequest {
	username: string;
	password: string;
}
interface SignupResponse {
	success: boolean;
	error?: string;
}
// interface SignupResponse {
//   username: string;
//   password: string;
// }