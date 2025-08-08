using System;
using Legaltech2025.Utils;

namespace Legaltech2025.Examples
{
    /// <summary>
    /// Ejemplo de autenticación 2FA (TOTP).
    /// </summary>
    public static class Ejemplo2FA
    {
        public static void Ejecutar()
        {
            string clave = "clave_secreta_demo";
            string codigo = TwoFactorUtil.GenerarCodigoTOTP(clave);
            Console.WriteLine($"Código 2FA generado: {codigo}");
        }
    }
}
