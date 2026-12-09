using Sistema_Tienda_Celulares.Datos;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Web;
using System.Web.UI.WebControls;
using WebGrease.Activities;

namespace Sistema_Tienda_Celulares
{
    public partial class Usuarios : System.Web.UI.Page
    {
        private bool autorizado;
        private int idUsuario;

        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session["ClaveVista"] == null)
                Session["ClaveVista"] = Guid.NewGuid().ToString();

            ViewStateUserKey = Session["ClaveVista"].ToString();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetNoStore();
            Response.Cache.SetCacheability(HttpCacheability.NoCache);

            if (!int.TryParse(Convert.ToString(Session["IdUsuario"]), out idUsuario))
            {
                Seguridad.CerrarSesion(this);
                return;
            }

            autorizado = CargarUsuario();

            if (!autorizado)
            {
                Seguridad.CerrarSesion(this);
                return;
            }

            if (!IsPostBack)
            {
                CerrarVentanas();

                lblAviso.Visible = false;

                CargarRoles();
                CargarUsuarios();
            }
        }

        private bool CargarUsuario()
        {
            DataTable tabla = Conexion.Consultar(@"
                SELECT u.Nombre, r.Nombre AS Rol
                FROM Usuarios u
                INNER JOIN Roles r ON u.IdRol = r.IdRol
                WHERE u.IdUsuario = @Id
                AND u.Estado = 1",
                new SqlParameter("@Id", idUsuario));

            if (tabla.Rows.Count != 1)
                return false;

            string nombre = tabla.Rows[0]["Nombre"].ToString();
            string rol = tabla.Rows[0]["Rol"].ToString();

            if (rol != "Administrador")
                return false;

            string inicial = nombre.Length > 0
                ? nombre.Substring(0, 1).ToUpper()
                : "U";

            lblUsuario.Text = Server.HtmlEncode(nombre);
            lblUsuarioMenu.Text = Server.HtmlEncode(nombre);

            lblRol.Text = Server.HtmlEncode(rol);
            lblRolMenu.Text = Server.HtmlEncode(rol);

            lblInicial.Text = Server.HtmlEncode(inicial);
            lblInicialMenu.Text = Server.HtmlEncode(inicial);

            return true;
        }

        private void CargarRoles()
        {
            DataTable tabla = Conexion.Consultar(@"
                SELECT IdRol, Nombre
                FROM Roles
                ORDER BY Nombre");

            ddlRol.DataSource = tabla;
            ddlRol.DataTextField = "Nombre";
            ddlRol.DataValueField = "IdRol";
            ddlRol.DataBind();

            ddlEditarRol.DataSource = tabla;
            ddlEditarRol.DataTextField = "Nombre";
            ddlEditarRol.DataValueField = "IdRol";
            ddlEditarRol.DataBind();
        }

        private void CargarUsuarios()
        {
            string buscar = txtBuscarUsuario.Text.Trim();

            gvUsuarios.DataSource = Conexion.Consultar(@"
                SELECT u.IdUsuario, u.Nombre,
                       u.Correo, u.NombreUsuario,
                       u.Telefono, u.Estado,
                       r.Nombre AS Rol
                FROM Usuarios u
                INNER JOIN Roles r ON u.IdRol = r.IdRol
                WHERE u.Nombre LIKE @Buscar
                OR u.Correo LIKE @Buscar
                OR u.NombreUsuario LIKE @Buscar
                ORDER BY u.Nombre",
                new SqlParameter("@Buscar", "%" + buscar + "%"));

            gvUsuarios.DataBind();

            lblTotal.Text = gvUsuarios.Rows.Count + " registros";
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            CargarUsuarios();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            txtBuscarUsuario.Text = "";
            CargarUsuarios();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            CerrarVentanas();

            txtNombre.Text = "";
            txtUsuario.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";

            txtContrasena.Text = "";
            txtConfirmarContrasena.Text = "";

            chkUsuarioActivo.Checked = true;

            pnlNuevoUsuario.Visible = true;
        }

        private bool CorreoValido(string correo)
        {
            try
            {
                MailAddress direccion = new MailAddress(correo);

                return direccion.Address == correo
                    && correo.Length <= 100;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private bool RolValido(int idRol)
        {
            object resultado = Conexion.Escalar(@"
                SELECT COUNT(*)
                FROM Roles
                WHERE IdRol = @Id",
                new SqlParameter("@Id", idRol));

            return Convert.ToInt32(resultado) == 1;
        }

        protected void btnGuardarUsuario_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            string nombre = txtNombre.Text.Trim();
            string usuario = txtUsuario.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            string contrasena = txtContrasena.Text;

            int idRol;

            if (nombre == "" || nombre.Length > 100
                || usuario == "" || usuario.Length > 50
                || telefono.Length > 20)
            {
                MostrarError("Revise los datos del usuario.");
                return;
            }

            if (!CorreoValido(correo))
            {
                MostrarError("Ingrese un correo electrónico válido.");
                return;
            }

            if (!int.TryParse(ddlRol.SelectedValue, out idRol)
                || !RolValido(idRol))
            {
                MostrarError("Seleccione un rol válido.");
                return;
            }

            if (!Seguridad.ValidarContrasena(contrasena))
            {
                MostrarError("La contraseña no cumple los requisitos.");
                return;
            }

            if (contrasena != txtConfirmarContrasena.Text)
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            try
            {
                string hash =
                    Seguridad.CrearHashContrasena(contrasena);

                Conexion.Ejecutar(@"
                    INSERT INTO Usuarios
                    (IdRol, Nombre, Correo, NombreUsuario,
                     Telefono, PasswordHash, Estado)
                    VALUES
                    (@Rol, @Nombre, @Correo, @Usuario,
                     @Telefono, @Hash, @Estado)",
                    new SqlParameter("@Rol", idRol),
                    new SqlParameter("@Nombre", nombre),
                    new SqlParameter("@Correo", correo),
                    new SqlParameter("@Usuario", usuario),
                    new SqlParameter("@Telefono",
                        telefono == ""
                        ? (object)DBNull.Value
                        : telefono),
                    new SqlParameter("@Hash", hash),
                    new SqlParameter("@Estado",
                        chkUsuarioActivo.Checked));

                CerrarVentanas();

                MostrarAviso("Usuario registrado correctamente.");
                CargarUsuarios();
            }
            catch (SqlException ex)
            {
                MostrarError(ex.Number == 2601 || ex.Number == 2627
                    ? "El correo o nombre de usuario ya está registrado."
                    : "No se pudo registrar el usuario.");
            }
        }

        protected void gvUsuarios_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (!autorizado)
                return;

            int id;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id))
                return;

            CerrarVentanas();

            hfIdUsuario.Value = id.ToString();

            if (e.CommandName == "EditarUsuario")
            {
                EditarUsuario(id);
            }
            else if (e.CommandName == "CambiarContrasena")
            {
                txtNuevaContrasena.Text = "";
                txtConfirmarNueva.Text = "";

                pnlContrasena.Visible = true;
            }
            else if (e.CommandName == "CambiarEstado")
            {
                PrepararEstado(id);
            }
        }

        private void EditarUsuario(int id)
        {
            DataTable tabla = Conexion.Consultar(@"
                SELECT IdRol, Nombre, Correo,
                       NombreUsuario, Telefono
                FROM Usuarios
                WHERE IdUsuario = @Id",
                new SqlParameter("@Id", id));

            if (tabla.Rows.Count == 0)
                return;

            DataRow fila = tabla.Rows[0];

            txtEditarNombre.Text = fila["Nombre"].ToString();
            txtEditarCorreo.Text = fila["Correo"].ToString();
            txtEditarUsuario.Text = fila["NombreUsuario"].ToString();
            txtEditarTelefono.Text = fila["Telefono"].ToString();

            ddlEditarRol.SelectedValue = fila["IdRol"].ToString();

            pnlEditarUsuario.Visible = true;
        }

        protected void btnGuardarEdicion_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            int id;
            int idRol;

            if (!int.TryParse(hfIdUsuario.Value, out id))
                return;

            if (!int.TryParse(ddlEditarRol.SelectedValue, out idRol)
                || !RolValido(idRol))
            {
                MostrarError("Seleccione un rol válido.");
                return;
            }

            string nombre = txtEditarNombre.Text.Trim();
            string correo = txtEditarCorreo.Text.Trim();
            string usuario = txtEditarUsuario.Text.Trim();
            string telefono = txtEditarTelefono.Text.Trim();

            if (nombre == "" || nombre.Length > 100
                || usuario == "" || usuario.Length > 50
                || telefono.Length > 20
                || !CorreoValido(correo))
            {
                MostrarError("Revise los datos ingresados.");
                return;
            }

            try
            {
                Conexion.Ejecutar(@"
                    UPDATE Usuarios
                    SET Nombre = @Nombre,
                        Correo = @Correo,
                        NombreUsuario = @Usuario,
                        Telefono = @Telefono,
                        IdRol = @Rol
                    WHERE IdUsuario = @Id
                    AND (
                        IdUsuario <> @Actual
                        OR IdRol = @Rol
                    )",
                    new SqlParameter("@Nombre", nombre),
                    new SqlParameter("@Correo", correo),
                    new SqlParameter("@Usuario", usuario),
                    new SqlParameter("@Telefono",
                        telefono == ""
                        ? (object)DBNull.Value
                        : telefono),
                    new SqlParameter("@Rol", idRol),
                    new SqlParameter("@Id", id),
                    new SqlParameter("@Actual", idUsuario));

                CerrarVentanas();

                MostrarAviso("Datos del usuario procesados.");
                CargarUsuarios();
            }
            catch (SqlException ex)
            {
                MostrarError(ex.Number == 2601 || ex.Number == 2627
                    ? "El correo o usuario ya está registrado."
                    : "No se pudo actualizar el usuario.");
            }
        }

        protected void btnCambiarContrasena_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            int id;

            if (!int.TryParse(hfIdUsuario.Value, out id))
                return;

            string contrasena = txtNuevaContrasena.Text;

            if (!Seguridad.ValidarContrasena(contrasena))
            {
                MostrarError("La contraseña no cumple los requisitos.");
                return;
            }

            if (contrasena != txtConfirmarNueva.Text)
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            try
            {
                Conexion.Ejecutar(@"
                    UPDATE Usuarios
                    SET PasswordHash = @Hash,
                        TokenRecuperacionHash = NULL,
                        ExpiracionRecuperacion = NULL,
                        IntentosRecuperacion = 0
                    WHERE IdUsuario = @Id",
                    new SqlParameter("@Hash",
                        Seguridad.CrearHashContrasena(contrasena)),
                    new SqlParameter("@Id", id));

                CerrarVentanas();

                MostrarAviso("Contraseña actualizada correctamente.");
            }
            catch (SqlException)
            {
                MostrarError("No se pudo cambiar la contraseña.");
            }
        }

        private void PrepararEstado(int id)
        {
            if (id == idUsuario)
            {
                MostrarAviso("No puede desactivar su propia cuenta.");
                return;
            }

            object resultado = Conexion.Escalar(@"
                SELECT Estado
                FROM Usuarios
                WHERE IdUsuario = @Id",
                new SqlParameter("@Id", id));

            if (resultado == null)
                return;

            bool activo = Convert.ToBoolean(resultado);

            ddlEstadoUsuario.SelectedValue =
                activo ? "0" : "1";

            pnlEstadoUsuario.Visible = true;
        }

        protected void btnConfirmarEstado_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            int id;

            if (!int.TryParse(hfIdUsuario.Value, out id))
                return;

            if (id == idUsuario)
            {
                MostrarError("No puede cambiar el estado de su cuenta.");
                return;
            }

            if (ddlEstadoUsuario.SelectedValue != "0"
                && ddlEstadoUsuario.SelectedValue != "1")
            {
                MostrarError("Seleccione un estado válido.");
                return;
            }

            bool activo = ddlEstadoUsuario.SelectedValue == "1";

            try
            {
                int resultado = Conexion.Ejecutar(@"
                    UPDATE Usuarios
                    SET Estado = @Estado
                    WHERE IdUsuario = @Id
                    AND (
                        @Estado = 0
                        OR PasswordHash IS NOT NULL
                    )",
                    new SqlParameter("@Estado", activo),
                    new SqlParameter("@Id", id));

                if (resultado == 0)
                {
                    MostrarError("El usuario necesita una contraseña antes de activarse.");
                    return;
                }

                CerrarVentanas();

                MostrarAviso(activo
                    ? "Usuario activado correctamente."
                    : "Usuario desactivado correctamente.");

                CargarUsuarios();
            }
            catch (SqlException)
            {
                MostrarError("No se pudo cambiar el estado.");
            }
        }

        private void CerrarVentanas()
        {
            pnlNuevoUsuario.Visible = false;
            pnlEditarUsuario.Visible = false;
            pnlContrasena.Visible = false;
            pnlEstadoUsuario.Visible = false;

            lblError.Visible = false;

            txtContrasena.Text = "";
            txtConfirmarContrasena.Text = "";

            txtNuevaContrasena.Text = "";
            txtConfirmarNueva.Text = "";
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            CerrarVentanas();
        }

        protected void btnCerrarModal_Click(object sender, EventArgs e)
        {
            CerrarVentanas();
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }

        private void MostrarAviso(string mensaje)
        {
            lblAviso.Text = Server.HtmlEncode(mensaje);
            lblAviso.Visible = true;
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Seguridad.CerrarSesion(this);
        }
    }
}