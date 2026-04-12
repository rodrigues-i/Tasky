namespace Tasky.Domain.Entities
{
    public interface ITokenService
    {
        (string accessToken, string refreshToken) CreateToken(User user);
        string GenerateRefreshToken();
    }
}
