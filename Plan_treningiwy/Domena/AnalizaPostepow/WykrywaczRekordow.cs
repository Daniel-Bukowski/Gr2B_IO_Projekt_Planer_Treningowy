using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;

namespace Plan_treningowy.Domena.AnalizaPostepow;

public class WykrywaczRekordow
{
    public bool CzyNowyRekord(
        Trening aktualnyTrening,
        IEnumerable<Trening> historiaTreningow,
        string nazwaCwiczenia,
        IStrategiaObliczaniaPostepu strategia)
    {
        ArgumentNullException.ThrowIfNull(aktualnyTrening);
        ArgumentNullException.ThrowIfNull(historiaTreningow);
        ArgumentException.ThrowIfNullOrWhiteSpace(nazwaCwiczenia);
        ArgumentNullException.ThrowIfNull(strategia);

        double wynikAktualny = strategia.Oblicz(aktualnyTrening, nazwaCwiczenia);
        if (wynikAktualny <= 0)
            return false;

        double najlepszyHistoryczny = PobierzNajlepszyHistorycznyWynik(
            historiaTreningow,
            nazwaCwiczenia,
            strategia);

        return wynikAktualny > najlepszyHistoryczny;
    }

    private static double PobierzNajlepszyHistorycznyWynik(
        IEnumerable<Trening> historiaTreningow,
        string nazwaCwiczenia,
        IStrategiaObliczaniaPostepu strategia)
    {
        return historiaTreningow
            .Select(trening => strategia.Oblicz(trening, nazwaCwiczenia))
            .DefaultIfEmpty(0.0)
            .Max();
    }
}