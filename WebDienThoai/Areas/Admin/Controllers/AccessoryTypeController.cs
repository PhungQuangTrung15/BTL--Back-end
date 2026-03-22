using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDienThoai.Models;
using WebDienThoai.Models.ViewModels;
using System.Text;
using System.Text.Encodings.Web;

namespace WebDienThoai.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccessoryTypeController : Controller
    {
        private readonly DienthoaiContext _context;

        public AccessoryTypeController(DienthoaiContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? search = null)
        {
            var query = _context.AccessoryTypes
                .Include(t => t.Accessories)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(t =>
                    t.TypeName.Contains(search) ||
                    (t.Icon != null && t.Icon.Contains(search)) ||
                    (t.Description != null && t.Description.Contains(search)));
            }

            var types = query.OrderBy(t => t.TypeName).ToList();

            return View(BuildAccessoryTypeIndexViewModel(types, search));
        }

        public IActionResult Create()
        {
            return View(BuildAccessoryTypeFormViewModel(null, "Thêm loại phụ kiện", "Tạo nhóm phụ kiện mới cho hệ thống", "Create"));
        }

        [HttpPost]
        public IActionResult Create(AccessoryType accessoryType)
        {
            if (!ModelState.IsValid)
                return View(BuildAccessoryTypeFormViewModel(accessoryType, "Thêm loại phụ kiện", "Tạo nhóm phụ kiện mới cho hệ thống", "Create"));

            _context.AccessoryTypes.Add(accessoryType);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Đã thêm loại phụ kiện.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var accessoryType = _context.AccessoryTypes.Find(id);
            if (accessoryType == null)
                return NotFound();

            return View(BuildAccessoryTypeFormViewModel(accessoryType, "Sửa loại phụ kiện", "Cập nhật thông tin nhóm phụ kiện", "Edit", id));
        }

        [HttpPost]
        public IActionResult Edit(int id, AccessoryType accessoryType)
        {
            if (id != accessoryType.AccessoryTypeId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(BuildAccessoryTypeFormViewModel(accessoryType, "Sửa loại phụ kiện", "Cập nhật thông tin nhóm phụ kiện", "Edit", id));

            var existing = _context.AccessoryTypes.Find(id);
            if (existing == null)
                return NotFound();

            existing.TypeName = accessoryType.TypeName;
            existing.Icon = accessoryType.Icon;
            existing.Description = accessoryType.Description;

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Đã cập nhật loại phụ kiện.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var accessoryType = _context.AccessoryTypes.Find(id);
            if (accessoryType != null)
            {
                var inUse = _context.Accessories.Any(a => a.AccessoryTypeId == id);
                if (inUse)
                {
                    TempData["ErrorMessage"] = "Không thể xóa vì loại phụ kiện đang được sử dụng.";
                    return RedirectToAction(nameof(Index));
                }

                _context.AccessoryTypes.Remove(accessoryType);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Đã xóa loại phụ kiện.";
            }

            return RedirectToAction(nameof(Index));
        }

        private static AdminAccessoryTypeIndexViewModel BuildAccessoryTypeIndexViewModel(List<AccessoryType> types, string? search)
        {
            var html = new StringBuilder();
            html.AppendLine("<div class=\"page-header\"><div><div class=\"page-title\">Loại phụ kiện</div><div class=\"page-subtitle\">Quản lý nhóm và phân loại phụ kiện</div></div><a href=\"/Admin/AccessoryType/Create\" class=\"btn-add\"><i class=\"fas fa-plus\"></i> Thêm loại</a></div>");
            html.AppendLine("<div class=\"panel\"><div class=\"panel-toolbar\"><form class=\"search-box\" method=\"get\" action=\"/Admin/AccessoryType/Index\"><i class=\"fas fa-search\" style=\"color:#5a5a72\"></i><input type=\"text\" name=\"search\" value=\"" + HtmlEncoder.Default.Encode(search ?? string.Empty) + "\" placeholder=\"Tìm kiếm loại phụ kiện...\" /></form><div class=\"toolbar-actions\"><a class=\"chip" + (string.IsNullOrWhiteSpace(search) ? " active" : string.Empty) + "\" href=\"/Admin/AccessoryType/Index\">Tất cả</a></div></div><table><thead><tr><th>Tên loại</th><th>Icon</th><th>Mô tả</th><th>Số phụ kiện</th><th>Hành động</th></tr></thead><tbody>");

            if (types.Count > 0)
            {
                foreach (var type in types)
                {
                    html.AppendLine($"<tr><td><a class=\"type-link\" href=\"/Admin/AccessoryType/Edit/{type.AccessoryTypeId}\"><span class=\"type-chip\">{HtmlEncoder.Default.Encode(type.TypeName)}</span></a></td><td class=\"muted\">{HtmlEncoder.Default.Encode(type.Icon)}</td><td class=\"muted\">{HtmlEncoder.Default.Encode(type.Description)}</td><td>{(type.Accessories?.Count ?? 0)}</td><td><div class=\"actions\"><a href=\"/Admin/AccessoryType/Edit/{type.AccessoryTypeId}\" class=\"btn-action btn-edit\"><i class=\"fas fa-pen\"></i> Sửa</a><a href=\"/Admin/AccessoryType/Delete/{type.AccessoryTypeId}\" class=\"btn-action btn-delete\" onclick=\"return confirm('Xóa loại phụ kiện này?')\"><i class=\"fas fa-trash\"></i> Xóa</a></div></td></tr>");
                }
            }
            else
            {
                html.AppendLine("<tr><td colspan=\"5\"><div class=\"empty-state\"><i class=\"fas fa-tags\" style=\"font-size:40px;opacity:.4\"></i><p class=\"mb-0 mt-2\">Chưa có loại phụ kiện nào</p></div></td></tr>");
            }

            html.AppendLine("</tbody></table></div>");
            return new AdminAccessoryTypeIndexViewModel { Markup = html.ToString() };
        }

        private static AdminFormMarkupViewModel BuildAccessoryTypeFormViewModel(AccessoryType? model, string title, string subtitle, string actionName, int? id = null)
        {
            var html = new StringBuilder();
            html.AppendLine("<div class=\"form-shell\">");
            html.AppendLine($"<div class=\"form-title\">{HtmlEncoder.Default.Encode(title)}</div><div class=\"form-sub\">{HtmlEncoder.Default.Encode(subtitle)}</div>");
            var formAction = id.HasValue ? $"/Admin/AccessoryType/{actionName}/{id.Value}" : $"/Admin/AccessoryType/{actionName}";
            html.AppendLine($"<form method=\"post\" action=\"{formAction}\">");
            if (id.HasValue)
            {
                html.AppendLine($"<input type=\"hidden\" name=\"AccessoryTypeId\" value=\"{id.Value}\" />");
            }
            html.AppendLine($"<div class=\"field\"><label>Tên loại</label><input name=\"TypeName\" value=\"{HtmlEncoder.Default.Encode(model?.TypeName ?? string.Empty)}\" required /></div>");
            html.AppendLine($"<div class=\"field\"><label>Icon Font Awesome</label><input name=\"Icon\" value=\"{HtmlEncoder.Default.Encode(model?.Icon ?? string.Empty)}\" placeholder=\"fas fa-plug\" /></div>");
            html.AppendLine($"<div class=\"field\"><label>Mô tả</label><textarea name=\"Description\">{HtmlEncoder.Default.Encode(model?.Description ?? string.Empty)}</textarea></div>");
            html.AppendLine("<div class=\"actions\"><button type=\"submit\" class=\"btn-primary\"><i class=\"fas fa-save\"></i> Lưu</button><a href=\"/Admin/AccessoryType/Index\" class=\"btn-secondary\">Hủy</a></div></form></div>");
            return new AdminFormMarkupViewModel { Markup = html.ToString() };
        }
    }
}
