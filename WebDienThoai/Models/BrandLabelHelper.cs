namespace WebDienThoai.Models;

public static class BrandLabelHelper
{
    private static readonly string[] PhoneBrands =
    {
        "Apple",
        "Samsung",
        "Sony",
        "Xiaomi",
        "Oppo",
        "Vivo",
        "Realme",
        "Asus",
        "Huawei",
        "Motorola",
        "Nokia",
        "OnePlus",
        "Google"
    };

    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return value.Trim();
    }

    public static string DisplayLabel(string? value) => Normalize(value);

    public static IReadOnlyList<string> GetPhoneBrands() => PhoneBrands;

    public static bool IsPhoneBrand(string? value)
    {
        var brand = Normalize(value);
        return PhoneBrands.Contains(brand, StringComparer.OrdinalIgnoreCase);
    }

    public static string GetIconClass(string? value)
    {
        var brand = Normalize(value).ToLowerInvariant();

        return brand switch
        {
            "apple" => "fas fa-apple-whole",
            "samsung" => "fas fa-mobile-screen-button",
            "xiaomi" => "fas fa-mobile-screen",
            "oppo" => "fas fa-mobile-screen",
            "vivo" => "fas fa-mobile-screen",
            "realme" => "fas fa-mobile-screen",
            "huawei" => "fas fa-mobile-screen",
            "motorola" => "fas fa-mobile-screen",
            "nokia" => "fas fa-mobile-screen",
            "oneplus" => "fas fa-mobile-screen",
            "sony" => "fas fa-mobile-screen",
            "asus" => "fas fa-mobile-screen",
            "google" => "fas fa-mobile-screen",
            _ => "fas fa-building"
        };
    }
}
