using Microsoft.AspNetCore.Identity.Data;
using Tasky.Application.Interfaces;
using Tasky.Domain.Interfaces;
using LoginRequest = Tasky.Api.DTOs.LoginRequest;
using RegisterRequest = Tasky.Api.DTOs.RegisterRequest;

namespace Tasky.Api.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/auth/register", async (RegisterRequest request, IAuthService authService) =>
            {
                await authService.Register(request.Name, request.Email, request.Password);
                return Results.Ok();
            });

            app.MapPost("/auth/login", (LoginRequest request, IAuthService authService) =>
            {
                var result = authService.Login(request.Email, request.Password);
                if (!result.IsSuccess)
                    return Results.Json(
                        new { error = result.Error?.Message },
                        statusCode: 401
                     );
                return Results.Ok(result.Value);
            });

            app.MapPost("/auth/refresh", async (RefreshRequest refreshRequest, IAuthService authService) =>
            {
                var result = await authService.Refresh(refreshRequest.RefreshToken);
                if (!result.IsSuccess)
                    return Results.Unauthorized();

                return Results.Ok(result.Value);
            });

            app.MapPost("/auth/logout", async (RefreshRequest refreshRequest, IRefreshTokenRepository repo) =>
            {
                var token = repo.GetByToken(refreshRequest.RefreshToken);
                if(token != null)
                {
                    token.IsRevoked = true;
                    await repo.Save(token);
                }

                return Results.Ok();
            });
        }
    }
}
