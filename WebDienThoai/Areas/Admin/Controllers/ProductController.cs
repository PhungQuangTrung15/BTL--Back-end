using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDienThoai.Models;
using WebDienThoai.Models.ViewModels;
using System.Text;
using System.Text.Encodings.Web;

namespace WebDienThoai.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly DienthoaiContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductController(DienthoaiContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index(string? search = null, string? category = null)
        {
            var query = _context.Products
                .Include(x => x.ProductImages)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(p =>
                    p.ProductName.Contains(search) ||
                    p.Brand.Contains(search) ||
                    p.Category.Contains(search) ||
                    (p.Compatible != null && p.Compatible.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(category) && !category.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                var availableCategories = _context.Products
                    .Select(p => p.Category)
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .ToList();

                var resolvedCategory = CategoryLabelHelper.ResolveStoredValue(category, availableCategories);
                query = query.AsEnumerable()
                    .Where(p => string.Equals(CategoryLabelHelper.Normalize(p.Category), CategoryLabelHelper.Normalize(resolvedCategory), StringComparison.OrdinalIgnoreCase))
                    .AsQueryable();
            }

            var categories = _context.Products
                .Select(p => p.Category)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .AsEnumerable()
                .Select(CategoryLabelHelper.Normalize)
                .Concat(new[]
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
                })
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();

            return View(BuildAdminProductIndexViewModel(query.OrderByDescending(x => x.ProductId).ToList(), categories, search, category));
        }

        public IActionResult Create()
        {
            return View(BuildProductFormViewModel(new Product(), "Thêm sản phẩm", "Tạo sản phẩm mới trong hệ thống", "Create", null, null));
        }

        [HttpPost]
        public IActionResult Create(Product p)
        {
            if (!ModelState.IsValid)
            {
                return View(BuildProductFormViewModel(p, "Thêm sản phẩm", "Tạo sản phẩm mới trong hệ thống", "Create", null, GetModelErrors()));
            }

            _context.Products.Add(p);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Đã thêm sản phẩm mới.";
            return RedirectToAction(nameof(Index));
        }

        private void LoadFormData()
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

            ViewBag.Categories = _context.Products
                .Select(p => p.Category)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .AsEnumerable()
                .Select(CategoryLabelHelper.Normalize)
                .Concat(fixedCategories)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();

            ViewBag.Brands = _context.Products
                .Select(p => p.Brand)
                .Where(b => !string.IsNullOrWhiteSpace(b))
                .AsEnumerable()
                .Select(BrandLabelHelper.Normalize)
                .Where(BrandLabelHelper.IsPhoneBrand)
                .Concat(BrandLabelHelper.GetPhoneBrands())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(b => b)
                .ToList();
        }

        private static AdminProductIndexViewModel BuildAdminProductIndexViewModel(List<Product> products, List<string> categories, string? search, string? currentCategory)
        {
            var html = new StringBuilder();
            html.AppendLine("<div class=\"page-header\"><div><div class=\"page-title\">Tất cả sản phẩm</div><div class=\"page-subtitle\">Quản lý toàn bộ sản phẩm trong hệ thống</div></div><a href=\"/Admin/Product/Create\" class=\"btn-add\"><i class=\"fas fa-plus\"></i> Thêm sản phẩm</a></div>");
            html.AppendLine("<div class=\"summary-grid\"><a class=\"summary-card\" href=\"/Admin/Product/Index\"><div class=\"sc-label\">Sản phẩm</div><div class=\"sc-value\">" + products.Count + "</div><div class=\"sc-note\">Tổng số sản phẩm</div></a><a class=\"summary-card\" href=\"/Admin/Accessory/Index\"><div class=\"sc-label\">Thương hiệu</div><div class=\"sc-value\">" + products.Select(p => p.Brand).Distinct().Count() + "</div><div class=\"sc-note\">Số thương hiệu đang dùng</div></a><a class=\"summary-card\" href=\"/Admin/AccessoryType/Index\"><div class=\"sc-label\">Danh mục</div><div class=\"sc-value\">" + products.Select(p => p.Category).Distinct().Count() + "</div><div class=\"sc-note\">Số danh mục sản phẩm</div></a></div>");
            html.AppendLine("<div class=\"panel\"><div class=\"panel-toolbar\"><form class=\"search-box\" method=\"get\" action=\"/Admin/Product/Index\"><i class=\"fas fa-search\" style=\"color:#5a5a72\"></i><input type=\"text\" name=\"search\" value=\"" + HtmlEncoder.Default.Encode(search ?? string.Empty) + "\" placeholder=\"Tìm kiếm sản phẩm...\" /></form><div class=\"chip-row\"><a class=\"chip" + (string.IsNullOrWhiteSpace(currentCategory) ? " active" : string.Empty) + "\" href=\"/Admin/Product/Index\">Tất cả</a>");
            foreach (var category in categories.Take(8))
            {
                var active = string.Equals(currentCategory, category, StringComparison.OrdinalIgnoreCase) ? " active" : string.Empty;
                html.AppendLine($"<a class=\"chip{active}\" href=\"/Admin/Product/Index?category={Uri.EscapeDataString(category)}\">{HtmlEncoder.Default.Encode(CategoryLabelHelper.DisplayLabel(category))}</a>");
            }
            html.AppendLine("</div></div><table><thead><tr><th>Tên sản phẩm</th><th>Hãng</th><th>Danh mục</th><th>Giá</th><th>Tồn kho</th><th>Hành động</th></tr></thead><tbody>");

            if (products.Count > 0)
            {
                foreach (var p in products)
                {
                    html.AppendLine($"<tr><td><a href=\"/Admin/Product/Edit/{p.ProductId}\" class=\"product-name text-decoration-none\">{HtmlEncoder.Default.Encode(p.ProductName)}</a><div style=\"font-size:12px;color:#9898b0; margin-top:4px;\"><a href=\"/Admin/Product/Edit/{p.ProductId}\" class=\"text-decoration-none\" style=\"color:#4facfe;\">Mở chi tiết</a></div></td><td><span class=\"brand-badge\">{HtmlEncoder.Default.Encode(p.Brand)}</span></td><td><span class=\"category-badge\">{HtmlEncoder.Default.Encode(CategoryLabelHelper.DisplayLabel(p.Category))}</span></td><td><span class=\"price\">{(p.SalePrice ?? p.Price):N0} ₫</span></td><td><span class=\"stock\"><span class=\"stock-dot {(p.Stock > 10 ? "ok" : p.Stock > 0 ? "low" : "out")}\"></span>{p.Stock}</span></td><td><div class=\"actions\"><a href=\"/Admin/Product/Edit/{p.ProductId}\" class=\"btn-action btn-edit\"><i class=\"fas fa-pen\"></i> Sửa</a><a href=\"/Admin/Product/Delete/{p.ProductId}\" class=\"btn-action btn-delete\" onclick=\"return confirm('Bạn có chắc chắn muốn xóa sản phẩm này?')\"><i class=\"fas fa-trash\"></i> Xóa</a></div></td></tr>");
                }
            }
            else
            {
                html.AppendLine("<tr><td colspan=\"6\"><div class=\"empty-state\"><i class=\"fas fa-box-open\" style=\"font-size:40px;opacity:.4\"></i><p class=\"mb-0 mt-2\">Chưa có sản phẩm nào</p></div></td></tr>");
            }

            html.AppendLine("</tbody></table></div>");
            return new AdminProductIndexViewModel { Markup = html.ToString() };
        }

        public IActionResult Edit(int id)
        {
            var p = _context.Products
                .Include(x => x.ProductImages)
                .FirstOrDefault(x => x.ProductId == id);
            if (p == null)
            {
                return NotFound();
            }
            return View(BuildProductFormViewModel(p, "Sửa sản phẩm", "Cập nhật thông tin sản phẩm", "Edit", id, null));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Product p, List<IFormFile>? images)
        {
            if (id != p.ProductId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(BuildProductFormViewModel(p, "Sửa sản phẩm", "Cập nhật thông tin sản phẩm", "Edit", id, GetModelErrors()));
            }

            var existingProduct = _context.Products
                .Include(x => x.ProductImages)
                .FirstOrDefault(x => x.ProductId == id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            existingProduct.ProductName = p.ProductName;
            existingProduct.Brand = p.Brand;
            existingProduct.Category = p.Category;
            existingProduct.Price = p.Price;
            existingProduct.SalePrice = p.SalePrice;
            existingProduct.Stock = p.Stock;
            existingProduct.Compatible = p.Compatible;
            existingProduct.ImagePath = p.ImagePath;

            // Xử lý upload ảnh mới
            if (images != null && images.Count > 0)
            {
                foreach (var file in images)
                {
                    if (file.Length > 0)
                    {
                        var fileName = Path.GetRandomFileName() + Path.GetExtension(file.FileName);
                        var uploadPath = Path.Combine(_environment.WebRootPath, "images", "products");

                        if (!Directory.Exists(uploadPath))
                            Directory.CreateDirectory(uploadPath);

                        var filePath = Path.Combine(uploadPath, fileName);
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        var productImage = new ProductImage
                        {
                            ProductId = existingProduct.ProductId,
                            ImagePath = $"/images/products/{fileName}",
                            IsMain = false,
                            DisplayOrder = (existingProduct.ProductImages?.Count ?? 0) + 1
                        };

                        existingProduct.ProductImages.Add(productImage);

                        if (string.IsNullOrWhiteSpace(existingProduct.ImagePath))
                        {
                            existingProduct.ImagePath = productImage.ImagePath;
                        }
                    }
                }
            }

            _context.Products.Update(existingProduct);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Đã cập nhật sản phẩm.";

            return RedirectToAction(nameof(Index));
        }

        private IEnumerable<string> GetModelErrors() => ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();

        private AdminFormMarkupViewModel BuildProductFormViewModel(Product model, string title, string subtitle, string actionName, int? id, IEnumerable<string>? errors)
        {
            var categories = _context.Products
                .Select(p => p.Category)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .AsEnumerable()
                .Select(CategoryLabelHelper.Normalize)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();

            var brands = _context.Products
                .Select(p => p.Brand)
                .Where(b => !string.IsNullOrWhiteSpace(b))
                .AsEnumerable()
                .Select(BrandLabelHelper.Normalize)
                .Where(BrandLabelHelper.IsPhoneBrand)
                .Concat(BrandLabelHelper.GetPhoneBrands())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(b => b)
                .ToList();

            var mainImagePath = model.ImagePath
                ?? model.ProductImages
                    .OrderByDescending(x => x.IsMain)
                    .ThenBy(x => x.DisplayOrder)
                    .Select(x => x.ImagePath)
                    .FirstOrDefault()
                ?? string.Empty;

            var html = new StringBuilder();
            html.AppendLine("<div class=\"form-shell\">");
            html.AppendLine($"<div class=\"form-title\">{HtmlEncoder.Default.Encode(title)}</div><div class=\"form-sub\">{HtmlEncoder.Default.Encode(subtitle)}</div>");

            if (errors != null && errors.Any())
            {
                html.AppendLine("<div class=\"alert alert-danger\" style=\"margin-bottom:16px;\"><strong>Lỗi:</strong><ul style=\"margin:8px 0 0;\">");
                foreach (var error in errors)
                {
                    html.AppendLine($"<li>{HtmlEncoder.Default.Encode(error)}</li>");
                }
                html.AppendLine("</ul></div>");
            }

            var formAction = id.HasValue ? $"/Admin/Product/{actionName}/{id.Value}" : $"/Admin/Product/{actionName}";
            html.AppendLine($"<form method=\"post\" enctype=\"multipart/form-data\" action=\"{formAction}\">");
            if (id.HasValue)
            {
                html.AppendLine($"<input type=\"hidden\" name=\"ProductId\" value=\"{id.Value}\" />");
                html.AppendLine($"<input type=\"hidden\" name=\"productId\" value=\"{id.Value}\" />");
            }
            html.AppendLine("<div class=\"form-grid\">");
            html.AppendLine($"<div class=\"field\"><label>Tên sản phẩm</label><input name=\"ProductName\" required value=\"{HtmlEncoder.Default.Encode(model.ProductName ?? string.Empty)}\" /></div>");

            html.AppendLine("<div class=\"field\"><label>Hãng</label>");
            if (brands.Count > 0)
            {
                html.AppendLine("<select name=\"Brand\" required><option value=\"\">-- Chọn hãng --</option>");
                foreach (var brand in brands)
                {
                    var selected = string.Equals(model.Brand, brand, StringComparison.OrdinalIgnoreCase) ? " selected" : string.Empty;
                    html.AppendLine($"<option value=\"{HtmlEncoder.Default.Encode(brand)}\"{selected}>{HtmlEncoder.Default.Encode(BrandLabelHelper.DisplayLabel(brand))}</option>");
                }
                html.AppendLine("</select>");
            }
            else
            {
                html.AppendLine($"<input name=\"Brand\" required value=\"{HtmlEncoder.Default.Encode(model.Brand ?? string.Empty)}\" />");
            }
            html.AppendLine("</div>");

            html.AppendLine("<div class=\"field\"><label>Danh mục</label>");
            if (categories.Count > 0)
            {
                html.AppendLine("<select name=\"Category\" required><option value=\"\">-- Chọn danh mục --</option>");
                foreach (var category in categories)
                {
                    var selected = string.Equals(model.Category, category, StringComparison.OrdinalIgnoreCase) ? " selected" : string.Empty;
                    html.AppendLine($"<option value=\"{HtmlEncoder.Default.Encode(category)}\"{selected}>{HtmlEncoder.Default.Encode(CategoryLabelHelper.DisplayLabel(category))}</option>");
                }
                html.AppendLine("</select>");
            }
            else
            {
                html.AppendLine($"<input name=\"Category\" required value=\"{HtmlEncoder.Default.Encode(model.Category ?? string.Empty)}\" />");
            }
            html.AppendLine("</div>");

            html.AppendLine($"<div class=\"field\"><label>Tương thích</label><input name=\"Compatible\" value=\"{HtmlEncoder.Default.Encode(model.Compatible ?? string.Empty)}\" placeholder=\"Ví dụ: iOS 17, Android 14\" /></div>");
            html.AppendLine($"<div class=\"field\"><label>Giá</label><input name=\"Price\" type=\"number\" step=\"1000\" required value=\"{model.Price}\" /></div>");
            html.AppendLine($"<div class=\"field\"><label>Giá khuyến mãi</label><input name=\"SalePrice\" type=\"number\" step=\"1000\" value=\"{(model.SalePrice.HasValue ? model.SalePrice.Value.ToString() : string.Empty)}\" /></div>");
            html.AppendLine($"<div class=\"field\"><label>Tồn kho</label><input name=\"Stock\" type=\"number\" required value=\"{model.Stock}\" /></div>");
            html.AppendLine("<div class=\"field\"><label>Ảnh mới</label><input type=\"file\" name=\"images\" accept=\"image/*\" multiple id=\"productImageInput\" /></div>");
            html.AppendLine("</div>");

            html.AppendLine("<div class=\"field\"><label>Ảnh chính hiện tại</label>");
            html.AppendLine("<div class=\"image-preview-wrap\">");
            if (!string.IsNullOrWhiteSpace(mainImagePath))
            {
                html.AppendLine($"<img id=\"productImagePreview\" src=\"{HtmlEncoder.Default.Encode(mainImagePath)}\" alt=\"Preview\" />");
                html.AppendLine("<div id=\"productImagePlaceholder\" class=\"thumb-placeholder\" style=\"display:none;\"><i class=\"fas fa-image\" style=\"margin-right:6px;\"></i>Chưa có ảnh</div>");
            }
            else
            {
                html.AppendLine("<img id=\"productImagePreview\" src=\"\" alt=\"Preview\" style=\"display:none;\" />");
                html.AppendLine("<div id=\"productImagePlaceholder\" class=\"thumb-placeholder\"><i class=\"fas fa-image\" style=\"margin-right:6px;\"></i>Chưa có ảnh</div>");
            }
            html.AppendLine("</div></div>");

            html.AppendLine($"<div class=\"field\"><label>Đường dẫn ảnh chính</label><input name=\"ImagePath\" value=\"{HtmlEncoder.Default.Encode(mainImagePath)}\" placeholder=\"/images/products/...\" /></div>");

            html.AppendLine("<div class=\"field\" style=\"grid-column: 1 / -1;\"><label>Ảnh hiện có</label>");
            if (model.ProductImages != null && model.ProductImages.Any())
            {
                html.AppendLine("<div style=\"display:grid;grid-template-columns:repeat(auto-fit,minmax(160px,1fr));gap:12px;\">");
                foreach (var image in model.ProductImages.OrderByDescending(x => x.IsMain).ThenBy(x => x.DisplayOrder))
                {
                    var isMain = image.IsMain || string.Equals(image.ImagePath, mainImagePath, StringComparison.OrdinalIgnoreCase);
                    html.AppendLine("<div style=\"padding:12px;border-radius:12px;background:#1c1c2e;border:1px solid rgba(255,255,255,0.07);\">");
                    html.AppendLine($"<img src=\"{HtmlEncoder.Default.Encode(image.ImagePath)}\" alt=\"Product image\" style=\"width:100%;height:120px;object-fit:cover;border-radius:10px;\" />");
                    html.AppendLine("<div style=\"display:flex;justify-content:space-between;align-items:center;gap:8px;margin-top:10px;\">");
                    html.AppendLine($"<span style=\"font-size:12px;color:{(isMain ? "#8bffb2" : "var(--mut)")};font-weight:700;\">{(isMain ? "Ảnh chính" : "Ảnh phụ")}</span>");
                    html.AppendLine("<div style=\"display:flex;gap:8px;\">");
                    if (!isMain)
                    {
                        html.AppendLine($"<button type=\"submit\" formaction=\"/Admin/Product/SetMainImage\" formmethod=\"post\" name=\"imageId\" value=\"{image.ProductImageId}\" style=\"border:0;border-radius:8px;padding:8px 10px;background:#1f2a44;color:#fff;font-size:12px;\">Đặt chính</button>");
                    }
                    html.AppendLine($"<button type=\"submit\" formaction=\"/Admin/Product/DeleteImage\" formmethod=\"post\" name=\"imageId\" value=\"{image.ProductImageId}\" onclick=\"return confirm('Xóa ảnh này?')\" style=\"border:0;border-radius:8px;padding:8px 10px;background:#3b1f28;color:#fff;font-size:12px;\">Xóa</button>");
                    html.AppendLine("</div></div></div>");
                }
                html.AppendLine("</div>");
            }
            else
            {
                html.AppendLine("<div class=\"thumb-placeholder\">Chưa có ảnh nào</div>");
            }
            html.AppendLine("</div>");

            html.AppendLine("<div class=\"actions\"><button type=\"submit\" class=\"btn-primary\"><i class=\"fas fa-save\"></i> Lưu sản phẩm</button><a href=\"/Admin/Product/Index\" class=\"btn-secondary\">Hủy</a></div></form>");
            html.AppendLine("<script>document.getElementById('productImageInput')?.addEventListener('change', function () { const file = this.files && this.files[0]; const preview = document.getElementById('productImagePreview'); const placeholder = document.getElementById('productImagePlaceholder'); if (!file) return; const reader = new FileReader(); reader.onload = function (e) { if (preview) { preview.src = e.target.result; preview.style.display = 'block'; } if (placeholder) placeholder.style.display = 'none'; }; reader.readAsDataURL(file); });</script>");
            html.AppendLine("</div>");

            return new AdminFormMarkupViewModel { Markup = html.ToString() };
        }

        [HttpPost]
        public IActionResult DeleteImage(int productId, int imageId)
        {
            var product = _context.Products
                .Include(x => x.ProductImages)
                .FirstOrDefault(x => x.ProductId == productId);

            var image = _context.ProductImages.Find(imageId);
            if (image != null && image.ProductId == productId)
            {
                // Xóa file vật lý
                var filePath = Path.Combine(_environment.WebRootPath, image.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _context.ProductImages.Remove(image);

                if (product != null && string.Equals(product.ImagePath, image.ImagePath, StringComparison.OrdinalIgnoreCase))
                {
                    var replacement = product.ProductImages
                        .Where(x => x.ProductImageId != imageId)
                        .OrderByDescending(x => x.IsMain)
                        .ThenBy(x => x.DisplayOrder)
                        .FirstOrDefault();

                    product.ImagePath = replacement?.ImagePath;
                    if (replacement != null)
                    {
                        replacement.IsMain = true;
                    }
                }

                _context.SaveChanges();
            }

            return RedirectToAction("Edit", new { id = productId });
        }

        [HttpPost]
        public IActionResult SetMainImage(int productId, int imageId)
        {
            var product = _context.Products
                .Include(x => x.ProductImages)
                .FirstOrDefault(x => x.ProductId == productId);

            if (product != null)
            {
                // Bỏ chọn ảnh chính hiện tại
                var currentMain = product.ProductImages.FirstOrDefault(x => x.IsMain);
                if (currentMain != null)
                    currentMain.IsMain = false;

                // Đặt ảnh chính mới
                var newMain = product.ProductImages.FirstOrDefault(x => x.ProductImageId == imageId);
                if (newMain != null)
                {
                    newMain.IsMain = true;
                    product.ImagePath = newMain.ImagePath;
                }

                _context.SaveChanges();
            }

            return RedirectToAction("Edit", new { id = productId });
        }

        public IActionResult Delete(int id)
        {
            var p = _context.Products
                .Include(x => x.ProductImages)
                .FirstOrDefault(x => x.ProductId == id);
            if (p != null)
            {
                // Xóa tất cả ảnh sản phẩm
                foreach (var image in p.ProductImages)
                {
                    var filePath = Path.Combine(_environment.WebRootPath, image.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.Products.Remove(p);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Đã xóa sản phẩm.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
