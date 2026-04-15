using System;
using System.Collections.Generic;
using System.Text;

namespace UebungenVerkauf._20260415;

public class Produkt
{
    public double Gewicht { get; private set; }

    public double Preis { get; set; }

    public string Titel { get; private set; }

    public Produkt(string titel, double gewicht)
    {
        Titel = titel;
        Gewicht = gewicht;
    }

}
