namespace tailorfit.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }

        public string ProductName { get; set; }   // ✅ ADD THIS
        public decimal Price { get; set; }        // ✅ ADD THIS

        public int Quantity { get; set; }

        public decimal Total => Price * Quantity; // ✅ ADD THIS
    }
}