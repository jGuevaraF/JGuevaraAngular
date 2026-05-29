import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

interface RandomUserResponse {
  results: {
    name: {
      title: string;
      first: string;
      last: string;
    };
    email: string;
    phone: string;
    picture: {
      large: string;
    };
  }[];
}

@Component({
  selector: 'app-random-user',
  standalone: false,
  templateUrl: './random-user.component.html',
  styleUrl: './random-user.component.css'
})
export class RandomUserComponent implements OnInit {

  public user: any;

  constructor(private http: HttpClient) {
    //this.user = new random
  }

  ngOnInit(): void {
    this.getRandomUser();
  }

  getRandomUser() {
    this.http.get<RandomUserResponse>('https://randomuser.me/api/')
      .subscribe({
        next: (response) => {
          this.user = response.results[0];
          console.log(this.user);
        },
        error: (err) => {
          console.error(err);
        }
      });
  }
}
