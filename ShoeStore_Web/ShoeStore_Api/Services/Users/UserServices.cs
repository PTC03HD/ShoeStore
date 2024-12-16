using GenericRepository.GenericRepository;
using ShoeStore_Api.Models.Tables;

namespace ShoeStore_Api.Services.Users
{
    public class UserServices : IUserServices
    {
        private readonly IGenericRepository<User, string> userRepo;
        public UserServices(IGenericRepository<User, string> userRepor)
        {
            this.userRepo = userRepor;
        }

        public bool deleteUser(string userId)
        {
            if(userId == null)
            {
                throw new ArgumentNullException("userId is null");
            }
            var deletedUser = this.userRepo.SelectWithKey(userId);
            if(deletedUser == null)
            {
                throw new ArgumentNullException("User don't existed!");
            }
            deletedUser.IsDelete = true;
            int result = this.userRepo.Update(deletedUser);
            userRepo.SaveChanges();
            return result > 0;
        }

        public bool unbanUser(string userId)
        {
            if (userId == null)
            {
                throw new ArgumentNullException("userId is null");
            }
            var unbanUser = this.userRepo.SelectWithKey(userId);
            if (unbanUser == null)
            {
                throw new ArgumentNullException("User don't existed!");
            }
            unbanUser.IsDelete = false;
            int result = this.userRepo.Update(unbanUser);
            userRepo.SaveChanges();
            return result > 0;
        }

        public User getUserById(string userId)
        {
            if (userId == null)
            {
                throw new ArgumentNullException("userId is null");
            }
            return userRepo.SelectWithKey(userId);
        }

        public User GetUserByEmail(string userEmail)
        {
            if (userEmail == null)
            {
                throw new ArgumentNullException("userId is null");
            }
            return userRepo.Select().Where(x => x.UserEmail == userEmail).FirstOrDefault();
        }

        public IEnumerable<User> getUsers()
        {
            return userRepo.Select().ToList();
        }

        public bool updateUser(User user)
        {
            if (user.UserId == null || user.UserEmail == null || user.Username == null)
            {
                throw new ArgumentNullException("user is null");
            }
            int result = userRepo.Update(user);
            userRepo.SaveChanges();
            return result > 0;
        }

        public bool AddUser(User user)
        {
            if (user.UserId == null || user.UserEmail == null || user.Username == null)
            {
                throw new ArgumentNullException("user is null");
            }
            user.IsDelete = false;
            int result = userRepo.Insert(user);
            userRepo.SaveChanges();
            return result > 0;
        }
    }
}
