using WebDienThoai.Models;

namespace WebDienThoai.Models.ViewModels;

public sealed class CombinedMenuViewModel
{
    public List<string> Categories { get; set; } = new();
    public List<AccessoryType> AccessoryTypes { get; set; } = new();
    public string Markup { get; set; } = string.Empty;
}
