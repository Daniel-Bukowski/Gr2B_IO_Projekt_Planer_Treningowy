using Plan_treningowy.Domena.AnalizaPostepow;
using Plan_treningiwy.Domena.AnalizaPostepow.Strategie;
using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using System;
using System.Collections.Generic;
using System.Text;

namespace Plan_treningowy.Tests.Jednostkowe;

public class WykrywaczRekordowTests
{
    [Fact]
    public void CzyNowyRekord_GdyWynikJestWyższyNizWHistorii_ZwracaTrue()
    {
        var historycznyTrening = new Trening("Trening 1", new DateTime(2026, 11, 1));
        var cwiczenieHistoria = new Cwiczenie("Wyciskanie leżąc");
        cwiczenieHistoria.DodajSerie(new SeriaCwiczenia(80.0, 5));
        historycznyTrening.DodajCwiczenie(cwiczenieHistoria);

        var aktualnyTrening = new Trening("Trening 2", new DateTime(2026, 11, 8));
        var cwiczenieAktualne = new Cwiczenie("Wyciskanie leżąc");
        cwiczenieAktualne.DodajSerie(new SeriaCwiczenia(90.0, 5));
        aktualnyTrening.DodajCwiczenie(cwiczenieAktualne);

        var wykrywacz = new WykrywaczRekordow();
        var strategia = new Strategia1RMEpley();

        var wynik = wykrywacz.CzyNowyRekord(
            aktualnyTrening,
            new[] { historycznyTrening },
            "Wyciskanie leżąc",
            strategia);

        Assert.True(wynik);
    }

    [Fact]
    public void CzyNowyRekord_GdyWynikJestRownyLubNizszyNizWHistorii_ZwracaFalse()
    {
        var historycznyTrening = new Trening("Trening 1", new DateTime(2026, 11, 1));
        var cwiczenieHistoria = new Cwiczenie("Przysiad");
        cwiczenieHistoria.DodajSerie(new SeriaCwiczenia(120.0, 5));
        historycznyTrening.DodajCwiczenie(cwiczenieHistoria);

        var aktualnyTrening = new Trening("Trening 2", new DateTime(2026, 11, 8));
        var cwiczenieAktualne = new Cwiczenie("Przysiad");
        cwiczenieAktualne.DodajSerie(new SeriaCwiczenia(120.0, 5));
        aktualnyTrening.DodajCwiczenie(cwiczenieAktualne);

        var wykrywacz = new WykrywaczRekordow();
        var strategia = new Strategia1RMEpley();

        var wynik = wykrywacz.CzyNowyRekord(
            aktualnyTrening,
            new[] { historycznyTrening },
            "Przysiad",
            strategia);

        Assert.False(wynik);
    }

    [Fact]
    public void CzyNowyRekord_GdyHistoriaJestPusta_ZwracaTrueDlaDodatniegoWyniku()
    {
        var aktualnyTrening = new Trening("Pierwszy trening", new DateTime(2026, 11, 1));
        var cwiczenie = new Cwiczenie("Martwy ciąg");
        cwiczenie.DodajSerie(new SeriaCwiczenia(100.0, 5));
        aktualnyTrening.DodajCwiczenie(cwiczenie);

        var wykrywacz = new WykrywaczRekordow();
        var strategia = new StrategiaSumarycznegoTonazu();

        var wynik = wykrywacz.CzyNowyRekord(
            aktualnyTrening,
            Enumerable.Empty<Trening>(),
            "Martwy ciąg",
            strategia);

        Assert.True(wynik);
    }

    [Fact]
    public void CzyNowyRekord_GdyCwiczenieNieWystepujeWAktualnymTreningu_ZwracaFalse()
    {
        var aktualnyTrening = new Trening("Trening B", new DateTime(2026, 11, 2));
        aktualnyTrening.DodajCwiczenie(new Cwiczenie("Podciąganie"));

        var wykrywacz = new WykrywaczRekordow();
        var strategia = new Strategia1RMEpley();

        var wynik = wykrywacz.CzyNowyRekord(
            aktualnyTrening,
            Enumerable.Empty<Trening>(),
            "Wyciskanie leżąc",
            strategia);

        Assert.False(wynik);
    }
}