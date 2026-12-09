
using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Sistema_Tienda_Celulares.Datos;

namespace Sistema_Tienda_Celulares
{
    public partial class Verificar_Codigo : System.Web.UI.Page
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


        // CARGAR PAGINA

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetNoStore();


            // COMPROBAR SESION

            if (Session["CorreoRecuperacion"] == null)
            {
                Response.Redirect("Recuperar_contrasena.aspx");
                return;
            }


            // MOSTRAR CORREO

            lblCorreo.Text = Server.HtmlEncode(
                Session["CorreoRecuperacion"].ToString());


            // MOSTRAR PANEL CORRESPONDIENTE

            pnlCodigo.Visible =
                Session["TokenValidado"] == null;

            pnlNuevaContrasena.Visible =
                Session["TokenValidado"] != null;
        }


        // VERIFICAR CODIGO DE CUATRO DIGITOS

        protected void btnVerificar_Click(
            object sender, EventArgs e)
        {
            lblMensaje.Visible = true;


            // COMPROBAR SESION

            if (Session["CorreoRecuperacion"] == null)
            {
                Response.Redirect("Recuperar_contrasena.aspx");
                return;
            }

            if (Session["TokenValidado"] != null)
            {
                return;
            }


            // OBTENER CORREO

            string correo =
                Session["CorreoRecuperacion"].ToString();


            // UNIR LOS CUATRO NUMEROS

            string codigo = txtCodigo1.Text +
                            txtCodigo2.Text +
                            txtCodigo3.Text +
                            txtCodigo4.Text;


            // VALIDAR CODIGO

            if (txtCodigo1.Text.Length != 1 ||
                txtCodigo2.Text.Length != 1 ||
                txtCodigo3.Text.Length != 1 ||
                txtCodigo4.Text.Length != 1 ||
                !Regex.IsMatch(codigo, @"^[0-9]{4}\z"))
            {
                lblMensaje.Text =
                    "Ingrese los cuatro números correctamente.";

                return;
            }


            // COMPROBAR EXPIRACION E INTENTOS

            string consulta = @"
                UPDATE Usuarios

                SET IntentosRecuperacion =
                    IntentosRecuperacion + 1

                OUTPUT inserted.TokenRecuperacionHash

                WHERE Correo = @Correo
                AND Estado = 1
                AND ExpiracionRecuperacion > SYSUTCDATETIME()
                AND IntentosRecuperacion < 5
                AND TokenRecuperacionHash IS NOT NULL";


            object resultado = Conexion.Escalar(consulta,

                new SqlParameter("@Correo", correo));


            // COMPROBAR CODIGO RECIBIDO

            if (resultado == null ||
                resultado == DBNull.Value ||
                !Seguridad.VerificarContrasena(
                    codigo, resultado.ToString()))
            {
                lblMensaje.Text =
                    "Código incorrecto, vencido o sin intentos.";

                return;
            }


            // INVALIDAR CODIGO UTILIZADO

            string token = Seguridad.CrearHash(
                Guid.NewGuid().ToString("N"));


            string actualizar = @"
                UPDATE Usuarios

                SET TokenRecuperacionHash = @NuevoToken

                WHERE Correo = @Correo
                AND Estado = 1
                AND TokenRecuperacionHash = @TokenAnterior
                AND ExpiracionRecuperacion > SYSUTCDATETIME()";


            int filas = Conexion.Ejecutar(actualizar,

                new SqlParameter("@NuevoToken", token),

                new SqlParameter("@Correo", correo),

                new SqlParameter("@TokenAnterior",
                    resultado.ToString()));


            // COMPROBAR ACTUALIZACION

            if (filas != 1)
            {
                lblMensaje.Text =
                    "Solicite un nuevo código.";

                return;
            }


            // GUARDAR TOKEN VALIDADO

            Session["TokenValidado"] = token;


            // LIMPIAR CODIGO

            txtCodigo1.Text = "";
            txtCodigo2.Text = "";
            txtCodigo3.Text = "";
            txtCodigo4.Text = "";


            // MOSTRAR NUEVA CONTRASENA

            pnlCodigo.Visible = false;

            pnlNuevaContrasena.Visible = true;

            lblMensaje.Visible = false;
        }


        // GUARDAR NUEVA CONTRASENA

        protected void btnGuardar_Click(
            object sender, EventArgs e)
        {
            lblMensaje.Visible = true;


            // COMPROBAR VERIFICACION

            if (Session["TokenValidado"] == null ||
                Session["CorreoRecuperacion"] == null)
            {
                lblMensaje.Text =
                    "Primero debe verificar el código.";

                return;
            }


            // OBTENER CONTRASENAS

            string contrasena = txtNuevaContrasena.Text;

            string confirmar = txtConfirmar.Text;


            // LIMPIAR CONTRASENAS DEL FORMULARIO

            txtNuevaContrasena.Text = "";

            txtConfirmar.Text = "";


            // VALIDAR CAMPOS VACIOS

            if (contrasena == "" || confirmar == "")
            {
                lblMensaje.Text =
                    "Complete todos los campos.";

                return;
            }


            // VALIDAR REQUISITOS

            if (!Seguridad.ValidarContrasena(contrasena))
            {
                lblMensaje.Text =
                    "La contraseña debe contener mínimo 8 caracteres, " +
                    "una mayúscula, una minúscula, un número y un símbolo.";

                return;
            }


            // COMPARAR CONTRASENAS

            if (contrasena != confirmar)
            {
                lblMensaje.Text =
                    "Las contraseñas no coinciden.";

                return;
            }


            // OBTENER CORREO

            string correo =
                Session["CorreoRecuperacion"].ToString();


            // PROTEGER NUEVA CONTRASENA

            string hash =
                Seguridad.CrearHashContrasena(contrasena);


            // ACTUALIZAR CONTRASENA EN SQL SERVER

            string consulta = @"
                UPDATE Usuarios

                SET PasswordHash = @Hash,
                    TokenRecuperacionHash = NULL,
                    ExpiracionRecuperacion = NULL,
                    IntentosRecuperacion = 0

                WHERE Correo = @Correo
                AND Estado = 1
                AND TokenRecuperacionHash = @Token
                AND ExpiracionRecuperacion > SYSUTCDATETIME()";


            int filas = Conexion.Ejecutar(consulta,

                new SqlParameter("@Hash", hash),

                new SqlParameter("@Correo", correo),

                new SqlParameter("@Token",
                    Session["TokenValidado"].ToString()));


            // COMPROBAR ACTUALIZACION

            if (filas == 1)
            {
                Session.Remove("CorreoRecuperacion");

                Session.Remove("TokenValidado");


                // REGRESAR AL INICIO DE SESION

                Seguridad.CerrarSesion(this);
            }
            else
            {
                Session.Remove("TokenValidado");

                pnlCodigo.Visible = true;

                pnlNuevaContrasena.Visible = false;

                lblMensaje.Text =
                    "El código venció. Solicite uno nuevo.";
            }
        }


        // EVITAR DEVOLVER CONTRASENAS AL NAVEGADOR

        protected void Page_PreRender(object sender, EventArgs e)
        {
            txtNuevaContrasena.Text = "";

            txtConfirmar.Text = "";
        }
    }
}
