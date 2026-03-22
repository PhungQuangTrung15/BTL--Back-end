namespace WebDienThoai.Models.ViewModels;

public sealed class HomeIndexViewModel
{
    public string SearchQuery { get; set; } = string.Empty;
    public bool IsFilteredPage { get; set; }
    public bool IsSearchPage { get; set; }
    public string HeroTitle { get; set; } = string.Empty;
    public string HeroSubtitle { get; set; } = string.Empty;
    public string TopSectionMarkup { get; set; } = string.Empty;
    public string BrandStripMarkup { get; set; } = string.Empty;
    public string FeatureStripMarkup { get; set; } = string.Empty;
    public string PromoStripMarkup { get; set; } = string.Empty;
    public string FeaturedProductsMarkup { get; set; } = string.Empty;
    public string CategorySectionsMarkup { get; set; } = string.Empty;
    public string EmptyStateMarkup { get; set; } = string.Empty;
}
