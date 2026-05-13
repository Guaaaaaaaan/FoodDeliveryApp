namespace FoodDeliveryApp.Models
{
    /// <summary>
    /// Represents a single item within an order, including quantity.
    /// </summary>
    public class OrderItem
    {
        public MenuItem MenuItem { get; }
        public int Quantity { get; set; }
        public decimal Subtotal => MenuItem.Price * Quantity;

        public OrderItem(MenuItem menuItem, int quantity)
        {
            MenuItem = menuItem;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"  {MenuItem.Name} x{Quantity} = ${Subtotal:F2}";
        }
    }
}
