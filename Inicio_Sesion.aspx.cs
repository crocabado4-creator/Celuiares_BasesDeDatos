using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Security;
using Sistema_Tienda_Celulares.Datos;

namespace Sistema_Tienda_Celulares
{
    public partial class Inicio_Sesion : System.Web.UI.Page
    {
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
            Response.Cache.SetNoStore();
        }

        protected void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string contrasena = txtContrasena.Text;

            txtContrasena.Text = "";

            lblMensaje.Visible = true;

            if (correo == "" || contrasena == "")
            {
                lblMensaje.Text = "Complete todos los campos.";
                return;
            }

            if (correo.Length > 100 || contrasena.Length > 256)
            {
                lblMensaje.Text = "Correo o contraseña incorrectos.";
                return;
            }

            try
            {
                string consulta = @"
                    SELECT u.IdUsuario,
                           u.Nombre,
                           u.Correo,
                           u.PasswordHash,
                           r.Nombre AS Rol
                    FROM Usuarios u
                    INNER JOIN Roles r ON u.IdRol = r.IdRol
                    WHERE u.Correo = @Correo
                    AND u.Estado = 1";

                DataTable tabla = Conexion.Consultar(
                    consulta,
                    new SqlParameter("@Correo", correo));

                if (tabla.Rows.Count != 1)
                {
                    lblMensaje.Text = "Correo o contraseña incorrectos.";
                    return;
                }

                DataRow usuario = tabla.Rows[0];

                string hash = usuario["PasswordHash"].ToString();

                if (string.IsNullOrWhiteSpace(hash))
                {
                    lblMensaje.Text = "Correo o contraseña incorrectos.";
                    return;
                }

                if (!Seguridad.VerificarContrasena(contrasena, hash))
                {
                    lblMensaje.Text = "Correo o contraseña incorrectos.";
                    return;
                }

                string rol = usuario["Rol"].ToString().Trim();
                string pagina;

                if (string.Equals(rol, "Administrador",
                    StringComparison.OrdinalIgnoreCase))
                {
                    rol = "Administrador";
                    pagina = "Menu_Principal.aspx";
                }
                else if (string.Equals(rol, "Vendedor",
                    StringComparison.OrdinalIgnoreCase))
                {
                    rol = "Vendedor";
                    pagina = "Menu_Vendedor.aspx";
                }
                else
                {
                    lblMensaje.Text = "El usuario no tiene un rol permitido.";
                    return;
                }

                Session.Clear();

                Session["IdUsuario"] = usuario["IdUsuario"];
                Session["Nombre"] = usuario["Nombre"];
                Session["Correo"] = usuario["Correo"];
                Session["Rol"] = rol;
                Session["ClaveVista"] = Guid.NewGuid().ToString();

                FormsAuthentication.SetAuthCookie(
                    usuario["IdUsuario"].ToString(),
                    chkRecordarme.Checked);

                lblMensaje.Visible = false;

                Response.Redirect(pagina, false);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                lblMensaje.Visible = true;

                lblMensaje.Text =
                    "No se pudo conectar con la base de datos. Intente nuevamente.";
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            txtContrasena.Text = "";
        }
    }
}