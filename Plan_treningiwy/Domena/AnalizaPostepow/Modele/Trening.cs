namespace Plan_treningowy.Domena.AnalizaPostepow.Modele
{
    /// <summary>
    /// Reprezentuje pojedynczą sesję treningową zawierającą listę wykonanych ćwiczeń.
    /// </summary>
    public class Trening
    {
        private List<Cwiczenie> _cwiczenia = new List<Cwiczenie>();

        /// <summary>
        /// Pobiera nazwę sesji treningowej.
        /// </summary>
        public string Nazwa { get; private set; }

        /// <summary>
        /// Pobiera datę wykonania treningu.
        /// </summary>
        public DateTime Data { get; private set; }

        /// <summary>
        /// Pobiera listę ćwiczeń wykonanych podczas treningu tylko do odczytu.
        /// </summary>
        public IReadOnlyList<Cwiczenie> Cwiczenia => _cwiczenia.AsReadOnly();

        /// <summary>
        /// Inicjalizuje nową instancję klasy <see cref="Trening"/>.
        /// </summary>
        /// <param name="nazwa">Nazwa treningu.</param>
        /// <param name="data">Data realizacji treningu.</param>
        public Trening(string nazwa, DateTime data)
        {
            Nazwa = nazwa;
            Data = data;
        }

        /// <summary>
        /// Dodaje ćwiczenie do sesji treningowej.
        /// </summary>
        /// <param name="cwiczenie">Obiekt ćwiczenia do dodania.</param>
        public void DodajCwiczenie(Cwiczenie cwiczenie)
        {
            _cwiczenia.Add(cwiczenie);
        }

        /// <summary>
        /// Wyszukuje ćwiczenie w treningu na podstawie jego nazwy (bez rozróżniania wielkości liter).
        /// </summary>
        /// <param name="nazwaCwiczenia">Nazwa szukanego ćwiczenia.</param>
        /// <returns>Znaleziony obiekt <see cref="Cwiczenie"/> lub <c>null</c>, jeśli ćwiczenie nie istnieje.</returns>
        public Cwiczenie? PobierzCwiczenie(string nazwaCwiczenia)
        {
            return _cwiczenia.FirstOrDefault(c => c.Nazwa.Equals(nazwaCwiczenia, StringComparison.OrdinalIgnoreCase));
        }
    }
}