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

        // Phương thức để đặt người dùng hiện tại
        public void SetCurrentUser(User user)
        {
            _currentUser = user;
        }

        // Phương thức để lấy người dùng hiện tại
        public User GetCurrentUser()
        {
            return _currentUser;
        }
    }
}