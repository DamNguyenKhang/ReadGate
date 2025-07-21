using DataAccess;
using Repository;

namespace Service
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        private User _currentUser; // Lưu thông tin người dùng hiện tại

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public List<User> GetAllUser() => _userRepository.FindAll();

        public User GetUserById(int id) => _userRepository.FindById(id);

        public bool AddUser(User user)
        {
            // Kiểm tra email đã tồn tại chưa
            bool isEmailExisted = _userRepository.FindByEmail(user.Email) != null;

            if (isEmailExisted)
            {
                throw new Exception("Email already exists");
            }

            return _userRepository.Add(user);
        }

        public void DeleteUser(int id) => _userRepository.Delete(id);
        public void SetCurrentUser(User user)
        {
            _currentUser = user;
        }

        public User GetCurrentUser()
        {
            return _currentUser;
        }

        public void UpdateUser(User user)
        {
            var existingUser = _userRepository.FindByEmail(user.Email);
            if (existingUser != null && existingUser.UserId != user.UserId)
            {
                throw new Exception("Email already exists");
            }
            _userRepository.Update(user);
            _currentUser = user;
        }
    }
}