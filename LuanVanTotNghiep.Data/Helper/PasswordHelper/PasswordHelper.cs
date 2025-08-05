using LuanVanTotNghiep.Data.ModelHelper.HashResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Helper.PasswordHelper
{
    public static class PasswordHelper
    {
        // LUÔN GIỮ ĐỘ DÀI CHUỖI = 256
        // KHÔNG ĐƯỢC XÓA/THÊM GÌ VÀO DÒNG NÀY
        // KHÔNG ĐƯỢC ĐỂ XUẤT HIỆN 2 GIÁ TRỊ GIỐNG NHAU
        const string COLLECTION_CHARS = @"ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789`~!@#$%^&*()_-+={[}]\|;:""\'<,>.?/abcdefghijklmnopqrstuvwxyzđáàảãạăắằẵẳặâấầẩẫậíìỉĩịúùủũụéèẻẽẹêếềễểệóòỏõọôốồổỗộơớờởỡợưứừửữựýỳỷỹỵĐÁÀẢÃẠĂẮẰẴẲẶÂẤẦẨẪẬÍÌỈĨỊÚÙỦŨỤÉÈẺẼẸÊẾỀỄỂỆÓÒỎÕỌÔỐỒỔỖỘƠỚỜỞỠỢƯỨỪỬỮỰÝỲỶỸỴƵƶẐẑĎďĆćĈĉČčḨḩḤḥḪḫṰṱṮṯŦŧȾⱦț";

        public static string CreateSalt(int min, int max)
        {
            const string mailCOLLECTION_CHARS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random rand = new Random();
            char[] salt = new char[rand.Next(min, max)];
            for (int i = 0; i < salt.Length; i++)
            {
                salt[i] = mailCOLLECTION_CHARS[rand.Next(mailCOLLECTION_CHARS.Length)];
            }

            string result = new String(salt);
            return result;
        }

        public static string CreateDigitOTP(int length)
        {
            const string digitsCollection = "0123456789";
            Random rand = new Random();
            char[] salt = new char[length];
            for (int i = 0; i < salt.Length; i++)
            {
                salt[i] = digitsCollection[rand.Next(digitsCollection.Length)];
            }

            return new string(salt);
        }

        public static string RandomNumber(int min, int max)
        {
            const string mailCOLLECTION_CHARS = "0123456789";
            Random rand = new Random();
            char[] salt = new char[rand.Next(min, max)];
            for (int i = 0; i < salt.Length; i++)
            {
                salt[i] = mailCOLLECTION_CHARS[rand.Next(mailCOLLECTION_CHARS.Length)];
            }

            string result = new String(salt);
            return result;
        }

        /// <summary>
        /// Mã hóa mật khẩu theo phương pháp SHA512
        /// </summary>
        /// <param name="plainText">Mật khẩu cần được mã hóa</param>
        /// <param name="salt">Chuỗi bổ sung tăng độ mạnh</param>
        /// <returns>Mật khẩu sau khi mã hóa có độ dài cố định 64 ký tự</returns>
        public static string EncryptSHA512(string plainText, string salt = "")
        {
            var sha512Hash = new SHA512Managed();
            string mixedPassword = plainText + salt + salt.Length.ToString();
            byte[] crypto = sha512Hash.ComputeHash(Encoding.UTF8.GetBytes(mixedPassword));
            string encodedPassword = string.Empty;
            foreach (byte theByte in crypto)
            {
                encodedPassword += COLLECTION_CHARS[(int)theByte % COLLECTION_CHARS.Length];
            }
            return encodedPassword;
        }

        public static byte[] HashHMACSHA512WithKey(string pwd, byte[] key)
        {
            HMACSHA512 hmac = new(key);
            var pwdByte = Encoding.UTF8.GetBytes(pwd);
            return hmac.ComputeHash(pwdByte);
        }

        public static HashResult HashHMACSHA512(string pwd)
        {
            var hashResult = new HashResult();
            HMACSHA512 hmac = new();
            var pwdByte = Encoding.UTF8.GetBytes(pwd);
            hashResult.Value = hmac.ComputeHash(pwdByte);
            hashResult.Key = hmac.Key;
            return hashResult;
        }

        // Creates a hashed version of the provided password along with a unique salt.
        // password: The plaintext password to be hashed.
        // passwordHash: Outputs the resulting password hash as a byte array.
        // passwordSalt: Outputs the unique salt used in hashing as a byte array.
        public static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            // Instantiate HMACSHA512 to generate a cryptographic hash and a unique key (salt).
            // The 'using' statement ensures that the HMACSHA512 instance is disposed of correctly after use.
            using (var hmac = new HMACSHA512())
            {
                // The Key property of HMACSHA512 provides a randomly generated salt.
                passwordSalt = hmac.Key; // Assign the generated salt to the output parameter.
                // Convert the plaintext password into a byte array using UTF-8 encoding.
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                // Compute the hash of the password bytes using the HMACSHA512 instance.
                passwordHash = hmac.ComputeHash(passwordBytes); // Assign the computed hash to the output parameter.
            }
        }
        // Verifies whether the provided password matches the stored hash using the stored salt.
        // password: The plaintext password to verify.
        // storedHash: The stored password hash to compare against.
        // storedSalt: The stored salt used during the original hashing process.
        // Return: True if the password is valid and matches the stored hash; otherwise, false.
        public static bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            // Instantiate HMACSHA512 with the stored salt as the key to ensure the same hashing parameters.
            // The 'using' statement ensures that the HMACSHA512 instance is disposed of correctly after use.
            using (var hmac = new HMACSHA512(storedSalt))
            {
                // Convert the plaintext password into a byte array using UTF-8 encoding.
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                // Compute the hash of the password bytes using the HMACSHA512 instance initialized with the stored salt.
                byte[] computedHash = hmac.ComputeHash(passwordBytes);
                // Compare the computed hash with the stored hash byte by byte.
                // SequenceEqual ensures that both byte arrays are identical in sequence and value.
                bool hashesMatch = computedHash.SequenceEqual(storedHash);
                // Return the result of the comparison.
                return hashesMatch;
            }
        }
    }
}
