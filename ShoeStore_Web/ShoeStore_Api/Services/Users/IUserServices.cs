using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Users
{
    public interface IUserServices
    {
        public IEnumerable<User> getUsers();

        public bool AddUser(User user);

        public bool updateUser(User user);

        public bool deleteUser(string userId);

        public bool unbanUser(string userId);

        public User getUserById(string userId);

        public User GetUserByEmail(string userEmail);
    }
}
