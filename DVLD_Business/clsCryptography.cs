using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    namespace clsCryptography
    {
        public static class clsHashPassword
        {
            private const int SaltSize = 16;
            private const int HashSize = 32;
            private const int Iterations = 50_000;

            public class stHashPassword
            {
                public string Salt { get; set; }
                public string Hash { get; set; }
                public int Iterations { get; set; }
            }

            public static stHashPassword HashPassword(string password)
            {
                stHashPassword result = new stHashPassword();
                byte[] salt = new byte[SaltSize];
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(salt);
                }
                byte[] hash;
                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256))
                {
                    hash = pbkdf2.GetBytes(HashSize);
                }

                result.Salt = ToHex(salt);
                result.Hash = ToHex(hash);
                result.Iterations = Iterations;

                return result;
            }

            public static string HashTypedPassword(string username,string password)
            {
                byte[] salt = FromHex(DVLD_DataAccess.clsUserData.GetSaltByUsername(username));
                int iterations = DVLD_DataAccess.clsUserData.GetIterationsByUsername(username);

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256))
                {
                    byte[] computedHash = pbkdf2.GetBytes(HashSize);
                    return ToHex(computedHash);
                }
            }

            private static bool FixedTimeEquals(byte[] a, byte[] b)
            {
                if (a == null || b == null)
                    return false;

                if (a.Length != b.Length)
                    return false;

                int result = 0;

                for (int i = 0; i < a.Length; i++)
                {
                    result |= a[i] ^ b[i];
                }

                return result == 0;
            }

            private static string ToHex(byte[] bytes)
            {
                return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            }

            private static byte[] FromHex(string hex)
            {
                if (hex.Length % 2 != 0)
                    throw new ArgumentException("Invalid hexadecimal string.");

                byte[] bytes = new byte[hex.Length / 2];

                for (int i = 0; i < bytes.Length; i++)
                {
                    bytes[i] = Convert.ToByte(
                        hex.Substring(i * 2, 2),
                        16);
                }

                return bytes;
            }
        }
    }
}
