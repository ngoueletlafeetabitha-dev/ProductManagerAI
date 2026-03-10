namespace ProductManagerAI.Models
{
    /// <summary>
    /// Représente un produit dans le système de gestion de stock.
    /// </summary>
    public class Product
    {
        /// <summary> Identifiant unique du produit. </summary>
        public int Id { get; set; }

        /// <summary> Nom du produit. </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary> Prix unitaire du produit. </summary>
        public decimal Price { get; set; }

        /// <summary> Quantité disponible en stock. </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Product"/>.
        /// </summary>
        public Product(int id, string name, decimal price, int quantity)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        /// <summary>
        /// Calcule la valeur totale pour ce produit (Prix * Quantité).
        /// </summary>
        /// <returns>La valeur monétaire totale du stock pour ce produit.</returns>
        public decimal GetTotalValue()
        {
            return Price * Quantity;
        }

        public override string ToString() => 
            $"ID: {Id} | {Name} | Prix: {Price:C} | Qté: {Quantity} | Total: {GetTotalValue():C}";
    }
}