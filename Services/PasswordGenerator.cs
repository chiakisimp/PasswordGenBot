using System.Security.Cryptography;

namespace PasswordGenBot.Services
{
    public class PasswordGenerator
    {
        private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Digits = "0123456789";
        private const string SpecialCharacters = "!@#$%^&*()-_=+";

        public string GeneratePassword(
            int length,
            bool includeLowercase,
            bool includeUppercase,
            bool includeDigits,
            bool includeSpecialCharacters)
        {
            if (length < 6 || length > 64)
            {
                throw new ArgumentException(
                    "Длина пароля должна быть от 6 до 64 символов.");
            }

            string allCharacters = "";

            if (includeLowercase)
                allCharacters += Lowercase;
            if (includeUppercase)
                allCharacters += Uppercase;
            if (includeDigits)
                allCharacters += Digits;
            if (includeSpecialCharacters)
                allCharacters += SpecialCharacters;

            if (allCharacters.Length == 0)
            {
                throw new ArgumentException(
                    "Необходимо выбрать хотя бы один тип символов.");
            }

            var password = new List<char>();

            if (includeLowercase)
                password.Add(Lowercase[RandomNumberGenerator.GetInt32(Lowercase.Length)]);
            if (includeUppercase)
                password.Add(Uppercase[RandomNumberGenerator.GetInt32(Uppercase.Length)]);
            if (includeDigits)
                password.Add(Digits[RandomNumberGenerator.GetInt32(Digits.Length)]);
            if (includeSpecialCharacters)
                password.Add(SpecialCharacters[RandomNumberGenerator.GetInt32(SpecialCharacters.Length)]);

            while (password.Count < length)
                password.Add(allCharacters[RandomNumberGenerator.GetInt32(allCharacters.Length)]);

            for (int i = password.Count - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);
                (password[i], password[j]) = (password[j], password[i]);
            }

            return new string([.. password]);
        }
    }
}
