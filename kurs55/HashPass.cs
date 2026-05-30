using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kurs55
{
    public class HashPass
    {
        public static string HashPasswordWithBcrypt(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, 12);
        }
        public static bool VerifyBcryptPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}
