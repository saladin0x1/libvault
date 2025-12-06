namespace libvault.Models;

public class DocumentPDF : Document
{
    public double TailleEnMo { get; set; }

    public DocumentPDF(Guid id, string titre, string auteur, int annee, double tailleEnMo)
        : base(id, titre, auteur, annee)
    {
        TailleEnMo = tailleEnMo;
    }

    public override void AfficherDetails()
    {
        Console.WriteLine($"[DOCUMENT PDF] ID: {Id}");
        Console.WriteLine($"  Titre: {Titre}");
        Console.WriteLine($"  Auteur: {Auteur}");
        Console.WriteLine($"  Annee: {Annee}");
        Console.WriteLine($"  Taille: {TailleEnMo} Mo");
    }
}
