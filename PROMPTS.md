# Journal de Prompt Engineering - ProductManagerAI

Ce document répertorie les instructions structurées utilisées pour guider l'IA Cursor durant l'examen.

---

## Prompt 1 : Création du Modèle de Données
**Contexte :** Tu es un expert en développement .NET. Je commence un projet de gestion de stock.
**Consigne :** Crée une classe `Product` dans le namespace `ProductManagerAI`.
**Contraintes :** - Propriétés : `Id` (int), `Name` (string), `Price` (decimal), `Quantity` (int).
- Ajoute un constructeur complet.
- Override la méthode `ToString()` pour afficher les détails du produit proprement.
**Résultat attendu :** Un fichier `Product.cs` propre et prêt à l'emploi.

---

## Prompt 2 : Logique métier et Calculs
**Contexte :** J'ai mon modèle de données. Je dois maintenant gérer la collection de produits.
**Consigne :** Crée une classe `ProductService` pour manipuler les produits.
**Contraintes :** - Utilise une `List<Product>` privée.
- Implémente une méthode `AddProduct`.
- Implémente une méthode `GetTotalStockValue` utilisant LINQ pour calculer (Prix * Quantité) de tous les produits.
- Respecte le principe de responsabilité unique (SOLID).
**Résultat attendu :** Une classe de service robuste dans `ProductService.cs`.

---

## Prompt 3 : Interface Utilisateur Console
**Contexte :** La logique métier est prête, je dois créer l'interface pour l'utilisateur final.
**Consigne :** Génère un menu interactif dans le `Program.cs`.
**Contraintes :** - Utilise une boucle `while` et une structure `switch`.
- Propose les options : Ajouter un produit, Lister les produits, Afficher la valeur totale, Quitter.
- Gère les saisies utilisateur pour le nom, le prix et la quantité.
**Résultat attendu :** Un programme console fonctionnel qui lie le service et l'utilisateur.
---

## Prompt 4 : Génération du Modèle Métier (Partie 3)
**Contexte :** Je finalise le modèle de données de mon application de gestion de stock.
**Consigne :** Implémente la classe `Product` avec ses propriétés de base.
**Contraintes :** - Ajoute une méthode `decimal GetTotalValue()` qui retourne le produit de `Price` et `Quantity`.
- Génère automatiquement la documentation XML (balises <summary> et <returns>) pour chaque propriété et méthode de la classe.
**Résultat attendu :** Un fichier `Product.cs` documenté selon les standards professionnels C#.