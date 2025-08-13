using System;
using System.Security.Cryptography;

namespace ApiIncidentes.Utils
{
    public static class FolioGenerator
    {
        public static string Crear(string prefijo = "INC")
        {
            var utc = DateTime.UtcNow;
            var rnd = RandomNumberGenerator.GetInt32(1000, 9999);
            return $"{prefijo}-{utc:yyyyMMdd}-{rnd}";
        }
    }
}
