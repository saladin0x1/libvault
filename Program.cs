using libvault.Models;
using libvault.Services;
using libvault.Exceptions;

namespace libvault;

class Program
{
    static void Main(string[] args)
    {
        Bibliotheque bibliotheque = new Bibliotheque();
        bool continuer = true;

        while (continuer)
        {
            try
            {
                AfficherMenu();
                string? choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        AjouterDocument(bibliotheque);
                        break;
                    case "2":
                        bibliotheque.AfficherTous();
                        break;
                    case "3":
                        RechercherDocuments(bibliotheque);
                        break;
                    case "4":
                        SupprimerDocument(bibliotheque);
                        break;
                    case "5":
                        SauvegarderBibliotheque(bibliotheque);
                        break;
                    case "6":
                        ChargerBibliotheque(bibliotheque);
                        break;
                    case "7":
                        Console.WriteLine("Au revoir!");
                        continuer = false;
                        break;
                    default:
                        Console.WriteLine("Option invalide. Veuillez reessayer.");
                        break;
                }

                if (continuer)
                {
                    Console.WriteLine("\nAppuyez sur une touche pour continuer...");
                    Console.ReadKey();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErreur inattendue: {ex.Message}");
                Console.WriteLine("Appuyez sur une touche pour continuer...");
                Console.ReadKey();
            }
        }
    }

    static void AfficherMenu()
    {
        Console.Clear();
        Console.WriteLine("=== LibVault - Bibliotheque Numerique ===");
        Console.WriteLine("1. Ajouter un document");
        Console.WriteLine("2. Afficher tous les documents");
        Console.WriteLine("3. Rechercher par mot-cle");
        Console.WriteLine("4. Supprimer un document");
        Console.WriteLine("5. Sauvegarder dans un fichier");
        Console.WriteLine("6. Charger depuis un fichier");
        Console.WriteLine("7. Quitter");
        Console.Write("\nVotre choix: ");
    }

    static void AjouterDocument(Bibliotheque bibliotheque)
    {
        try
        {
            Console.WriteLine("\n=== Ajouter un document ===");
            Console.WriteLine("Type de document:");
            Console.WriteLine("1. Livre");
            Console.WriteLine("2. Magazine");
            Console.WriteLine("3. Document PDF");
            Console.Write("Votre choix: ");
            string? typeChoix = Console.ReadLine();

            Console.Write("Titre: ");
            string? titre = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(titre))
            {
                Console.WriteLine("Le titre ne peut pas etre vide.");
                return;
            }

            Console.Write("Auteur: ");
            string? auteur = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(auteur))
            {
                Console.WriteLine("L'auteur ne peut pas etre vide.");
                return;
            }

            Console.Write("Annee: ");
            if (!int.TryParse(Console.ReadLine(), out int annee))
            {
                Console.WriteLine("Annee invalide.");
                return;
            }

            Guid id = Guid.NewGuid();
            Document? document = null;

            switch (typeChoix)
            {
                case "1":
                    Console.Write("Nombre de pages: ");
                    if (!int.TryParse(Console.ReadLine(), out int nombrePages))
                    {
                        Console.WriteLine("Nombre de pages invalide.");
                        return;
                    }
                    document = new Livre(id, titre, auteur, annee, nombrePages);
                    break;

                case "2":
                    Console.Write("Numero: ");
                    if (!int.TryParse(Console.ReadLine(), out int numero))
                    {
                        Console.WriteLine("Numero invalide.");
                        return;
                    }
                    document = new Magazine(id, titre, auteur, annee, numero);
                    break;

                case "3":
                    Console.Write("Taille en Mo: ");
                    if (!double.TryParse(Console.ReadLine(), out double taille))
                    {
                        Console.WriteLine("Taille invalide.");
                        return;
                    }
                    document = new DocumentPDF(id, titre, auteur, annee, taille);
                    break;

                default:
                    Console.WriteLine("Type de document invalide.");
                    return;
            }

            if (document != null)
            {
                bibliotheque.AjouterDocument(document);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de l'ajout du document: {ex.Message}");
        }
    }

    static void RechercherDocuments(Bibliotheque bibliotheque)
    {
        try
        {
            Console.Write("\nEntrez un mot-cle pour rechercher (titre ou auteur): ");
            string? motCle = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(motCle))
            {
                Console.WriteLine("Le mot-cle ne peut pas etre vide.");
                return;
            }

            var resultats = bibliotheque.Rechercher(motCle);

            if (resultats.Count == 0)
            {
                Console.WriteLine("Aucun document trouve.");
            }
            else
            {
                Console.WriteLine($"\n=== {resultats.Count} document(s) trouve(s) ===\n");
                foreach (var doc in resultats)
                {
                    doc.AfficherDetails();
                    Console.WriteLine();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la recherche: {ex.Message}");
        }
    }

    static void SupprimerDocument(Bibliotheque bibliotheque)
    {
        try
        {
            Console.Write("\nEntrez l'ID du document a supprimer: ");
            string? idStr = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(idStr))
            {
                Console.WriteLine("L'ID ne peut pas etre vide.");
                return;
            }

            if (!Guid.TryParse(idStr, out Guid id))
            {
                Console.WriteLine("Format d'ID invalide.");
                return;
            }

            bibliotheque.SupprimerDocument(id);
        }
        catch (DocumentNonTrouveException ex)
        {
            Console.WriteLine($"Erreur: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la suppression: {ex.Message}");
        }
    }

    static void SauvegarderBibliotheque(Bibliotheque bibliotheque)
    {
        try
        {
            Console.Write("\nNom du fichier (par defaut: bibliotheque_sauvegarde.txt): ");
            string? nomFichier = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nomFichier))
            {
                nomFichier = "bibliotheque_sauvegarde.txt";
            }

            bibliotheque.Sauvegarder(nomFichier);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la sauvegarde: {ex.Message}");
        }
    }

    static void ChargerBibliotheque(Bibliotheque bibliotheque)
    {
        try
        {
            Console.Write("\nNom du fichier a charger (par defaut: bibliotheque_sauvegarde.txt): ");
            string? nomFichier = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nomFichier))
            {
                nomFichier = "bibliotheque_sauvegarde.txt";
            }

            bibliotheque.Charger(nomFichier);
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Fichier non trouve: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors du chargement: {ex.Message}");
        }
    }
}
