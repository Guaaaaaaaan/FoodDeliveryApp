namespace FoodDeliveryApp.Models
{
    /// <summary>
    /// Represents a menu item offered by a restaurant.
    /// </summary>
    public class MenuItem
    {
        private static int _nextId = 1;

        public int Id { get; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public bool IsAvailable { get; set; }

        public MenuItem(string name, string description, decimal price, string category)
        {
            Id = _nextId++;
            Name = name;
            Description = description;
            Price = price;
            Category = category;
            IsAvailable = true;
        }

        public override string ToString()
        {
            string availability = IsAvailable ? "Available" : "Unavailable";
            return $"[{Id}] {Name} - {Description} | ${Price:F2} ({Category}) [{availability}]";
        }
    }
}
