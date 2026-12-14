using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;

namespace Plan_treningowy.Domena.AnalizaPostepow;

/// <summary>
/// Odpowiada za wykrywanie nowych rekordów osobistych (PR) na podstawie historii treningów.
/// </summary>
public class WykrywaczRekordow
{
    /// <summary>
    /// Sprawdza, czy wynik w aktualnym treningu dla podanego ćwiczenia stanowi nowy rekord osobisty względem historii.
    /// </summary>
    /// <param name="aktualnyTrening">Bieżąca sesja treningowa.</param>
    /// <param name="historiaTreningow">Kolekcja wcześniejszych sesji treningowych do porównania.</param>
    /// <param name="nazwaCwiczenia">Nazwa sprawdzanego ćwiczenia.</param>
    /// <param name="strategia">Strategia używana do wyznaczenia wyniku (np. 1RM lub tonaż).</param>
    /// <returns><c>true</c>, jeśli aktualny wynik jest dodatni i wyższy od najlepszego wyniku historycznego; w przeciwnym razie <c>false</c>.</returns>
    /// <exception cref="ArgumentNullException">Rzucany, gdy <paramref name="aktualnyTrening"/>, <paramref name="historiaTreningow"/> lub <paramref name="strategia"/> jest <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Rzucany, gdy <paramref name="nazwaCwiczenia"/> jest pusta lub składa się wyłącznie z białych znaków.</exception>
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