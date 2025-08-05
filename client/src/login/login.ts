import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { inject } from '@angular/core';

import { importProvidersFrom } from '@angular/core'

interface RandomDuckResponse {
  message: string;
  url: string;
}

@Component({
selector: 'app-login',
imports: [FormsModule],
templateUrl: './login.html',
styleUrl: './login.css'
})

export class Login {
  // This service can now make HTTP requests via `this.http`.}
  imageUrl: string = "";
  username: string = ""; 
  password: string = "";
  statusMsg: string = "";
  statusColor: string = "#4a1831";

  userExists: boolean = false;

  private router = inject(Router);

  constructor( private http: HttpClient) {};

  onLoginClicked() {
    if (!this.username || !this.password) {
        this.statusMsg = "fill all fields";
        return;
    }
    
    this.http.get("http://localhost:5035/api/user-exists", {params: {username: this.username}}).subscribe({
      // if username exists
      next: resp => {
        console.log("resp:", resp)
        this.http.get("http://localhost:5035/api/check-password", {params: {username: this.username, password: this.password}}).subscribe({
          // if correct password
          next: resp => {
            this.statusColor = "#20C9B6";
            this.statusMsg = "success - logging in";
            console.log("sucessful login", resp);
            
            this.router.navigate(["/home"]);

          },
          error: err => {
            this.statusMsg = "incorrect password";
            console.log("err", err);
          }

        });
      },
      // username does not exist
      error: err => {
        this.statusMsg = "must sign up first";
        console.log("err", err)
      }

    });
  }


  onSignupClicked() {
    console.log("signup clicked");
    this.router.navigate(["/signup"]);
  }


  onClick() {
    console.log("Button clicked.")

    this.http.get<RandomDuckResponse>("http://localhost:5035/externaldata").subscribe(buffer => {
      console.log("type", typeof buffer);
      console.log("contents", buffer);
      //this.imageUrl = buffer['url'];

  });

  }

}

  //   constructor(
  //     private http: HttpClient
  //   ) {}

  //   onClick() {

  //     this.http.get("http://localhost:5035/weatherforecast")
  //       .subscribe(response => onResponse(response));
  //     console.log("button clicked");
  //     // call backend API here
  //   }
  // }

  // function onResponse(response: any) {
  //   console.log(response)

  // }

