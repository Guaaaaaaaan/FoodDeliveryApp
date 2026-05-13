namespace FoodDeliveryApp.Models
{
    /// <summary>
    /// Possible states for an order.
    /// </summary>
    public enum OrderStatus
    {
        Placed,
        Preparing,
        OutForDelivery,
        Delivered,
        Cancelled
    }

    /// <summary>
    /// Represents a customer order from a specific restaurant.
    /// </summary>
    public class Order
    {
        private static int _nextId = 1;

        public int Id { get; }
        public Customer Customer { get; }
        public Restaurant Restaurant { get; }
        public List<OrderItem> Items { get; }
        public DateTime OrderDate { get; }
        public OrderStatus Status { get; set; }
        public string DeliveryAddress { get; set; }

        /// <summary>
        /// The delivery distance in kilometers.
        /// </summary>
        public double DeliveryDistance { get; set; }

        /// <summary>
        /// Indicates whether this order is flagged as urgent.
        /// </summary>
        public bool IsUrgent { get; set; }

        /// <summary>
        /// Calculates the total cost of all items in the order.
        /// </summary>
        public decimal TotalAmount => Items.Sum(item => item.Subtotal);

        /// <summary>
        /// Returns the total number of individual items (sum of all quantities).
        /// </summary>
        public int TotalItems => Items.Sum(item => item.Quantity);

        /// <summary>
        /// Calculates the delivery fee based on the formula:
        /// Delivery Fee = 50 + (DeliveryDistance * 10) + (IsUrgent ? 20 : 0)
        /// </summary>
        public decimal CalculateDeliveryFee()
        {
            decimal baseFee = 50;
            decimal distanceFee = (decimal)DeliveryDistance * 10;
            decimal urgentFee = IsUrgent ? 20 : 0;
            return baseFee + distanceFee + urgentFee;
        }

        /// <summary>
        /// Grand total = item total + delivery fee.
        /// </summary>
        public decimal GrandTotal => TotalAmount + CalculateDeliveryFee();

        public Order(Customer customer, Restaurant restaurant, string deliveryAddress,
                     double deliveryDistance = 0, bool isUrgent = false)
        {
            Id = _nextId++;
            Customer = customer;
            Restaurant = restaurant;
            Items = new List<OrderItem>();
            OrderDate = DateTime.Now;
            Status = OrderStatus.Placed;
            DeliveryAddress = deliveryAddress;
            DeliveryDistance = deliveryDistance;
            IsUrgent = isUrgent;
        }

        /// <summary>
        /// Adds an item to this order.
        /// </summary>
        public void AddItem(MenuItem menuItem, int quantity)
        {
            // Check if the item already exists in the order
            var existingItem = Items.Find(i => i.MenuItem.Id == menuItem.Id);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                Items.Add(new OrderItem(menuItem, quantity));
            }
        }

        /// <summary>
        /// Updates the status of this order.
        /// </summary>
        public bool UpdateStatus(OrderStatus newStatus)
        {
            // Validate status transitions
            if (Status == OrderStatus.Cancelled || Status == OrderStatus.Delivered)
            {
                return false; // Cannot change status of completed/cancelled orders
            }

            Status = newStatus;
            return true;
        }

        public override string ToString()
        {
            string urgent = IsUrgent ? " [URGENT]" : "";
            return $"Order #{Id} | {Restaurant.Name} -> {Customer.Name} | {Status} | ${GrandTotal:F2}{urgent} | {OrderDate:g}";
        }

        /// <summary>
        /// Returns a detailed summary of the order including all items.
        /// </summary>
        public string GetDetailedSummary()
        {
            var summary = $"\n{"",2}===== Order #{Id} Details =====\n";
            summary += $"  Customer       : {Customer.Name}\n";
            summary += $"  Restaurant     : {Restaurant.Name}\n";
            summary += $"  Address        : {DeliveryAddress}\n";
            summary += $"  Distance       : {DeliveryDistance:F1} km\n";
            summary += $"  Urgent         : {(IsUrgent ? "Yes" : "No")}\n";
            summary += $"  Date           : {OrderDate:g}\n";
            summary += $"  Status         : {Status}\n";
            summary += $"  ---- Items ----\n";

            foreach (var item in Items)
            {
                summary += $"  {item}\n";
            }

            summary += $"  --------------------------\n";
            summary += $"  Total Items    : {TotalItems}\n";
            summary += $"  Items Total    : ${TotalAmount:F2}\n";
            summary += $"  Delivery Fee   : ${CalculateDeliveryFee():F2}\n";
            summary += $"    (Base $50 + Distance ${(decimal)DeliveryDistance * 10:F2} + Urgent ${(IsUrgent ? 20 : 0):F2})\n";
            summary += $"  ---- Grand Total: ${GrandTotal:F2} ----\n";
            return summary;
        }
    }
}
