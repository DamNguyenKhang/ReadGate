using DataAccess;

namespace Repository
{
    public class UserRepository
    {
        private readonly LibraryDbContext _context;
        public UserRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public List<User> GetAllUser() => _context.Users.ToList();

        public User GetUserById(int userId) => _context.Users.Find(userId);
        public User CreateUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        public User UpdateUser(int userId, User user)
        {
            User exisingUser = _context.Users.Find(userId);
            _context.Users.Update(user);
        }
    }
}
