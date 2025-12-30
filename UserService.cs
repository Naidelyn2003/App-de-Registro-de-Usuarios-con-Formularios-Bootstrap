using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace App_de_Registro_de_Usuarios
{
    public class UserService
    {
        private readonly List<User> _users = new();
        private int _nextId = 1;

        public Task<List<User>> GetUsersAsync()
        {
            return Task.FromResult(_users.OrderByDescending(u => u.RegistrationDate).ToList());
        }

        public Task<User?> GetUserByIdAsync(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            return Task.FromResult(user);
        }

        public Task<User?> GetUserByEmailAsync(string email)
        {
            var user = _users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());
            return Task.FromResult(user);
        }

        public Task<bool> RegisterUserAsync(User user)
        {
            // Verificar si el email ya existe
            if (_users.Any(u => u.Email.ToLower() == user.Email.ToLower()))
            {
                return Task.FromResult(false);
            }

            user.Id = _nextId++;
            _users.Add(user);
            return Task.FromResult(true);
        }

        public Task<bool> UpdateUserAsync(User user)
        {
            var existingUser = _users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser == null)
            {
                return Task.FromResult(false);
            }

            // Verificar si el email ya existe en otro usuario
            if (_users.Any(u => u.Id != user.Id && u.Email.ToLower() == user.Email.ToLower()))
            {
                return Task.FromResult(false);
            }

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            existingUser.Password = user.Password;
            return Task.FromResult(true);
        }

        public Task<bool> DeleteUserAsync(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return Task.FromResult(false);
            }

            _users.Remove(user);
            return Task.FromResult(true);
        }

        public Task<int> GetTotalUsersAsync()
        {
            return Task.FromResult(_users.Count);
        }
    }
}

