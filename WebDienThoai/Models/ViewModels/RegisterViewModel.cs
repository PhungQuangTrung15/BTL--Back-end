namespace WebDienThoai.Models.ViewModels;

public sealed class RegisterViewModel
{
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? ErrorMessage { get; set; }
}
