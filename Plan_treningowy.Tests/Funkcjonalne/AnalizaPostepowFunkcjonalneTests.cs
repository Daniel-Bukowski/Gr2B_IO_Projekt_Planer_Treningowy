using Plan_treningiwy.Domena.AnalizaPostepow.Strategie;
using Plan_treningowy.Domena.AnalizaPostepow;
using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;

namespace Plan_treningowy.Tests.Funkcjonalne;

public class RejestracjaSesjiTreningowejTests
{
    [Fact]
    public void RejestracjaWynikowSesjiTreningowej_PrzebiegGlowny_ObliczaObjetoscWykrywaRekordIZapisujeWHistorii()
    {

        var poprzedniTrening = new Trening("Push A", new DateTime(2026, 11, 1));
        var wyciskanieHistoria = new Cwiczenie("Wyciskanie sztangi na ławce");
        wyciskanieHistoria.DodajSerie(new SeriaCwiczenia(80.0, 8));
        wyciskanieHistoria.DodajSerie(new SeriaCwiczenia(85.0, 5));
        poprzedniTrening.DodajCwiczenie(wyciskanieHistoria);

        var historiaTreningow = new List<Trening> { poprzedniTrening };

      
        var biezacaSesja = new Trening("Push A", new DateTime(2026, 11, 8));
        var wyciskanieSesja = new Cwiczenie("Wyciskanie sztangi na ławce");
        wyciskanieSesja.DodajSerie(new SeriaCwiczenia(85.0, 8));
        wyciskanieSesja.DodajSerie(new SeriaCwiczenia(92.5, 5));
        biezacaSesja.DodajCwiczenie(wyciskanieSesja);


        var strategiaTonazu = new StrategiaSumarycznegoTonazu();
        var strategia1RM = new Strategia1RMEpley();
        var wykrywaczRekordow = new WykrywaczRekordow();

        double calkowitaObjetosc = strategiaTonazu.Oblicz(biezacaSesja, "Wyciskanie sztangi na ławce");
        bool czyNowyRekord1RM = wykrywaczRekordow.CzyNowyRekord(
            biezacaSesja,
            historiaTreningow,
            "Wyciskanie sztangi na ławce",
            strategia1RM);

        historiaTreningow.Add(biezacaSesja);


        Assert.Equal(2, historiaTreningow.Count);
        Assert.Equal(1142.5, calkowitaObjetosc, precision: 2);
        Assert.True(czyNowyRekord1RM);
    }
}