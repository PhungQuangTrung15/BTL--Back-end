using Microsoft.AspNetCore.Mvc;
using WebDienThoai.Models;
using WebDienThoai.Models.ViewModels;
using System.Text;
using System.Text.Encodings.Web;

namespace WebDienThoai.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly DienthoaiContext _context;

        public UserController(DienthoaiContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? search = null, string? role = null)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(u =>
                    u.Email.Contains(search) ||
                    u.UserName.Contains(search) ||
                    (u.FullName != null && u.FullName.Contains(search)) ||
                    (u.Phone != null && u.Phone.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(role) && !role.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(u => u.Role == role);
            }

            var users = query.OrderByDescending(u => u.UserId).ToList();

            return View(BuildUserIndexViewModel(users, search, role));
        }

        public IActionResult Edit(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound();

            return View(BuildUserEditViewModel(user));
        }

        [HttpPost]
        public IActionResult Edit(int id, User user)
        {
            if (id != user.UserId)
                return BadRequest();

            var existing = _context.Users.Find(id);
            if (existing == null)
                return NotFound();

            existing.Email = user.Email;
            existing.UserName = user.UserName;
            existing.FullName = user.FullName;
            existing.Phone = user.Phone;
            existing.Address = user.Address;
            existing.Role = user.Role;

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Đã cập nhật thành viên.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Đã xóa thành viên.";
            }

            return RedirectToAction(nameof(Index));
        }

        private static AdminUserIndexViewModel BuildUserIndexViewModel(List<User> users, string? search, string? role)
        {
            var html = new StringBuilder();
            html.AppendLine("<div class=\"page-header\"><div><div class=\"page-title\">Thành viên</div><div class=\"page-subtitle\">Quản lý tài khoản người dùng trong hệ thống</div></div><a href=\"/Admin/Home/Index\" class=\"btn-add\"><i class=\"fas fa-arrow-left\"></i> Quay lại dashboard</a></div>");
            html.AppendLine("<div class=\"summary-grid\"><a class=\"summary-card\" href=\"#\"><div class=\"sc-label\">Tổng thành viên</div><div class=\"sc-value\">" + users.Count + "</div><div class=\"sc-note\">Tất cả người dùng</div></a><a class=\"summary-card\" href=\"#\"><div class=\"sc-label\">Quản trị</div><div class=\"sc-value\">" + users.Count(u => string.Equals(u.Role, "admin", StringComparison.OrdinalIgnoreCase)) + "</div><div class=\"sc-note\">Tài khoản admin</div></a><a class=\"summary-card\" href=\"#\"><div class=\"sc-label\">Khách hàng</div><div class=\"sc-value\">" + users.Count(u => string.Equals(u.Role, "customer", StringComparison.OrdinalIgnoreCase)) + "</div><div class=\"sc-note\">Tài khoản customer</div></a></div>");
            html.AppendLine("<div class=\"panel\"><div class=\"panel-toolbar\"><form class=\"search-box\" method=\"get\" action=\"/Admin/User/Index\"><i class=\"fas fa-search\" style=\"color:#5a5a72\"></i><input type=\"text\" name=\"search\" value=\"" + HtmlEncoder.Default.Encode(search ?? string.Empty) + "\" placeholder=\"Tìm thành viên...\" /></form><div class=\"toolbar-actions\"><a class=\"chip" + (string.IsNullOrWhiteSpace(role) ? " active" : string.Empty) + "\" href=\"/Admin/User/Index\">Tất cả</a><a class=\"chip" + (string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase) ? " active" : string.Empty) + "\" href=\"/Admin/User/Index?role=admin\">Admin</a><a class=\"chip" + (string.Equals(role, "customer", StringComparison.OrdinalIgnoreCase) ? " active" : string.Empty) + "\" href=\"/Admin/User/Index?role=customer\">Customer</a></div></div><table><thead><tr><th>Người dùng</th><th>Email</th><th>SĐT</th><th>Vai trò</th><th>Hành động</th></tr></thead><tbody>");

            if (users.Count > 0)
            {
                foreach (var user in users)
                {
                    html.AppendLine($"<tr><td><div style=\"font-weight:700;color:#fff;\">{HtmlEncoder.Default.Encode(user.FullName ?? string.Empty)}</div><div style=\"color:#9898b0;font-size:12px;\">{HtmlEncoder.Default.Encode(user.UserName ?? string.Empty)}</div></td><td>{HtmlEncoder.Default.Encode(user.Email ?? string.Empty)}</td><td>{HtmlEncoder.Default.Encode(user.Phone ?? string.Empty)}</td><td><span class=\"role {(string.Equals(user.Role, "admin", StringComparison.OrdinalIgnoreCase) ? "admin" : string.Empty)}\">{HtmlEncoder.Default.Encode(user.Role ?? string.Empty)}</span></td><td><div class=\"actions\"><a href=\"/Admin/User/Edit/{user.UserId}\" class=\"btn-action btn-edit\"><i class=\"fas fa-pen\"></i> Sửa</a><a href=\"/Admin/User/Delete/{user.UserId}\" class=\"btn-action btn-delete\" onclick=\"return confirm('Xóa thành viên này?')\"><i class=\"fas fa-trash\"></i> Xóa</a></div></td></tr>");
                }
            }
            else
            {
                html.AppendLine("<tr><td colspan=\"5\"><div class=\"empty-state\"><i class=\"fas fa-users\" style=\"font-size:40px;opacity:.4\"></i><p class=\"mb-0 mt-2\">Chưa có thành viên nào</p></div></td></tr>");
            }

            html.AppendLine("</tbody></table></div>");
            return new AdminUserIndexViewModel { Markup = html.ToString() };
        }

        private static AdminFormMarkupViewModel BuildUserEditViewModel(User user)
        {
            var html = new StringBuilder();
            html.AppendLine("<div class=\"form-shell\"><div class=\"form-title\">Sửa thành viên</div><div class=\"form-sub\">Cập nhật thông tin tài khoản</div><form method=\"post\" action=\"/Admin/User/Edit/" + user.UserId + "\"><input type=\"hidden\" name=\"UserId\" value=\"" + user.UserId + "\" /><div class=\"form-grid\"><div class=\"field\"><label>Email</label><input name=\"Email\" value=\"" + HtmlEncoder.Default.Encode(user.Email ?? string.Empty) + "\" required /></div><div class=\"field\"><label>Tên đăng nhập</label><input name=\"UserName\" value=\"" + HtmlEncoder.Default.Encode(user.UserName ?? string.Empty) + "\" required /></div><div class=\"field\"><label>Họ tên</label><input name=\"FullName\" value=\"" + HtmlEncoder.Default.Encode(user.FullName ?? string.Empty) + "\" /></div><div class=\"field\"><label>Số điện thoại</label><input name=\"Phone\" value=\"" + HtmlEncoder.Default.Encode(user.Phone ?? string.Empty) + "\" /></div><div class=\"field\"><label>Địa chỉ</label><input name=\"Address\" value=\"" + HtmlEncoder.Default.Encode(user.Address ?? string.Empty) + "\" /></div><div class=\"field\"><label>Vai trò</label><select name=\"Role\"><option value=\"customer\"" + (string.Equals(user.Role, "customer", StringComparison.OrdinalIgnoreCase) ? " selected" : string.Empty) + ">customer</option><option value=\"admin\"" + (string.Equals(user.Role, "admin", StringComparison.OrdinalIgnoreCase) ? " selected" : string.Empty) + ">admin</option></select></div></div><div class=\"actions\"><button type=\"submit\" class=\"btn-primary\"><i class=\"fas fa-save\"></i> Lưu thay đổi</button><a href=\"/Admin/User/Index\" class=\"btn-secondary\">Hủy</a></div></form></div>");
            return new AdminFormMarkupViewModel { Markup = html.ToString() };
        }
    }
}