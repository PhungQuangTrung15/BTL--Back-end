using Microsoft.AspNetCore.Mvc;
using WebDienThoai.Models;
using WebDienThoai.Models.ViewModels;
using System.Text;
using System.Text.Encodings.Web;

namespace WebDienThoai.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        private readonly DienthoaiContext _context;

        public HomeController(DienthoaiContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(BuildAdminHomeViewModel());
        }

        private AdminHomeViewModel BuildAdminHomeViewModel()
        {
            var totalProducts = _context.Products.Count();
            var totalCategories = _context.Products.Select(p => p.Category).Distinct().Count();
            var totalAccessories = _context.Accessories.Count();
            var totalAccessoryTypes = _context.AccessoryTypes.Count();
            var totalMembers = _context.Users.Count();
            var pendingOrders = _context.Orders.Count(o => o.Status == "Pending");
            var completedOrders = _context.Orders.Count(o => o.Status == "Done");
            var totalRevenue = _context.Orders.Any() ? _context.Orders.Sum(o => o.TotalAmount) : 0;

            var html = new StringBuilder();
            html.AppendLine("<div class=\"dashboard-header\"><div><h1 class=\"dashboard-title\">Tổng quan</h1><div class=\"dashboard-subtitle\">Bảng điều khiển quản trị hệ thống</div></div></div>");
            html.AppendLine("<div class=\"dashboard-grid\">");
            html.AppendLine($"<a class=\"stat-card blue text-decoration-none\" href=\"/Admin/Product\"><div class=\"stat-number\">{totalProducts}</div><div class=\"stat-label\">Sản phẩm</div><div class=\"stat-footer\">Chi tiết <i class=\"fa-solid fa-circle-arrow-right ms-1\"></i></div></a>");
            html.AppendLine($"<a class=\"stat-card green text-decoration-none\" href=\"/Admin/AccessoryType\"><div class=\"stat-number\">{totalCategories}</div><div class=\"stat-label\">Danh mục sản phẩm</div><div class=\"stat-footer\">Chi tiết <i class=\"fa-solid fa-circle-arrow-right ms-1\"></i></div></a>");
            html.AppendLine($"<a class=\"stat-card cyan text-decoration-none\" href=\"/Admin/Accessory\"><div class=\"stat-number\">{totalAccessories}</div><div class=\"stat-label\">Phụ kiện</div><div class=\"stat-footer\">Chi tiết <i class=\"fa-solid fa-circle-arrow-right ms-1\"></i></div></a>");
            html.AppendLine($"<a class=\"stat-card red text-decoration-none\" href=\"/Admin/AccessoryType\"><div class=\"stat-number\">{totalAccessoryTypes}</div><div class=\"stat-label\">Loại phụ kiện</div><div class=\"stat-footer\">Chi tiết <i class=\"fa-solid fa-circle-arrow-right ms-1\"></i></div></a>");
            html.AppendLine($"<a class=\"stat-card purple text-decoration-none\" href=\"/Admin/User\"><div class=\"stat-number\">{totalMembers}</div><div class=\"stat-label\">Thành viên</div><div class=\"stat-footer\">Chi tiết <i class=\"fa-solid fa-circle-arrow-right ms-1\"></i></div></a>");
            html.AppendLine($"<a class=\"stat-card pink text-decoration-none\" href=\"/Admin/Order/Index?status=Pending\"><div class=\"stat-number\">{pendingOrders}</div><div class=\"stat-label\">Đơn hàng chưa xử lý</div><div class=\"stat-footer\">Chi tiết <i class=\"fa-solid fa-circle-arrow-right ms-1\"></i></div></a>");
            html.AppendLine($"<a class=\"stat-card magenta text-decoration-none\" href=\"/Admin/Order/Index?status=Done\"><div class=\"stat-number\">{completedOrders}</div><div class=\"stat-label\">Đơn hàng đã xử lý</div><div class=\"stat-footer\">Chi tiết <i class=\"fa-solid fa-circle-arrow-right ms-1\"></i></div></a>");
            html.AppendLine($"<a class=\"stat-card lime text-decoration-none\" href=\"/Admin/Order\"><div class=\"stat-number\">{totalRevenue:N0}</div><div class=\"stat-label\">Doanh thu</div><div class=\"stat-footer\">VNĐ <i class=\"fa-solid fa-circle-arrow-right ms-1\"></i></div></a>");
            html.AppendLine("</div>");
            html.AppendLine("<div class=\"section-row\"><div class=\"section-card\"><div class=\"section-head\"><span>Thao tác nhanh</span><span class=\"badge-soft\">Admin</span></div><div class=\"section-body\"><div class=\"quick-links\"><a class=\"quick-link\" href=\"/Admin/Product/Create\"><i class=\"fa-solid fa-plus\"></i> Thêm sản phẩm</a><a class=\"quick-link\" href=\"/Admin/Accessory/Create\"><i class=\"fa-solid fa-plus\"></i> Thêm phụ kiện</a><a class=\"quick-link\" href=\"/Admin/AccessoryType/Create\"><i class=\"fa-solid fa-plus\"></i> Thêm loại phụ kiện</a><a class=\"quick-link\" href=\"/Admin/Product\"><i class=\"fa-solid fa-box\"></i> Sản phẩm</a><a class=\"quick-link\" href=\"/Admin/Accessory\"><i class=\"fa-solid fa-plug\"></i> Phụ kiện</a><a class=\"quick-link\" href=\"/Admin/AccessoryType\"><i class=\"fa-solid fa-tags\"></i> Loại phụ kiện</a><a class=\"quick-link\" href=\"/Admin/User\"><i class=\"fa-solid fa-users\"></i> Thành viên</a><a class=\"quick-link\" href=\"/Admin/Order\"><i class=\"fa-solid fa-receipt\"></i> Đơn hàng</a><a class=\"quick-link\" href=\"/\"><i class=\"fa-solid fa-arrow-up-right-from-square\"></i> Xem website</a></div></div></div><div class=\"section-card\"><div class=\"section-head\"><span>Trạng thái hệ thống</span><span class=\"badge-soft\">Live</span></div><div class=\"section-body\"><div class=\"mini-list\"><div class=\"mini-item\"><span>Đang chờ xử lý</span><span class=\"badge-soft\">" + pendingOrders + "</span></div><div class=\"mini-item\"><span>Đã hoàn thành</span><span class=\"badge-soft\">" + completedOrders + "</span></div><div class=\"mini-item\"><span>Doanh thu</span><span class=\"badge-soft\">" + HtmlEncoder.Default.Encode(totalRevenue.ToString("N0")) + "</span></div></div></div></div></div>");

            return new AdminHomeViewModel { Markup = html.ToString() };
        }
    }
}