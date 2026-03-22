namespace WebDienThoai.Models
{
    public class CartViewModel
    {
        public int CartItemId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImagePath { get; set; }
    }
}