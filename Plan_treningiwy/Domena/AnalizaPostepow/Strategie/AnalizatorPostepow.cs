using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;

namespace Plan_treningiwy.Domena.AnalizaPostepow.Strategie
{
    /// <summary>
    /// Klasa kontekstu wzorca Strategia zarządzająca wybranym algorytmem analizy postępów treningowych.
    /// </summary>
    public class AnalizatorPostepow
    {
        private IStrategiaObliczaniaPostepu _strategia;

        /// <summary>
        /// Inicjalizuje nową instancję klasy <see cref="AnalizatorPostepow"/> z początkową strategią.
        /// </summary>
        /// <param name="strategia">Strategia obliczania postępów.</param>
        /// <exception cref="ArgumentNullException">Rzucany, gdy <paramref name="strategia"/> ma wartość <c>null</c>.</exception>
        public AnalizatorPostepow(IStrategiaObliczaniaPostepu strategia)
        {
            _strategia = strategia ?? throw new ArgumentNullException(nameof(strategia));
        }

        /// <summary>
        /// Zmienia aktualnie używaną strategię obliczania postępów.
        /// </summary>
        /// <param name="strategia">Nowa strategia obliczania postępów.</param>
        /// <exception cref="ArgumentNullException">Rzucany, gdy <paramref name="strategia"/> ma wartość <c>null</c>.</exception>
        public void UstawStrategie(IStrategiaObliczaniaPostepu strategia)
        {
            _strategia = strategia ?? throw new ArgumentNullException(nameof(strategia));
        }

        /// <summary>
        /// Przeprowadza analizę treningu przy użyciu aktualnie ustawionej strategii.
        /// </summary>
        /// <param name="trening">Sesja treningowa do przeanalizowania.</param>
        /// <param name="nazwaCwiczenia">Opcjonalna nazwa konkretnego ćwiczenia.</param>
        /// <returns>Wyliczona wartość postępu.</returns>
        public double Analizuj(Trening trening, string? nazwaCwiczenia = null)
        {
            return _strategia.Oblicz(trening, nazwaCwiczenia);
        }

        /// <summary>
        /// Zwraca nazwę aktualnie aktywnej strategii obliczeniowej.
        /// </summary>
        /// <returns>Nazwa aktywnej strategii.</returns>
        public string PobierzNazweAktualnejStrategii()
        {
            return _strategia.NazwaStrategii;
        }
    }
}