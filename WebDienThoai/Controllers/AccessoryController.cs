using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Encodings.Web;
using WebDienThoai.Models;
using WebDienThoai.Models.ViewModels;

namespace WebDienThoai.Controllers
{
    public class AccessoryController : Controller
    {
        private readonly DienthoaiContext _context;

        public AccessoryController(DienthoaiContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var accessories = _context.Accessories
                .Include(a => a.AccessoryType)
                .ToList();
            return View(BuildAccessoryIndexViewModel(accessories, "Phụ kiện điện thoại", $"Tìm thấy {accessories.Count} phụ kiện phù hợp với bạn"));
        }

        public IActionResult ByType(int? id = null, int? typeId = null)
        {
            var effectiveTypeId = typeId ?? id;
            if (!effectiveTypeId.HasValue)
                return NotFound();

            var type = _context.AccessoryTypes.Find(effectiveTypeId.Value);
            if (type == null)
                return NotFound();

            var typeName = type.TypeName?.Trim() ?? string.Empty;
            var includeKeywords = GetAccessoryKeywords(typeName).ToArray();
            var excludeKeywords = GetAccessoryExclusions(typeName).ToArray();

            var accessories = _context.Accessories
                .Include(a => a.AccessoryType)
                .ToList();

            if (includeKeywords.Length > 0)
            {
                accessories = accessories
                    .Where(a => MatchesAccessory(a, includeKeywords, excludeKeywords) || a.AccessoryTypeId == effectiveTypeId.Value)
                    .ToList();
            }

            return View("Index", BuildAccessoryIndexViewModel(accessories, type.TypeName ?? "Phụ kiện", $"Tìm thấy {accessories.Count} phụ kiện phù hợp với bạn", type.Icon));
        }

        private static IEnumerable<string> GetAccessoryKeywords(string typeName)
        {
            var normalized = typeName.Trim().ToLowerInvariant();

            return normalized switch
            {
                "camera" => new[] { "camera", "máy ảnh", "ống kính", "lens", "gimbal", "tripod", "webcam", "selfie stick", "action camera", "dji", "insta360", "flycam" },
                "cáp sạc" => new[] { "cáp", "sạc", "lightning", "type c", "type-c", "usb c", "usb-c", "micro usb", "magsafe", "dây sạc" },
                "đế sạc" => new[] { "đế sạc", "dock", "wireless charger", "sạc không dây", "charger pad", "charging pad" },
                "giá đỡ" => new[] { "giá đỡ", "holder", "stand", "mount", "kẹp", "chân đế" },
                "kính cường lực" => new[] { "kính cường lực", "tempered glass", "screen protector" },
                "miếng dán màn hình" => new[] { "miếng dán", "film", "screen film", "protective film", "mica" },
                "ốp điện thoại" => new[] { "ốp", "case", "cover", "bumper", "phone case", "magsafe case" },
                "phụ kiện khác" => new[] { "phụ kiện", "accessory", "đồ công nghệ" },
                "pin dự phòng" => new[] { "pin dự phòng", "power bank", "sạc dự phòng" },
                "sạc nhanh" => new[] { "sạc nhanh", "fast charge", "quick charge", "pd", "qc", "gan" },
                "tai nghe" => new[] { "tai nghe", "airpods", "headphone", "earbud", "buds", "earphone", "wireless earbuds" },
                "túi/ba lô" => new[] { "túi", "ba lô", "balo", "backpack", "bag", "pouch" },
                _ => Array.Empty<string>()
            };
        }

        private static IEnumerable<string> GetAccessoryExclusions(string typeName)
        {
            var normalized = typeName.Trim().ToLowerInvariant();

            return normalized switch
            {
                "camera" => new[] { "ốp", "case", "cover", "bumper", "cường lực", "miếng dán" },
                "tai nghe" => new[] { "ốp", "case", "cover", "cường lực", "miếng dán" },
                "cáp sạc" => new[] { "ốp điện thoại", "kính cường lực", "miếng dán" },
                _ => Array.Empty<string>()
            };
        }

        private static bool MatchesAccessory(Accessory accessory, IEnumerable<string> includeKeywords, IEnumerable<string> excludeKeywords)
        {
            var haystack = string.Join(" ", new[]
            {
                accessory.AccessoryName,
                accessory.Description,
                accessory.CompatiblePhone
            }.Where(s => !string.IsNullOrWhiteSpace(s))).ToLowerInvariant();

            if (excludeKeywords.Any(keyword => haystack.Contains(keyword.ToLowerInvariant(), StringComparison.OrdinalIgnoreCase)))
                return false;

            return includeKeywords.Any(keyword => haystack.Contains(keyword.ToLowerInvariant(), StringComparison.OrdinalIgnoreCase));
        }

        public IActionResult Details(int id)
        {
            var accessory = _context.Accessories
                .Include(a => a.AccessoryType)
                .Include(a => a.ProductAccessories)
                    .ThenInclude(pa => pa.Product)
                .FirstOrDefault(a => a.AccessoryId == id);

            if (accessory == null)
                return NotFound();

            ViewBag.RelatedAccessories = _context.Accessories
                .Include(a => a.AccessoryType)
                .Where(a => a.AccessoryTypeId == accessory.AccessoryTypeId && a.AccessoryId != accessory.AccessoryId)
                .OrderByDescending(a => a.Stock)
                .Take(8)
                .ToList();

            var relatedAccessories = _context.Accessories
                .Include(a => a.AccessoryType)
                .Where(a => a.AccessoryTypeId == accessory.AccessoryTypeId && a.AccessoryId != accessory.AccessoryId)
                .OrderByDescending(a => a.Stock)
                .Take(8)
                .ToList();

            var compatibleProducts = accessory.ProductAccessories?
                .Select(pa => pa.Product)
                .Where(p => p != null)
                .ToList() ?? new List<Product?>();

            return View(BuildAccessoryDetailsViewModel(accessory, relatedAccessories, compatibleProducts));
        }

        public IActionResult ByProduct(int productId)
        {
            var accessories = _context.ProductAccessories
                .Include(pa => pa.Accessory)
                .ThenInclude(a => a.AccessoryType)
                .Where(pa => pa.ProductId == productId)
                .Select(pa => pa.Accessory)
                .ToList();

            var product = _context.Products.Find(productId);

            return View("Index", BuildAccessoryIndexViewModel(accessories, product?.ProductName ?? "Phụ kiện tương thích", $"Tìm thấy {accessories.Count} phụ kiện phù hợp với {product?.ProductName ?? "sản phẩm"}"));
        }

        private static AccessoryIndexViewModel BuildAccessoryIndexViewModel(List<Accessory> accessories, string title, string subtitle, string? typeIcon = null)
        {
            var html = new StringBuilder();
            html.AppendLine("<div class=\"accessory-hero\">");
            html.AppendLine($"    <h1>{(string.IsNullOrWhiteSpace(typeIcon) ? string.Empty : $"<i class=\"{HtmlEncoder.Default.Encode(typeIcon)}\" style=\"margin-right: 8px;\"></i>")}{HtmlEncoder.Default.Encode(title)}</h1>");
            html.AppendLine($"    <p>{HtmlEncoder.Default.Encode(subtitle)}</p>");
            html.AppendLine("</div>");

            if (accessories.Count > 0)
            {
                html.AppendLine("<div class=\"accessories-grid\">");
                foreach (var accessory in accessories)
                {
                    var badge = accessory.AccessoryType?.TypeName;
                    var image = !string.IsNullOrEmpty(accessory.ImagePath)
                        ? $"<img src=\"{HtmlEncoder.Default.Encode(accessory.ImagePath)}\" alt=\"{HtmlEncoder.Default.Encode(accessory.AccessoryName)}\" />"
                        : "<i class=\"fas fa-image\" style=\"font-size: 40px; color: #ccc;\"></i>";
                    var priceHtml = accessory.SalePrice.HasValue && accessory.SalePrice > 0
                        ? $"<span class=\"price-current\">{accessory.SalePrice.Value:N0} đ</span><span class=\"price-original\">{accessory.Price:N0} đ</span>"
                        : $"<span class=\"price-current\">{accessory.Price:N0} đ</span>";
                    var compatible = string.IsNullOrWhiteSpace(accessory.CompatiblePhone)
                        ? string.Empty
                        : $"<div class=\"accessory-compatible\"><i class=\"fas fa-mobile-alt\" style=\"margin-right: 4px;\"></i>Dùng cho: {HtmlEncoder.Default.Encode(accessory.CompatiblePhone)}</div>";

                    html.AppendLine("    <div class=\"accessory-card\">");
                    html.AppendLine("        <div class=\"accessory-image\">");
                    html.AppendLine($"            {image}");
                    if (!string.IsNullOrWhiteSpace(badge))
                        html.AppendLine($"            <div class=\"accessory-type-badge\">{HtmlEncoder.Default.Encode(badge)}</div>");
                    html.AppendLine("        </div>");
                    html.AppendLine("        <div class=\"accessory-body\">");
                    html.AppendLine($"            <h6 class=\"accessory-name\">{HtmlEncoder.Default.Encode(accessory.AccessoryName)}</h6>");
                    html.AppendLine($"            <div class=\"accessory-brand\"><i class=\"fas fa-tag\" style=\"margin-right: 4px;\"></i>{HtmlEncoder.Default.Encode(accessory.Brand)}</div>");
                    html.AppendLine(compatible);
                    html.AppendLine($"            <div class=\"accessory-price\">{priceHtml}</div>");
                    html.AppendLine("            <div class=\"accessory-actions\">");
                    html.AppendLine($"                <a href=\"/Accessory/Details/{accessory.AccessoryId}\" class=\"btn-view\"><i class=\"fas fa-eye\"></i> Xem</a>");
                    html.AppendLine($"                <a href=\"/Cart/AddAccessory?accessoryId={accessory.AccessoryId}\" class=\"btn-add-cart\"><i class=\"fas fa-shopping-bag\"></i> Thêm</a>");
                    html.AppendLine("            </div>");
                    html.AppendLine("        </div>");
                    html.AppendLine("    </div>");
                }
                html.AppendLine("</div>");
            }
            else
            {
                html.AppendLine("<div class=\"empty-state\"><i class=\"fas fa-inbox empty-state-icon\"></i><p>Không tìm thấy phụ kiện nào</p></div>");
            }

            return new AccessoryIndexViewModel { Markup = html.ToString() };
        }

        private static AccessoryDetailsViewModel BuildAccessoryDetailsViewModel(Accessory accessory, List<Accessory> relatedAccessories, List<Product?> compatibleProducts)
        {
            var mainPrice = accessory.SalePrice.HasValue && accessory.SalePrice > 0 ? accessory.SalePrice.Value : accessory.Price;
            var hasDiscount = accessory.SalePrice.HasValue && accessory.SalePrice > 0 && accessory.Price > 0;
            var html = new StringBuilder();

            html.AppendLine("<div class=\"accessory-details\">");
            html.AppendLine("    <div class=\"accessory-breadcrumb\"><a href=\"/Home/Index\"><i class=\"fas fa-home\"></i> Trang chủ</a><span> / </span><a href=\"/Accessory/Index\">Phụ kiện</a><span> / </span><span class=\"fw-bold\">" + HtmlEncoder.Default.Encode(accessory.AccessoryName) + "</span></div>");
            html.AppendLine("    <div class=\"detail-panel\">");
            html.AppendLine("        <div class=\"detail-gallery\">");
            html.AppendLine("            <div class=\"detail-image\">");
            if (!string.IsNullOrWhiteSpace(accessory.ImagePath))
                html.AppendLine($"                <img src=\"{HtmlEncoder.Default.Encode(accessory.ImagePath)}\" alt=\"{HtmlEncoder.Default.Encode(accessory.AccessoryName)}\" />");
            else
                html.AppendLine("                <i class=\"fas fa-image\" style=\"font-size: 64px; color: #cfcfcf;\"></i>");
            if (accessory.AccessoryType != null)
                html.AppendLine($"                <span class=\"type-badge\">{HtmlEncoder.Default.Encode(accessory.AccessoryType.TypeName)}</span>");
            html.AppendLine("            </div>");
            html.AppendLine("        </div>");
            html.AppendLine("        <div class=\"detail-info\">");
            html.AppendLine($"            <h1 class=\"detail-title\">{HtmlEncoder.Default.Encode(accessory.AccessoryName)}</h1>");
            html.AppendLine($"            <div class=\"detail-subtitle\"><i class=\"fas fa-tag me-1\"></i>{HtmlEncoder.Default.Encode(accessory.Brand)}" + (string.IsNullOrWhiteSpace(accessory.CompatiblePhone) ? string.Empty : $"<span class=\"ms-3\"><i class=\"fas fa-mobile-screen-button me-1\"></i>{HtmlEncoder.Default.Encode(accessory.CompatiblePhone)}</span>") + "</div>");
            html.AppendLine("            <div class=\"price-box\">");
            html.AppendLine($"                <div><span class=\"price-current\">{mainPrice:N0} đ</span>" + (hasDiscount ? $"<span class=\"price-original\">{accessory.Price:N0} đ</span>" : string.Empty) + "</div>");
            if (hasDiscount)
            {
                html.AppendLine($"                <div class=\"discount-badge\">Giảm {((int)Math.Round((1 - (accessory.SalePrice!.Value / accessory.Price)) * 100))}%</div>");
            }
            html.AppendLine("            </div>");
            html.AppendLine("            <div class=\"spec-grid\">");
            html.AppendLine($"                <div class=\"spec-item\"><div class=\"spec-label\">Loại phụ kiện</div><div class=\"spec-value\">{HtmlEncoder.Default.Encode(accessory.AccessoryType?.TypeName ?? "Chưa xác định")}</div></div>");
            html.AppendLine($"                <div class=\"spec-item\"><div class=\"spec-label\">Tồn kho</div><div class=\"spec-value\">{(accessory.Stock > 0 ? $"Còn {accessory.Stock} sản phẩm" : "Hết hàng")}</div></div>");
            html.AppendLine($"                <div class=\"spec-item\"><div class=\"spec-label\">Thương hiệu</div><div class=\"spec-value\">{HtmlEncoder.Default.Encode(accessory.Brand)}</div></div>");
            html.AppendLine($"                <div class=\"spec-item\"><div class=\"spec-label\">Tương thích</div><div class=\"spec-value\">{HtmlEncoder.Default.Encode(string.IsNullOrWhiteSpace(accessory.CompatiblePhone) ? "Universal" : accessory.CompatiblePhone)}</div></div>");
            html.AppendLine("            </div>");
            html.AppendLine("            <div class=\"description-box\"><h5 class=\"fw-bold mb-3\">Mô tả sản phẩm</h5><p class=\"mb-0\">" + HtmlEncoder.Default.Encode(string.IsNullOrWhiteSpace(accessory.Description) ? "Chưa có mô tả chi tiết cho phụ kiện này." : accessory.Description) + "</p></div>");
            html.AppendLine("            <div class=\"action-row\">");
            html.AppendLine($"                <a href=\"/Cart/AddAccessory?accessoryId={accessory.AccessoryId}\" class=\"btn-primary-custom\"><i class=\"fas fa-shopping-cart\"></i> Thêm vào giỏ hàng</a>");
            html.AppendLine("                <a href=\"/Accessory/Index\" class=\"btn-secondary-custom\"><i class=\"fas fa-arrow-left\"></i> Quay lại danh sách</a>");
            html.AppendLine("            </div>");
            html.AppendLine("        </div>");
            html.AppendLine("    </div>");

            html.AppendLine("    <section><div class=\"section-title-row\"><h2>Sản phẩm tương thích</h2></div>");
            if (compatibleProducts.Count > 0)
            {
                html.AppendLine("        <div class=\"related-grid\">");
                foreach (var product in compatibleProducts.Where(p => p != null).Take(6)!)
                {
                    html.AppendLine($"            <a class=\"related-card\" href=\"/Home/Details/{product!.ProductId}\"><div class=\"related-image\">{(string.IsNullOrWhiteSpace(product.ImagePath) ? "<i class=\"fas fa-image\" style=\"font-size: 36px; color: #cfcfcf;\"></i>" : $"<img src=\"{HtmlEncoder.Default.Encode(product.ImagePath)}\" alt=\"{HtmlEncoder.Default.Encode(product.ProductName)}\" />")}</div><div class=\"related-name\">{HtmlEncoder.Default.Encode(product.ProductName)}</div><div class=\"related-meta\">{HtmlEncoder.Default.Encode(product.Brand)} - {HtmlEncoder.Default.Encode(product.Category)}</div></a>");
                }
                html.AppendLine("        </div>");
            }
            else
            {
                html.AppendLine("        <div class=\"empty-related\">Chưa có sản phẩm tương thích được liên kết.</div>");
            }
            html.AppendLine("    </section>");

            html.AppendLine("    <section><div class=\"section-title-row mt-3\"><h2>Phụ kiện cùng loại</h2></div>");
            if (relatedAccessories.Count > 0)
            {
                html.AppendLine("        <div class=\"related-grid\">");
                foreach (var related in relatedAccessories)
                {
                    html.AppendLine($"            <a class=\"related-card\" href=\"/Accessory/Details/{related.AccessoryId}\"><div class=\"related-image\">{(string.IsNullOrWhiteSpace(related.ImagePath) ? "<i class=\"fas fa-image\" style=\"font-size: 36px; color: #cfcfcf;\"></i>" : $"<img src=\"{HtmlEncoder.Default.Encode(related.ImagePath)}\" alt=\"{HtmlEncoder.Default.Encode(related.AccessoryName)}\" />")}</div><div class=\"related-name\">{HtmlEncoder.Default.Encode(related.AccessoryName)}</div><div class=\"related-meta\">{HtmlEncoder.Default.Encode(related.Brand)}" + (related.SalePrice.HasValue && related.SalePrice > 0 ? $"<span class=\"ms-2 text-danger\">{related.SalePrice.Value:N0} đ</span>" : $"<span class=\"ms-2\">{related.Price:N0} đ</span>") + "</div></a>");
                }
                html.AppendLine("        </div>");
            }
            else
            {
                html.AppendLine("        <div class=\"empty-related\">Chưa có phụ kiện cùng loại.</div>");
            }
            html.AppendLine("    </section>");
            html.AppendLine("</div>");

            return new AccessoryDetailsViewModel { Markup = html.ToString() };
        }
    }
}
