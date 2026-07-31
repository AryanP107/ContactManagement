using ContactManager.Application.DTOs.Auth;
using ContactManager.Application.Interfaces;
using ContactManager.Application.Interfaces.Services;
using ContactManager.Domain.Entities;
using ContactManager.Domain.Exceptions;

namespace ContactManager.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtService _jwtService;

        public AuthService(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IJwtService jwtService)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            var exists = await _unitOfWork.Users
                .ExistsByEmailAsync(request.Email);

            if (exists)
                throw new BadRequestException("Email already exists.");

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                PasswordHash = _passwordHasher
                    .HashPassword(request.Password),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Users.AddAsync(user);

            var refreshToken = _jwtService.GenerateRefreshToken();

            await _unitOfWork.RefreshTokens.AddAsync(
                new RefreshToken
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Token = refreshToken,
                    ExpiresAt = DateTime.UtcNow.AddDays(1),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });

            await _unitOfWork.SaveChangesAsync();

            return new AuthResponseDto
            {
                AccessToken = _jwtService.GenerateAccessToken(user),
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };
        }
        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _unitOfWork.Users
                .GetByEmailAsync(request.Email);

            if (user is null)
                throw new UnauthorizedException("Invalid credentials.");

            var valid = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash);

            if (!valid)
                throw new UnauthorizedException("Invalid credentials.");

            var refreshToken = _jwtService.GenerateRefreshToken();

            await _unitOfWork.RefreshTokens.AddAsync(
                new RefreshToken
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Token = refreshToken,
                    ExpiresAt = DateTime.UtcNow.AddDays(1),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });

            await _unitOfWork.SaveChangesAsync();

            return new AuthResponseDto
            {
                AccessToken = _jwtService.GenerateAccessToken(user),
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        {
            var toekn = await _unitOfWork.RefreshTokens
                .GetTokenAsync(refreshToken);

            if(toekn is null ||
                toekn.IsRevoked ||
                toekn.ExpiresAt < DateTime.UtcNow)
            {
                throw new UnauthorizedException("Invalid refresh token.");
            }

            var user = await _unitOfWork.Users
                .GetByIdAsync(toekn.UserId);

            if (user is null)
                throw new UnauthorizedException("User not found.");

            return new AuthResponseDto
            {
                AccessToken = _jwtService.GenerateAccessToken(user),
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };
        }
    }
}
