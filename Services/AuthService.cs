using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiApiC.DTO;
using MiApiC.Models;

namespace MiApiC.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;

        private readonly string _jwtKey;
        private readonly string _jwtIssuer;
        private readonly string _jwtAudience;
        private readonly int _jwtExpirationMinutes;

        public AuthService(AppDbContext context)
        {
            _context = context;

            _jwtKey = GetRequiredEnvironmentVariable("JWT_KEY");
            _jwtIssuer = GetRequiredEnvironmentVariable("JWT_ISSUER");
            _jwtAudience = GetRequiredEnvironmentVariable("JWT_AUDIENCE");

            string expirationValue =
                Environment.GetEnvironmentVariable("JWT_EXPIRATION_MINUTES")
                ?? "60";

            if (
                !int.TryParse(expirationValue, out _jwtExpirationMinutes) ||
                _jwtExpirationMinutes <= 0
            )
            {
                _jwtExpirationMinutes = 60;
            }

            if (Encoding.UTF8.GetByteCount(_jwtKey) < 32)
            {
                throw new InvalidOperationException(
                    "JWT_KEY debe tener al menos 32 caracteres."
                );
            }
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto request)
        {
            string normalizedEmail = request.Email
                .Trim()
                .ToLowerInvariant();

            var usuario = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(usuario =>
                    usuario.Email.ToLower() == normalizedEmail &&
                    usuario.Status == 'A'
                );

            if (usuario is null)
            {
                return null;
            }

            bool passwordIsValid = BCrypt.Net.BCrypt.Verify(
                request.Password,
                usuario.Password
            );

            if (!passwordIsValid)
            {
                return null;
            }

            DateTime expiresAt = DateTime.UtcNow.AddMinutes(
                _jwtExpirationMinutes
            );

            string token = GenerateToken(usuario, expiresAt);

            return new AuthResponseDto
            {
                AccessToken = token,
                TokenType = "Bearer",
                ExpiresAt = expiresAt,
                Usuario = new AuthUsuarioDto
                {
                    Id = usuario.Id,
                    Nombre = usuario.Nombre,
                    Email = usuario.Email
                }
            };
        }

        private string GenerateToken(
            Usuario usuario,
            DateTime expiresAt
        )
        {
            var claims = new List<Claim>
            {
                new(
                    JwtRegisteredClaimNames.Sub,
                    usuario.Id.ToString()
                ),

                new(
                    ClaimTypes.NameIdentifier,
                    usuario.Id.ToString()
                ),

                new(
                    ClaimTypes.Name,
                    usuario.Nombre
                ),

                new(
                    ClaimTypes.Email,
                    usuario.Email
                ),

                new(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString()
                )
            };

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtKey)
            );

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _jwtIssuer,
                audience: _jwtAudience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }

        private static string GetRequiredEnvironmentVariable(
            string variableName
        )
        {
            string? value = Environment.GetEnvironmentVariable(
                variableName
            );

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    $"La variable {variableName} no está configurada."
                );
            }

            return value;
        }
    }
}