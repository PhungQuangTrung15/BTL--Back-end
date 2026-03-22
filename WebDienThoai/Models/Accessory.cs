using System;
using System.Collections.Generic;

namespace WebDienThoai.Models;

public partial class Accessory
{
    public int AccessoryId { get; set; }

    public int AccessoryTypeId { get; set; }

    public string AccessoryName { get; set; } = null!;

    public string Brand { get; set; } = null!;

    public string? CompatiblePhone { get; set; }

    public decimal Price { get; set; }

    public decimal? SalePrice { get; set; }

    public int Stock { get; set; }

    public string? ImagePath { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual AccessoryType AccessoryType { get; set; } = null!;

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual ICollection<ProductAccessory> ProductAccessories { get; set; } = new List<ProductAccessory>();
}
