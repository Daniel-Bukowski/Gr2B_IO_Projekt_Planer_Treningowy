namespace Plan_treningowy.Domena.AnalizaPostepow.Modele
{
    public class Trening
    {
        private List<Cwiczenie> _cwiczenia = new List<Cwiczenie>();

        public string Nazwa { get; private set; }
        public DateTime Data { get; private set; }
        public IReadOnlyList<Cwiczenie> Cwiczenia => _cwiczenia.AsReadOnly();

        public Trening(string nazwa, DateTime data)
        {
            Nazwa = nazwa;
            Data = data;
        }

        public void DodajCwiczenie(Cwiczenie cwiczenie)
        {
            _cwiczenia.Add(cwiczenie);
        }

        public Cwiczenie? PobierzCwiczenie(string nazwaCwiczenia)
        {
            return _cwiczenia.FirstOrDefault(c => c.Nazwa.Equals(nazwaCwiczenia, StringComparison.OrdinalIgnoreCase));
        }
    }
}