using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kurs55.Model
{
    public class DbContextWrapper : IDbContext
    {
        private readonly stroikaEntities1 _context;

        public DbContextWrapper(stroikaEntities1 context)
        {
            _context = context;
        }

        public IQueryable<employee> employee => _context.employee;
        public IQueryable<Role> Role => _context.Role;
        public IQueryable<Tovari> Tovari => _context.Tovari;
        public IQueryable<category> category => _context.category;
        public IQueryable<Postavschiki> Postavschiki => _context.Postavschiki;
        public IQueryable<Client> Client => _context.Client;
        public IQueryable<Zakazi> Zakazi => _context.Zakazi;
        public IQueryable<Zakaz_items> Zakaz_items => _context.Zakaz_items;
        public IQueryable<OrderStatus> OrderStatus => _context.OrderStatus;

        public void Add<T>(T entity) where T : class => _context.Set<T>().Add(entity);
        public void Remove<T>(T entity) where T : class => _context.Set<T>().Remove(entity);
        public int SaveChanges() => _context.SaveChanges();
    }
}
