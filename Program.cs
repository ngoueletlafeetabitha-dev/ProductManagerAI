Program.cs
using System;
using ProductManagerAI;

ProductService service = new ProductService();
bool continueApp = true;

while (continueApp)
{
    Console.WriteLine("\n--- GESTION DE PRODUITS ---");
    Console.WriteLine("1. Ajouter un produit");
    Console.WriteLine("2. Afficher la liste");
    Console.WriteLine("3. Valeur totale du stock");
    Console.WriteLine("4. Quitter");
    Console.Write("Votre choix : ");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Nom : ");
            string name = Console.ReadLine();
            Console.Write("Prix : ");
            decimal price = decimal.Parse(Console.ReadLine());
            Console.Write("Quantité : ");
            int qty = int.Parse(Console.ReadLine());
            
            int newId = service.GetProducts().Count + 1;
            service.AddProduct(new Product(newId, name, price, qty));
            Console.WriteLine("Produit ajouté !");
            break;

        case "2":
            Console.WriteLine("\nListe des produits :");
            foreach (var p in service.GetProducts())
            {
                Console.WriteLine(p.ToString());
            }
            break;

        case "3":
            Console.WriteLine($"\nValeur totale du stock : {service.GetTotalValue()}€");
            break;

        case "4":
            continueApp = false;
            break;
    }
}