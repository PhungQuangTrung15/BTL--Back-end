using Microsoft.AspNetCore.Mvc;
using WebDienThoai.Models;
using WebDienThoai.Models.ViewModels;

namespace WebDienThoai.Controllers
{
    public class AccountController : Controller
    {
        private readonly DienthoaiContext _context;

        public AccountController(DienthoaiContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (_context.Users.Any(x => x.UserName == model.UserName))
            {
                model.ErrorMessage = "Username đã tồn tại";
                return View(model);
            }

            var user = new User
            {
                UserName = model.UserName ?? string.Empty,
                Email = model.Email ?? string.Empty,
                Password = model.Password ?? string.Empty,
                Role = "customer"
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.UserName == model.UserName && x.Password == model.Password);

            if (user == null)
            {
                model.ErrorMessage = "Sai tài khoản hoặc mật khẩu";
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserName", user.UserName);
            HttpContext.Session.SetString("Role", user.Role);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        public IActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == model.Email);

            if (user == null)
            {
                model.ErrorMessage = "Email không tồn tại";
                return View(model);
            }

            user.Password = model.NewPassword ?? string.Empty;
            _context.SaveChanges();

            model.SuccessMessage = "Đổi mật khẩu thành công";
            model.ErrorMessage = null;
            return View(model);
        }
    }
}