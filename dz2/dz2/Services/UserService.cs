using dz2.Models;

namespace dz2.Services
{
    public class UserService : IUserService
    {
        private List<User> users = new List<User>()
        {
            new User
            {
                Name = "Alex",
                Password = "alex123",
                Email = "alex@gmail.com",
                age = 25
            },

            new User
            {
                Name = "Maria",
                Password = "maria456",
                Email = "maria@gmail.com",
                age = 30
            },

            new User
            {
                Name = "John",
                Password = "john789",
                Email = "john@gmail.com",
                age = 22
            },

            new User
            {
                Name = "Emma",
                Password = "emma111",
                Email = "emma@gmail.com",
                age = 28
            }
        };

        public List<User> GetUsers()
        {
            return users;
        }

        public User GetByName(string name)
        {
            return users.FirstOrDefault(x => x.Name == name);
        }

        public User GetByEmail(string email)
        {
            return users.FirstOrDefault(x => x.Email == email);
        }
    }
}