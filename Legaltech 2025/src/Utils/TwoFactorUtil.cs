using System;
using System.Security.Cryptography;
using System.Text;

namespace Legaltech2025.Utils
{
    /// <summary>
    /// Utilidad para autenticación 2FA basada en TOTP.
    /// </summary>
    public static class TwoFactorUtil
    {
        public static string GenerarCodigoTOTP(string claveSecreta)
        {
            // Lógica simplificada (placeholder, usar librería TOTP real en producción)
            using var hmac = new HMACSHA1(Encoding.UTF8.GetBytes(claveSecreta));
            var timestamp = BitConverter.GetBytes(DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30);
            var hash = hmac.ComputeHash(timestamp);
            int offset = hash[hash.Length - 1] & 0x0F;
            int code = (hash[offset] & 0x7f) << 24 |
                       (hash[offset + 1] & 0xff) << 16 |
                       (hash[offset + 2] & 0xff) << 8 |
                       (hash[offset + 3] & 0xff);
            return (code % 1000000).ToString("D6");
        }
    }
}
