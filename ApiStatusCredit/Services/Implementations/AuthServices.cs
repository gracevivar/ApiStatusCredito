using ApiStatusCredit.Data;
using ApiStatusCredit.Data.Models;
using ApiStatusCredit.Dtos;
using ApiStatusCredit.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiStatusCredit.Services.Implementations
{
    public class AuthServices : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthServices> _logger;
        private readonly IPasswordHasher<User> _hasher;

        public AuthServices(AppDbContext context, IConfiguration configuration, ILogger<AuthServices> logger,IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _configuration = configuration;
            _hasher = passwordHasher;
            _logger = logger;
        }
        public async Task<UserResponse> RegisterUserAsync(UserRequest request)
        {
            var userexits = await _context.Usuarios.AnyAsync(u => u.usuario == request.usuario);
            if (userexits)
                throw new ArgumentException("El nombre de usuario ya existe.");

            var usuario = new User
            {
                usuario = request.usuario
            };

            usuario.contrasena = _hasher.HashPassword(usuario, request.contrasena);
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Usuario {User} registrado correctamente", usuario.usuario);
            return new UserResponse
            {
                id = usuario.Id,
                usuario = usuario.usuario
            };
        }

        public async Task<LoginResponse> LoginAsync(Dtos.LoginRequest request)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.usuario == request.UserName);

            if (usuario == null)
                throw new UnauthorizedAccessException("Usuario o contraseña incorrectos.");

            var result = _hasher.VerifyHashedPassword(usuario, usuario.contrasena, request.Password);
            if (result == PasswordVerificationResult.Failed)
                throw new UnauthorizedAccessException("Usuario o contraseña incorrectos.");

            var expiresMinutes = int.TryParse(_configuration["Jwt:ExpiresInMinutes"], out var mins)
                ? mins : 60;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.usuario)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            _logger.LogInformation("Usuario {User} autenticado correctamente", usuario.usuario);
            return new LoginResponse
            {
                Token = tokenString,
                Expire = token.ValidTo
            };
        }
    }
}
