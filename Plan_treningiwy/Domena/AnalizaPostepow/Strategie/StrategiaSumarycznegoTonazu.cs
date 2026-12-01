using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;

namespace Plan_treningiwy.Domena.AnalizaPostepow.Strategie
{
    public class StrategiaSumarycznegoTonazu : IStrategiaObliczaniaPostepu
    {
        public string NazwaStrategii => "Sumaryczny Tonaż";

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