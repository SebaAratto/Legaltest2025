using System.Security.Cryptography;
using System.Text;

namespace Legaltech2025.Utils
{
    /// <summary>
    /// Utilidad para encriptación AES-256.
    /// </summary>
    public static class SeguridadUtil
    {
        public static byte[] EncriptarAES(string textoPlano, byte[] clave, byte[] iv)
        {
            using var aes = Aes.Create();
            aes.Key = clave;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            var plainBytes = Encoding.UTF8.GetBytes(textoPlano);
            return encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
        }
    }
}
