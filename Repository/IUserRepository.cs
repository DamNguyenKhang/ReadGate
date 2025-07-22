using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace Repository
{
    public interface IUserRepository
    {
        public List<User> FindAll();
        public User FindById(int id);
        public User FindByEmail(string email);
        public bool Add(User user);
        public bool Update(User user);
        public bool Delete(int id);
        public int FindTotalCustomer();
    }
}
