using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebDienThoai.Models;
using WebDienThoai.Models.ViewModels;
using WebDienThoai.Services;
using System.Net;
using System.Text;
using System.Text.Encodings.Web;

namespace WebDienThoai.Controllers
{
    public class HomeController : Controller
    {
        private readonly DienthoaiContext _context;
        private readonly INavigationMenuService _navigationMenuService;

        public HomeController(DienthoaiContext context, INavigationMenuService navigationMenuService)
        {
            _context = context;
            _navigationMenuService = navigationMenuService;
        }

        public IActionResult Index(string? q)
        {
            IQueryable<Product> query = _context.Products
                .Include(p => p.ProductImages);

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(p =>
                    (p.ProductName != null && p.ProductName.Contains(q)) ||
                    (p.Category != null && p.Category.Contains(q)) ||
                    (p.Brand != null && p.Brand.Contains(q)));
            }

            var products = query.ToList();
            return View(BuildHomeIndexViewModel(products, q, null, null));
        }

        public IActionResult Category(string name)
        {
            if (string.IsNullOrEmpty(name))
                return RedirectToAction("Index");

            var availableCategories = _context.Products
                .Select(p => p.Category)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .ToList();

            var resolvedCategory = CategoryLabelHelper.ResolveStoredValue(name, availableCategories);

            var products = _context.Products
                .Include(p => p.ProductImages)
                .AsEnumerable()
                .Where(p => string.Equals(CategoryLabelHelper.Normalize(p.Category), CategoryLabelHelper.Normalize(resolvedCategory), StringComparison.OrdinalIgnoreCase))
                .ToList();

            return View("Index", BuildHomeIndexViewModel(products, null, CategoryLabelHelper.Normalize(name), null));
        }

        public IActionResult Brand(string name)
        {
            if (string.IsNullOrEmpty(name))
                return RedirectToAction("Index");

            var products = _context.Products
                .Include(p => p.ProductImages)
                .Where(p => p.Brand.ToLower() == name.ToLower())
                .ToList();

            return View("Index", BuildHomeIndexViewModel(products, null, null, name));
        }

        public IActionResult Details(int id)
        {
            var product = _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefault(p => p.ProductId == id);
            if (product == null) return NotFound();

            var relatedProducts = _context.Products
                .Include(p => p.ProductImages)
                .Where(p => p.Category == product.Category && p.ProductId != product.ProductId)
                .Take(8)
                .ToList();

            return View(BuildProductDetailsViewModel(product, relatedProducts));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            var html = new StringBuilder();
            html.AppendLine("<h1 class=\"text-danger\">Error.</h1><h2 class=\"text-danger\">An error occurred while processing your request.</h2>");
            html.AppendLine($"<p><strong>Request ID:</strong> <code>{HtmlEncoder.Default.Encode(requestId)}</code></p>");
            html.AppendLine("<h3>Development Mode</h3><p>Swapping to <strong>Development</strong> environment will display more detailed information about the error that occurred.</p><p><strong>The Development environment shouldn't be enabled for deployed applications.</strong> It can result in displaying sensitive information from exceptions to end users. For local debugging, enable the <strong>Development</strong> environment by setting the <strong>ASPNETCORE_ENVIRONMENT</strong> environment variable to <strong>Development</strong> and restarting the app.</p>");
            return View(new ErrorMarkupViewModel { Markup = html.ToString() });
        }

        private HomeIndexViewModel BuildHomeIndexViewModel(List<Product> products, string? searchQuery, string? categoryName, string? brandName)
        {
            var categories = _navigationMenuService.GetCategories();
            var accessoryTypes = _navigationMenuService.GetAccessoryTypes();
            var brands = _navigationMenuService.GetPhoneBrands();
            var groupedProducts = products
                .GroupBy(p => string.IsNullOrWhiteSpace(p.Category) ? "Khác" : CategoryLabelHelper.Normalize(p.Category))
                .OrderBy(g => g.Key)
                .ToList();

            var isFilteredPage = !string.IsNullOrWhiteSpace(categoryName) || !string.IsNullOrWhiteSpace(brandName);
            var isSearchPage = !string.IsNullOrWhiteSpace(searchQuery);
            var heroTitle = isSearchPage
                ? $"Kết quả tìm kiếm cho \"{searchQuery}\""
                : categoryName ?? brandName ?? "VUA PHU KIEN";

            var heroSubtitle = isSearchPage
                ? $"Tìm thấy {products.Count} sản phẩm phù hợp với từ khóa"
                : categoryName != null
                    ? $"Tìm thấy {products.Count} sản phẩm trong danh mục này"
                    : brandName != null
                        ? $"Tìm thấy {products.Count} sản phẩm từ thương hiệu này"
                        : "Phụ kiện, thiết bị và đồ công nghệ bán chạy nhất";

            var deviceCategories = categories.Where(c => !IsAccessoryCategory(c)).ToList();
            var sections = isFilteredPage || isSearchPage ? groupedProducts : groupedProducts.Take(4).ToList();
            var featuredProducts = products.Where(p => p.Stock > 0).OrderByDescending(p => p.SalePrice.HasValue && p.SalePrice > 0).ThenByDescending(p => p.ProductId).Take(8).ToList();

            return new HomeIndexViewModel
            {
                SearchQuery = searchQuery ?? string.Empty,
                IsFilteredPage = isFilteredPage,
                IsSearchPage = isSearchPage,
                HeroTitle = heroTitle,
                HeroSubtitle = heroSubtitle,
                TopSectionMarkup = BuildTopSectionMarkup(isFilteredPage, heroTitle, categories, accessoryTypes),
                BrandStripMarkup = BuildBrandStripMarkup(isFilteredPage, isSearchPage, brands),
                FeatureStripMarkup = BuildFeatureStripMarkup(isFilteredPage, isSearchPage),
                PromoStripMarkup = BuildPromoStripMarkup(isFilteredPage, isSearchPage),
                FeaturedProductsMarkup = BuildFeaturedProductsMarkup(featuredProducts),
                CategorySectionsMarkup = BuildCategorySectionsMarkup(sections),
                EmptyStateMarkup = sections.Count == 0 ? BuildEmptyStateMarkup() : string.Empty
            };
        }

        private static bool IsAccessoryCategory(string category) => new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Accessories", "Camera", "Cáp sạc", "Đế sạc", "Giá đỡ", "Kính cường lực", "Miếng dán màn hình", "Ốp điện thoại", "Phụ kiện khác", "Pin dự phòng", "Sạc nhanh", "Tai nghe", "Túi/Ba lô"
        }.Contains(CategoryLabelHelper.Normalize(category));

        private static string BuildTopSectionMarkup(bool isFilteredPage, string heroTitle, IReadOnlyList<string> categories, IReadOnlyList<AccessoryType> accessoryTypes)
        {
            var html = new StringBuilder();
            if (isFilteredPage)
            {
                html.AppendLine("<div class=\"section-title-row\" id=\"featured-products\">\n    <h2>" + HtmlEncoder.Default.Encode(heroTitle) + "</h2>\n    <a href=\"/Home/Index\">Quay lại trang chủ <i class=\"fas fa-arrow-right\"></i></a>\n</div>");
            }
            else
            {
                html.AppendLine("<div class=\"storefront-top\">");
                html.AppendLine("    <aside class=\"category-sidebar\">");
                html.AppendLine("        <div class=\"sidebar-heading\"><i class=\"fas fa-bars\"></i><span>Danh mục</span></div>");
                html.AppendLine("        <ul class=\"sidebar-list\">");
                html.AppendLine("            <li><a class=\"sidebar-item\" href=\"/Home/Index\"><span>Tất cả sản phẩm</span><i class=\"fas fa-chevron-right\"></i></a></li>");
                html.AppendLine("            <li class=\"sidebar-section\"><div class=\"sidebar-subheading\"><i class=\"fas fa-mobile-screen-button\"></i><span>Điện thoại & thiết bị</span></div></li>");
                foreach (var category in categories.Where(c => !IsAccessoryCategory(c)))
                {
                    html.AppendLine($"            <li><a class=\"sidebar-item\" href=\"/Home/Category?name={Uri.EscapeDataString(category)}\"><span>{HtmlEncoder.Default.Encode(CategoryLabelHelper.DisplayLabel(category))}</span><i class=\"fas fa-chevron-right\"></i></a></li>");
                }
                html.AppendLine("            <li class=\"sidebar-section\"><div class=\"sidebar-subheading\"><i class=\"fas fa-plug-circle-bolt\"></i><span>Phụ kiện</span></div></li>");
                html.AppendLine("            <li><a class=\"sidebar-item\" href=\"/Accessory/Index\"><span>Tất cả phụ kiện</span><i class=\"fas fa-chevron-right\"></i></a></li>");
                foreach (var type in accessoryTypes)
                {
                    var icon = string.IsNullOrWhiteSpace(type.Icon) ? string.Empty : $"<i class=\"{HtmlEncoder.Default.Encode(type.Icon)} me-1\"></i>";
                    html.AppendLine($"            <li><a class=\"sidebar-item\" href=\"/Accessory/ByType/{type.AccessoryTypeId}\"><span>{icon}{HtmlEncoder.Default.Encode(type.TypeName)}</span><i class=\"fas fa-chevron-right\"></i></a></li>");
                }
                html.AppendLine("        </ul>");
                html.AppendLine("    </aside>");
                html.AppendLine("    <section class=\"hero-panel\"><div class=\"hero-art\"><div class=\"hero-device\"></div></div><div class=\"hero-content\"><div class=\"hero-badge\"><i class=\"fas fa-star\"></i><span>Khuyến mãi nổi bật</span></div><h1 class=\"hero-title\">" + HtmlEncoder.Default.Encode(heroTitle) + "</h1><p class=\"hero-subtitle\">Phụ kiện, thiết bị và đồ công nghệ bán chạy nhất</p><div class=\"hero-actions\"><a class=\"btn-hero primary\" href=\"#featured-products\"><i class=\"fas fa-bolt\"></i><span>Mua ngay</span></a><a class=\"btn-hero secondary\" href=\"#category-sections\"><i class=\"fas fa-layer-group\"></i><span>Xem danh mục</span></a></div></div></section>");
                html.AppendLine("</div>");
            }

            return html.ToString();
        }

        private static string BuildBrandStripMarkup(bool isFilteredPage, bool isSearchPage, IReadOnlyList<string> brands)
        {
            if (isFilteredPage || isSearchPage || brands.Count == 0) return string.Empty;

            var html = new StringBuilder();
            html.AppendLine("<div class=\"brand-strip\">");
            html.AppendLine("<span class=\"text-uppercase fw-bold me-1\" style=\"font-size: 13px; color: #666;\">Thương hiệu:</span>");
            foreach (var brand in brands.Take(10))
            {
                var href = $"/Home/Brand?name={Uri.EscapeDataString(brand)}";
                html.AppendLine($"<a class=\"brand-chip\" href=\"{href}\"><span class=\"brand-avatar\"><i class=\"{BrandLabelHelper.GetIconClass(brand)}\"></i></span><span>{HtmlEncoder.Default.Encode(brand)}</span></a>");
            }
            html.AppendLine("</div>");
            return html.ToString();
        }

        private static string BuildFeatureStripMarkup(bool isFilteredPage, bool isSearchPage)
        {
            if (isFilteredPage || isSearchPage) return string.Empty;

            var features = new[]
            {
                new { Icon = "fa-truck-fast", Title = "Giao hàng nhanh", Text = "Nhận hàng sớm, theo dõi đơn dễ dàng" },
                new { Icon = "fa-shield-halved", Title = "Bảo hành chính hãng", Text = "Cam kết hỗ trợ đổi trả rõ ràng" },
                new { Icon = "fa-headset", Title = "Hỗ trợ 24/7", Text = "Tư vấn mua hàng và kỹ thuật liên tục" },
                new { Icon = "fa-credit-card", Title = "Thanh toán an toàn", Text = "Đa dạng phương thức thanh toán" }
            };

            var html = new StringBuilder();
            html.AppendLine("<div class=\"feature-strip\">");
            foreach (var feature in features)
            {
                html.AppendLine($"<div class=\"feature-card\"><div class=\"feature-icon\"><i class=\"fas {feature.Icon}\"></i></div><div><h3>{HtmlEncoder.Default.Encode(feature.Title)}</h3><p>{HtmlEncoder.Default.Encode(feature.Text)}</p></div></div>");
            }
            html.AppendLine("</div>");
            return html.ToString();
        }

        private static string BuildPromoStripMarkup(bool isFilteredPage, bool isSearchPage)
        {
            if (isFilteredPage || isSearchPage) return string.Empty;

            var promos = new[]
            {
                (Title: "Sản phẩm nổi bật", Text: "Gợi ý những sản phẩm đang được quan tâm nhất", Button: "Xem ngay", Href: "#featured-products", ClassName: "promo-banner-main"),
                (Title: "Phụ kiện hot", Text: "Khám phá các món phụ kiện bán chạy", Button: "Vào phụ kiện", Href: "/Accessory/Index", ClassName: "promo-banner-secondary"),
                (Title: "Ưu đãi hôm nay", Text: "Nhiều sản phẩm đang giảm giá tốt", Button: "Mua ngay", Href: "#category-sections", ClassName: "promo-banner-tertiary")
            };

            var html = new StringBuilder();
            html.AppendLine("<div class=\"promo-section\"><div class=\"promo-grid\">");
            foreach (var promo in promos)
            {
                html.AppendLine($"<a class=\"promo-banner {promo.ClassName}\" href=\"{promo.Href}\"><div class=\"promo-banner-content\"><div class=\"promo-banner-badge\"><i class=\"fas fa-sparkles\"></i><span>Hot deal</span></div><h3>{HtmlEncoder.Default.Encode(promo.Title)}</h3><p>{HtmlEncoder.Default.Encode(promo.Text)}</p><span class=\"promo-cta\">{HtmlEncoder.Default.Encode(promo.Button)} <i class=\"fas fa-arrow-right\"></i></span></div></a>");
            }
            html.AppendLine("</div></div>");
            return html.ToString();
        }

        private static string BuildFeaturedProductsMarkup(IReadOnlyList<Product> products)
        {
            if (products.Count == 0) return string.Empty;

            var html = new StringBuilder();
            html.AppendLine("<section class=\"featured-products-shell mt-3\"><div class=\"section-title-row\" id=\"featured-products\"><h2>Sản phẩm nổi bật</h2><a href=\"#category-sections\">Xem thêm <i class=\"fas fa-chevron-right\"></i></a></div><div class=\"product-grid\">");
            foreach (var item in products)
            {
                var imagePath = GetProductImage(item);
                var priceMarkup = item.SalePrice.HasValue && item.SalePrice > 0
                    ? $"<span class=\"price-current\">{item.SalePrice.Value:N0} đ</span><span class=\"price-original\">{item.Price:N0} đ</span>"
                    : $"<span class=\"price-current\">{item.Price:N0} đ</span>";
                html.AppendLine($"<div class=\"product-card\"><div class=\"product-media\"><span class=\"product-badge\">Nổi bật</span>{(string.IsNullOrWhiteSpace(imagePath) ? "<i class=\"fas fa-image\" style=\"font-size: 48px; color: #cfcfcf;\"></i>" : $"<img src=\"{HtmlEncoder.Default.Encode(imagePath)}\" alt=\"{HtmlEncoder.Default.Encode(item.ProductName)}\" />")}</div><div class=\"product-body\"><h3 class=\"product-name\">{HtmlEncoder.Default.Encode(item.ProductName)}</h3><div class=\"product-price\">{priceMarkup}</div><div class=\"product-actions\"><a href=\"/Home/Details/{item.ProductId}\" class=\"btn-product btn-details\"><i class=\"fas fa-eye\"></i><span>Xem</span></a><a href=\"/Cart/Add?productId={item.ProductId}\" class=\"btn-product btn-add-cart\"><i class=\"fas fa-shopping-cart\"></i><span>Thêm</span></a></div></div></div>");
            }
            html.AppendLine("</div></section>");
            return html.ToString();
        }

        private static string BuildCategorySectionsMarkup(IReadOnlyList<IGrouping<string, Product>> sections)
        {
            if (sections.Count == 0) return string.Empty;

            var html = new StringBuilder();
            html.AppendLine("<div id=\"category-sections\"></div>");
            foreach (var group in sections)
            {
                html.AppendLine($"<section class=\"category-section mt-3\"><div class=\"section-title-row\"><h2>{HtmlEncoder.Default.Encode(CategoryLabelHelper.DisplayLabel(group.Key))}</h2><a href=\"/Home/Category?name={Uri.EscapeDataString(group.Key)}\">Xem tất cả <i class=\"fas fa-chevron-right\"></i></a></div><div class=\"product-grid\">");
                foreach (var item in group.Take(8))
                {
                    var imagePath = GetProductImage(item);
                    var priceMarkup = item.SalePrice.HasValue && item.SalePrice > 0
                        ? $"<span class=\"price-current\">{item.SalePrice.Value:N0} đ</span><span class=\"price-original\">{item.Price:N0} đ</span>"
                        : $"<span class=\"price-current\">{item.Price:N0} đ</span>";
                    html.AppendLine($"<div class=\"product-card\"><div class=\"product-media\"><span class=\"product-badge\">Mới</span>{(string.IsNullOrWhiteSpace(imagePath) ? "<i class=\"fas fa-image\" style=\"font-size: 48px; color: #cfcfcf;\"></i>" : $"<img src=\"{HtmlEncoder.Default.Encode(imagePath)}\" alt=\"{HtmlEncoder.Default.Encode(item.ProductName)}\" />")}</div><div class=\"product-body\"><h3 class=\"product-name\">{HtmlEncoder.Default.Encode(item.ProductName)}</h3><div class=\"product-price\">{priceMarkup}</div><div class=\"product-actions\"><a href=\"/Home/Details/{item.ProductId}\" class=\"btn-product btn-details\"><i class=\"fas fa-eye\"></i><span>Xem</span></a><a href=\"/Cart/Add?productId={item.ProductId}\" class=\"btn-product btn-add-cart\"><i class=\"fas fa-shopping-cart\"></i><span>Thêm</span></a></div></div></div>");
                }
                html.AppendLine("</div></section>");
            }
            return html.ToString();
        }

        private static string BuildEmptyStateMarkup() => "<div class=\"empty-state mt-3\"><i class=\"fas fa-inbox\" style=\"font-size: 48px; margin-bottom: 14px;\"></i><p class=\"mb-0\">Hiện chưa có sản phẩm nào</p></div>";

        private static string? GetProductImage(Product item)
        {
            var image = item.ProductImages?.FirstOrDefault(x => x.IsMain)
                ?? item.ProductImages?.OrderBy(x => x.DisplayOrder).FirstOrDefault();

            return !string.IsNullOrWhiteSpace(image?.ImagePath)
                ? image!.ImagePath
                : item.ImagePath;
        }

        private static ProductDetailsViewModel BuildProductDetailsViewModel(Product product, List<Product> relatedProducts)
        {
            var mainImage = product.ProductImages?.FirstOrDefault(x => x.IsMain)
                ?? product.ProductImages?.OrderBy(x => x.DisplayOrder).FirstOrDefault();
            var mainImagePath = !string.IsNullOrWhiteSpace(mainImage?.ImagePath) ? mainImage!.ImagePath : product.ImagePath;
            var currentPrice = product.SalePrice.HasValue && product.SalePrice > 0 ? product.SalePrice.Value : product.Price;
            var hasDiscount = product.SalePrice.HasValue && product.SalePrice > 0 && product.Price > 0;

            var html = new StringBuilder();
            html.AppendLine("<div class=\"product-details\">");
            html.AppendLine($"<div class=\"breadcrumb-nav\"><a href=\"/\"><i class=\"fas fa-home\"></i> Trang chủ</a><span>/</span><span>{HtmlEncoder.Default.Encode(product.Category ?? string.Empty)}</span><span>/</span><span class=\"fw-bold\">{HtmlEncoder.Default.Encode(product.ProductName)}</span></div>");
            html.AppendLine("<div class=\"product-showcase\">");
            html.AppendLine("<div class=\"product-gallery\">");
            html.AppendLine("<div class=\"main-image\">");
            html.AppendLine(!string.IsNullOrWhiteSpace(mainImagePath)
                ? $"<img src=\"{HtmlEncoder.Default.Encode(mainImagePath)}\" alt=\"{HtmlEncoder.Default.Encode(product.ProductName)}\" id=\"mainImage\" />"
                : "<i class=\"fas fa-image\" style=\"font-size: 64px; color: #ccc;\"></i>");
            html.AppendLine("</div>");
            html.AppendLine("<div class=\"thumbnail-grid\">");
            if (product.ProductImages != null && product.ProductImages.Count > 0)
            {
                foreach (var img in product.ProductImages.OrderBy(x => x.DisplayOrder))
                {
                    html.AppendLine($"<div class=\"thumbnail {(img.IsMain ? "active" : string.Empty)}\" onclick=\"changeMainImage('{img.ImagePath}')\"><img src=\"{HtmlEncoder.Default.Encode(img.ImagePath)}\" alt=\"Product Image\" /></div>");
                }
            }
            else if (!string.IsNullOrWhiteSpace(product.ImagePath))
            {
                html.AppendLine($"<div class=\"thumbnail active\" onclick=\"changeMainImage('{product.ImagePath}')\"><img src=\"{HtmlEncoder.Default.Encode(product.ImagePath)}\" alt=\"Product Image\" /></div>");
            }
            html.AppendLine("</div></div>");

            html.AppendLine("<div class=\"product-info\">");
            html.AppendLine($"<h1 class=\"product-title\">{HtmlEncoder.Default.Encode(product.ProductName)}</h1>");
            html.AppendLine("<div class=\"product-rating\"><div class=\"stars\"><i class=\"fas fa-star\"></i><i class=\"fas fa-star\"></i><i class=\"fas fa-star\"></i><i class=\"fas fa-star\"></i><i class=\"fas fa-star-half-alt\"></i></div><span class=\"rating-count\">(4.5) 328 đánh giá</span></div>");
            html.AppendLine("<div class=\"product-price-section\">");
            if (hasDiscount)
            {
                html.AppendLine($"<div class=\"discount-badge\">Giảm {((int)((1 - (product.SalePrice!.Value / product.Price)) * 100))}%</div>");
            }
            html.AppendLine($"<div class=\"price-container\"><span class=\"price-current\">{currentPrice:N0} ₫</span>{(hasDiscount ? $"<span class=\"price-original\">{product.Price:N0} ₫</span>" : string.Empty)}</div>");
            html.AppendLine("</div>");
            html.AppendLine($"<div class=\"specs-grid\"><div class=\"spec-item\"><div class=\"spec-label\"><i class=\"fas fa-building\"></i> Hãng</div><div class=\"spec-value\">{HtmlEncoder.Default.Encode(product.Brand)}</div></div><div class=\"spec-item\"><div class=\"spec-label\"><i class=\"fas fa-tag\"></i> Loại</div><div class=\"spec-value\">{HtmlEncoder.Default.Encode(product.Category)}</div></div><div class=\"spec-item\"><div class=\"spec-label\"><i class=\"fas fa-check-circle\"></i> Tương thích</div><div class=\"spec-value\">{HtmlEncoder.Default.Encode(product.Compatible ?? string.Empty)}</div></div><div class=\"spec-item\"><div class=\"spec-label\"><i class=\"fas fa-box\"></i> Tình trạng</div><div class=\"spec-value\">{(product.Stock > 0 ? "Còn hàng" : "Hết hàng")}</div></div></div>");
            html.AppendLine("<div class=\"quantity-selector\"><span class=\"qty-label\">Số lượng:</span><div class=\"qty-control\"><button class=\"qty-btn\" onclick=\"decreaseQty()\">−</button><input type=\"number\" id=\"quantity\" class=\"qty-input\" value=\"1\" min=\"1\" /><button class=\"qty-btn\" onclick=\"increaseQty()\">+</button></div></div>");
            html.AppendLine($"<div class=\"action-buttons\"><a href=\"/Cart/Add?productId={product.ProductId}\" class=\"btn-add-cart\"><i class=\"fas fa-shopping-bag\"></i> Thêm vào giỏ</a><button class=\"btn-wishlist\" title=\"Thêm vào yêu thích\"><i class=\"far fa-heart\"></i></button></div>");
            html.AppendLine("</div></div>");
            html.AppendLine("<div class=\"description\"><h3>Mô tả sản phẩm</h3>");
            html.AppendLine($"<p>{HtmlEncoder.Default.Encode(product.ProductName)} là một chiếc điện thoại tuyệt vời từ {HtmlEncoder.Default.Encode(product.Brand)}. Sản phẩm này thuộc danh mục {HtmlEncoder.Default.Encode(product.Category)} và hoàn toàn tương thích với {HtmlEncoder.Default.Encode(product.Compatible ?? string.Empty)}. Được thiết kế với công nghệ hiện đại nhất, mang đến trải nghiệm tuyệt vời cho người dùng.</p>");
            html.AppendLine("<p>✓ Thiết kế tinh gọn và sang trọng<br />✓ Hiệu suất cao với bộ xử lý mạnh mẽ<br />✓ Camera chất lượng 48MP<br />✓ Pin tới 24 giờ sử dụng<br />✓ Bảo hành chính hãng 12 tháng</p></div>");

            if (relatedProducts.Count > 0)
            {
                html.AppendLine("<div class=\"section-title-row\"><h2>Sản phẩm cùng loại</h2></div><div class=\"related-grid\">");
                foreach (var related in relatedProducts)
                {
                    var relatedImage = GetProductImage(related);
                    html.AppendLine($"<a class=\"related-card\" href=\"/Home/Details/{related.ProductId}\"><div class=\"related-image\">{(string.IsNullOrWhiteSpace(relatedImage) ? "<i class=\"fas fa-image\" style=\"font-size: 36px; color: #cfcfcf;\"></i>" : $"<img src=\"{HtmlEncoder.Default.Encode(relatedImage)}\" alt=\"{HtmlEncoder.Default.Encode(related.ProductName)}\" />")}</div><div class=\"related-name\">{HtmlEncoder.Default.Encode(related.ProductName)}</div><div class=\"related-meta\">{HtmlEncoder.Default.Encode(related.Brand)} - {HtmlEncoder.Default.Encode(related.Category)}</div></a>");
                }
                html.AppendLine("</div>");
            }

            html.AppendLine("</div>");
            html.AppendLine(@"<script>
    function changeMainImage(imageSrc) {
        document.getElementById('mainImage').src = imageSrc;
        document.querySelectorAll('.thumbnail').forEach(thumb => {
            thumb.classList.remove('active');
            const img = thumb.querySelector('img');
            if (img && img.getAttribute('src') === imageSrc) {
                thumb.classList.add('active');
            }
        });
    }
    function increaseQty() { const input = document.getElementById('quantity'); input.value = parseInt(input.value) + 1; }
    function decreaseQty() { const input = document.getElementById('quantity'); if (parseInt(input.value) > 1) input.value = parseInt(input.value) - 1; }
    document.querySelector('.btn-wishlist')?.addEventListener('click', function() { this.querySelector('i').classList.toggle('fas'); this.querySelector('i').classList.toggle('far'); });
</script>");

            return new ProductDetailsViewModel { Markup = html.ToString() };
        }
    }
}