namespace ClassLibrary
{
    public enum Verschijningsperiode
    {
        Dagelijks,
        Wekelijks,
        Maandelijks
    }

    public class Tijdschrift : Boek
    {
        public Verschijningsperiode Verschijningsperiode { get; set; }

        public Tijdschrift(string isbn, string naam, string uitgever, double prijs, Verschijningsperiode verschijningsperiode)
            : base(isbn, naam, uitgever, prijs)
        {
            Verschijningsperiode = verschijningsperiode;
        }

        public Tijdschrift() : base("", "", "", 0.0)
        {
            Verschijningsperiode = Verschijningsperiode.Maandelijks;
        }

        public void Lees()
        {
            Read();
            Console.Write("Verschijningsperiode (0=Dagelijks, 1=Wekelijks, 2=Maandelijks): ");
            if (int.TryParse(Console.ReadLine(), out int keuze) && Enum.IsDefined(typeof(Verschijningsperiode), keuze))
            {
                Verschijningsperiode = (Verschijningsperiode)keuze;
            }
            else
            {
                Verschijningsperiode = Verschijningsperiode.Maandelijks;
            }
        }

        public override string ToString()
        {
            return base.ToString() + $", Verschijningsperiode: {Verschijningsperiode}";
        }
    }
}
