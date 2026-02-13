using System.Security.Cryptography;

namespace ApplicationConnectSql.Services
{
    public class RsaKeyService
    {
        private readonly RSA rsa;

        public RsaKeyService()
        {
            rsa = RSA.Create(2048);
        }

        public string GetPublicKey()
        {
            return Convert.ToBase64String(rsa.ExportRSAPublicKey());
        }

        public byte[] Decrypt(byte[] encryptedKey)
        {
            return rsa.Decrypt(encryptedKey, RSAEncryptionPadding.OaepSHA256);
        }
    }
}
