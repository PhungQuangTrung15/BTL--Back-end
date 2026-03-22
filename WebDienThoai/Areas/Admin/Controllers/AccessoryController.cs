using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDienThoai.Models;
using WebDienThoai.Models.ViewModels;
using System.Text;
using System.Text.Encodings.Web;

namespace WebDienThoai.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccessoryController : Controller
    {
        private readonly DienthoaiContext _context;

        public AccessoryController(DienthoaiContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? search = null, int? typeId = null)
        {
            var query = _context.Accessories
                .Include(a => a.AccessoryType)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(a =>
                    a.AccessoryName.Contains(search) ||
                    a.Brand.Contains(search) ||
                    (a.CompatiblePhone != null && a.CompatiblePhone.Contains(search)));
            }

            if (typeId.HasValue)
            {
                query = query.Where(a => a.AccessoryTypeId == typeId.Value);
            }

            var accessories = query
                .OrderByDescending(a => a.AccessoryId)
                .ToList();

            var accessoryTypes = _context.AccessoryTypes.OrderBy(t => t.TypeName).ToList();
            return View(BuildAccessoryIndexViewModel(accessories, accessoryTypes, search, typeId));
        }

        public IActionResult Create()
        {
            return View(BuildAccessoryFormViewModel(new Accessory(), "Thêm phụ kiện", "Nhập thông tin phụ kiện mới vào hệ thống", "Create", null, null));
        }

        [HttpPost]
        public async Task<IActionResult> Create(Accessory accessory, IFormFile? imageFile)
        {
            ModelState.Remove(nameof(Accessory.AccessoryType));

            if (!ModelState.IsValid)
            {
                return View(BuildAccessoryFormViewModel(accessory, "Thêm phụ kiện", "Nhập thông tin phụ kiện mới vào hệ thống", "Create", null, GetModelErrors()));
            }

            accessory.ImagePath = await SaveAccessoryImageAsync(imageFile, accessory.ImagePath);
            accessory.CreatedDate = DateTime.Now;
            _context.Accessories.Add(accessory);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Đã thêm phụ kiện thành công.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var accessory = _context.Accessories.Find(id);
            if (accessory == null)
                return NotFound();

            return View(BuildAccessoryFormViewModel(accessory, "Sửa phụ kiện", "Cập nhật thông tin phụ kiện đã có", "Edit", id, null));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Accessory accessory, IFormFile? imageFile)
        {
            ModelState.Remove(nameof(Accessory.AccessoryType));

            if (id != accessory.AccessoryId)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(BuildAccessoryFormViewModel(accessory, "Sửa phụ kiện", "Cập nhật thông tin phụ kiện đã có", "Edit", id, GetModelErrors()));
            }

            var existing = _context.Accessories.Find(id);
            if (existing == null)
                return NotFound();

            var imagePath = await SaveAccessoryImageAsync(imageFile, accessory.ImagePath);
            existing.AccessoryTypeId = accessory.AccessoryTypeId;
            existing.AccessoryName = accessory.AccessoryName;
            existing.Brand = accessory.Brand;
            existing.CompatiblePhone = accessory.CompatiblePhone;
            existing.Price = accessory.Price;
            existing.SalePrice = accessory.SalePrice;
            existing.Stock = accessory.Stock;
            existing.ImagePath = imagePath;
            existing.Description = accessory.Description;
            if (!existing.CreatedDate.HasValue)
                existing.CreatedDate = DateTime.Now;

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Đã cập nhật phụ kiện thành công.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var accessory = _context.Accessories.Find(id);
            if (accessory != null)
            {
                _context.Accessories.Remove(accessory);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Đã xóa phụ kiện thành công.";
            }

            return RedirectToAction(nameof(Index));
        }

        private IEnumerable<string> GetModelErrors() => ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();

        private async Task<string?> SaveAccessoryImageAsync(IFormFile? imageFile, string? fallbackPath)
        {
            if (imageFile is { Length: > 0 })
            {
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "accessories");
                Directory.CreateDirectory(uploadPath);

                var fileName = Path.GetRandomFileName() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadPath, fileName);
                await using var stream = new FileStream(filePath, FileMode.Create);
                await imageFile.CopyToAsync(stream);
                return $"/images/accessories/{fileName}";
            }

            return string.IsNullOrWhiteSpace(fallbackPath) ? null : fallbackPath;
        }

        private AdminFormMarkupViewModel BuildAccessoryFormViewModel(Accessory model, string title, string subtitle, string actionName, int? id, IEnumerable<string>? errors)
        {
            var types = _context.AccessoryTypes.OrderBy(t => t.TypeName).ToList();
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

            var currentImagePath = model.ImagePath ?? string.Empty;
            html.AppendLine($"<form method=\"post\" enctype=\"multipart/form-data\" action=\"/Admin/Accessory/{actionName}\">{(id.HasValue ? $"<input type=\"hidden\" name=\"AccessoryId\" value=\"{id.Value}\" />" : string.Empty)}");
            html.AppendLine("<div class=\"form-grid\">");
            html.AppendLine("<div class=\"field\"><label>Loại phụ kiện</label><select name=\"AccessoryTypeId\" required><option value=\"\">-- Chọn loại --</option>");
            foreach (var type in types)
            {
                var selected = type.AccessoryTypeId == model.AccessoryTypeId ? " selected" : string.Empty;
                html.AppendLine($"<option value=\"{type.AccessoryTypeId}\"{selected}>{HtmlEncoder.Default.Encode(type.TypeName)}</option>");
            }
            html.AppendLine("</select></div>");
            html.AppendLine("<div class=\"field\"><label>Thương hiệu</label>");
            if (brands.Count > 0)
            {
                html.AppendLine("<select name=\"Brand\" required><option value=\"\">-- Chọn hãng --</option>");
                foreach (var group in new[]
                {
                    new { Title = "Thương hiệu phổ biến", Items = brands.Take(8).ToList() },
                    new { Title = "Thương hiệu khác", Items = brands.Skip(8).ToList() }
                })
                {
                    if (group.Items.Count == 0) continue;

                    html.AppendLine($"<optgroup label=\"{HtmlEncoder.Default.Encode(group.Title)}\">");
                    foreach (var brand in group.Items)
                    {
                        var selected = string.Equals(model.Brand, brand, StringComparison.OrdinalIgnoreCase) ? " selected" : string.Empty;
                        html.AppendLine($"<option value=\"{HtmlEncoder.Default.Encode(brand)}\"{selected}>{HtmlEncoder.Default.Encode(BrandLabelHelper.DisplayLabel(brand))}</option>");
                    }
                    html.AppendLine("</optgroup>");
                }
                html.AppendLine("</select>");
            }
            else
            {
                html.AppendLine($"<input name=\"Brand\" value=\"{HtmlEncoder.Default.Encode(model.Brand ?? string.Empty)}\" required />");
            }
            html.AppendLine("</div>");
            html.AppendLine($"<div class=\"field\"><label>Tên phụ kiện</label><input name=\"AccessoryName\" value=\"{HtmlEncoder.Default.Encode(model.AccessoryName ?? string.Empty)}\" required /></div>");
            html.AppendLine($"<div class=\"field\"><label>Tương thích</label><input name=\"CompatiblePhone\" value=\"{HtmlEncoder.Default.Encode(model.CompatiblePhone ?? string.Empty)}\" /></div>");
            html.AppendLine($"<div class=\"field\"><label>Giá</label><input name=\"Price\" type=\"number\" step=\"1000\" value=\"{model.Price}\" required /></div>");
            html.AppendLine($"<div class=\"field\"><label>Giá khuyến mãi</label><input name=\"SalePrice\" type=\"number\" step=\"1000\" value=\"{(model.SalePrice.HasValue ? model.SalePrice.Value.ToString() : string.Empty)}\" /></div>");
            html.AppendLine($"<div class=\"field\"><label>Tồn kho</label><input name=\"Stock\" type=\"number\" value=\"{model.Stock}\" required /></div>");
            html.AppendLine("<div class=\"field\"><label>Ảnh từ thiết bị</label><input type=\"file\" name=\"imageFile\" accept=\"image/*\" id=\"accessoryImageInput\" /></div>");
            html.AppendLine("</div>");
            html.AppendLine($"<div class=\"field\"><label>Xem trước ảnh</label><div style=\"display:flex; align-items:center; gap:12px; padding:14px; border-radius:12px; background:#1c1c2e; border:1px solid rgba(255,255,255,0.07);\"><img id=\"accessoryImagePreview\" src=\"{HtmlEncoder.Default.Encode(currentImagePath)}\" alt=\"Preview\" style=\"width:88px;height:88px;object-fit:cover;border-radius:12px;{(string.IsNullOrWhiteSpace(currentImagePath) ? "display:none;" : string.Empty)}\" /><div id=\"accessoryImagePlaceholder\" style=\"color:var(--mut);{(string.IsNullOrWhiteSpace(currentImagePath) ? string.Empty : "display:none;")}\"><i class=\"fas fa-image\" style=\"margin-right:6px;\"></i>Chưa có ảnh</div></div></div>");
            html.AppendLine($"<div class=\"field\"><label>Đường dẫn ảnh (tùy chọn)</label><input name=\"ImagePath\" value=\"{HtmlEncoder.Default.Encode(currentImagePath)}\" placeholder=\"/images/accessories/...\" /></div>");
            html.AppendLine($"<div class=\"field\"><label>Mô tả</label><textarea name=\"Description\">{HtmlEncoder.Default.Encode(model.Description ?? string.Empty)}</textarea></div>");
            html.AppendLine("<div class=\"actions\"><button type=\"submit\" class=\"btn-primary\"><i class=\"fas fa-save\"></i> Lưu</button><a href=\"/Admin/Accessory/Index\" class=\"btn-secondary\">Hủy</a></div></form>");
            html.AppendLine("<script>document.getElementById('accessoryImageInput')?.addEventListener('change', function () { const file = this.files && this.files[0]; const preview = document.getElementById('accessoryImagePreview'); const placeholder = document.getElementById('accessoryImagePlaceholder'); if (!file) return; const reader = new FileReader(); reader.onload = function (e) { preview.src = e.target.result; preview.style.display = 'block'; if (placeholder) placeholder.style.display = 'none'; }; reader.readAsDataURL(file); });</script>");
            html.AppendLine("</div>");

            return new AdminFormMarkupViewModel { Markup = html.ToString() };
        }

        private static AdminAccessoryIndexViewModel BuildAccessoryIndexViewModel(List<Accessory> accessories, List<AccessoryType> types, string? search, int? currentTypeId)
        {
            var html = new StringBuilder();
            html.AppendLine("<div class=\"page-header\"><div><div class=\"page-title\">Phụ kiện</div><div class=\"page-subtitle\">Quản lý phụ kiện và nhóm phụ kiện</div></div><a href=\"/Admin/Accessory/Create\" class=\"btn-add\"><i class=\"fas fa-plus\"></i> Thêm phụ kiện</a></div>");
            html.AppendLine("<div class=\"panel\"><div class=\"panel-toolbar\"><form class=\"search-box\" method=\"get\" action=\"/Admin/Accessory/Index\"><i class=\"fas fa-search\" style=\"color:#5a5a72\"></i><input type=\"text\" name=\"search\" value=\"" + HtmlEncoder.Default.Encode(search ?? string.Empty) + "\" placeholder=\"Tìm kiếm phụ kiện...\" /></form><div class=\"toolbar-actions\"><a class=\"chip" + (currentTypeId == null ? " active" : string.Empty) + "\" href=\"/Admin/Accessory/Index\">Tất cả</a>");

            foreach (var type in types.Take(8))
            {
                var active = currentTypeId.HasValue && currentTypeId.Value == type.AccessoryTypeId ? " active" : string.Empty;
                html.AppendLine($"<a class=\"chip{active}\" href=\"/Admin/Accessory/Index?typeId={type.AccessoryTypeId}\">{HtmlEncoder.Default.Encode(type.TypeName)}</a>");
            }
            html.AppendLine("</div></div><table><thead><tr><th>Tên phụ kiện</th><th>Loại</th><th>Thương hiệu</th><th>Giá</th><th>Tồn kho</th><th>Hành động</th></tr></thead><tbody>");

            if (accessories.Count > 0)
            {
                foreach (var accessory in accessories)
                {
                    var stockClass = accessory.Stock <= 0 ? "stock-out" : accessory.Stock < 20 ? "stock-low" : string.Empty;
                    html.AppendLine($"<tr><td><a href=\"/Admin/Accessory/Edit/{accessory.AccessoryId}\" class=\"name text-decoration-none\">{HtmlEncoder.Default.Encode(accessory.AccessoryName)}</a></td><td><a href=\"/Admin/Accessory/Index?typeId={accessory.AccessoryType?.AccessoryTypeId}\" class=\"type-badge text-decoration-none\" style=\"cursor:pointer;\">{HtmlEncoder.Default.Encode(accessory.AccessoryType?.TypeName ?? "Chưa phân loại")}</a></td><td>{HtmlEncoder.Default.Encode(accessory.Brand)}</td><td><span class=\"price\">{(accessory.SalePrice ?? accessory.Price):N0} ₫</span></td><td><span class=\"{stockClass}\">{accessory.Stock}</span></td><td><div class=\"actions\"><a class=\"btn-action btn-edit\" href=\"/Admin/Accessory/Edit/{accessory.AccessoryId}\">Sửa</a><a class=\"btn-action btn-delete\" href=\"/Admin/Accessory/Delete/{accessory.AccessoryId}\" onclick=\"return confirm('Xóa phụ kiện này?')\">Xóa</a></div></td></tr>");
                }
            }
            else
            {
                html.AppendLine("<tr><td colspan=\"6\"><div class=\"empty-state\">Chưa có phụ kiện nào</div></td></tr>");
            }

            html.AppendLine("</tbody></table></div>");
            return new AdminAccessoryIndexViewModel { Markup = html.ToString() };
        }
    }
}
