import { Component, OnInit } from '@angular/core';
import { HighfieldApiService } from '../core/highfield-api.service';
import { UserDataResponse } from '../shared/models/user-data-response';

@Component({
  selector: 'app-main',
  imports: [],
  templateUrl: './main.html',
  styleUrl: './main.scss',
})
export class Main implements OnInit {
  public userData: UserDataResponse | null = null;

  public constructor(private _highfieldApiService: HighfieldApiService) {}

  ngOnInit(): void {
    this._highfieldApiService.getUserData().subscribe({
      next: (data) => {
        this.userData = data;
      },
      error: (err) => {
        console.error('Error fetching data:', err);
      },
    });
  }
}
