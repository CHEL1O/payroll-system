using System;
using System.Security.Cryptography;

namespace PayrollSystem
{
    public static class Auth
    {
        public static int CurrentUserId;
        public static string CurrentLogin;
        public static string CurrentFullName;
        public static string CurrentRole;
        public static int? CurrentEmployeeId;

        public static bool VerifyPassword(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored))
                return false;

            string[] parts = stored.Split(':');
            if (parts.Length != 3)
                return false;

            int iterations;
            if (!int.TryParse(parts[0], out iterations))
                return false;

            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expected = Convert.FromBase64String(parts[2]);

            using (Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(password, salt, iterations))
            {
                byte[] actual = derive.GetBytes(expected.Length);
                return FixedTimeEquals(actual, expected);
            }
        }

        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            if (left.Length != right.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < left.Length; i++)
                diff |= left[i] ^ right[i];

            return diff == 0;
        }

        public static string HashPassword(string password)
        {
            const int iterations = 600000;
            byte[] salt = new byte[16];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(password, salt, iterations))
            {
                byte[] hash = derive.GetBytes(32);
                return iterations + ":" + Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
            }
        }

        public static bool IsInRole(params string[] roles)
        {
            if (string.IsNullOrEmpty(CurrentRole))
                return false;

            foreach (string role in roles)
            {
                if (string.Equals(role, CurrentRole, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }
    }
}
