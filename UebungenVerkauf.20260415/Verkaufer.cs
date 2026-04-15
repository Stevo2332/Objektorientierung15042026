using System;
using System.Collections.Generic;
using System.Text;

namespace UebungenVerkauf._20260415;

public class Verkaufer
{
    public string Name { get; set; }
    private double _umsatz = 0; 
    public Verkaufer(string name)
    {
        Name = name;    
    }

    public void Verkauft(Produkt p)
    {
        Console.WriteLine("Gratuliere, das war ein guter Kauf. viel Spaß mit {0}", p.Titel);
        _umsatz = _umsatz + p.Preis; 
    }
    public double GibUmsatz()
    {
        Console.WriteLine($"Ich habe {_umsatz} Euro Umsatz getätigt.");
        return _umsatz; 
    }


}
