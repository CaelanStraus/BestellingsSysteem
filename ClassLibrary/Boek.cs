namespace ClassLibrary
{
    public class Boek(string isbn, string naam, string uitgever, double prijs)
    {
        public string Isbn { get; set; } = isbn;
        public string Naam { get; set; } = naam;
        public string Uitgever { get; set; } = uitgever;

        private double _prijs = prijs;
        public double Prijs
        {
            get => _prijs;
            set
            {
                if (value < 5) _prijs = 5;
                else if (value > 50) _prijs = 50;
                else _prijs = value;
            }
        }

        public void Read()
        {
            Console.Write("ISBN: ");
            Isbn = Console.ReadLine() ?? string.Empty;
            Console.Write("Naam: ");
            Naam = Console.ReadLine() ?? string.Empty;
            Console.Write("Uitgever: ");
            Uitgever = Console.ReadLine() ?? string.Empty;

            double parsedPrijs;
            while (true)
            {
                Console.Write("Prijs: ");
                var input = Console.ReadLine();
                if (double.TryParse(input, out parsedPrijs))
                {
                    Prijs = parsedPrijs;
                    break;
                }
                Console.WriteLine("Ongeldige invoer. Voer een geldig getal in voor de prijs.");
            }
        }

        public override string ToString()
        {
            return $"ISBN: {Isbn}, Naam: {Naam}, Uitgever: {Uitgever}, Prijs: {Prijs}";
        }
    }
}
