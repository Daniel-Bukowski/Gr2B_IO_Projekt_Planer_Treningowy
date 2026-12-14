namespace Plan_treningowy.Domena.AnalizaPostepow.Modele
{
    /// <summary>
    /// Reprezentuje pojedynczą serię ćwiczenia wraz z użytym ciężarem i liczbą powtórzeń.
    /// </summary>
    public class SeriaCwiczenia
    {
        /// <summary>
        /// Pobiera ciężar użyty w serii wyrażony w kilogramach.
        /// </summary>
        public double CiezarKg { get; private set; }

        /// <summary>
        /// Pobiera liczbę wykonanych powtórzeń w serii.
        /// </summary>
        public int Powtorzenia { get; private set; }

        /// <summary>
        /// Inicjalizuje nową instancję klasy <see cref="SeriaCwiczenia"/>.
        /// </summary>
        /// <param name="ciezarKg">Ciężar użyty w serii (w kg).</param>
        /// <param name="powtorzenia">Liczba wykonanych powtórzeń.</param>

        public SeriaCwiczenia(double ciezarKg, int powtorzenia)
        {
            CiezarKg = ciezarKg;
            Powtorzenia = powtorzenia;
        }
    }
}