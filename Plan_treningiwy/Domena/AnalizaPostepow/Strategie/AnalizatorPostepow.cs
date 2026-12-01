using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;

namespace Plan_treningiwy.Domena.AnalizaPostepow.Strategie
{
    public class AnalizatorPostepow
    {
        private IStrategiaObliczaniaPostepu _strategia;

        public AnalizatorPostepow(IStrategiaObliczaniaPostepu strategia)
        {
            _strategia = strategia ?? throw new ArgumentNullException(nameof(strategia));
        }

        public void UstawStrategie(IStrategiaObliczaniaPostepu strategia)
        {
            _strategia = strategia ?? throw new ArgumentNullException(nameof(strategia));
        }

        public double Analizuj(Trening trening, string? nazwaCwiczenia = null)
        {
            return _strategia.Oblicz(trening, nazwaCwiczenia);
        }

        public string PobierzNazweAktualnejStrategii()
        {
            return _strategia.NazwaStrategii;
        }
    }
}