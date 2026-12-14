using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;

namespace Plan_treningiwy.Domena.AnalizaPostepow.Strategie
{
    /// <summary>
    /// Strategia szacująca maksymalny ciężar na jedno powtórzenie (1RM) za pomocą wzoru Epleya.
    /// </summary>
    public class Strategia1RMEpley : IStrategiaObliczaniaPostepu
    {
        /// <inheritdoc/>
        public string NazwaStrategii => "1RM (wzór Epleya)";

        /// <summary>
        /// Wyznacza najwyższe szacowane 1RM dla wskazanego ćwiczenia według wzoru Epleya.
        /// </summary>
        /// <param name="trening">Sesja treningowa zawierająca ćwiczenie.</param>
        /// <param name="nazwaCwiczenia">Nazwa ćwiczenia, dla którego liczone jest 1RM.</param>
        /// <returns>Najwyższa wyliczona wartość 1RM w kg lub 0, gdy brak danych.</returns>
        public double Oblicz(Trening trening, string? nazwaCwiczenia = null)
        {
            if (string.IsNullOrEmpty(nazwaCwiczenia)) return 0;

            var cwiczenie = trening.PobierzCwiczenie(nazwaCwiczenia);
            if (cwiczenie == null || cwiczenie.Serie.Count == 0) return 0;

            double max1RM = 0;
            foreach (var seria in cwiczenie.Serie)
            {
                double wynik = seria.Powtorzenia == 1
                    ? seria.CiezarKg
                    : seria.CiezarKg * (1 + seria.Powtorzenia / 30.0);

                if (wynik > max1RM) max1RM = wynik;
            }
            return max1RM;
        }
    }
}