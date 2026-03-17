using System;

class Film
{
    public string Tytul;
    public string Autor;
    public int Rok;
    public string Gatunek;
    public int CzasTrwania;
    public string Opis;

    // Konstruktor
    public Film(string tytul, string autor, int rok, string gatunek, int czasTrwania, string opis)
    {
        Tytul = tytul;
        Autor = autor;
        Rok = rok;
        Gatunek = gatunek;
        CzasTrwania = czasTrwania;
        Opis = opis;
    }

    public void Odtworz()
    {
        Console.WriteLine("Odtwarzanie filmu: " + Tytul);
    }

    public void DodajDoListy()
    {
        Console.WriteLine("Dodano film do listy: " + Tytul);
    }

    public void Ocen(int ocena)
    {
        Console.WriteLine("Ocena filmu: " + ocena);
    }

    public void NapiszRecenzje(string tekst)
    {
        Console.WriteLine("Recenzja: " + tekst);
    }
}