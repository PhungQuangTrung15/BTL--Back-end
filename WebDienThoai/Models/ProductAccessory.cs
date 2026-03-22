using System;
using System.Collections.Generic;

namespace WebDienThoai.Models;

public partial class ProductAccessory
{
    public int ProductAccessoryId { get; set; }

    public int ProductId { get; set; }

    public int AccessoryId { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual Accessory Accessory { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
