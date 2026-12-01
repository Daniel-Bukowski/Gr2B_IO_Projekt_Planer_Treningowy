namespace Plan_treningowy.Domena.AnalizaPostepow.Modele
{
    public class SeriaCwiczenia
    {
        public double CiezarKg { get; private set; }
        public int Powtorzenia { get; private set; }

        public SeriaCwiczenia(double ciezarKg, int powtorzenia)
        {
            CiezarKg = ciezarKg;
            Powtorzenia = powtorzenia;
        }
    }
}