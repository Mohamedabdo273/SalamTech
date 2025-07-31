import { Component } from '@angular/core';
import { cityService } from '../services/city.service';

@Component({
  selector: 'app-city',
  templateUrl: './city.component.html',
  styleUrls: ['./city.component.css']
})
export class CityComponent  {
  citiesList: any[];
  constructor(cityservice: cityService)
  {
    var x = cityservice.getcityList();
    cityservice.getcityList().subscribe(res => {
      this.citiesList = res.Data;
    }, err => { })
  }

 

}
