class Nyre
{
    public string Blodtype { get; set; } = "";
}

class Person
{
    public string Navn { get; set; } = "";
    public string Relasjon { get; set; } = "";
    public Nyre? Nyre { get; set; }

    public void SkrivUtInfo()
    {
        Console.WriteLine($"Navn: {Navn}");

        if (Relasjon == "")
        {
            Console.WriteLine($"{Navn} har blodtype O+ og trenger en fungerende nyre");
        }
        else
        {
            Console.WriteLine($"{Navn} er {Relasjon} og har også blodtype {Nyre?.Blodtype}");
        }

        Console.WriteLine();
    }
}

class Sykehus
{
    public void TransplanterNyre(Person donor, Person mottaker)
    {
        Console.WriteLine("Starter transplantasjon...");

        if (donor.Nyre == null)
        {
            Console.WriteLine($"{donor.Navn} har ingen nyre å donere.");
            return;
        }

        mottaker.Nyre = donor.Nyre;

        Console.WriteLine($"{donor.Navn} har donert en nyre til {mottaker.Navn}");
        Console.WriteLine("Transplantasjonen var vellykket");
    }
}

class Program
{
    static void Main()
    {
        Person bernt = new Person
        {
            Navn = "Bernt"
        };

        Person kåre = new Person
        {
            Navn = "Kåre",
            Relasjon = "fetteren til Bernt",
            Nyre = new Nyre
            {
                Blodtype = "O+"
            }
        };

        Sykehus sykehus = new Sykehus();

        bernt.SkrivUtInfo();
        kåre.SkrivUtInfo();

        sykehus.TransplanterNyre(kåre, bernt);
    }
}
