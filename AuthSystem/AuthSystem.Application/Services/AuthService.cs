using AuthSystem.Application.DTOs;
using AuthSystem.Domain.Entities;
using AuthSystem.Domain.Interfaces;
using AuthSystem.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthSystem.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;
        private readonly IJwtService _jwt;

        public AuthService(IUserRepository repo, IJwtService jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<string> Register(RegisterRequest req)
        {
            if (req.Password != req.ConfirmPassword)
                throw new Exception("Password not match");

            var exist = await _repo.GetByUsername(req.Username);
            if (exist != null)
                throw new Exception("User exists");

            var hash = BCrypt.Net.BCrypt.HashPassword(req.Password);

            await _repo.Add(new User
            {
                Username = req.Username,
                PasswordHash = hash,
                CreatedAt = DateTime.Now
            });

            return "Register success";
        }

        public async Task<string> Login(LoginRequest req)
        {
            var user = await _repo.GetByUsername(req.Username);
            if (user == null)
                throw new Exception("Invalid user");

            var valid = BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash);
            if (!valid)
                throw new Exception("Invalid password");

            return _jwt.GenerateToken(user.Username);
        }
    }
}
