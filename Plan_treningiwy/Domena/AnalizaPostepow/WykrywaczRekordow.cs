using Plan_treningowy.Domena.AnalizaPostepow.Modele;
using Plan_treningowy.Domena.AnalizaPostepow.Strategie;
using System;
using System.Collections.Generic;
using System.Text;

namespace Plan_treningowy.Domena.AnalizaPostepow;

public class WykrywaczRekordow
{
    public bool CzyNowyRekord(
        Trening aktualnyTrening,
        IEnumerable<Trening> historiaTreningow,
        string nazwaCwiczenia,
        IStrategiaObliczaniaPostepu strategia)
    {
        double wynikAktualny = strategia.Oblicz(aktualnyTrening, nazwaCwiczenia);
        if (wynikAktualny <= 0)
            return false;

        double najlepszyHistoryczny = historiaTreningow
            .Select(t => strategia.Oblicz(t, nazwaCwiczenia))
            .DefaultIfEmpty(0.0)
            .Max();

        return wynikAktualny > najlepszyHistoryczny;
    }
}
