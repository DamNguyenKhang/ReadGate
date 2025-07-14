using DataAccess;
using Repository;

namespace Service
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        public UserService (IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public List<User> GetAllUser() => _userRepository.FindAll();

        public User GetUserById(int id) => _userRepository.FindById(id);

        public User AddUser(User user)
        {
            _userRepository.Add(user);
            return user;
        }
        public void DeleteUser(int id) => _userRepository.Delete(id);

    }
}
