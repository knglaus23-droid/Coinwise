using Coinwise.Models;
using System.Threading.Tasks;

namespace Coinwise.Services
{
    public static class AuthService
    {
        public static User CurrentUser { get; private set; }

        // Login user
        public static async Task<bool> LoginAsync(string email, string password)
        {
            var user = await DatabaseService.Instance.GetUserAsync(email);
            if (user != null && user.Password == password)
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        // Register user
        public static async Task<bool> RegisterAsync(string name, string email, string password)
        {
            var existing = await DatabaseService.Instance.GetUserAsync(email);
            if (existing != null)
                return false;

            var user = new User
            {
                FullName = name,
                Email = email,
                Password = password
            };

            await DatabaseService.Instance.AddUserAsync(user);
            CurrentUser = user;
            return true;
        }

        // Logout user
        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}

