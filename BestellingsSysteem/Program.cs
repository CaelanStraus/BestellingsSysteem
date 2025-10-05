using ClassLibrary;

List<Boek> boeken = [];
List<Tijdschrift> tijdschriften = [];

void VoegBoekToe()
{
    var boek = new Boek("", "", "", 0.0);
    boek.Read();
    boeken.Add(boek);
    Console.WriteLine("Boek toegevoegd!\n");
}

void VoegTijdschriftToe()
{
    var tijdschrift = new Tijdschrift();
    tijdschrift.Lees();
    tijdschriften.Add(tijdschrift);
    Console.WriteLine("Tijdschrift toegevoegd!\n");
}

void ToonAlles()
{
    Console.WriteLine("\nBoeken:");
    foreach (var boek in boeken)
        Console.WriteLine(boek);

    Console.WriteLine("\nTijdschriften:");
    foreach (var tijdschrift in tijdschriften)
        Console.WriteLine(tijdschrift);

    Console.WriteLine();
}

void BestelBoek()
{
    if (boeken.Count == 0)
    {
        Console.WriteLine("Er zijn geen boeken beschikbaar om te bestellen.\n");
        return;
    }

    Console.WriteLine("\nBeschikbare boeken:");
    for (int i = 0; i < boeken.Count; i++)
        Console.WriteLine($"{i + 1}. {boeken[i]}");

    Console.Write("Kies het nummer van het boek dat je wilt bestellen: ");
    if (!int.TryParse(Console.ReadLine(), out int keuze) || keuze < 1 || keuze > boeken.Count)
    {
        Console.WriteLine("Ongeldige keuze.\n");
        return;
    }

    var gekozenBoek = boeken[keuze - 1];

    int aantal;
    while (true)
    {
        Console.Write("Aantal te bestellen exemplaren: ");
        if (int.TryParse(Console.ReadLine(), out aantal) && aantal > 0)
            break;
        Console.WriteLine("Voer een geldig positief getal in.");
    }

    var bestelling = new Bestelling<Boek>(gekozenBoek, aantal);
    bestelling.BestellingGeplaatst += msg => Console.WriteLine(msg);

    var bestelResultaat = bestelling.Bestel();
    if (bestelResultaat.HasValue)
    {
        var (isbn, aantalBesteld, totaalPrijs) = bestelResultaat.Value;
        Console.WriteLine($"Besteloverzicht: ISBN={isbn}, Aantal={aantalBesteld}, Totaalprijs={totaalPrijs:0.00} euro\n");
    }
}

boeken.Add(new Boek("9781234567890", "C# Programmeren", "Noordhoff", 39.95));
boeken.Add(new Boek("9780987654321", "Design Patterns", "Pearson", 49.99));
tijdschriften.Add(new Tijdschrift("1111111111111", "Tech Weekly", "TechMedia", 5.99, Verschijningsperiode.Wekelijks));
tijdschriften.Add(new Tijdschrift("2222222222222", "Science Monthly", "SciencePub", 7.99, Verschijningsperiode.Maandelijks));

while (true)
{
    Console.WriteLine("1. Boek toevoegen");
    Console.WriteLine("2. Tijdschrift toevoegen");
    Console.WriteLine("3. Alles tonen");
    Console.WriteLine("4. Boek bestellen");
    Console.WriteLine("0. Afsluiten");
    Console.Write("Keuze: ");
    var keuze = Console.ReadLine();

    switch (keuze)
    {
        case "1":
            VoegBoekToe();
            break;
        case "2":
            VoegTijdschriftToe();
            break;
        case "3":
            ToonAlles();
            break;
        case "4":
            BestelBoek();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Ongeldige keuze.\n");
            break;
    }
}
