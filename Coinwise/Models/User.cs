using SQLite;
using System;

namespace Coinwise.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique]
        public string Email { get; set; }

        public string FullName { get; set; }

        public string Password { get; set; } 

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
