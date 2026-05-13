using FoodDeliveryApp.Models;

namespace FoodDeliveryApp.Services
{
    /// <summary>
    /// Service class that manages all food delivery operations including
    /// restaurants, customers, menu items, and orders.
    /// </summary>
    public class DeliveryService
    {
        private readonly List<Restaurant> _restaurants;
        private readonly List<Customer> _customers;
        private readonly List<Order> _orders;

        public DeliveryService()
        {
            _restaurants = new List<Restaurant>();
            _customers = new List<Customer>();
            _orders = new List<Order>();
        }

        // ===================== Restaurant Management =====================

        /// <summary>
        /// Adds a new restaurant to the system.
        /// </summary>
        public Restaurant AddRestaurant(string name, string address, string phone, string cuisineType)
        {
            var restaurant = new Restaurant(name, address, phone, cuisineType);
            _restaurants.Add(restaurant);
            return restaurant;
        }

        /// <summary>
        /// Removes a restaurant from the system by ID.
        /// </summary>
        public bool RemoveRestaurant(int id)
        {
            var restaurant = FindRestaurant(id);
            if (restaurant != null)
            {
                _restaurants.Remove(restaurant);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Finds a restaurant by its ID.
        /// </summary>
        public Restaurant? FindRestaurant(int id)
        {
            return _restaurants.Find(r => r.Id == id);
        }

        /// <summary>
        /// Returns all restaurants.
        /// </summary>
        public List<Restaurant> GetAllRestaurants()
        {
            return new List<Restaurant>(_restaurants);
        }

        /// <summary>
        /// Searches restaurants by name or cuisine type.
        /// </summary>
        public List<Restaurant> SearchRestaurants(string keyword)
        {
            return _restaurants
                .Where(r => r.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                          || r.CuisineType.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // ===================== Menu Item Management =====================

        /// <summary>
        /// Adds a menu item to a specific restaurant.
        /// </summary>
        public MenuItem? AddMenuItemToRestaurant(int restaurantId, string name, string description, decimal price, string category)
        {
            var restaurant = FindRestaurant(restaurantId);
            if (restaurant == null) return null;

            var menuItem = new MenuItem(name, description, price, category);
            restaurant.AddMenuItem(menuItem);
            return menuItem;
        }

        /// <summary>
        /// Removes a menu item from a specific restaurant.
        /// </summary>
        public bool RemoveMenuItemFromRestaurant(int restaurantId, int menuItemId)
        {
            var restaurant = FindRestaurant(restaurantId);
            return restaurant?.RemoveMenuItem(menuItemId) ?? false;
        }

        /// <summary>
        /// Toggles the availability of a menu item.
        /// </summary>
        public bool ToggleMenuItemAvailability(int restaurantId, int menuItemId)
        {
            var restaurant = FindRestaurant(restaurantId);
            var item = restaurant?.FindMenuItem(menuItemId);
            if (item == null) return false;

            item.IsAvailable = !item.IsAvailable;
            return true;
        }

        // ===================== Customer Management =====================

        /// <summary>
        /// Registers a new customer.
        /// </summary>
        public Customer AddCustomer(string name, string email, string phone, string address)
        {
            var customer = new Customer(name, email, phone, address);
            _customers.Add(customer);
            return customer;
        }

        /// <summary>
        /// Removes a customer from the system by ID.
        /// </summary>
        public bool RemoveCustomer(int id)
        {
            var customer = FindCustomer(id);
            if (customer != null)
            {
                _customers.Remove(customer);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Finds a customer by ID.
        /// </summary>
        public Customer? FindCustomer(int id)
        {
            return _customers.Find(c => c.Id == id);
        }

        /// <summary>
        /// Returns all customers.
        /// </summary>
        public List<Customer> GetAllCustomers()
        {
            return new List<Customer>(_customers);
        }

        /// <summary>
        /// Searches customers by name or email.
        /// </summary>
        public List<Customer> SearchCustomers(string keyword)
        {
            return _customers
                .Where(c => c.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                          || c.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // ===================== Order Management =====================

        /// <summary>
        /// Creates a new order for a customer from a restaurant.
        /// </summary>
        public Order? CreateOrder(int customerId, int restaurantId, string? deliveryAddress = null,
                                  double deliveryDistance = 0, bool isUrgent = false)
        {
            var customer = FindCustomer(customerId);
            var restaurant = FindRestaurant(restaurantId);

            if (customer == null || restaurant == null) return null;

            var address = deliveryAddress ?? customer.DeliveryAddress;
            var order = new Order(customer, restaurant, address, deliveryDistance, isUrgent);
            _orders.Add(order);
            customer.AddOrder(order);
            return order;
        }

        /// <summary>
        /// Adds an item to an existing order.
        /// </summary>
        public bool AddItemToOrder(int orderId, int menuItemId, int quantity)
        {
            var order = FindOrder(orderId);
            if (order == null || order.Status != OrderStatus.Placed) return false;

            var menuItem = order.Restaurant.FindMenuItem(menuItemId);
            if (menuItem == null || !menuItem.IsAvailable) return false;

            order.AddItem(menuItem, quantity);
            return true;
        }

        /// <summary>
        /// Updates the status of an order.
        /// </summary>
        public bool UpdateOrderStatus(int orderId, OrderStatus newStatus)
        {
            var order = FindOrder(orderId);
            return order?.UpdateStatus(newStatus) ?? false;
        }

        /// <summary>
        /// Finds an order by its ID.
        /// </summary>
        public Order? FindOrder(int orderId)
        {
            return _orders.Find(o => o.Id == orderId);
        }

        /// <summary>
        /// Returns all orders.
        /// </summary>
        public List<Order> GetAllOrders()
        {
            return new List<Order>(_orders);
        }

        /// <summary>
        /// Gets all orders for a specific customer.
        /// </summary>
        public List<Order> GetOrdersByCustomer(int customerId)
        {
            return _orders.Where(o => o.Customer.Id == customerId).ToList();
        }

        /// <summary>
        /// Gets all orders for a specific restaurant.
        /// </summary>
        public List<Order> GetOrdersByRestaurant(int restaurantId)
        {
            return _orders.Where(o => o.Restaurant.Id == restaurantId).ToList();
        }

        /// <summary>
        /// Gets orders filtered by status.
        /// </summary>
        public List<Order> GetOrdersByStatus(OrderStatus status)
        {
            return _orders.Where(o => o.Status == status).ToList();
        }

        // ===================== Seed Data =====================

        /// <summary>
        /// Loads sample data for demonstration purposes.
        /// </summary>
        public void SeedSampleData()
        {
            // --- Restaurants ---
            var r1 = AddRestaurant("Golden Dragon", "123 Main St", "555-0101", "Chinese");
            var r2 = AddRestaurant("Bella Italia", "456 Oak Ave", "555-0202", "Italian");
            var r3 = AddRestaurant("Taco Fiesta", "789 Elm Blvd", "555-0303", "Mexican");

            // --- Menu Items for Golden Dragon ---
            AddMenuItemToRestaurant(r1.Id, "Kung Pao Chicken", "Spicy diced chicken with peanuts", 12.99m, "Main Course");
            AddMenuItemToRestaurant(r1.Id, "Spring Rolls", "Crispy vegetable spring rolls (4 pcs)", 6.50m, "Appetizer");
            AddMenuItemToRestaurant(r1.Id, "Fried Rice", "Egg fried rice with vegetables", 8.99m, "Main Course");
            AddMenuItemToRestaurant(r1.Id, "Wonton Soup", "Pork wontons in chicken broth", 7.50m, "Soup");

            // --- Menu Items for Bella Italia ---
            AddMenuItemToRestaurant(r2.Id, "Margherita Pizza", "Classic tomato, mozzarella & basil", 14.99m, "Pizza");
            AddMenuItemToRestaurant(r2.Id, "Spaghetti Carbonara", "Creamy pasta with pancetta & egg", 13.50m, "Pasta");
            AddMenuItemToRestaurant(r2.Id, "Tiramisu", "Coffee-flavored Italian dessert", 7.99m, "Dessert");
            AddMenuItemToRestaurant(r2.Id, "Caesar Salad", "Romaine lettuce with Caesar dressing", 9.50m, "Salad");

            // --- Menu Items for Taco Fiesta ---
            AddMenuItemToRestaurant(r3.Id, "Beef Tacos", "Three soft tacos with seasoned beef", 10.99m, "Main Course");
            AddMenuItemToRestaurant(r3.Id, "Chicken Burrito", "Large burrito with grilled chicken", 11.50m, "Main Course");
            AddMenuItemToRestaurant(r3.Id, "Guacamole & Chips", "Fresh guacamole with tortilla chips", 6.99m, "Appetizer");
            AddMenuItemToRestaurant(r3.Id, "Churros", "Cinnamon sugar churros with chocolate sauce", 5.99m, "Dessert");

            // --- Customers ---
            var c1 = AddCustomer("Alice Johnson", "alice@email.com", "555-1001", "10 Maple Drive");
            var c2 = AddCustomer("Bob Smith", "bob@email.com", "555-1002", "25 Pine Street");
            var c3 = AddCustomer("Carol Davis", "carol@email.com", "555-1003", "88 Cedar Lane");

            // --- Sample Orders ---
            var order1 = CreateOrder(c1.Id, r1.Id, deliveryDistance: 5.0, isUrgent: false);
            if (order1 != null)
            {
                AddItemToOrder(order1.Id, r1.Menu[0].Id, 2); // 2x Kung Pao Chicken
                AddItemToOrder(order1.Id, r1.Menu[1].Id, 1); // 1x Spring Rolls
            }

            var order2 = CreateOrder(c2.Id, r2.Id, deliveryDistance: 12.5, isUrgent: true);
            if (order2 != null)
            {
                AddItemToOrder(order2.Id, r2.Menu[0].Id, 1); // 1x Margherita Pizza
                AddItemToOrder(order2.Id, r2.Menu[2].Id, 2); // 2x Tiramisu
            }
        }
    }
}
