using dz2.Models;


namespace dz2.Services
{
    public interface IUserService
    {
        List<User> GetUsers();

        User GetByName(string name);

        User GetByEmail(string email);
    }
}
