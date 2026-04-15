using Tasky.Domain.Entities;

namespace Tasky.Domain.Interfaces
{
    public interface IRefreshTokenRepository
    {
        System.Threading.Tasks.Task Save(RefreshToken token);
        RefreshToken? GetByToken(string token);
        System.Threading.Tasks.Task Revoke(string token);
    }
}
