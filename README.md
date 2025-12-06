# LibVault - Bibliothèque Numérique

Une application console C# (.NET 6+) pour la gestion d'une bibliothèque numérique.

## Structure du Projet

```
libvault/
├── libvault.csproj
├── Program.cs
├── Models/
│   ├── Document.cs          (classe abstraite de base)
│   ├── Livre.cs
│   ├── Magazine.cs
│   └── DocumentPDF.cs
├── Services/
│   └── Bibliotheque.cs
├── Exceptions/
│   └── DocumentNonTrouveException.cs
└── bibliotheque_sauvegarde.txt   (fichier de données de test)
```

## Fonctionnalités

### Modèles

- **Document** (abstrait) : Classe de base avec Id, Titre, Auteur, Annee
- **Livre** : Hérite de Document, ajoute NombrePages
- **Magazine** : Hérite de Document, ajoute Numero
- **DocumentPDF** : Hérite de Document, ajoute TailleEnMo

### Service Bibliotheque

- `AjouterDocument(Document d)` : Ajoute un document à la bibliothèque
- `SupprimerDocument(Guid id)` : Supprime un document (lance DocumentNonTrouveException si introuvable)
- `Rechercher(string motCle)` : Recherche dans les titres et auteurs
- `AfficherTous()` : Affiche tous les documents
- `Sauvegarder(string cheminFichier)` : Sauvegarde en format CSV
- `Charger(string cheminFichier)` : Charge depuis un fichier CSV

### Format CSV

```
Type;Id;Titre;Auteur;Annee;ProprieteSpecifique
Livre;guid;Titre du livre;Auteur;2020;350
Magazine;guid;Titre magazine;Editeur;2024;42
DocumentPDF;guid;Titre PDF;Auteur;2023;2.5
```

## Utilisation

### Compilation

```bash
dotnet build
```

### Exécution

```bash
dotnet run
```

### Menu Principal

```
=== LibVault - Bibliotheque Numerique ===
1. Ajouter un document
2. Afficher tous les documents
3. Rechercher par mot-cle
4. Rechercher un document
5. Sauvegarder dans un fichier
6. Charger depuis un fichier
7. Quitter
```

## Gestion des Erreurs

L'application gère les exceptions suivantes :
- `DocumentNonTrouveException` : Document introuvable lors d'une suppression
- `FileNotFoundException` : Fichier inexistant lors du chargement
- `FormatException` : Erreur de format dans le CSV
- `IOException` : Erreur d'accès aux fichiers

## Données de Test

Le fichier `bibliotheque_sauvegarde.txt` contient des données de test préchargées avec :
- 4 livres (Le Seigneur des Anneaux, 1984, Harry Potter, Les Misérables)
- 3 magazines (National Geographic, Science & Vie, Le Monde Informatique)
- 3 documents PDF (manuels et guides techniques)

## Technologies

- .NET 6+
- C# avec types nullable activés
- Utilisation de `using` statements pour la gestion des ressources
- Pattern matching avec switch expressions
- LINQ pour les recherches
