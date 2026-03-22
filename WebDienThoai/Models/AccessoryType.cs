using System;
using System.Collections.Generic;

namespace WebDienThoai.Models;

public partial class AccessoryType
{
    public int AccessoryTypeId { get; set; }

    public string TypeName { get; set; } = null!;

    public string? Icon { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Accessory> Accessories { get; set; } = new List<Accessory>();
}
