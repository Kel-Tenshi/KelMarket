using KelMarket.HelpFunc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace KelMarket
{
    public class UserService
    {
        private readonly string _path;
        private List<User> _users;

        public UserService()
        {
            _path = Path.Combine(AppContext.BaseDirectory, "users.json");
            LoadUsers();
        }

        private void LoadUsers()
        {
            if (File.Exists(_path))
            {
                try
                {
                    string json = File.ReadAllText(_path);
                    _users = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                }
                catch
                {
                    _users = new List<User>();
                }
            }
            else
            {
                _users = new List<User>();
                Register("admin", "admin", "Главный Админ", UserRole.Admin);
            }
        }
        public void UpdateUserData(User updatedUser)
        {
            var userInList = _users.FirstOrDefault(u => u.Login == updatedUser.Login);

            if (userInList != null)
            {
                userInList.Balance = updatedUser.Balance;
                userInList.OwnedGames = updatedUser.OwnedGames;

                SaveUsers();
            }
        }
        public void SaveUsers()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_users, options);
            File.WriteAllText(_path, json);
        }

        public User? Authenticate(string login, string password)
        {
            var hash = Security.HashPassword(password);
            return _users.FirstOrDefault(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase) && u.PasswordHash == hash);
        }

        public bool Register(string login, string password, string name, UserRole role)
        {
            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            if (!Regex.IsMatch(login, @"^[a-zA-Z0-9_]+$"))
            {
                return false;
            }

            if (_users.Any(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            var newUser = new User
            {
                Login = login,
                PasswordHash = Security.HashPassword(password),
                DisplayName = name,
                Role = role
            };

            _users.Add(newUser);
            SaveUsers();
            return true;
        }
    }
}