using WebDienThoai.Models;
using WebDienThoai.Models.ViewModels;

namespace WebDienThoai.Services;

public interface INavigationMenuService
{
    List<string> GetCategories();
    List<AccessoryType> GetAccessoryTypes();
    List<string> GetPhoneBrands();
    CombinedMenuViewModel GetCombinedMenu();
    string GetBrandMenuMarkup();
    string GetCategoriesMenuMarkup();
    string GetAccessoryTypesMenuMarkup();
}
