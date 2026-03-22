using Microsoft.AspNetCore.Mvc;
using WebDienThoai.Models.ViewModels;
using WebDienThoai.Services;

namespace WebDienThoai.ViewComponents
{
    public class CombinedMenuViewComponent : ViewComponent
    {
        private readonly INavigationMenuService _navigationMenuService;

        public CombinedMenuViewComponent(INavigationMenuService navigationMenuService)
        {
            _navigationMenuService = navigationMenuService;
        }

        public IViewComponentResult Invoke()
        {
            return View(_navigationMenuService.GetCombinedMenu());
        }
    }
}