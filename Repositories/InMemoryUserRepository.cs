using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using LibraryUserManagementAPI.Models;

namespace LibraryUserManagementAPI.Repositories
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly ConcurrentDictionary<Guid, User> _store = new();

        public InMemoryUserRepository()
        {
            // Seed with some sample users
            var u1 = new User { Id = Guid.NewGuid(), Name = "Andrés Gonzalez", Email = "andres@example.com", Age = 25 };
            var u2 = new User { Id = Guid.NewGuid(), Name = "María Pérez", Email = "maria@example.com", Age = 30 };
            _store[u1.Id] = u1;
            _store[u2.Id] = u2;
        }

        public IEnumerable<User> GetAll() => _store.Values;

        public User Get(Guid id)
        {
            _store.TryGetValue(id, out var user);
            return user;
        }

        public void Create(User user)
        {
            user.Id = Guid.NewGuid();
            user.CreatedAt = DateTime.UtcNow;
            _store[user.Id] = user;
        }

        public bool Update(User user)
        {
            if (!_store.ContainsKey(user.Id)) return false;
            _store[user.Id] = user;
            return true;
        }

        public bool Delete(Guid id)
        {
            return _store.TryRemove(id, out _);
        }
    }
}
