import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { UserDataResponse } from '../shared/models/user-data-response';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class HighfieldApiService {
  private _http: HttpClient = inject(HttpClient);
  private _url: string = 'api';

  public getUserData(): Observable<UserDataResponse> {
    return this._http.get<UserDataResponse>(`${this._url}/UserData`);
  }
}
