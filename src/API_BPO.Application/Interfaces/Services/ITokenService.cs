namespace API_BPO.Application.Interfaces.Services;

public interface ITokenService
{
    string GenerateToken(string userId, string role, int expirationMinutes);
    bool ValidateToken(string token, out string userId, out string role);
}
