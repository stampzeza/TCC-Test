using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthSystem.Infrastructure.Services
{
    public interface IJwtService
    {
        string GenerateToken(string username);
    }
}
