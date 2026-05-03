using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuthSystem.Domain.Entities;

namespace AuthSystem.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByUsername(string username);
        Task Add(User user);
    }
}
