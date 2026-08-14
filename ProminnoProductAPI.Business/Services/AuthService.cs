using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ProminnoProductAPI.Business.DTOs.Auth;
using ProminnoProductAPI.Business.Interfaces;
using ProminnoProductAPI.Data.Repositories.Interfaces;

namespace ProminnoProductAPI.Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _configuration;

        public AuthService(
            IAuthRepository authRepository,
            IConfiguration configuration)
        {
            _authRepository = authRepository;
            _configuration = configuration;
        }

        public async Task<LoginResponseDto> AdminLoginAsync(
            LoginRequestDto request)
        {
            var admin = await _authRepository
                .GetAdminByEmailAsync(request.Email);

            if (admin == null ||
                !BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    admin.PasswordHash))
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            var token = GenerateToken(
                admin.Id,
                admin.Email,
                "Admin");

            return new LoginResponseDto
            {
                AccessToken = token,
                Role = "Admin"
            };
        }

        public async Task<LoginResponseDto> SellerLoginAsync(
            LoginRequestDto request)
        {
            var seller = await _authRepository
                .GetSellerByEmailAsync(request.Email);

            if (seller == null ||
                !BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    seller.PasswordHash))
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            var token = GenerateToken(
                seller.Id,
                seller.Email,
                "Seller");

            return new LoginResponseDto
            {
                AccessToken = token,
                Role = "Seller"
            };
        }

        private string GenerateToken(
            int userId,
            string email,
            string role)
        {
            var jwtSettings = _configuration
                .GetSection("Jwt");

            var key = jwtSettings["Key"]
                ?? throw new InvalidOperationException(
                    "JWT key is not configured.");

            var issuer = jwtSettings["Issuer"];

            var audience = jwtSettings["Audience"];

            var expiryMinutes = int.Parse(
                jwtSettings["ExpiryInMinutes"] ?? "60");

            var claims = new List<Claim>
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    userId.ToString()),

                new Claim(
                    JwtRegisteredClaimNames.Email,
                    email),

                new Claim(
                    ClaimTypes.NameIdentifier,
                    userId.ToString()),

                new Claim(
                    ClaimTypes.Email,
                    email),

                new Claim(
                    ClaimTypes.Role,
                    role)
            };

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    expiryMinutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}