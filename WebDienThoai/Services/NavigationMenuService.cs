using Microsoft.EntityFrameworkCore;
using System.Net;
using WebDienThoai.Models;
using WebDienThoai.Models.ViewModels;
using System.Text;
using System.Text.Encodings.Web;

namespace WebDienThoai.Services;

public sealed class NavigationMenuService : INavigationMenuService
{
    private readonly DienthoaiContext _context;

    public NavigationMenuService(DienthoaiContext context)
    {
        _context = context;
    }

    public List<string> GetCategories()
    {
        var fixedCategories = new[]
        {
            "Accessories",
            "Laptop",
            "Smartwatch",
            "Tablet",
            "Camera",
            "Cáp sạc",
            "Đế sạc",
            "Giá đỡ",
            "Kính cường lực",
            "Miếng dán màn hình",
            "Ốp điện thoại",
            "Phụ kiện khác",
            "Pin dự phòng",
            "Sạc nhanh",
            "Tai nghe",
            "Túi/Ba lô"
        };

        return _context.Products
            .Select(p => p.Category)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .AsEnumerable()
            .Select(CategoryLabelHelper.Normalize)
            .Concat(fixedCategories)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();
    }

    public List<AccessoryType> GetAccessoryTypes()
    {
        return _context.AccessoryTypes
            .AsNoTracking()
            .OrderBy(t => t.TypeName)
            .ToList();
    }

    public List<string> GetPhoneBrands()
    {
        return BrandLabelHelper.GetPhoneBrands().ToList();
    }

    public CombinedMenuViewModel GetCombinedMenu()
    {
        var categories = GetCategories();
        var accessoryTypes = GetAccessoryTypes();

        return new CombinedMenuViewModel
        {
            Categories = categories,
            AccessoryTypes = accessoryTypes,
            Markup = BuildCombinedMenuMarkup(categories, accessoryTypes)
        };
    }

    public string GetBrandMenuMarkup() => BuildBrandMenuMarkup(GetPhoneBrands());

    public string GetCategoriesMenuMarkup() => BuildCategoriesMenuMarkup(GetCategories());

    public string GetAccessoryTypesMenuMarkup() => BuildAccessoryTypesMenuMarkup(GetAccessoryTypes());

    private static string BuildBrandMenuMarkup(IReadOnlyList<string> brands)
    {
        var html = new StringBuilder();
        html.AppendLine("<ul class=\"dropdown-menu\">");

        foreach (var brand in brands)
        {
            var encodedBrand = HtmlEncoder.Default.Encode(brand);
            var iconClass = HtmlEncoder.Default.Encode(BrandLabelHelper.GetIconClass(brand));
            var href = $"/Home/Brand?name={Uri.EscapeDataString(brand)}";

            html.AppendLine("    <li>");
            html.AppendLine($"        <a class=\"dropdown-item\" href=\"{href}\">");
            html.AppendLine($"            <i class=\"{iconClass} me-2\" style=\"color: #667eea;\"></i>{encodedBrand}");
            html.AppendLine("        </a>");
            html.AppendLine("    </li>");
        }

        html.AppendLine("</ul>");
        return html.ToString();
    }

    private static string BuildCategoriesMenuMarkup(IReadOnlyList<string> categories)
    {
        var html = new StringBuilder();
        html.AppendLine("<ul class=\"dropdown-menu\">");

        if (categories.Count > 0)
        {
            foreach (var category in categories)
            {
                var encodedCategory = HtmlEncoder.Default.Encode(category);
                var href = $"/Home/Category?name={Uri.EscapeDataString(category)}";

                html.AppendLine("    <li>");
                html.AppendLine($"        <a class=\"dropdown-item\" href=\"{href}\">");
                html.AppendLine($"            <i class=\"fas fa-tag me-2\"></i>{encodedCategory}");
                html.AppendLine("        </a>");
                html.AppendLine("    </li>");
            }
        }
        else
        {
            html.AppendLine("    <li><span class=\"dropdown-item-text\">Không có danh mục</span></li>");
        }

        html.AppendLine("</ul>");
        return html.ToString();
    }

    private static string BuildAccessoryTypesMenuMarkup(IReadOnlyList<AccessoryType> types)
    {
        var html = new StringBuilder();
        html.AppendLine("<ul class=\"dropdown-menu\">");
        html.AppendLine("    <li><a class=\"dropdown-item\" href=\"/Accessory/Index\"><i class=\"fas fa-list me-2\"></i>Tất cả phụ kiện</a></li>");
        html.AppendLine("    <li><hr class=\"dropdown-divider\"></li>");

        if (types.Count > 0)
        {
            foreach (var type in types)
            {
                var encodedName = HtmlEncoder.Default.Encode(type.TypeName);
                var iconClass = HtmlEncoder.Default.Encode(string.IsNullOrWhiteSpace(type.Icon) ? "fas fa-tag" : type.Icon);
                var href = $"/Accessory/ByType/{type.AccessoryTypeId}";

                html.AppendLine("    <li>");
                html.AppendLine($"        <a class=\"dropdown-item\" href=\"{href}\">");
                html.AppendLine($"            <i class=\"{iconClass} me-2\"></i>{encodedName}");
                html.AppendLine("        </a>");
                html.AppendLine("    </li>");
            }
        }
        else
        {
            html.AppendLine("    <li><span class=\"dropdown-item-text\">Không có phụ kiện</span></li>");
        }

        html.AppendLine("</ul>");
        return html.ToString();
    }

    private static string BuildCombinedMenuMarkup(IReadOnlyList<string> categories, IReadOnlyList<AccessoryType> accessoryTypes)
    {
        var html = new StringBuilder();

        html.AppendLine("<ul class=\"dropdown-menu\" style=\"min-width: 250px;\">");
        html.AppendLine("    <li>");
        html.AppendLine("        <span class=\"dropdown-item-text\" style=\"background: var(--light-bg); font-size: 12px; text-transform: uppercase; letter-spacing: 0.5px;\">");
        html.AppendLine("            <i class=\"fas fa-mobile-alt me-2\" style=\"color: var(--primary-color);\"></i>Sản phẩm");
        html.AppendLine("        </span>");
        html.AppendLine("    </li>");

        foreach (var category in categories)
        {
            var encodedCategory = HtmlEncoder.Default.Encode(category);
            var categoryHref = $"/Home/Category?name={Uri.EscapeDataString(category)}";
            html.AppendLine("    <li>");
            html.AppendLine($"        <a class=\"dropdown-item\" href=\"{categoryHref}\">");
            html.AppendLine("            <i class=\"fas fa-tag me-2\" style=\"color: #667eea;\"></i>" + encodedCategory);
            html.AppendLine("        </a>");
            html.AppendLine("    </li>");
        }

        html.AppendLine("    <li><hr class=\"dropdown-divider\" style=\"margin: 8px 0;\"></li>");
        html.AppendLine("    <li>");
        html.AppendLine("        <span class=\"dropdown-item-text\" style=\"background: var(--light-bg); font-size: 12px; text-transform: uppercase; letter-spacing: 0.5px;\">");
        html.AppendLine("            <i class=\"fas fa-shopping-bag me-2\" style=\"color: var(--primary-color);\"></i>Phụ kiện");
        html.AppendLine("        </span>");
        html.AppendLine("    </li>");
        html.AppendLine("    <li>");
        html.AppendLine("        <a class=\"dropdown-item\" href=\"/Accessory/Index\">");
        html.AppendLine("            <i class=\"fas fa-list me-2\" style=\"color: #667eea;\"></i>Tất cả phụ kiện");
        html.AppendLine("        </a>");
        html.AppendLine("    </li>");

        foreach (var type in accessoryTypes)
        {
            var typeName = HtmlEncoder.Default.Encode(type.TypeName);
            var iconClass = HtmlEncoder.Default.Encode(string.IsNullOrWhiteSpace(type.Icon) ? "fas fa-tag" : type.Icon);
            var typeHref = $"/Accessory/ByType/{type.AccessoryTypeId}";
            html.AppendLine("    <li>");
            html.AppendLine($"        <a class=\"dropdown-item\" href=\"{typeHref}\">");
            html.AppendLine($"            <i class=\"{iconClass} me-2\" style=\"color: #667eea;\"></i>{typeName}");
            html.AppendLine("        </a>");
            html.AppendLine("    </li>");
        }

        html.AppendLine("</ul>");
        return html.ToString();
    }
}
