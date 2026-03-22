using Microsoft.AspNetCore.Mvc;
using WebDienThoai.Models.ViewModels;
using WebDienThoai.Services;

namespace WebDienThoai.ViewComponents
{
    public class CategoriesMenuViewComponent : ViewComponent
    {
        private readonly INavigationMenuService _navigationMenuService;

        public CategoriesMenuViewComponent(INavigationMenuService navigationMenuService)
        {
            _navigationMenuService = navigationMenuService;
        }

        public IViewComponentResult Invoke()
        {
            return View(new MenuMarkupViewModel { Markup = _navigationMenuService.GetCategoriesMenuMarkup() });
        }
    }
}
