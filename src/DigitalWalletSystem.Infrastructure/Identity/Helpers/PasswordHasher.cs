using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using Konscious.Security.Cryptography;
using System.Security.Cryptography;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Identity.Security
{


    internal class Hasher
    {
        // ---- Argon2id configuration ----

        private const int SaltSize = 16; // 128-bit
        private const int KeySize = 32;  // 256-bit hash

        private const int MemorySize = 19 * 1024; // 19 MiB
        private const int Iterations = 2;
        private const int DegreeOfParallelism = 1;

        // ---- For passwords (salted using Argon2id) ----

        public (string Hash, string Salt) HashWithSalt(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Value cannot be empty.");

            var saltBytes = RandomNumberGenerator.GetBytes(SaltSize);

            using var argon2 = new Argon2id(
                Encoding.UTF8.GetBytes(value))
            {
                Salt = saltBytes,
                MemorySize = MemorySize,
                Iterations = Iterations,
                DegreeOfParallelism = DegreeOfParallelism
            };

            var hashBytes = argon2.GetBytes(KeySize);

            string salt = Convert.ToBase64String(saltBytes);
            string hash = Convert.ToBase64String(hashBytes);

            return (hash, salt);
        }

        public bool VerifyWithSalt(
            string value,
            string storedHash,
            string storedSalt)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            try
            {
                var saltBytes = Convert.FromBase64String(storedSalt);
                var storedHashBytes = Convert.FromBase64String(storedHash);

                if (saltBytes.Length != SaltSize ||
                    storedHashBytes.Length != KeySize)
                    return false;

                using var argon2 = new Argon2id(
                    Encoding.UTF8.GetBytes(value))
                {
                    Salt = saltBytes,
                    MemorySize = MemorySize,
                    Iterations = Iterations,
                    DegreeOfParallelism = DegreeOfParallelism
                };

                var computedHash = argon2.GetBytes(KeySize);

                return CryptographicOperations.FixedTimeEquals(
                    computedHash,
                    storedHashBytes
                );
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // ---- For tokens / one-time codes (no salt needed) ----

        public string HashWithoutSalt(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Value cannot be empty.");

            var bytes = Encoding.UTF8.GetBytes(value);
            var hashBytes = SHA256.HashData(bytes);

            return Convert.ToBase64String(hashBytes);
        }

        public bool VerifyWithoutSalt(string value, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(value) ||
                string.IsNullOrWhiteSpace(storedHash))
                return false;

            try
            {
                var computedHash = Convert.FromBase64String(
                    HashWithoutSalt(value));

                var storedHashBytes = Convert.FromBase64String(storedHash);

                return CryptographicOperations.FixedTimeEquals(
                    computedHash,
                    storedHashBytes
                );
            }
            catch (FormatException)
            {
                return false;
            }
        }

    }




    }
