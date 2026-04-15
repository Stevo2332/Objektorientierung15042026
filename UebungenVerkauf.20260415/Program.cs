using System.Diagnostics.CodeAnalysis;
using UebungenVerkauf._20260415;

Produkt buch = new Produkt("Buch 1,", 0.2) { Preis = 24.90 }; 
Produkt drucker = new Produkt("Brother XYZ", 7);
drucker.Preis = 230; 
Console.WriteLine($"Buch: {buch.Titel}");
Console.WriteLine($"Drucker: {drucker.Titel}");

Verkaufer max = new Verkaufer("Max");
Verkaufer hugo = new Verkaufer("Hugo");

max.Verkauft(buch);
max.Verkauft(buch);
max.Verkauft(drucker);

hugo.Verkauft(buch);


max.GibUmsatz();
hugo.GibUmsatz();

double ergebnis = max.GibUmsatz() + hugo.GibUmsatz();
Console.WriteLine("Gesamtumsatz: {0}", ergebnis);
