namespace WebDienThoai.Models;

public static class CategoryLabelHelper
{
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return value.Trim();
    }

    public static string DisplayLabel(string? value)
    {
        var normalized = Normalize(value);

        return normalized switch
        {
            "Accessories" => "Phụ kiện",
            "Laptop" => "Laptop",
            "Smartwatch" => "Đồng hồ thông minh",
            "Tablet" => "Máy tính bảng",
            "Camera" => "Camera",
            "Cáp s?c" => "Cáp sạc",
            "Cáp sạc" => "Cáp sạc",
            "Đế sạc" => "Đế sạc",
            "Giá đỡ" => "Giá đỡ",
            "Kính cường lực" => "Kính cường lực",
            "Miếng dán màn hình" => "Miếng dán màn hình",
            "Ốp điện thoại" => "Ốp điện thoại",
            "Phụ kiện khác" => "Phụ kiện khác",
            "Pin dự phòng" => "Pin dự phòng",
            "Sạc nhanh" => "Sạc nhanh",
            "Tai nghe" => "Tai nghe",
            "Túi/Ba lô" => "Túi/Ba lô",
            _ => normalized
        };
    }

    public static string? ResolveStoredValue(string? requestedValue, IEnumerable<string> availableValues)
    {
        if (string.IsNullOrWhiteSpace(requestedValue))
        {
            return null;
        }

        var requested = Normalize(requestedValue);
        foreach (var value in availableValues)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            if (string.Equals(Normalize(value), requested, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(DisplayLabel(value), DisplayLabel(requested), StringComparison.OrdinalIgnoreCase))
            {
                return value;
            }
        }

        return requested;
    }
}
