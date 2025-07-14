using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public interface IGenericRepository<T> where T : class
    {
        List<T> FindAll();
        T? FindById(int id);
        bool Add(T entity);
        bool Update(T entity);
        bool Delete(int id);
    }
}
