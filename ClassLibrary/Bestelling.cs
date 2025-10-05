namespace ClassLibrary
{
    public class Bestelling<T>(T item, int aantal, int? abonnementPeriodeMaanden = null)
    {
        private static int _volgnummer = 1;

        public int Id { get; } = _volgnummer++;
        public T Item { get; set; } = item;
        public DateTime Datum { get; set; } = DateTime.Now;
        public int Aantal { get; set; } = aantal;
        public int? AbonnementPeriodeMaanden { get; set; } = abonnementPeriodeMaanden;

        public event Action<string>? BestellingGeplaatst;

        public (string Isbn, int Aantal, double TotaalPrijs)? Bestel()
        {
            if (Item is Boek boek)
            {
                double totaal = boek.Prijs * Aantal;
                BestellingGeplaatst?.Invoke($"Bestelling bevestigd voor boek '{boek.Naam}' (ISBN: {boek.Isbn}), aantal: {Aantal}, totaalprijs: {totaal:0.00} euro.");
                return (boek.Isbn, Aantal, totaal);
            }
            return null;
        }

        public override string ToString()
        {
            string extra = AbonnementPeriodeMaanden.HasValue
                ? $", Abonnement: {AbonnementPeriodeMaanden} maand(en)"
                : "";
            return $"Bestelling {Id}: {Item}, Datum: {Datum}, Aantal: {Aantal}{extra}";
        }
    }
}
