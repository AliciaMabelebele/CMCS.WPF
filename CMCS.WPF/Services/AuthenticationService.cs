using System.Linq;
using CMCS.WPF.Models;

namespace CMCS.WPF.Services
{
    public class AuthenticationService
    {
        private static AuthenticationService? _instance;
        private static readonly object _lock = new object();

        public User? CurrentUser { get; private set; }

        private AuthenticationService() { }

        public static AuthenticationService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new AuthenticationService();
                        }
                    }
                }
                return _instance;
            }
        }

        public bool Login(string email, string password)
        {
            var context = DatabaseService.Instance.Context;
            var user = context.Users.FirstOrDefault(u => u.Email == email);

            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                CurrentUser = user;
                return true;
            }

            return false;
        }

        public bool Register(string firstName, string lastName, string email, string password, string role, string department)
        {
            var context = DatabaseService.Instance.Context;

            if (context.Users.Any(u => u.Email == email))
            {
                return false;
            }

            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role,
                Department = department
            };

            context.Users.Add(user);
            context.SaveChanges();

            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}