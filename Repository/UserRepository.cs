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

        public List<User> FindAll() => FindAll();

        public User FindById(int userId) => FindById(userId);

        public bool Add(User user) => Add(user);
        
        public bool Update(User user) => Update(user);

        public bool Delete(int userId) => Delete(userId);

        public User FindByEmail(string email) => FindByAttribute("Email", email).FirstOrDefault();

    }
}
