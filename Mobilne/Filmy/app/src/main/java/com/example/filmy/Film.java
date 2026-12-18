package com.example.filmy;

public class Film {
     private String tytul;
     private int rok;
     private String gatunek;
     private double ocena;
     private int obraz;

     public Film(String tytul, int rok, String gatunek, double ocena, int obraz){
         this.tytul = tytul;
         this.rok = rok;
         this.gatunek = gatunek;
         this.ocena = ocena;
         this.obraz = obraz;
     }

     public String getTytul() { return tytul; }
    public int getRok(){return rok;}
    public String getGatunek(){return gatunek;}
    public double getOcena(){return ocena;}
    public int getObraz(){return obraz;}

}
