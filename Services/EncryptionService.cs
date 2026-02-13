using System.Security.Cryptography;
using System.Text;

namespace ApplicationConnectSql.Services
{
    public class EncryptionService
    {
        private readonly string key;
        private readonly string iv;

        public EncryptionService(IConfiguration config)
        {
            key = config["Encryption:key"];
            iv = config["Encryption:iv"];
        }

        public string Encrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.GenerateIV();
            //aes.IV = Encoding.UTF8.GetBytes(iv);

            using var encryptor = aes.CreateEncryptor();
            var bytes = Encoding.UTF8.GetBytes(plainText);

            var cipherBytes = encryptor.TransformFinalBlock(bytes, 0, bytes.Length);
            var result = aes.IV.Concat(cipherBytes).ToArray();
            return Convert.ToBase64String(cipherBytes);
        }
        public string Decrypt(string cipherText)
        {
            var fullbytes = Convert.FromBase64String(cipherText);
            var iv = fullbytes.Take(16).ToArray();
            var cipher = fullbytes.Skip(16).ToArray();
            
            using var aes = Aes.Create();
            aes.Key= Encoding.UTF8.GetBytes(key);
            aes.IV = iv;
            //aes.IV= Encoding.UTF8.GetBytes(iv);

            using var decryptor = aes.CreateDecryptor();

            var decrypted = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);

            return Encoding.UTF8.GetString(decrypted);
        }
    }
}
