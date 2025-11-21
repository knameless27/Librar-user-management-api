using System;

namespace LibraryUserManagementAPI.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; }

        public string Email { get; set; }

        public int Age { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
