using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;

namespace Plan_treningiwy.Domena.AnalizaPostepow.Strategie
{
    public class Strategia1RMEpley : IStrategiaObliczaniaPostepu
    {
        public string NazwaStrategii => "1RM (wzór Epleya)";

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
