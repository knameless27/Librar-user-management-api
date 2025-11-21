using System;
using System.Collections.Generic;
using LibraryUserManagementAPI.Models;

namespace LibraryUserManagementAPI.Repositories
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
        User Get(Guid id);
        void Create(User user);
        bool Update(User user);
        bool Delete(Guid id);
    }
}
