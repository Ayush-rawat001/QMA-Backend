using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using QuantityMeasurementAppBusinessLayer.Interface;
using QuantityMeasurementAppModelLayer.DTOs;
using QuantityMeasurementAppModelLayer.Entity;
using QuantityMeasurementAppRepositoryLayer.Interface;

namespace QuantityMeasurementAppBusinessLayer.Service
{
    public class QuantityMeasurementAuthService : IAuthService
    {
        private readonly IQuantityMeasurementRepository _repository;
        private readonly IConfiguration _configuration;

        public QuantityMeasurementAuthService(
            IQuantityMeasurementRepository repository,
            IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        public AuthResponseDTO Register(RegisterDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                throw new ArgumentException("Username and password are required.");

            var existing = _repository.GetUserbyName(dto.Username);
            if (existing != null)
                throw new InvalidOperationException("Username already exists.");

            var user = new UserEntity
            {
                UserName = dto.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Email = null,
                GoogleId = null
            };

            _repository.Register(user);

            var saved = _repository.GetUserbyName(dto.Username)!;
            return BuildAuthResponse(saved);
        }

        public AuthResponseDTO Login(LoginDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                throw new ArgumentException("Username and password are required.");

            var user = _repository.GetUserbyName(dto.Username)
                ?? throw new UnauthorizedAccessException("Invalid credentials.");

            if (string.IsNullOrEmpty(user.Password) ||
                !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                throw new UnauthorizedAccessException("Invalid credentials.");

            return BuildAuthResponse(user);
        }

       

        // ──────────────────────────────────────────────────
        // Private helpers
        // ──────────────────────────────────────────────────

        private AuthResponseDTO BuildAuthResponse(UserEntity user)
        {
            var token = GenerateJwtToken(user);
            return new AuthResponseDTO
            {
                Token = token,
                Username = user.UserName,
                UserId = user.Id,
                Email = user.Email
            };
        }

        private string GenerateJwtToken(UserEntity user)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName ?? ""),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer:   _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims:   claims,
                expires:  DateTime.UtcNow.AddHours(8),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
