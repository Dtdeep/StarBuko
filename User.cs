using System;

namespace StarBuko
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } // "Cashier" or "Administrator"
        public string FullName { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        public User() { }

        public User(int userId, string username, string role, string fullName)
        {
            UserId = userId;
            Username = username;
            Role = role;
            FullName = fullName;
        }
    }
}