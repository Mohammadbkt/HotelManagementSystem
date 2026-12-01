namespace HotelManagementSystem.Infrastructure.Options;

public class UrlOptions
{
    public const string SectionName = "Urls";
    public string ConfirmationUrlFormat { get; set; } = string.Empty;
    public string PasswordResetUrlFormat { get; set; } = string.Empty;
}
