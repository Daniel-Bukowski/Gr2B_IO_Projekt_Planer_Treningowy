using Plan_treningowy.Domena.AnalizaPostepow.Modele;

namespace Plan_treningowy.Domena.AnalizaPostepow.Strategie
{
    /// <summary>
    /// Interfejs wzorca Strategia definiujący algorytm obliczania postępów treningowych.
    /// </summary>
    public interface IStrategiaObliczaniaPostepu
    {
        /// <summary>
        /// Pobiera czytelną nazwę strategii obliczeniowej.
        /// </summary>
        string NazwaStrategii { get; }

        /// <summary>
        /// Oblicza wskaźnik postępu dla podanego treningu i opcjonalnie wybranego ćwiczenia.
        /// </summary>
        /// <param name="trening">Sesja treningowa poddawana analizie.</param>
        /// <param name="nazwaCwiczenia">Opcjonalna nazwa konkretnego ćwiczenia do analizy.</param>
        /// <returns>Wyliczona wartość wskaźnika postępu.</returns>
        double Oblicz(Trening trening, string? nazwaCwiczenia = null);
    }
}