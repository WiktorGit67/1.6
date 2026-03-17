class Program
{
    static void Main(string[] args)
    {
        Film film1 = new Film(
            "Avatar",
            "James Cameron",
            2009,
            "Sci-Fi",
            162,
            "Film o planecie Pandora"
        );

        film1.Odtworz();
        film1.DodajDoListy();
        film1.Ocen(8);
        film1.NapiszRecenzje("Bardzo dobry film.");
    }
}