using DataAccess;

namespace Repository
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly LibraryDbContext _context;
        public UserRepository(LibraryDbContext context) : base(context) 
        {
            _context = context;
        }

        public List<User> FindAll() => base.FindAll();

        public User FindById(int userId) => base.FindById(userId);

        public bool Add(User user) => base.Add(user);
        
        public bool Update(User user) => base.Update(user);

        public bool Delete(int userId) => base.Delete(userId);

        public User FindByEmail(string email) => _context.Users.FirstOrDefault(u => u.Email == email);

        public int FindTotalCustomer() => _context.Users.Where(u => u.Role.Equals("CUSTOMER")).Count();


    }
}
