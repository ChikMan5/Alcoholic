using System.Collections.Generic;
using System.Linq;
using Alcoholic.Model;
using AlcoholicModel = Alcoholic.Model.Alcoholic;

namespace Alcoholic.DAL
{
    /// <summary>
    /// Репозиторий для работы через Entity Framework.
    /// </summary>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly DataContext _context;

        public EntityRepository(DataContext context)
        {
            _context = context;
        }

        public void Add(T obj)
        {
            _context.Set<T>().Add(obj);
            _context.SaveChanges();
        }

        public void Delete(T obj)
        {
            _context.Set<T>().Remove(obj);
            _context.SaveChanges();
        }

        public List<T> ReadAll()
        {
            return _context.Set<T>().ToList();
        }

        public T ReadById(int id)
        {
            return _context.Set<T>().FirstOrDefault(x => x.Id == id);
        }

        public void Update(T obj)
        {
            var existing = _context.Set<T>().Find(obj.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(obj);
                _context.SaveChanges();
            }
        }
    }
}