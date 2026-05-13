using FoodDeliveryApp.Models;
using FoodDeliveryApp.Services;

namespace FoodDeliveryApp
{
    /// <summary>
    /// Main entry point — provides an interactive console menu for the
    /// Food Delivery Management System.
    /// </summary>
    class Program
    {
        private static readonly DeliveryService _service = new DeliveryService();

        static void Main(string[] args)
        {
            // Pre-load sample data so the user can explore right away
            _service.SeedSampleData();

            Console.Title = "Food Delivery Management System";
            bool running = true;

            while (running)
            {
                ShowMainMenu();
                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": RestaurantMenu(); break;
                    case "2": MenuItemMenu(); break;
                    case "3": CustomerMenu(); break;
                    case "4": OrderMenu(); break;
                    case "0":
                        running = false;
                        PrintColored("\n  Goodbye! Thank you for using the Food Delivery System.\n", ConsoleColor.Cyan);
                        break;
                    default:
                        PrintColored("  Invalid option. Please try again.\n", ConsoleColor.Red);
                        break;
                }
            }
        }

        // ========================= Main Menu =========================

        static void ShowMainMenu()
        {
            Console.WriteLine();
            PrintHeader("FOOD DELIVERY MANAGEMENT SYSTEM");
            Console.WriteLine("  1. Manage Restaurants");
            Console.WriteLine("  2. Manage Menu Items");
            Console.WriteLine("  3. Manage Customers");
            Console.WriteLine("  4. Manage Orders");
            Console.WriteLine("  0. Exit");
            PrintPrompt("Select an option");
        }

        // ========================= Restaurant Menu =========================

        static void RestaurantMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                PrintHeader("RESTAURANT MANAGEMENT");
                Console.WriteLine("  1. View All Restaurants");
                Console.WriteLine("  2. Add Restaurant");
                Console.WriteLine("  3. Search Restaurants");
                Console.WriteLine("  4. View Restaurant Details");
                Console.WriteLine("  5. Remove Restaurant");
                Console.WriteLine("  0. Back to Main Menu");
                PrintPrompt("Select an option");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        ViewAllRestaurants();
                        break;
                    case "2":
                        AddRestaurant();
                        break;
                    case "3":
                        SearchRestaurants();
                        break;
                    case "4":
                        ViewRestaurantDetails();
                        break;
                    case "5":
                        RemoveRestaurant();
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        PrintColored("  Invalid option.\n", ConsoleColor.Red);
                        break;
                }
            }
        }

        static void ViewAllRestaurants()
        {
            var restaurants = _service.GetAllRestaurants();
            PrintSubHeader("All Restaurants");
            if (restaurants.Count == 0)
            {
                PrintColored("  No restaurants found.\n", ConsoleColor.Yellow);
                return;
            }
            foreach (var r in restaurants)
                Console.WriteLine($"  {r}");
        }

        static void AddRestaurant()
        {
            PrintSubHeader("Add New Restaurant");
            string name = ReadInput("Restaurant Name");
            string address = ReadInput("Address");
            string phone = ReadInput("Phone Number");
            string cuisine = ReadInput("Cuisine Type");

            var restaurant = _service.AddRestaurant(name, address, phone, cuisine);
            PrintColored($"\n  Restaurant '{restaurant.Name}' added successfully (ID: {restaurant.Id}).\n", ConsoleColor.Green);
        }

        static void SearchRestaurants()
        {
            PrintSubHeader("Search Restaurants");
            string keyword = ReadInput("Search keyword (name or cuisine)");
            var results = _service.SearchRestaurants(keyword);

            if (results.Count == 0)
            {
                PrintColored("  No matching restaurants found.\n", ConsoleColor.Yellow);
                return;
            }
            foreach (var r in results)
                Console.WriteLine($"  {r}");
        }

        static void ViewRestaurantDetails()
        {
            PrintSubHeader("Restaurant Details");
            int id = ReadInt("Enter Restaurant ID");
            var restaurant = _service.FindRestaurant(id);

            if (restaurant == null)
            {
                PrintColored("  Restaurant not found.\n", ConsoleColor.Red);
                return;
            }

            Console.WriteLine($"\n  {restaurant}");
            Console.WriteLine("  ---- Menu ----");
            if (restaurant.Menu.Count == 0)
            {
                PrintColored("  No menu items.\n", ConsoleColor.Yellow);
            }
            else
            {
                foreach (var item in restaurant.Menu)
                    Console.WriteLine($"    {item}");
            }
        }

        static void RemoveRestaurant()
        {
            PrintSubHeader("Remove Restaurant");
            int id = ReadInt("Enter Restaurant ID to remove");
            if (_service.RemoveRestaurant(id))
                PrintColored("  Restaurant removed successfully.\n", ConsoleColor.Green);
            else
                PrintColored("  Restaurant not found.\n", ConsoleColor.Red);
        }

        // ========================= Menu Item Menu =========================

        static void MenuItemMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                PrintHeader("MENU ITEM MANAGEMENT");
                Console.WriteLine("  1. View Menu for a Restaurant");
                Console.WriteLine("  2. Add Menu Item to Restaurant");
                Console.WriteLine("  3. Remove Menu Item from Restaurant");
                Console.WriteLine("  4. Toggle Item Availability");
                Console.WriteLine("  0. Back to Main Menu");
                PrintPrompt("Select an option");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        ViewMenuForRestaurant();
                        break;
                    case "2":
                        AddMenuItemToRestaurant();
                        break;
                    case "3":
                        RemoveMenuItemFromRestaurant();
                        break;
                    case "4":
                        ToggleMenuItemAvailability();
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        PrintColored("  Invalid option.\n", ConsoleColor.Red);
                        break;
                }
            }
        }

        static void ViewMenuForRestaurant()
        {
            PrintSubHeader("View Restaurant Menu");
            int restaurantId = ReadInt("Enter Restaurant ID");
            var restaurant = _service.FindRestaurant(restaurantId);

            if (restaurant == null)
            {
                PrintColored("  Restaurant not found.\n", ConsoleColor.Red);
                return;
            }

            Console.WriteLine($"\n  Menu for: {restaurant.Name}");
            if (restaurant.Menu.Count == 0)
            {
                PrintColored("  No menu items.\n", ConsoleColor.Yellow);
                return;
            }
            foreach (var item in restaurant.Menu)
                Console.WriteLine($"    {item}");
        }

        static void AddMenuItemToRestaurant()
        {
            PrintSubHeader("Add Menu Item");
            int restaurantId = ReadInt("Restaurant ID");
            string name = ReadInput("Item Name");
            string description = ReadInput("Description");
            decimal price = ReadDecimal("Price");
            string category = ReadInput("Category");

            var item = _service.AddMenuItemToRestaurant(restaurantId, name, description, price, category);
            if (item != null)
                PrintColored($"\n  Menu item '{item.Name}' added (ID: {item.Id}).\n", ConsoleColor.Green);
            else
                PrintColored("  Failed to add item. Restaurant not found.\n", ConsoleColor.Red);
        }

        static void RemoveMenuItemFromRestaurant()
        {
            PrintSubHeader("Remove Menu Item");
            int restaurantId = ReadInt("Restaurant ID");
            int itemId = ReadInt("Menu Item ID");

            if (_service.RemoveMenuItemFromRestaurant(restaurantId, itemId))
                PrintColored("  Menu item removed.\n", ConsoleColor.Green);
            else
                PrintColored("  Failed. Restaurant or item not found.\n", ConsoleColor.Red);
        }

        static void ToggleMenuItemAvailability()
        {
            PrintSubHeader("Toggle Item Availability");
            int restaurantId = ReadInt("Restaurant ID");
            int itemId = ReadInt("Menu Item ID");

            if (_service.ToggleMenuItemAvailability(restaurantId, itemId))
                PrintColored("  Availability toggled.\n", ConsoleColor.Green);
            else
                PrintColored("  Failed. Restaurant or item not found.\n", ConsoleColor.Red);
        }

        // ========================= Customer Menu =========================

        static void CustomerMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                PrintHeader("CUSTOMER MANAGEMENT");
                Console.WriteLine("  1. View All Customers");
                Console.WriteLine("  2. Add Customer");
                Console.WriteLine("  3. Search Customers");
                Console.WriteLine("  4. View Customer Details & Order History");
                Console.WriteLine("  5. Remove Customer");
                Console.WriteLine("  0. Back to Main Menu");
                PrintPrompt("Select an option");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        ViewAllCustomers();
                        break;
                    case "2":
                        AddCustomer();
                        break;
                    case "3":
                        SearchCustomers();
                        break;
                    case "4":
                        ViewCustomerDetails();
                        break;
                    case "5":
                        RemoveCustomer();
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        PrintColored("  Invalid option.\n", ConsoleColor.Red);
                        break;
                }
            }
        }

        static void ViewAllCustomers()
        {
            var customers = _service.GetAllCustomers();
            PrintSubHeader("All Customers");
            if (customers.Count == 0)
            {
                PrintColored("  No customers found.\n", ConsoleColor.Yellow);
                return;
            }
            foreach (var c in customers)
                Console.WriteLine($"  {c}");
        }

        static void AddCustomer()
        {
            PrintSubHeader("Register New Customer");
            string name = ReadInput("Customer Name");
            string email = ReadInput("Email");
            string phone = ReadInput("Phone Number");
            string address = ReadInput("Delivery Address");

            var customer = _service.AddCustomer(name, email, phone, address);
            PrintColored($"\n  Customer '{customer.Name}' registered (ID: {customer.Id}).\n", ConsoleColor.Green);
        }

        static void SearchCustomers()
        {
            PrintSubHeader("Search Customers");
            string keyword = ReadInput("Search keyword (name or email)");
            var results = _service.SearchCustomers(keyword);

            if (results.Count == 0)
            {
                PrintColored("  No matching customers found.\n", ConsoleColor.Yellow);
                return;
            }
            foreach (var c in results)
                Console.WriteLine($"  {c}");
        }

        static void ViewCustomerDetails()
        {
            PrintSubHeader("Customer Details");
            int id = ReadInt("Enter Customer ID");
            var customer = _service.FindCustomer(id);

            if (customer == null)
            {
                PrintColored("  Customer not found.\n", ConsoleColor.Red);
                return;
            }

            Console.WriteLine($"\n  {customer}");
            Console.WriteLine("  ---- Order History ----");
            var orders = _service.GetOrdersByCustomer(id);
            if (orders.Count == 0)
            {
                PrintColored("  No orders yet.\n", ConsoleColor.Yellow);
            }
            else
            {
                foreach (var order in orders)
                    Console.WriteLine($"    {order}");
            }
        }

        static void RemoveCustomer()
        {
            PrintSubHeader("Remove Customer");
            int id = ReadInt("Enter Customer ID to remove");
            if (_service.RemoveCustomer(id))
                PrintColored("  Customer removed.\n", ConsoleColor.Green);
            else
                PrintColored("  Customer not found.\n", ConsoleColor.Red);
        }

        // ========================= Order Menu =========================

        static void OrderMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                PrintHeader("ORDER MANAGEMENT");
                Console.WriteLine("  1. View All Orders");
                Console.WriteLine("  2. Place New Order");
                Console.WriteLine("  3. View Order Details");
                Console.WriteLine("  4. Update Order Status");
                Console.WriteLine("  5. Filter Orders by Status");
                Console.WriteLine("  6. View Orders by Restaurant");
                Console.WriteLine("  0. Back to Main Menu");
                PrintPrompt("Select an option");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        ViewAllOrders();
                        break;
                    case "2":
                        PlaceNewOrder();
                        break;
                    case "3":
                        ViewOrderDetails();
                        break;
                    case "4":
                        UpdateOrderStatus();
                        break;
                    case "5":
                        FilterOrdersByStatus();
                        break;
                    case "6":
                        ViewOrdersByRestaurant();
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        PrintColored("  Invalid option.\n", ConsoleColor.Red);
                        break;
                }
            }
        }

        static void ViewAllOrders()
        {
            var orders = _service.GetAllOrders();
            PrintSubHeader("All Orders");
            if (orders.Count == 0)
            {
                PrintColored("  No orders found.\n", ConsoleColor.Yellow);
                return;
            }
            foreach (var o in orders)
                Console.WriteLine($"  {o}");
        }

        static void PlaceNewOrder()
        {
            PrintSubHeader("Place New Order");

            // Show available restaurants
            var restaurants = _service.GetAllRestaurants();
            Console.WriteLine("\n  Available Restaurants:");
            foreach (var r in restaurants)
                Console.WriteLine($"    {r}");

            int customerId = ReadInt("Customer ID");
            int restaurantId = ReadInt("Restaurant ID");

            var customer = _service.FindCustomer(customerId);
            var restaurant = _service.FindRestaurant(restaurantId);

            if (customer == null)
            {
                PrintColored("  Customer not found.\n", ConsoleColor.Red);
                return;
            }
            if (restaurant == null)
            {
                PrintColored("  Restaurant not found.\n", ConsoleColor.Red);
                return;
            }

            Console.Write("  Use default delivery address? (Y/N): ");
            string? useDefault = Console.ReadLine()?.Trim().ToUpper();
            string? deliveryAddress = null;
            if (useDefault == "N")
            {
                deliveryAddress = ReadInput("Delivery Address");
            }

            double distance = ReadDouble("Delivery Distance (km)");

            Console.Write("  Is this order urgent? (Y/N): ");
            bool isUrgent = Console.ReadLine()?.Trim().ToUpper() == "Y";

            var order = _service.CreateOrder(customerId, restaurantId, deliveryAddress,
                                             distance, isUrgent);
            if (order == null)
            {
                PrintColored("  Failed to create order.\n", ConsoleColor.Red);
                return;
            }

            // Show available menu items
            Console.WriteLine($"\n  Menu for {restaurant.Name}:");
            var availableItems = restaurant.GetAvailableItems();
            if (availableItems.Count == 0)
            {
                PrintColored("  No available items on this menu.\n", ConsoleColor.Yellow);
                return;
            }
            foreach (var item in availableItems)
                Console.WriteLine($"    {item}");

            // Add items to the order
            bool addingItems = true;
            while (addingItems)
            {
                int itemId = ReadInt("Menu Item ID (0 to finish)");
                if (itemId == 0)
                {
                    addingItems = false;
                    continue;
                }

                int quantity = ReadInt("Quantity");
                if (_service.AddItemToOrder(order.Id, itemId, quantity))
                    PrintColored($"  Item added to order.\n", ConsoleColor.Green);
                else
                    PrintColored("  Failed to add item (not found or unavailable).\n", ConsoleColor.Red);
            }

            if (order.Items.Count == 0)
            {
                PrintColored("  Order has no items. It was still created but is empty.\n", ConsoleColor.Yellow);
            }
            else
            {
                PrintColored($"\n  Order #{order.Id} placed successfully! Grand Total: ${order.GrandTotal:F2}\n", ConsoleColor.Green);
                Console.WriteLine(order.GetDetailedSummary());
            }
        }

        static void ViewOrderDetails()
        {
            PrintSubHeader("Order Details");
            int orderId = ReadInt("Enter Order ID");
            var order = _service.FindOrder(orderId);

            if (order == null)
            {
                PrintColored("  Order not found.\n", ConsoleColor.Red);
                return;
            }

            Console.WriteLine(order.GetDetailedSummary());
        }

        static void UpdateOrderStatus()
        {
            PrintSubHeader("Update Order Status");
            int orderId = ReadInt("Enter Order ID");
            var order = _service.FindOrder(orderId);

            if (order == null)
            {
                PrintColored("  Order not found.\n", ConsoleColor.Red);
                return;
            }

            Console.WriteLine($"\n  Current status: {order.Status}");
            Console.WriteLine("  Available statuses:");
            Console.WriteLine("    1. Placed");
            Console.WriteLine("    2. Preparing");
            Console.WriteLine("    3. Out for Delivery");
            Console.WriteLine("    4. Delivered");
            Console.WriteLine("    5. Cancelled");
            PrintPrompt("Select new status");

            OrderStatus newStatus;
            switch (Console.ReadLine()?.Trim())
            {
                case "1": newStatus = OrderStatus.Placed; break;
                case "2": newStatus = OrderStatus.Preparing; break;
                case "3": newStatus = OrderStatus.OutForDelivery; break;
                case "4": newStatus = OrderStatus.Delivered; break;
                case "5": newStatus = OrderStatus.Cancelled; break;
                default:
                    PrintColored("  Invalid status.\n", ConsoleColor.Red);
                    return;
            }

            if (_service.UpdateOrderStatus(orderId, newStatus))
                PrintColored($"  Order #{orderId} status updated to '{newStatus}'.\n", ConsoleColor.Green);
            else
                PrintColored("  Cannot update status (order may already be delivered or cancelled).\n", ConsoleColor.Red);
        }

        static void FilterOrdersByStatus()
        {
            PrintSubHeader("Filter Orders by Status");
            Console.WriteLine("  Statuses: 1-Placed  2-Preparing  3-OutForDelivery  4-Delivered  5-Cancelled");
            PrintPrompt("Select status to filter");

            OrderStatus status;
            switch (Console.ReadLine()?.Trim())
            {
                case "1": status = OrderStatus.Placed; break;
                case "2": status = OrderStatus.Preparing; break;
                case "3": status = OrderStatus.OutForDelivery; break;
                case "4": status = OrderStatus.Delivered; break;
                case "5": status = OrderStatus.Cancelled; break;
                default:
                    PrintColored("  Invalid status.\n", ConsoleColor.Red);
                    return;
            }

            var orders = _service.GetOrdersByStatus(status);
            if (orders.Count == 0)
            {
                PrintColored($"  No orders with status '{status}'.\n", ConsoleColor.Yellow);
                return;
            }
            foreach (var o in orders)
                Console.WriteLine($"  {o}");
        }

        static void ViewOrdersByRestaurant()
        {
            PrintSubHeader("Orders by Restaurant");
            int restaurantId = ReadInt("Enter Restaurant ID");
            var orders = _service.GetOrdersByRestaurant(restaurantId);

            if (orders.Count == 0)
            {
                PrintColored("  No orders found for this restaurant.\n", ConsoleColor.Yellow);
                return;
            }
            foreach (var o in orders)
                Console.WriteLine($"  {o}");
        }

        // ========================= Helper Methods =========================

        static string ReadInput(string label)
        {
            Console.Write($"  {label}: ");
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }

        static int ReadInt(string label)
        {
            while (true)
            {
                Console.Write($"  {label}: ");
                if (int.TryParse(Console.ReadLine()?.Trim(), out int value))
                    return value;
                PrintColored("  Please enter a valid whole number.\n", ConsoleColor.Red);
            }
        }

        static decimal ReadDecimal(string label)
        {
            while (true)
            {
                Console.Write($"  {label}: ");
                if (decimal.TryParse(Console.ReadLine()?.Trim(), out decimal value))
                    return value;
                PrintColored("  Please enter a valid number.\n", ConsoleColor.Red);
            }
        }

        static double ReadDouble(string label)
        {
            while (true)
            {
                Console.Write($"  {label}: ");
                if (double.TryParse(Console.ReadLine()?.Trim(), out double value))
                    return value;
                PrintColored("  Please enter a valid number.\n", ConsoleColor.Red);
            }
        }

        static void PrintHeader(string title)
        {
            string border = new string('=', title.Length + 6);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  {border}");
            Console.WriteLine($"  |  {title}  |");
            Console.WriteLine($"  {border}");
            Console.ResetColor();
        }

        static void PrintSubHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"\n  --- {title} ---");
            Console.ResetColor();
        }

        static void PrintPrompt(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"\n  {message}: ");
            Console.ResetColor();
        }

        static void PrintColored(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(message);
            Console.ResetColor();
        }
    }
}
