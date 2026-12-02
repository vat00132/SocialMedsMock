using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace SocialMedsMock.Services
{
    /// <summary>
    /// Генерация и параметры валидации JWT для мока.
    /// Ключ захардкожен: токены, выпущенные другими сервисами, не принимаются.
    /// </summary>
    public static class MockJwt
    {
        // Хардкодный ключ подписи (достаточной длины для HS256)
        public const string SigningKey = "social-meds-mock-signing-key-0123456789abcdef";

        public static readonly SymmetricSecurityKey SecurityKey =
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey));

        /// <summary>Выпускает JWT, подписанный хардкодным ключом (срок жизни — 12 часов)</summary>
        public static string GenerateToken()
        {
            var credentials = new SigningCredentials(SecurityKey, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                claims: new[]
                {
                    new System.Security.Claims.Claim("sub", "mock-cashdesk"),
                    new System.Security.Claims.Claim("pharmacyId", "pharm-001"),
                    new System.Security.Claims.Claim("pharmacistId", "pharmacist-001"),
                    new System.Security.Claims.Claim("cashDeskId", "cash-001")
                },
                expires: DateTime.UtcNow.AddHours(12),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
