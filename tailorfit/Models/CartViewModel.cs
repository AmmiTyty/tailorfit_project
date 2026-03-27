using System.Collections.Generic;
using System.Linq;

namespace tailorfit.Models
{
    public class CartViewModel
    {
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();

        public decimal GrandTotal => CartItems.Sum(x => x.Total);
    }
}