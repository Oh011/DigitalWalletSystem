
using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Common.Errors;
using DigitalWalletSystem.Application.Common.Messages.Success;
using DigitalWalletSystem.Application.Features.Authentication.Dtos.Internal;
using DigitalWalletSystem.Infrastructure.Identity.Access;
using DigitalWalletSystem.Infrastructure.Identity.Models;
using DigitalWalletSystem.Infrastructure.Identity.Options;
using DigitalWalletSystem.Infrastructure.Identity.Security;
using DigitalWalletSystem.Infrastructure.Identity.Services.Interfaces;
using DigitalWalletSystem.Shared.Results;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Identity.Services.Implementations
{
    internal class TokenService : ITokenService
    {

        private readonly JwtOptions JwtOptions;

        private readonly IUserClaimsFactory userClaimsFactory;
        private readonly UserQueryService _queryService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly Hasher hasher;


        public TokenService( IUserClaimsFactory userClaimsFactory, Hasher hasher, IUnitOfWork unitOfWork, IOptions<JwtOptions> jwtOptions, UserQueryService queryService  )
        {
            this.userClaimsFactory = userClaimsFactory;
            this.hasher=hasher;

            JwtOptions = jwtOptions.Value;
            this._queryService = queryService;
            _unitOfWork = unitOfWork;
        }

        public async Task<RefreshTokenDto> IssueRefreshTokenForDeviceAsync(long userId, string DeviceId)
        {

            var repository = _unitOfWork.GetRepository<RefreshToken>();

            var OldToken = await repository.FirstOrDefaultAsync(t => t.UserId == userId && t.DeviceId == DeviceId
            && t.IsRevoked == false);

            if (OldToken != null)
            {
                OldToken.Revoke();
            }


            var rawToken = GenerateRefreshToken();

            var NewRefreshToken = new RefreshToken
            {

                UserId = userId,
                TokenHash = hasher.HashWithoutSalt(rawToken),
                ExpiresAt = DateTime.UtcNow.AddDays(14), 
                CreatedAt = DateTime.UtcNow,
                IsRevoked = false,
                DeviceId = DeviceId,
            };


            await repository.AddAsync(NewRefreshToken);

            await _unitOfWork.Commit();

            return new RefreshTokenDto 
            { Token = rawToken, Expiration = NewRefreshToken.ExpiresAt };
        }







        public async Task<Result> RevokeAllUserSessionsAsync(long userId)
        {
            var repository = _unitOfWork.GetRepository<RefreshToken>();

            var userTokens =await repository.ListAsync(t => t.UserId == userId && !t.IsRevoked && t.ExpiresAt > DateTime.UtcNow,asNoTracking:false);

            if (userTokens != null)
            {
                foreach (var token in userTokens)
                {

                    token.IsRevoked = true;
                    token.RevokedAt = DateTime.UtcNow;

                }

                await _unitOfWork.Commit();
            }

            return Result.Success();
        }


        private string GenerateRefreshToken(int size = 64)
        {
            var randomBytes = RandomNumberGenerator.GetBytes(size);

            // Convert to Base64 string
            return Convert.ToBase64String(randomBytes);
        }

        public async Task<string> IssueAccessTokenAsync(long userId, string Email, string UserName)
        {

            var JwtOptions = this.JwtOptions;
            var claims = await userClaimsFactory.CreateClaimsAsync(userId, Email, UserName);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtOptions.SecretKey));


            var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var x = DateTime.UtcNow;

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(JwtOptions.ExpirationInHours),
                Issuer = JwtOptions.Issuer,
                Audience = JwtOptions.Audiance,
                SigningCredentials = signingCredentials
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }



        // --------------------
        // Shared Validation
        // --------------------
        private async Task<Result<RefreshToken>> GetValidRefreshTokenAsync(string token, string deviceId, bool allowExpired = false)
        {
            var repository = _unitOfWork.GetRepository<RefreshToken>();

            var existingToken = (await repository.FirstOrDefaultAsync(t => t.TokenHash == token && t.DeviceId == deviceId));
     

            if (existingToken == null)
                return Result<RefreshToken>.Unauthorized(AuthErrorMessages.REFRESH_TOKEN_INVALID_OR_EXPIRED);

            if (!allowExpired && (existingToken.IsExpired || existingToken.IsRevoked))
                return Result<RefreshToken>.Unauthorized(AuthErrorMessages.REFRESH_TOKEN_INVALID_OR_EXPIRED);

            return Result<RefreshToken>.Success(existingToken);
        }






        public async Task<Result<UserDto>> RotateAccessTokenAsync(string refreshToken, string deviceId)
        {
            var hashedToken=hasher.HashWithoutSalt(refreshToken);
            var tokenResult = await  GetValidRefreshTokenAsync(hashedToken, deviceId);

            if (!tokenResult.IsSuccess)
                return Result<UserDto   >.FromResult(tokenResult);

            var storedToken = tokenResult.Value;
            var user = await _queryService.GetByIdAsync(storedToken.UserId);

            if (user == null)
                return Result<UserDto>.NotFound(AuthErrorMessages.USER_NOT_FOUND);

            // Revoke old refresh token
            storedToken.Revoke();
            await _unitOfWork.Commit();

            //var accessToken =await IssueAccessTokenAsync(user.Id, user.Email, user.UserName);
            //var newRefreshToken = await IssueRefreshTokenForDeviceAsync(user.Id, deviceId);

            var UserResponse=new UserDto
            {
                Email = user.Email,
                UserName = user.UserName,
                Id = user.Id,
               
            };
            return Result<UserDto>.Success(UserResponse);
        }

        // --------------------
        // Logout (revoke token)
        // --------------------
        public async Task<Result> RevokeDeviceSessionAsync(string? refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return Result.Success(AuthSuccessMessages.LOGOUT_SUCCESS);

            var tokenHash = hasher.HashWithoutSalt(refreshToken);

            var repository = _unitOfWork.GetRepository<RefreshToken>();

            var session = await repository.FirstOrDefaultAsync(x => x.TokenHash == tokenHash);

            if (session is not null)
            {
                session.Revoke();
                await _unitOfWork.Commit();
            }

            return Result.Success(AuthSuccessMessages.LOGOUT_SUCCESS);
        }

    }
}


