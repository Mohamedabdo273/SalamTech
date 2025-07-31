
import { Injectable } from '@angular/core'
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Log } from 'oidc-client';
interface login {

  phone: string;
  password: string;

}
@Injectable({
  providedIn :'root'
})

export class cityService {
  constructor(private http: HttpClient)
  {
    
  }
 

//this.http.post<Article>('https://salamtech.azurewebsites.net/api/user/login', { title: 'Angular POST Request Example' }).subscribe(data => {
//  this.postId = data.id;
//})

  getcityList(): Observable<any> {
    return this.http.post<login>('https://salamtech.azurewebsites.net/api/user/login', JSON.stringify({ "phone": "01288208416", "password": "123456","userTypeId":2 }));
  }
  
}
