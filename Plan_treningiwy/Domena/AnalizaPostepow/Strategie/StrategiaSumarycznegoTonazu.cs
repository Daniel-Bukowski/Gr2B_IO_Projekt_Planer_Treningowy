using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;

namespace Plan_treningiwy.Domena.AnalizaPostepow.Strategie
{
    /// <summary>
    /// Strategia obliczająca całkowity tonaż (objętość treningową) jako sumę iloczynów ciężaru i powtórzeń.
    /// </summary>
    public class StrategiaSumarycznegoTonazu : IStrategiaObliczaniaPostepu
    {
        /// <inheritdoc/>
        public string NazwaStrategii => "Sumaryczny Tonaż";

        /// <summary>
        /// Oblicza sumaryczny tonaż dla konkretnego ćwiczenia lub dla całego treningu.
        /// </summary>
        /// <param name="trening">Sesja treningowa poddawana analizie.</param>
        /// <param name="nazwaCwiczenia">Opcjonalna nazwa ćwiczenia; jeśli <c>null</c>, liczony jest tonaż całego treningu.</param>
        /// <returns>Całkowity przerzucony ciężar w kilogramach.</returns>
        public double Oblicz(Trening trening, string? nazwaCwiczenia = null)
        {
            if (!string.IsNullOrEmpty(nazwaCwiczenia))
            {
                var cwiczenie = trening.PobierzCwiczenie(nazwaCwiczenia);
                return cwiczenie?.Serie.Sum(s => s.CiezarKg * s.Powtorzenia) ?? 0;
            }

            return trening.Cwiczenia.Sum(c => c.Serie.Sum(s => s.CiezarKg * s.Powtorzenia));
        }
    }
}