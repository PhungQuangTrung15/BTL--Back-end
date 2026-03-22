namespace WebDienThoai.Models.ViewModels;

public sealed class ForgotPasswordViewModel
{
    public string? Email { get; set; }
    public string? NewPassword { get; set; }
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }
}
