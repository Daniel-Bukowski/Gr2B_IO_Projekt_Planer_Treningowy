using Plan_treningiwy.Domena.AnalizaPostepow.Strategie;
using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using System;

class Program
{
    static void Main(string[] args)
    {
        var trening = new Trening("Trening Siłowy - Góra", DateTime.Now);

        var wyciskanie = new Cwiczenie("Wyciskanie leżąc", "Klatka piersiowa");
        wyciskanie.DodajSerie(new SeriaCwiczenia(80, 8));
        wyciskanie.DodajSerie(new SeriaCwiczenia(90, 5));

        trening.DodajCwiczenie(wyciskanie);

        var analizator = new AnalizatorPostepow(new StrategiaSumarycznegoTonazu());
        Console.WriteLine($"{analizator.PobierzNazweAktualnejStrategii()}: {analizator.Analizuj(trening)} kg");

        analizator.UstawStrategie(new Strategia1RMEpley());
        Console.WriteLine($"{analizator.PobierzNazweAktualnejStrategii()}: {analizator.Analizuj(trening, "Wyciskanie leżąc"):F2} kg");

        analizator.UstawStrategie(new Strategia1RMBrzycki());
        Console.WriteLine($"{analizator.PobierzNazweAktualnejStrategii()}: {analizator.Analizuj(trening, "Wyciskanie leżąc"):F2} kg");
    }
}
