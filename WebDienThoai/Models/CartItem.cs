using System;
using System.Collections.Generic;

namespace WebDienThoai.Models;

public partial class CartItem
{
    public int CartItemId { get; set; }

    public int CartId { get; set; }

    public int? ProductId { get; set; }

    public int? AccessoryId { get; set; }

    public int Quantity { get; set; }

    public virtual Accessory? Accessory { get; set; }

    public virtual Cart Cart { get; set; } = null!;

    public virtual Product? Product { get; set; }
}
