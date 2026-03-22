using Microsoft.AspNetCore.Mvc;
using WebDienThoai.Models;
using Microsoft.AspNetCore.Http;
using WebDienThoai.Models.ViewModels;
using System.Text;
using System.Text.Encodings.Web;

public class OrderController : Controller
{
    private readonly DienthoaiContext _context;

    public OrderController(DienthoaiContext context)
    {
        _context = context;
    }

    public IActionResult Checkout()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Account");

        var cart = _context.Carts.FirstOrDefault(c => c.UserId == userId);
        if (cart == null)
            return View(new List<CartViewModel>());

        var items = _context.CartItems
            .Where(c => c.CartId == cart.CartId)
            .Select(c => new CartViewModel
            {
                CartItemId = c.CartItemId,
                ProductName = c.ProductId != null
                    ? _context.Products.Where(p => p.ProductId == c.ProductId).Select(p => p.ProductName).FirstOrDefault() ?? string.Empty
                    : _context.Accessories.Where(a => a.AccessoryId == c.AccessoryId).Select(a => a.AccessoryName).FirstOrDefault() ?? string.Empty,
                Price = c.ProductId != null
                    ? _context.Products.Where(p => p.ProductId == c.ProductId).Select(p => p.Price).FirstOrDefault()
                    : _context.Accessories.Where(a => a.AccessoryId == c.AccessoryId).Select(a => a.SalePrice ?? a.Price).FirstOrDefault(),
                Quantity = c.Quantity,
                ImagePath = c.ProductId != null
                    ? _context.Products
                        .Where(p => p.ProductId == c.ProductId)
                        .Select(p => p.ProductImages
                            .OrderByDescending(pi => pi.IsMain)
                            .ThenBy(pi => pi.DisplayOrder)
                            .Select(pi => pi.ImagePath)
                            .FirstOrDefault() ?? p.ImagePath)
                        .FirstOrDefault() ?? string.Empty
                    : _context.Accessories.Where(a => a.AccessoryId == c.AccessoryId).Select(a => a.ImagePath).FirstOrDefault() ?? string.Empty
            })
            .ToList();

        return View(BuildCheckoutViewModel(items));
    }

    [HttpPost]  // ← chỉ giữ 1 [HttpPost]
    public IActionResult Checkout(string address)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Account");

        var cart = _context.Carts.FirstOrDefault(c => c.UserId == userId);
        if (cart == null)
            return RedirectToAction("Index", "Cart");

        var items = _context.CartItems
            .Where(c => c.CartId == cart.CartId)
            .ToList();

        decimal total = 0;

        foreach (var item in items)
        {
            if (item.ProductId != null)
            {
                var product = _context.Products.Find(item.ProductId);
                if (product != null)
                    total += product.Price * item.Quantity;
            }
            else if (item.AccessoryId != null)
            {
                var accessory = _context.Accessories.Find(item.AccessoryId);
                if (accessory != null)
                    total += (accessory.SalePrice ?? accessory.Price) * item.Quantity;
            }
        }

        var order = new Order
        {
            UserId = userId.Value,
            TotalAmount = total,
            ShippingAddress = address,
            Status = "Pending"
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        foreach (var item in items)
        {
            if (item.ProductId != null)
            {
                var product = _context.Products.Find(item.ProductId);
                if (product != null)
                {
                    _context.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.OrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price
                    });
                }
            }
            else if (item.AccessoryId != null)
            {
                var accessory = _context.Accessories.Find(item.AccessoryId);
                if (accessory != null)
                {
                    _context.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.OrderId,
                        ProductId = null,
                        Quantity = item.Quantity,
                        UnitPrice = accessory.SalePrice ?? accessory.Price
                    });
                }
            }
        }

        _context.CartItems.RemoveRange(items);
        _context.SaveChanges();

        return RedirectToAction("Index", "Home");
    }

    private static CheckoutViewModel BuildCheckoutViewModel(List<CartViewModel> items)
    {
        var total = items.Sum(x => x.Price * x.Quantity);
        var html = new StringBuilder();

        html.AppendLine("<div class=\"checkout-page\"><div class=\"checkout-header\"><h1>📦 Xác nhận đơn hàng</h1><p>Điền thông tin giao hàng và thanh toán</p></div><div class=\"checkout-container\"><div class=\"checkout-form\"><form method=\"post\"><div class=\"form-section\"><div class=\"form-section-title\"><i class=\"fas fa-map-marker-alt\"></i>Thông tin giao hàng</div><div class=\"form-row\"><div class=\"form-group\"><label class=\"form-label\">Họ và tên</label><input type=\"text\" name=\"fullname\" class=\"form-control\" placeholder=\"Nhập họ và tên\" required /></div><div class=\"form-group\"><label class=\"form-label\">Số điện thoại</label><input type=\"tel\" name=\"phone\" class=\"form-control\" placeholder=\"Nhập số điện thoại\" required /></div></div><div class=\"form-group\"><label class=\"form-label\">Email</label><input type=\"email\" name=\"email\" class=\"form-control\" placeholder=\"Nhập email\" required /></div><div class=\"form-group\"><label class=\"form-label\">Địa chỉ giao hàng</label><input type=\"text\" name=\"address\" class=\"form-control\" placeholder=\"Nhập địa chỉ đầy đủ\" required /></div><div class=\"form-row\"><div class=\"form-group\"><label class=\"form-label\">Tỉnh / Thành phố</label><input type=\"text\" name=\"city\" class=\"form-control\" placeholder=\"Nhập tỉnh / thành phố\" required /></div><div class=\"form-group\"><label class=\"form-label\">Mã bưu chính</label><input type=\"text\" name=\"zipcode\" class=\"form-control\" placeholder=\"Nhập mã bưu chính\" /></div></div></div><div class=\"form-divider\"></div><div class=\"form-section\"><div class=\"form-section-title\"><i class=\"fas fa-credit-card\"></i>Phương thức thanh toán</div><div class=\"payment-method\"><label class=\"payment-option checked\"><input type=\"radio\" name=\"payment\" value=\"cod\" checked /><div class=\"payment-icon\">💵</div><div class=\"payment-label\">Thanh toán khi nhận hàng</div></label><label class=\"payment-option\"><input type=\"radio\" name=\"payment\" value=\"card\" /><div class=\"payment-icon\">💳</div><div class=\"payment-label\">Thẻ tín dụng</div></label><label class=\"payment-option\"><input type=\"radio\" name=\"payment\" value=\"bank\" /><div class=\"payment-icon\">🏦</div><div class=\"payment-label\">Chuyển khoản ngân hàng</div></label></div></div><div class=\"form-divider\"></div><div class=\"form-section\"><div class=\"form-group\"><label class=\"form-label\">Ghi chú (Không bắt buộc)</label><textarea name=\"notes\" class=\"form-control\" rows=\"4\" placeholder=\"Ghi chú thêm cho cửa hàng...\" style=\"resize: none;\"></textarea></div></div><button type=\"submit\" class=\"btn-checkout\"><i class=\"fas fa-check-circle\"></i> Đặt hàng</button></form></div><div class=\"order-summary\"><div class=\"summary-title\">📋 Tóm tắt đơn hàng</div>");

        if (items.Count > 0)
        {
            foreach (var item in items)
            {
                var image = !string.IsNullOrWhiteSpace(item.ImagePath)
                    ? $"<img src=\"{HtmlEncoder.Default.Encode(item.ImagePath)}\" alt=\"{HtmlEncoder.Default.Encode(item.ProductName)}\" />"
                    : "<i class=\"fas fa-image\" style=\"color: #ccc; font-size: 24px;\"></i>";
                html.AppendLine($"<div class=\"summary-item\"><div class=\"summary-item-image\" style=\"background: linear-gradient(135deg, #f5f5f7 0%, #f0f0f0 100%); display: flex; align-items: center; justify-content: center;\">{image}</div><div class=\"summary-item-info\"><div class=\"summary-item-name\">{HtmlEncoder.Default.Encode(item.ProductName)}</div><div class=\"summary-item-qty\">x{item.Quantity}</div></div><div class=\"summary-item-price\">{(item.Price * item.Quantity):N0} ₫</div></div>");
            }
        }
        else
        {
            html.AppendLine("<div class=\"summary-item\"><div class=\"summary-item-info\"><div class=\"summary-item-name\">Giỏ hàng trống</div><div class=\"summary-item-qty\">Không có sản phẩm nào</div></div></div>");
        }

        html.AppendLine($"<div class=\"summary-total\"><div class=\"summary-row\"><span class=\"label\">Tạm tính:</span><span class=\"value\">{total:N0} ₫</span></div><div class=\"summary-row\"><span class=\"label\">Phí vận chuyển:</span><span class=\"value\">Miễn phí</span></div><div class=\"summary-row\"><span class=\"label\">Giảm giá:</span><span class=\"value\">0 ₫</span></div><div class=\"summary-row total\"><span class=\"label\">Tổng cộng:</span><span class=\"value\">{total:N0} ₫</span></div></div></div></div></div>");
        html.AppendLine("<script>");
        html.AppendLine("document.querySelectorAll('input[name=\"payment\"]').forEach(function (radio) { radio.addEventListener('change', function () { document.querySelectorAll('.payment-option').forEach(function (opt) { opt.classList.remove('checked'); }); this.closest('.payment-option').classList.add('checked'); }); });");
        html.AppendLine("</script>");

        return new CheckoutViewModel { Markup = html.ToString() };
    }
}