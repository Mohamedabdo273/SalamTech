import { Component } from '@angular/core';
import { loginService } from '../services/login.service';


@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
})
export class LoginComponent {
  userList: any[];
  constructor(loginservice: loginService)
  {
    
    this.userList = loginservice.getUsers();


  }
}
