using Plan_treningiwy.Domena.AnalizaPostepow.Strategie;
using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;

namespace Plan_treningowy.Tests;

public class AnalizaPostepowTests
{
    [Fact]
    public void StrategiaTonazu_CalyTrening_SumujeWszystkieSerieZeWszystkichCwiczen()
    {
        // Arrange
        var trening = new Trening("FBW", new DateTime(2026, 12, 14));
        var wyciskanie = new Cwiczenie("Wyciskanie leżąc");
        wyciskanie.DodajSerie(new SeriaCwiczenia(80.0, 8));
        wyciskanie.DodajSerie(new SeriaCwiczenia(90.0, 5)); 

        var przysiad = new Cwiczenie("Przysiad");
        przysiad.DodajSerie(new SeriaCwiczenia(100.0, 5)); 

        trening.DodajCwiczenie(wyciskanie);
        trening.DodajCwiczenie(przysiad);
        var analizator = new AnalizatorPostepow(new StrategiaSumarycznegoTonazu());
        var tonaz = analizator.Analizuj(trening);
        Assert.Equal(1590.0, tonaz);
    }

    [Fact]
    public void StrategiaEpley_WieleSerii_ZwracaNajwyzsze1RM()
    {
        var trening = new Trening("Klatka", new DateTime(2026, 12, 14));
        var wyciskanie = new Cwiczenie("Wyciskanie leżąc");
        wyciskanie.DodajSerie(new SeriaCwiczenia(80.0, 6)); 
        wyciskanie.DodajSerie(new SeriaCwiczenia(90.0, 6)); 
        trening.DodajCwiczenie(wyciskanie);

        var analizator = new AnalizatorPostepow(new Strategia1RMEpley());

        var wynik = analizator.Analizuj(trening, "Wyciskanie leżąc");
        
        Assert.Equal(108.0, wynik, precision: 2);
    }

    [Fact]
    public void StrategiaEpley_JednoPowtorzenie_ZwracaDokladnyCiezar()
    {
      
        var trening = new Trening("Test siły", new DateTime(2026, 12, 14));
        var przysiad = new Cwiczenie("Przysiad");
        przysiad.DodajSerie(new SeriaCwiczenia(140.0, 1));
        trening.DodajCwiczenie(przysiad);

        var analizator = new AnalizatorPostepow(new Strategia1RMEpley());
        var wynik = analizator.Analizuj(trening, "Przysiad");

        Assert.Equal(140.0, wynik, precision: 2);
    }

    [Fact]
    public void StrategiaBrzycki_PoprawneDane_ObliczaPrawidlowe1RM()
    {
    
        var trening = new Trening("Góra", new DateTime(2026, 12, 14));
        var wyciskanie = new Cwiczenie("Wyciskanie leżąc");
        wyciskanie.DodajSerie(new SeriaCwiczenia(90.0, 7)); 
        trening.DodajCwiczenie(wyciskanie);

        var analizator = new AnalizatorPostepow(new Strategia1RMBrzycki());
        var wynik = analizator.Analizuj(trening, "Wyciskanie leżąc");
        Assert.Equal(108.0, wynik, precision: 2);
    }

    [Fact]
    public void StrategiaBrzycki_37LubWiecejPowtorzen_PomijaSerieIZwracaZero()
    {
        var trening = new Trening("Wytrzymałość", new DateTime(2026, 12, 14));
        var pompki = new Cwiczenie("Pompki");
        pompki.DodajSerie(new SeriaCwiczenia(50.0, 37));
        pompki.DodajSerie(new SeriaCwiczenia(40.0, 50));
        trening.DodajCwiczenie(pompki);

        var analizator = new AnalizatorPostepow(new Strategia1RMBrzycki());
        var wynik = analizator.Analizuj(trening, "Pompki");
        Assert.Equal(0.0, wynik);
    }

    [Fact]
    public void AnalizatorPostepow_NullWKonstruktorze_RzucaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new AnalizatorPostepow(null!));
    }
}