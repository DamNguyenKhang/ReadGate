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

        public bool UpdateUser(User user) => _userRepository.Update(user);

        public int GetTotalCustomer() => _userRepository.FindTotalCustomer();
        
    }
}
