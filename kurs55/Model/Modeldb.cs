using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kurs55.Model
{
    public static class Modeldb
    {
        public static stroikaEntities1 _context;
        public static stroikaEntities1 GetContext()
        {
            if (_context == null)
            {
                _context = new stroikaEntities1();
            }
            return _context;
        }
    }
}
