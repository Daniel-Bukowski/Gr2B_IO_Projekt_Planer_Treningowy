namespace Plan_treningowy.Domena.AnalizaPostepow.Modele
{
    public class Cwiczenie
    {
        private List<SeriaCwiczenia> _serie = new List<SeriaCwiczenia>();

        public string Nazwa { get; private set; }
        public string Opis { get; private set; }
        public IReadOnlyList<SeriaCwiczenia> Serie => _serie.AsReadOnly();

        public Cwiczenie(string nazwa, string opis = "")
        {
            Nazwa = nazwa;
            Opis = opis;
        }

        public void DodajSerie(SeriaCwiczenia seria)
        {
            _serie.Add(seria);
        }
    }
}