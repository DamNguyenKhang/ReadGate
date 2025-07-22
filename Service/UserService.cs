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

        public User GetUserByEmail(string email) => _userRepository.FindByEmail(email);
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


        public int GetTotalCustomer() => _userRepository.FindTotalCustomer();
        
        public User GetCurrentUser()
        {
            return _currentUser;
        }

        public bool UpdateUser(User user) => _userRepository.Update(user);
    }
}