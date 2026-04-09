using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace TrainigService.Servies.Helper
{
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }
        public static bool Verify(string password, string hash)
        {
            string hashedPassword = Hash(password);
            return hashedPassword.Equals(hash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
