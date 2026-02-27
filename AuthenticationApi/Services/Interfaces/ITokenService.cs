using AuthenticationApi.Models.Entities;

namespace AuthenticationApi.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}