using AuthSystem.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthSystem.Application.Services
{
    public interface IAuthService
    {
        Task<string> Register(RegisterRequest req);
        Task<string> Login(LoginRequest req);
    }
}
