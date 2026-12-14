namespace Plan_treningowy.Domena.AnalizaPostepow.Modele
{
    /// <summary>
    /// Reprezentuje pojedyncze ćwiczenie wykonane podczas treningu wraz z jego seriami.
    /// </summary>
    public class Cwiczenie
    {
        private List<SeriaCwiczenia> _serie = new List<SeriaCwiczenia>();

        /// <summary>
        /// Pobiera nazwę ćwiczenia.
        /// </summary>
        public string Nazwa { get; private set; }

        /// <summary>
        /// Pobiera opcjonalny opis ćwiczenia.
        /// </summary>
        public string Opis { get; private set; }

        /// <summary>
        /// Pobiera kolekcję wykonanych serii tylko do odczytu.
        /// </summary>
        public IReadOnlyList<SeriaCwiczenia> Serie => _serie.AsReadOnly();

        /// <summary>
        /// Inicjalizuje nową instancję klasy <see cref="Cwiczenie"/>.
        /// </summary>
        /// <param name="nazwa">Nazwa ćwiczenia.</param>
        /// <param name="opis">Opcjonalny opis ćwiczenia (domyślnie pusty ciąg).</param>
        public Cwiczenie(string nazwa, string opis = "")
        {
            Nazwa = nazwa;
            Opis = opis;
        }

        /// <summary>
        /// Dodaje nową serię do listy wykonanych serii ćwiczenia.
        /// </summary>
        /// <param name="seria">Obiekt reprezentujący wykonaną serię.</param>
        public void DodajSerie(SeriaCwiczenia seria)
        {
            _serie.Add(seria);
        }
    }
}