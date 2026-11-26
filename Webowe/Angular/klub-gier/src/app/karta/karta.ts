import { Component } from '@angular/core';
import { Gra } from '../GraInterface';
import { Input } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-karta',
  styleUrl: './karta.css',
  templateUrl: './karta.html',
})
export class Karta {
  @Input() gra!: Gra;
  nowaUwaga: string = "";

  dodajUwage(){
    this.nowaUwaga.trim();
    if(this.nowaUwaga != ""){
      this.gra.uwagi.push(this.nowaUwaga);
      this.nowaUwaga = "";
    }
  }
}
