using Plan_treningowy.Domena.AnalizaPostepow.Modele;

namespace Plan_treningowy.Domena.AnalizaPostepow.Strategie
{
    public interface IStrategiaObliczaniaPostepu
    {
        string NazwaStrategii { get; }
        double Oblicz(Trening trening, string? nazwaCwiczenia = null);
    }
}
