namespace FoodDeliveryApp.Models
{
    /// <summary>
    /// Represents a customer who can place orders.
    /// </summary>
    public class Customer
    {
        private static int _nextId = 1;

        public int Id { get; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string DeliveryAddress { get; set; }
        public List<Order> OrderHistory { get; }

        public Customer(string name, string email, string phoneNumber, string deliveryAddress)
        {
            Id = _nextId++;
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
            DeliveryAddress = deliveryAddress;
            OrderHistory = new List<Order>();
        }

        /// <summary>
        /// Adds an order to this customer's order history.
        /// </summary>
        public void AddOrder(Order order)
        {
            OrderHistory.Add(order);
        }

        public override string ToString()
        {
            return $"[{Id}] {Name} | {Email} | Tel: {PhoneNumber} | Address: {DeliveryAddress} | Orders: {OrderHistory.Count}";
        }
    }
}
