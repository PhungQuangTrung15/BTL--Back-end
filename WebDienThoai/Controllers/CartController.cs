using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using WebDienThoai.Models;
using WebDienThoai.Models.ViewModels;
using System.Text;
using System.Text.Encodings.Web;

namespace WebDienThoai.Controllers
{
    public class CartController : Controller
    {
        private readonly DienthoaiContext _context;

        public CartController(DienthoaiContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var cart = _context.Carts.FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
                return View(BuildCartIndexViewModel(new List<CartViewModel>()));

            var cartItems = _context.CartItems
                .Where(c => c.CartId == cart.CartId)
                .Include(c => c.Product)
                    .ThenInclude(p => p.ProductImages)
                .Include(c => c.Accessory)
                .ToList();

            var items = cartItems.Select(c =>
            {
                var isAccessory = c.AccessoryId.HasValue && c.Accessory != null;
                var productName = isAccessory
                    ? c.Accessory!.AccessoryName
                    : c.Product?.ProductName ?? string.Empty;
                var price = isAccessory
                    ? c.Accessory!.SalePrice ?? c.Accessory.Price
                    : c.Product?.SalePrice ?? c.Product?.Price ?? 0m;
                var imagePath = isAccessory
                    ? c.Accessory!.ImagePath ?? string.Empty
                    : c.Product?.ProductImages
                        .OrderByDescending(pi => pi.IsMain)
                        .ThenBy(pi => pi.DisplayOrder)
                        .Select(pi => pi.ImagePath)
                        .FirstOrDefault() ?? c.Product?.ImagePath ?? string.Empty;

                return new CartViewModel
                {
                    CartItemId = c.CartItemId,
                    ProductName = productName,
                    Price = price,
                    Quantity = c.Quantity,
                    ImagePath = imagePath
                };
            }).ToList();

            return View(BuildCartIndexViewModel(items));
        }
        public IActionResult Add(int productId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var cart = _context.Carts.FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId.Value };
                _context.Carts.Add(cart);
                _context.SaveChanges();
            }

            var item = _context.CartItems
                .FirstOrDefault(c => c.CartId == cart.CartId && c.ProductId == productId);

            if (item == null)
            {
                _context.CartItems.Add(new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = productId,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult AddAccessory(int accessoryId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var accessory = _context.Accessories.Find(accessoryId);
            if (accessory == null)
                return NotFound();

            var cart = _context.Carts.FirstOrDefault(c => c.UserId == userId);
            if (cart == null)
            {
                cart = new Cart { UserId = userId.Value };
                _context.Carts.Add(cart);
                _context.SaveChanges();
            }

            var item = _context.CartItems
                .FirstOrDefault(c => c.CartId == cart.CartId && c.AccessoryId == accessoryId);

            if (item == null)
            {
                _context.CartItems.Add(new CartItem
                {
                    CartId = cart.CartId,
                    AccessoryId = accessoryId,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Remove(int id)
        {
            var item = _context.CartItems.Find(id);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int cartItemId, int quantity)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var cart = _context.Carts.FirstOrDefault(c => c.UserId == userId);
            if (cart == null)
                return RedirectToAction(nameof(Index));

            var item = _context.CartItems.FirstOrDefault(c => c.CartItemId == cartItemId && c.CartId == cart.CartId);
            if (item == null)
                return RedirectToAction(nameof(Index));

            if (quantity <= 0)
            {
                _context.CartItems.Remove(item);
            }
            else
            {
                item.Quantity = quantity;
            }

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private static CartIndexViewModel BuildCartIndexViewModel(List<CartViewModel> items)
        {
            var total = items.Sum(x => x.Price * x.Quantity);
            var html = new StringBuilder();

            html.AppendLine("<div class=\"cart-page\"><div class=\"cart-header\"><h1>🛍️ Giỏ hàng của bạn</h1><p>" + items.Count + " sản phẩm</p></div>");

            if (items.Count > 0)
            {
                html.AppendLine("<div class=\"cart-container\"><div class=\"cart-items\">");
                foreach (var item in items)
                {
                    var sum = item.Price * item.Quantity;
                    var image = !string.IsNullOrWhiteSpace(item.ImagePath)
                        ? $"<img src=\"{HtmlEncoder.Default.Encode(item.ImagePath)}\" alt=\"{HtmlEncoder.Default.Encode(item.ProductName)}\" />"
                        : "<i class=\"fas fa-image\" style=\"font-size: 32px; color: #ccc;\"></i>";

                    html.AppendLine($"<div class=\"cart-item\"><div class=\"item-image\">{image}</div><div class=\"item-details\"><div class=\"item-name\">{HtmlEncoder.Default.Encode(item.ProductName)}</div><div class=\"item-price\">{item.Price:N0} ₫</div><div class=\"item-controls\"><div class=\"qty-control\"><form class=\"qty-form\" method=\"post\" action=\"/Cart/UpdateQuantity\"><input type=\"hidden\" name=\"cartItemId\" value=\"{item.CartItemId}\" /><input type=\"hidden\" name=\"quantity\" value=\"{item.Quantity - 1}\" /><button type=\"submit\"{(item.Quantity <= 1 ? " disabled" : string.Empty)}>−</button></form><input type=\"number\" value=\"{item.Quantity}\" min=\"1\" readonly /><form class=\"qty-form\" method=\"post\" action=\"/Cart/UpdateQuantity\"><input type=\"hidden\" name=\"cartItemId\" value=\"{item.CartItemId}\" /><input type=\"hidden\" name=\"quantity\" value=\"{item.Quantity + 1}\" /><button type=\"submit\">+</button></form></div></div></div><div class=\"item-total\">{sum:N0} ₫</div><a href=\"/Cart/Remove/{item.CartItemId}\" class=\"item-remove\"><i class=\"fas fa-trash\"></i> Xóa</a></div>");
                }

                html.AppendLine($"</div><div class=\"summary-card\"><div class=\"summary-label\">Tóm tắt</div><div class=\"summary-row\"><span class=\"label\">Tạm tính:</span><span class=\"value\">{total:N0} ₫</span></div><div class=\"summary-row\"><span class=\"label\">Phí vận chuyển:</span><span class=\"value\">Miễn phí</span></div><div class=\"summary-row\"><span class=\"label\">Giảm giá:</span><span class=\"value\">0 ₫</span></div><div class=\"summary-row total\"><span class=\"label\">Tổng cộng:</span><span class=\"value\">{total:N0} ₫</span></div><div class=\"summary-actions\"><a href=\"/Order/Checkout\" class=\"btn-checkout\"><i class=\"fas fa-credit-card\"></i> Tiến hành thanh toán</a><a href=\"/\" class=\"btn-continue\"><i class=\"fas fa-arrow-left\"></i> Tiếp tục mua sắm</a></div></div></div>");
            }
            else
            {
                html.AppendLine("<div class=\"empty-cart\"><div class=\"empty-cart-icon\"><i class=\"fas fa-shopping-bag\"></i></div><p class=\"empty-cart-text\">Giỏ hàng của bạn đang trống</p><a href=\"/\" class=\"btn-checkout\" style=\"background: #667eea;\"><i class=\"fas fa-arrow-left\"></i> Quay lại mua sắm</a></div>");
            }

            html.AppendLine("</div>");
            return new CartIndexViewModel { Markup = html.ToString() };
        }
    }
}