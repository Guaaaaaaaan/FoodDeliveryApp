namespace FoodDeliveryApp.Models
{
    /// <summary>
    /// Represents a restaurant that offers menu items for delivery.
    /// </summary>
    public class Restaurant
    {
        private static int _nextId = 1;

        public int Id { get; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string CuisineType { get; set; }
        public List<MenuItem> Menu { get; }

        public Restaurant(string name, string address, string phoneNumber, string cuisineType)
        {
            Id = _nextId++;
            Name = name;
            Address = address;
            PhoneNumber = phoneNumber;
            CuisineType = cuisineType;
            Menu = new List<MenuItem>();
        }

        /// <summary>
        /// Adds a menu item to this restaurant's menu.
        /// </summary>
        public void AddMenuItem(MenuItem item)
        {
            Menu.Add(item);
        }

        /// <summary>
        /// Removes a menu item from this restaurant's menu by ID.
        /// </summary>
        public bool RemoveMenuItem(int menuItemId)
        {
            var item = Menu.Find(m => m.Id == menuItemId);
            if (item != null)
            {
                Menu.Remove(item);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Finds a menu item by its ID.
        /// </summary>
        public MenuItem? FindMenuItem(int menuItemId)
        {
            return Menu.Find(m => m.Id == menuItemId);
        }

        /// <summary>
        /// Gets all available menu items.
        /// </summary>
        public List<MenuItem> GetAvailableItems()
        {
            return Menu.Where(m => m.IsAvailable).ToList();
        }

        public override string ToString()
        {
            return $"[{Id}] {Name} | {CuisineType} | {Address} | Tel: {PhoneNumber} | Menu Items: {Menu.Count}";
        }
    }
}
