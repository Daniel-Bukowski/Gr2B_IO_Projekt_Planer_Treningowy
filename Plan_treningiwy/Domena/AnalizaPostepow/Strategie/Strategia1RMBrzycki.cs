using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;

namespace Plan_treningiwy.Domena.AnalizaPostepow.Strategie
{
    public class Strategia1RMBrzycki : IStrategiaObliczaniaPostepu
    {
        public string NazwaStrategii => "1RM (wzór Brzyckiego)";

        public double Oblicz(Trening trening, string? nazwaCwiczenia = null)
        {
            if (string.IsNullOrEmpty(nazwaCwiczenia)) return 0;

            var cwiczenie = trening.PobierzCwiczenie(nazwaCwiczenia);
            if (cwiczenie == null || cwiczenie.Serie.Count == 0) return 0;

            double max1RM = 0;
            foreach (var seria in cwiczenie.Serie)
            {
                if (seria.Powtorzenia >= 37) continue;

                double wynik = seria.Powtorzenia == 1
                    ? seria.CiezarKg
                    : seria.CiezarKg * (36.0 / (37.0 - seria.Powtorzenia));

                if (wynik > max1RM) max1RM = wynik;
            }
            return max1RM;
        }
    }
}