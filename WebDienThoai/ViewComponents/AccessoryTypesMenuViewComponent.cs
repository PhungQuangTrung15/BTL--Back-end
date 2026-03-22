using Microsoft.AspNetCore.Mvc;
using WebDienThoai.Models.ViewModels;
using WebDienThoai.Services;

namespace WebDienThoai.ViewComponents
{
    public class AccessoryTypesMenuViewComponent : ViewComponent
    {
        private readonly INavigationMenuService _navigationMenuService;

        public AccessoryTypesMenuViewComponent(INavigationMenuService navigationMenuService)
        {
            _navigationMenuService = navigationMenuService;
        }

        public IViewComponentResult Invoke()
        {
            return View(new MenuMarkupViewModel { Markup = _navigationMenuService.GetAccessoryTypesMenuMarkup() });
        }
    }
}
