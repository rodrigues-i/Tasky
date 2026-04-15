using Tasky.Application.Common;
using Tasky.Application.Common.Errors;
using Tasky.Application.DTOs.Auth;
using Tasky.Application.Interfaces;
using Tasky.Domain.Entities;
using Tasky.Domain.Interfaces;

namespace Tasky.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly IRefreshTokenRepository _refreshTokenReposittory;

        public AuthService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            IRefreshTokenRepository refreshTokenReposittory
        )
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _refreshTokenReposittory = refreshTokenReposittory;
        }

        public async System.Threading.Tasks.Task Register(string name, string email, string password)
        {
            var existing = _userRepository.GetUserByEmail(email);
            if(existing is not null)
            {
                throw new Exception("Email already exists");
            }

            var (hash, salt) = _passwordHasher.Hash(password);
            var user = new User(Guid.NewGuid(), name, email, hash, salt, "User");

            await _userRepository.CreateUser(user);
        }

        public Result<LoginResponse> Login(string email, string password)
        {
            var user = _userRepository.GetUserByEmail(email);
            if (user is null)
                return Result<LoginResponse>.Failure(
                    new Error(401, "Invalid Credentials")
                    );

            var valid = _passwordHasher.Verify(password, user.PasswordHash, user.PasswordSalt);
            if (!valid)
                return Result<LoginResponse>.Failure(
                    new Error(401, "Invalid Credentials")
                );

            var (accessToken, refreshToken) = _tokenService.CreateToken(user);
            return Result<LoginResponse>
                .Success(new LoginResponse(accessToken, refreshToken));
        }

        public async Task<Result<LoginResponse>> Refresh(string refreshToken)
        {
            var storedToken = _refreshTokenReposittory.GetByToken(refreshToken);
            if (storedToken == null || storedToken.IsRevoked || storedToken.ExpiryDate <= DateTime.UtcNow)
            {
                return Result<LoginResponse>.Failure(
                    new Error(401, "Invalid Refresh Token")
                );
            }

            var user = _userRepository.GetUserById(storedToken.UserId);
            if(user == null)
            {
                return Result<LoginResponse>.Failure(
                    new Error(401, "User not found")
                    );
            }

            var (newAccessToken, newRefreshToken) = _tokenService.CreateToken(user);
            storedToken.IsRevoked = true;
            await _refreshTokenReposittory.Save(storedToken);

            await _refreshTokenReposittory.Save(new RefreshToken {
                Id = Guid.NewGuid(),
                Token = newRefreshToken,
                UserId = user.Id,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            });

            return Result<LoginResponse>.Success(
                new LoginResponse(newAccessToken, newRefreshToken)
            );
        }
    }
}
