using System.Globalization;
using libvault.Models;
using libvault.Exceptions;

namespace libvault.Services;

public class Bibliotheque
{
    private List<Document> documents;

    public Bibliotheque()
    {
        documents = new List<Document>();
    }

    public void AjouterDocument(Document d)
    {
        if (d == null)
        {
            throw new ArgumentNullException(nameof(d), "Le document ne peut pas etre null.");
        }
        documents.Add(d);
        Console.WriteLine("Document ajoute avec succes.");
    }

    public void SupprimerDocument(Guid id)
    {
        var document = documents.FirstOrDefault(d => d.Id == id);
        if (document == null)
        {
            throw new DocumentNonTrouveException(id);
        }
        documents.Remove(document);
        Console.WriteLine("Document supprime avec succes.");
    }

    public List<Document> Rechercher(string motCle)
    {
        if (string.IsNullOrWhiteSpace(motCle))
        {
            return new List<Document>();
        }

        return documents.Where(d =>
            d.Titre.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
            d.Auteur.Contains(motCle, StringComparison.OrdinalIgnoreCase)
        ).ToList();
    }

    public void AfficherTous()
    {
        if (documents.Count == 0)
        {
            Console.WriteLine("Aucun document dans la bibliotheque.");
            return;
        }

        Console.WriteLine($"\n=== {documents.Count} document(s) dans la bibliotheque ===\n");
        foreach (var doc in documents)
        {
            doc.AfficherDetails();
            Console.WriteLine();
        }
    }

    public void Sauvegarder(string cheminFichier)
    {
        try
        {
            using (FileStream fs = new FileStream(cheminFichier, FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(fs))
            {
                foreach (var doc in documents)
                {
                    string ligne = doc switch
                    {
                        Livre livre => $"Livre;{livre.Id};{livre.Titre};{livre.Auteur};{livre.Annee};{livre.NombrePages}",
                        Magazine mag => $"Magazine;{mag.Id};{mag.Titre};{mag.Auteur};{mag.Annee};{mag.Numero}",
                        DocumentPDF pdf => $"DocumentPDF;{pdf.Id};{pdf.Titre};{pdf.Auteur};{pdf.Annee};{pdf.TailleEnMo.ToString(CultureInfo.InvariantCulture)}",
                        _ => throw new InvalidOperationException($"Type de document inconnu: {doc.GetType().Name}")
                    };
                    writer.WriteLine(ligne);
                }
            }
            Console.WriteLine($"Bibliotheque sauvegardee avec succes dans '{cheminFichier}'.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Erreur d'entree/sortie lors de la sauvegarde: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la sauvegarde: {ex.Message}");
            throw;
        }
    }

    public void Charger(string cheminFichier)
    {
        try
        {
            if (!File.Exists(cheminFichier))
            {
                throw new FileNotFoundException($"Le fichier '{cheminFichier}' n'existe pas.");
            }

            documents.Clear();
            int lignesChargees = 0;
            int lignesIgnorees = 0;

            using (FileStream fs = new FileStream(cheminFichier, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(fs))
            {
                string? ligne;
                int numeroLigne = 0;
                while ((ligne = reader.ReadLine()) != null)
                {
                    numeroLigne++;
                    if (string.IsNullOrWhiteSpace(ligne))
                    {
                        continue;
                    }

                    try
                    {
                        var parts = ligne.Split(';');
                        if (parts.Length < 6)
                        {
                            Console.WriteLine($"Ligne {numeroLigne}: Format invalide (nombre de champs insuffisant).");
                            lignesIgnorees++;
                            continue;
                        }

                        string type = parts[0];
                        Guid id = Guid.Parse(parts[1]);
                        string titre = parts[2];
                        string auteur = parts[3];
                        int annee = int.Parse(parts[4]);

                        Document? document = type switch
                        {
                            "Livre" => new Livre(id, titre, auteur, annee, int.Parse(parts[5])),
                            "Magazine" => new Magazine(id, titre, auteur, annee, int.Parse(parts[5])),
                            "DocumentPDF" => new DocumentPDF(id, titre, auteur, annee, double.Parse(parts[5], CultureInfo.InvariantCulture)),
                            _ => null
                        };

                        if (document != null)
                        {
                            documents.Add(document);
                            lignesChargees++;
                        }
                        else
                        {
                            Console.WriteLine($"Ligne {numeroLigne}: Type de document inconnu '{type}'.");
                            lignesIgnorees++;
                        }
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine($"Ligne {numeroLigne}: Erreur de format - {ex.Message}");
                        lignesIgnorees++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ligne {numeroLigne}: Erreur - {ex.Message}");
                        lignesIgnorees++;
                    }
                }
            }

            Console.WriteLine($"Chargement termine: {lignesChargees} document(s) charge(s), {lignesIgnorees} ligne(s) ignoree(s).");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Erreur: {ex.Message}");
            throw;
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Erreur d'entree/sortie lors du chargement: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors du chargement: {ex.Message}");
            throw;
        }
    }
}
