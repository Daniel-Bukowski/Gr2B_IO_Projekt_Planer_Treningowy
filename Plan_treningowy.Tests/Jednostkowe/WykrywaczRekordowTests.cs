using Plan_treningiwy.Domena.AnalizaPostepow.Strategie;
using Plan_treningowy.Domena.AnalizaPostepow;
using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;

namespace Plan_treningowy.Tests.Jednostkowe;

public class WykrywaczRekordowTests
{
    [Fact]
    public void CzyNowyRekord_GdyWynikWyzszyNizWHistorii_ZwracaTrue()
    {
        var historycznyTrening = UtworzTreningZJednaSeria("Trening 1", new DateTime(2026, 11, 1), "Wyciskanie", 100.0, 5);
        var aktualnyTrening = UtworzTreningZJednaSeria("Trening 2", new DateTime(2026, 11, 8), "Wyciskanie", 105.0, 5);
        var wykrywacz = new WykrywaczRekordow();

        var wynik = wykrywacz.CzyNowyRekord(
            aktualnyTrening,
            new[] { historycznyTrening },
            "Wyciskanie",
            new Strategia1RMEpley());

        Assert.True(wynik);
    }

    [Fact]
    public void CzyNowyRekord_GdyWynikJestRownyLubNizszyNizWHistorii_ZwracaFalse()
    {
        var historycznyTrening = UtworzTreningZJednaSeria("Trening 1", new DateTime(2026, 11, 1), "Przysiad", 120.0, 5);
        var aktualnyTrening = UtworzTreningZJednaSeria("Trening 2", new DateTime(2026, 11, 8), "Przysiad", 120.0, 5);
        var wykrywacz = new WykrywaczRekordow();

        var wynik = wykrywacz.CzyNowyRekord(
            aktualnyTrening,
            new[] { historycznyTrening },
            "Przysiad",
            new Strategia1RMEpley());

        Assert.False(wynik);
    }

    [Fact]
    public void CzyNowyRekord_GdyHistoriaJestPusta_ZwracaTrueDlaDodatniegoWyniku()
    {
        var aktualnyTrening = UtworzTreningZJednaSeria("Pierwszy trening", new DateTime(2026, 11, 1), "Martwy ciąg", 100.0, 5);
        var wykrywacz = new WykrywaczRekordow();

        var wynik = wykrywacz.CzyNowyRekord(
            aktualnyTrening,
            Array.Empty<Trening>(),
            "Martwy ciąg",
            new StrategiaSumarycznegoTonazu());

        Assert.True(wynik);
    }

    [Fact]
    public void CzyNowyRekord_GdyAktualnyWynikWynosiZero_ZwracaFalse()
    {
        var aktualnyTrening = new Trening("Pusty trening", new DateTime(2026, 11, 1));
        var wykrywacz = new WykrywaczRekordow();

        var wynik = wykrywacz.CzyNowyRekord(
            aktualnyTrening,
            Array.Empty<Trening>(),
            "Wyciskanie",
            new Strategia1RMBrzycki());

        Assert.False(wynik);
    }

    private static Trening UtworzTreningZJednaSeria(
        string nazwaTreningu,
        DateTime data,
        string nazwaCwiczenia,
        double ciezar,
        int powtorzenia)
    {
        var trening = new Trening(nazwaTreningu, data);
        var cwiczenie = new Cwiczenie(nazwaCwiczenia);
        cwiczenie.DodajSerie(new SeriaCwiczenia(ciezar, powtorzenia));
        trening.DodajCwiczenie(cwiczenie);
        return trening;
    }
}