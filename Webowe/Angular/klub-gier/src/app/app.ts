import { Component } from '@angular/core';
import { Gra } from './GraInterface';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Karta } from './karta/karta';
@Component({
  imports: [FormsModule, Karta],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  gry: Gra[] = [{tytul: "Wyspa latarni", okladka: "okladka1.png", gracze_od:2, gracze_do:4, uwagi:["Egzemplarz w sali 12"]},
    {tytul: "Kolej na Pieprz", okladka: "okladka2.png", gracze_od:3, gracze_do:5, uwagi:[]},
    {tytul: "Zamek Tysiąca Kluczy", okladka: "okladka3.png", gracze_od:1, gracze_do:4, uwagi:["Brakuje jednego pionka"]},
    {tytul: "Kosmiczny Targ", okladka: "okladka4.png", gracze_od:2, gracze_do:6, uwagi:[]}];

  dostepneOkladki:string[]=["okladka1.png", "okladka2.png", "okladka3.png", "okladka4.png", "okladka5.png", "okladka6.png"]

  tytulInput:string ="";
  graczeOd:number=2;
  graczeDo:number=4;
  wybranaOkladka:string="okladka1.png";

  czyPoprawne:boolean = true;
  liczbaGier:number = this.gry.length;


  dodajGre(){
    this.tytulInput.trim();
    if(this.graczeDo < this.graczeOd || this.graczeOd < 1 || this.tytulInput == ""){
      this.czyPoprawne = false; 
      return;
    }
    this.czyPoprawne = true;
    this.gry.push({tytul: this.tytulInput, gracze_od: this.graczeOd, gracze_do: this.graczeDo, okladka: this.wybranaOkladka, uwagi: []});
    this.tytulInput="";
    this.graczeOd=2;
    this.graczeDo=4;
    this.wybranaOkladka="okladka1.png"
    this.liczbaGier = this.gry.length;
  }

  
}
