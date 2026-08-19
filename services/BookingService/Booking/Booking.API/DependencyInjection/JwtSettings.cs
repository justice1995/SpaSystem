namespace BookingSystem.API.DependencyInjection;

public class JwtSettings
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string RsaPublicKey { get; set; } = string.Empty;
}
