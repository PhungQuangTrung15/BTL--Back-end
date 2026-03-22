using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDienThoai.Models;
using WebDienThoai.Models.ViewModels;
using System.Text;
using System.Text.Encodings.Web;

namespace WebDienThoai.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrderController : Controller
    {
        private readonly DienthoaiContext _context;

        public OrderController(DienthoaiContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? status = null, string? search = null)
        {
            IQueryable<Order> query = _context.Orders.OrderByDescending(o => o.OrderId);

            if (!string.IsNullOrWhiteSpace(status) && !status.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(o => o.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(o =>
                    o.OrderId.ToString().Contains(search) ||
                    o.ShippingAddress.Contains(search) ||
                    (o.User.FullName != null && o.User.FullName.Contains(search)) ||
                    o.User.UserName.Contains(search));
            }

            return View(BuildOrderIndexViewModel(query.ToList(), status ?? "All", search));
        }

        public IActionResult Details(int id)
        {
            var order = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
                return NotFound();

            return View(BuildOrderDetailsViewModel(order));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            var order = _context.Orders.Find(id);
            if (order != null)
            {
                order.Status = status;
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Đã cập nhật trạng thái đơn hàng.";
            }

            return RedirectToAction(nameof(Index));
        }

        private static AdminOrderIndexViewModel BuildOrderIndexViewModel(List<Order> orders, string currentStatus, string? search)
        {
            var html = new StringBuilder();
            html.AppendLine("<div class=\"page-header\"><div><div class=\"page-title\">Đơn hàng</div><div class=\"page-subtitle\">Theo dõi và cập nhật trạng thái đơn hàng</div></div></div>");
            html.AppendLine("<div class=\"summary-grid\"><a class=\"summary-card\" href=\"/Admin/Order/Index?status=Pending\"><div class=\"sc-label\">Chờ xử lý</div><div class=\"sc-value\">" + orders.Count(o => o.Status == "Pending") + "</div><div class=\"sc-note\">Đơn hàng đang chờ</div></a><a class=\"summary-card\" href=\"/Admin/Order/Index?status=Done\"><div class=\"sc-label\">Hoàn thành</div><div class=\"sc-value\">" + orders.Count(o => o.Status == "Done") + "</div><div class=\"sc-note\">Đơn hàng đã xử lý</div></a><a class=\"summary-card\" href=\"/Admin/Order/Index?status=Cancelled\"><div class=\"sc-label\">Đã hủy</div><div class=\"sc-value\">" + orders.Count(o => o.Status == "Cancelled") + "</div><div class=\"sc-note\">Đơn hàng bị hủy</div></a></div>");
            html.AppendLine("<div class=\"panel\"><div class=\"panel-toolbar\"><form class=\"search-box\" method=\"get\" action=\"/Admin/Order/Index\"><i class=\"fas fa-search\" style=\"color:#5a5a72\"></i><input type=\"text\" name=\"search\" value=\"" + HtmlEncoder.Default.Encode(search ?? string.Empty) + "\" placeholder=\"Tìm theo ID hoặc địa chỉ...\" /></form><div class=\"filter-tabs\"><a class=\"ftab" + (currentStatus == "All" ? " active" : string.Empty) + "\" href=\"/Admin/Order/Index?status=All\">Tất cả</a><a class=\"ftab" + (currentStatus == "Pending" ? " active" : string.Empty) + "\" href=\"/Admin/Order/Index?status=Pending\">Chờ xử lý</a><a class=\"ftab" + (currentStatus == "Done" ? " active" : string.Empty) + "\" href=\"/Admin/Order/Index?status=Done\">Hoàn thành</a><a class=\"ftab" + (currentStatus == "Cancelled" ? " active" : string.Empty) + "\" href=\"/Admin/Order/Index?status=Cancelled\">Đã hủy</a></div></div><table><thead><tr><th>Mã đơn</th><th>Tổng tiền</th><th>Trạng thái</th><th>Địa chỉ giao hàng</th><th>Hành động</th></tr></thead><tbody>");

            if (orders.Count > 0)
            {
                foreach (var o in orders)
                {
                    var sc = o.Status == "Pending" ? "status-pending" : o.Status == "Done" ? "status-done" : "status-cancel";
                    var sl = o.Status == "Pending" ? "Chờ xử lý" : o.Status == "Done" ? "Hoàn thành" : o.Status == "Cancelled" ? "Đã hủy" : o.Status;
                    html.AppendLine($"<tr><td><span class=\"order-id\">#<span>{o.OrderId}</span></span></td><td><span class=\"amount\">{o.TotalAmount:N0} ₫</span></td><td><span class=\"status-badge {sc}\"><span class=\"dot\"></span>{HtmlEncoder.Default.Encode(sl)}</span></td><td><span class=\"address\" title=\"{HtmlEncoder.Default.Encode(o.ShippingAddress)}\">{HtmlEncoder.Default.Encode(o.ShippingAddress)}</span></td><td><div class=\"actions\"><a class=\"btn-action btn-view\" href=\"/Admin/Order/Details/{o.OrderId}\">Xem</a><form action=\"/Admin/Order/UpdateStatus\" method=\"post\" style=\"display:inline;\"><input type=\"hidden\" name=\"id\" value=\"{o.OrderId}\" /><input type=\"hidden\" name=\"status\" value=\"Done\" /><button type=\"submit\" class=\"btn-action btn-done\"><i class=\"fas fa-check\"></i> Hoàn thành</button></form><form action=\"/Admin/Order/UpdateStatus\" method=\"post\" style=\"display:inline;\"><input type=\"hidden\" name=\"id\" value=\"{o.OrderId}\" /><input type=\"hidden\" name=\"status\" value=\"Cancelled\" /><button type=\"submit\" class=\"btn-action btn-cancel\" onclick=\"return confirm('Hủy đơn hàng này?')\"><i class=\"fas fa-times\"></i> Hủy</button></form></div></td></tr>");
                }
            }
            else
            {
                html.AppendLine("<tr><td colspan=\"5\"><div class=\"empty-state\"><i class=\"fas fa-box-open\" style=\"font-size:40px;opacity:.4\"></i><p class=\"mb-0 mt-2\">Chưa có đơn hàng nào</p></div></td></tr>");
            }

            html.AppendLine("</tbody></table></div>");
            return new AdminOrderIndexViewModel { Markup = html.ToString() };
        }

        private static AdminOrderDetailsViewModel BuildOrderDetailsViewModel(Order order)
        {
            var html = new StringBuilder();
            html.AppendLine("<div class=\"detail-shell\">");
            html.AppendLine($"<div class=\"head\"><div><h1 class=\"title\">Chi tiết đơn hàng #{order.OrderId}</h1><div class=\"subtitle\">Xem đầy đủ thông tin đơn hàng và sản phẩm</div></div><a href=\"/Admin/Order/Index\" class=\"btn-back\"><i class=\"fas fa-arrow-left\"></i> Quay lại</a></div>");
            html.AppendLine("<div class=\"card\"><div class=\"card-head\">Thông tin đơn hàng</div><div class=\"card-body\"><div class=\"grid\">");
            html.AppendLine($"<div class=\"field\"><div class=\"label\">Khách hàng</div><div class=\"value\">{HtmlEncoder.Default.Encode(order.User?.FullName ?? order.User?.UserName ?? string.Empty)}</div></div>");
            html.AppendLine($"<div class=\"field\"><div class=\"label\">Trạng thái</div><div class=\"value\"><span class=\"badge\">{HtmlEncoder.Default.Encode(order.Status)}</span></div></div>");
            html.AppendLine($"<div class=\"field\"><div class=\"label\">Địa chỉ giao hàng</div><div class=\"value\">{HtmlEncoder.Default.Encode(order.ShippingAddress ?? string.Empty)}</div></div>");
            html.AppendLine($"<div class=\"field\"><div class=\"label\">Thanh toán</div><div class=\"value\">{HtmlEncoder.Default.Encode(order.PaymentMethod ?? "COD")}</div></div>");
            html.AppendLine($"<div class=\"field\"><div class=\"label\">Ngày tạo</div><div class=\"value\">{order.CreatedAt.ToString("dd/MM/yyyy HH:mm")}</div></div>");
            html.AppendLine($"<div class=\"field\"><div class=\"label\">Tổng tiền</div><div class=\"value\">{order.TotalAmount:N0} ₫</div></div>");
            html.AppendLine("</div></div></div>");

            html.AppendLine("<div class=\"card\"><div class=\"card-head\">Sản phẩm trong đơn</div><div class=\"card-body\"><table><thead><tr><th>Sản phẩm</th><th>Số lượng</th><th>Đơn giá</th><th>Thành tiền</th></tr></thead><tbody>");
            foreach (var item in order.OrderItems)
            {
                html.AppendLine($"<tr><td>{HtmlEncoder.Default.Encode(item.Product?.ProductName ?? string.Empty)}</td><td>{item.Quantity}</td><td>{item.UnitPrice:N0} ₫</td><td>{(item.UnitPrice * item.Quantity):N0} ₫</td></tr>");
            }
            html.AppendLine("</tbody></table></div></div></div>");

            return new AdminOrderDetailsViewModel { Markup = html.ToString() };
        }
    }
}