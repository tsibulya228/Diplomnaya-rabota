using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kurs55.Model
{
    public interface IDbContext
    {
        IQueryable<employee> employee { get; }
        IQueryable<Role> Role { get; }
        IQueryable<Tovari> Tovari { get; }
        IQueryable<category> category { get; }
        IQueryable<Postavschiki> Postavschiki { get; }
        IQueryable<Client> Client { get; }
        IQueryable<Zakazi> Zakazi { get; }
        IQueryable<Zakaz_items> Zakaz_items { get; }
        IQueryable<OrderStatus> OrderStatus { get; }

        void Add<T>(T entity) where T : class;
        void Remove<T>(T entity) where T : class;
        int SaveChanges();
    }
}
