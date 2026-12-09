
using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web.Security;
using System.Web.UI;

namespace Sistema_Tienda_Celulares
{
    public static class Seguridad
    {
        private const int Iteraciones = 600000;
        private const int LongitudSal = 16;
        private const int LongitudHash = 32;

        private const string Prefijo =
            "pbkdf2-sha256$600000$";


        // CREAR HASH DE CONTRASENA

        public static string CrearHashContrasena(string contrasena)
        {
            if (string.IsNullOrEmpty(contrasena))
            {
                throw new ArgumentException(
                    "La contraseña no puede estar vacía.");
            }

            byte[] sal = new byte[LongitudSal];

            using (var generador = RandomNumberGenerator.Create())
            {
                generador.GetBytes(sal);
            }

            byte[] hash = Derivar(contrasena, sal);

            return Prefijo +
                Convert.ToBase64String(sal) + "$" +
                Convert.ToBase64String(hash);
        }


        // CREAR HASH PARA RECUPERACION

        public static string CrearHash(string texto)
        {
            return CrearHashContrasena(texto);
        }


        // VERIFICAR CONTRASENA

        public static bool VerificarContrasena(
            string contrasena, string hash)
        {
            if (string.IsNullOrEmpty(contrasena) ||
                string.IsNullOrEmpty(hash))
            {
                return false;
            }

            string[] partes;

            // FORMATO NUEVO

            if (hash.StartsWith(Prefijo, StringComparison.Ordinal))
            {
                partes = hash.Substring(Prefijo.Length).Split('$');
            }

            // FORMATO ANTERIOR

            else if (hash.Length == 69 && hash.Contains(":"))
            {
                partes = hash.Split(':');
            }
            else
            {
                return false;
            }

            if (partes.Length != 2)
                return false;

            byte[] sal;
            byte[] esperado;

            try
            {
                sal = Convert.FromBase64String(partes[0]);
                esperado = Convert.FromBase64String(partes[1]);
            }
            catch (FormatException)
            {
                return false;
            }

            if (sal.Length != LongitudSal ||
                esperado.Length != LongitudHash)
            {
                return false;
            }

            byte[] obtenido = Derivar(contrasena, sal);

            int diferencia = 0;

            for (int i = 0; i < LongitudHash; i++)
            {
                diferencia |= obtenido[i] ^ esperado[i];
            }

            return diferencia == 0;
        }


        // GENERAR HASH PBKDF2

        private static byte[] Derivar(
            string contrasena, byte[] sal)
        {
            using (var derivador = new Rfc2898DeriveBytes(
                contrasena,
                sal,
                Iteraciones,
                HashAlgorithmName.SHA256))
            {
                return derivador.GetBytes(LongitudHash);
            }
        }


        // VALIDAR NUEVA CONTRASENA

        public static bool ValidarContrasena(string contrasena)
        {
            if (string.IsNullOrEmpty(contrasena))
                return false;

            // MINIMO 8 CARACTERES

            if (contrasena.Length < 8 ||
                contrasena.Length > 256)
                return false;

            // LETRA MAYUSCULA

            if (!Regex.IsMatch(contrasena, "[A-Z]"))
                return false;

            // LETRA MINUSCULA

            if (!Regex.IsMatch(contrasena, "[a-z]"))
                return false;

            // NUMERO

            if (!Regex.IsMatch(contrasena, "[0-9]"))
                return false;

            // SIMBOLO

            if (!Regex.IsMatch(contrasena,
                @"[\x21-\x2F\x3A-\x40\x5B-\x60\x7B-\x7E]"))
                return false;

            // EVITAR SALTOS DE LINEA

            if (contrasena.Contains("\r") ||
                contrasena.Contains("\n"))
                return false;

            return true;
        }


        // CERRAR SESION

        public static void CerrarSesion(Page pagina)
        {
            FormsAuthentication.SignOut();

            pagina.Session.Clear();
            pagina.Session.Abandon();

            pagina.Response.Redirect("Inicio_Sesion.aspx");
        }
    }
}
