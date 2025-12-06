namespace libvault.Models;

public class Livre : Document
{
    public int NombrePages { get; set; }

    public Livre(Guid id, string titre, string auteur, int annee, int nombrePages)
        : base(id, titre, auteur, annee)
    {
        NombrePages = nombrePages;
    }

    public override void AfficherDetails()
    {
        Console.WriteLine($"[LIVRE] ID: {Id}");
        Console.WriteLine($"  Titre: {Titre}");
        Console.WriteLine($"  Auteur: {Auteur}");
        Console.WriteLine($"  Annee: {Annee}");
        Console.WriteLine($"  Nombre de pages: {NombrePages}");
    }
}
