using System;
using System.Collections.Generic;

namespace WebDienThoai.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Brand { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string? Compatible { get; set; }

    public decimal Price { get; set; }

    public decimal? SalePrice { get; set; }

    public int Stock { get; set; }

    public string? ImagePath { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductAccessory> ProductAccessories { get; set; } = new List<ProductAccessory>();

    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
}
