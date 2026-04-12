using Tasky.Domain.Entities;
using Tasky.Domain.Interfaces;
using Tasky.Infrastructure.Persistence;

namespace Tasky.Infrastructure.Auth
{
    public class RefreshTokenRepository : IRefreshTokenReposittory
    {
        private readonly AppDbContext _context;

        public RefreshTokenRepository(AppDbContext context)
        {
            _context = context;
        }

        public RefreshToken? GetByToken(string token)
        {
            return _context.RefreshTokens.FirstOrDefault(t => t.Token == token);
        }

        public async System.Threading.Tasks.Task Revoke(string token)
        {
            var rt = GetByToken(token);
            if(rt != null)
            {
                rt.IsRevoked = true;
                await _context.SaveChangesAsync();
            }
        }

        public async System.Threading.Tasks.Task Save(RefreshToken token)
        {
            _context.RefreshTokens.Add(token);
            await _context.SaveChangesAsync();
        }
    }
}
