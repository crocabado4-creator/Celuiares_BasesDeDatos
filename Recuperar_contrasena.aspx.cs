
using System;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using Sistema_Tienda_Celulares.Datos;

namespace Sistema_Tienda_Celulares
{
    public partial class Recuperar_contrasena : System.Web.UI.Page
    {
        // SEGURIDAD DEL FORMULARIO

        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session["ClaveVista"] == null)
            {
                Session["ClaveVista"] = Guid.NewGuid().ToString();
            }

            ViewStateUserKey = Session["ClaveVista"].ToString();
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // BOTON ENVIAR CODIGO

        protected void btnEnviarCodigo_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();

            lblMensaje.Visible = true;

            // Validar correo electronico

            if (correo == "" || correo.Length > 100)
            {
                lblMensaje.Text = "Ingrese un correo válido.";
                return;
            }

            try
            {
                MailAddress direccion = new MailAddress(correo);

                if (direccion.Address != correo)
                {
                    lblMensaje.Text = "Ingrese un correo válido.";
                    return;
                }
            }
            catch (FormatException)
            {
                lblMensaje.Text = "Ingrese un correo válido.";
                return;
            }

            // Obtener la contraseña de aplicacion de Gmail

            string claveCorreo = Environment.GetEnvironmentVariable(
                "TECNOPHONE_SMTP_PASSWORD",
                EnvironmentVariableTarget.User);

            if (string.IsNullOrWhiteSpace(claveCorreo))
            {
                claveCorreo = Environment.GetEnvironmentVariable(
                    "TECNOPHONE_SMTP_PASSWORD");
            }

            // Comprobar la configuracion

            if (string.IsNullOrWhiteSpace(claveCorreo))
            {
                lblMensaje.Text =
                    "El servicio de correo no está configurado.";

                return;
            }

            // Eliminar espacios de la contraseña de aplicacion

            claveCorreo = claveCorreo.Replace(" ", "").Trim();

            if (claveCorreo.Length != 16)
            {
                lblMensaje.Text =
                    "La contraseña de aplicación debe tener 16 caracteres.";

                return;
            }

            // Generar codigo de cuatro numeros

            string codigo = GenerarCodigo();

            // Proteger el codigo

            string hash = Seguridad.CrearHash(codigo);

            // Guardar codigo en la base de datos

            string consulta = @"
                UPDATE Usuarios
                SET TokenRecuperacionHash = @Hash,
                    ExpiracionRecuperacion =
                        DATEADD(MINUTE, 10, SYSUTCDATETIME()),
                    IntentosRecuperacion = 0

                OUTPUT inserted.Correo

                WHERE Correo = @Correo
                AND Estado = 1
                AND (ExpiracionRecuperacion IS NULL
                OR ExpiracionRecuperacion <= SYSUTCDATETIME())";

            object resultado = Conexion.Escalar(consulta,
                new SqlParameter("@Hash", hash),
                new SqlParameter("@Correo", correo));

            // Enviar correo electronico

            if (resultado != null)
            {
                try
                {
                    EnviarCorreo(
                        resultado.ToString(),
                        codigo,
                        claveCorreo);

                    System.Diagnostics.Debug.WriteLine(
                        "Correo enviado correctamente al servidor SMTP.");
                }
                catch (SmtpException ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Error SMTP: " + ex.Message);

                    // Eliminar el codigo si el envio falla

                    Conexion.Ejecutar(@"
                        UPDATE Usuarios

                        SET TokenRecuperacionHash = NULL,
                            ExpiracionRecuperacion = NULL,
                            IntentosRecuperacion = 0

                        WHERE Correo = @Correo
                        AND TokenRecuperacionHash = @Hash",

                        new SqlParameter("@Correo", correo),
                        new SqlParameter("@Hash", hash));
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine(
                    "Cuenta no disponible o código todavía vigente.");
            }

            // Guardar correo durante la recuperacion

            Session["CorreoRecuperacion"] = correo;

            Session.Remove("TokenValidado");

            // Ir a la ventana de verificacion

            Response.Redirect("Verificar_Codigo.aspx");
        }


        // GENERAR CODIGO DE CUATRO DIGITOS

        private string GenerarCodigo()
        {
            byte[] datos = new byte[2];

            int numero;

            using (RandomNumberGenerator rng =
                RandomNumberGenerator.Create())
            {
                do
                {
                    rng.GetBytes(datos);

                    numero = BitConverter.ToUInt16(datos, 0);

                } while (numero >= 60000);
            }

            return (numero % 10000).ToString("D4");
        }


        // ENVIAR CORREO MEDIANTE GMAIL

        private void EnviarCorreo(string destino,
            string codigo, string claveCorreo)
        {
            string remitente = "joel.axel005@gmail.com";

            using (MailMessage mensaje = new MailMessage())
            {
                mensaje.From = new MailAddress(
                    remitente, "TecnoPhone");

                mensaje.To.Add(destino);

                mensaje.Subject =
                    "Recuperación de contraseña - TecnoPhone";

                mensaje.Body =
                    "Hola,\n\n" +

                    "Hemos recibido una solicitud para recuperar " +
                    "tu contraseña de TecnoPhone.\n\n" +

                    "Tu código de verificación es: " +
                    codigo + "\n\n" +

                    "El código es válido durante 10 minutos.\n\n" +

                    "Si no solicitaste este código, " +
                    "ignora este mensaje.\n\n" +

                    "Atentamente,\n" +
                    "TecnoPhone - Ventas e Inventario";

                using (SmtpClient smtp =
                    new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.DeliveryMethod =
                        SmtpDeliveryMethod.Network;

                    smtp.EnableSsl = true;

                    smtp.UseDefaultCredentials = false;

                    smtp.Credentials = new NetworkCredential(
                        remitente, claveCorreo);

                    smtp.Timeout = 20000;

                    smtp.Send(mensaje);
                }
            }
        }
    }
}
