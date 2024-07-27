using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpStaff
    {
        [NotMapped]
        public DateTime? createSfStdate { get; set; }

        [NotMapped]
        public DateTime? createSfEndate { get; set; }

        [NotMapped]
        public DateTime? createSfBrthday { get; set; }

        [NotMapped]
        public DateTime? createSfChgdate { get; set; }

        [NotMapped]
        public DateTime? createSfCrdate { get; set; }

        public string? StatusDesc(int status)
        {
            if (status == 1) return "Active";
            if (status == 2) return "Suspended";
            if (status == 3) return "Gone";
            return null;
        }
    }

    public class PasswordGenerator
    {
        private static readonly char[] AvailableChars =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()".ToCharArray();

        public static string GeneratePassword(int length)
        {
            if (length < 1)
                throw new ArgumentException("Password length must be greater than 0.", nameof(length));

            using (var rng = new RNGCryptoServiceProvider())
            {
                var passwordChars = new char[length];
                var randomBytes = new byte[length];

                rng.GetBytes(randomBytes);

                for (int i = 0; i < length; i++)
                {
                    int index = randomBytes[i] % AvailableChars.Length;
                    passwordChars[i] = AvailableChars[index];
                }

                return new string(passwordChars);
            }
        }
    }
}
