using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Sistema_Tienda_Celulares.Datos;

namespace Sistema_Tienda_Celulares
{
    public partial class Clientes_Vendedor : Page
    {
        private int idUsuario;
        private bool autorizado;

        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session["ClaveVista"] == null)
            {
                Session["ClaveVista"] =
                    Guid.NewGuid().ToString();
            }

            ViewStateUserKey =
                Session["ClaveVista"].ToString();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetNoStore();

            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            if (!int.TryParse(
                Convert.ToString(Session["IdUsuario"]),
                out idUsuario) || idUsuario <= 0)
            {
                Response.Redirect("~/Inicio_Sesion.aspx");
                return;
            }

            try
            {
                autorizado = CargarUsuario();

                pnlContenido.Visible = autorizado;

                if (!autorizado)
                {
                    pnlCliente.Visible = false;
                    pnlEstado.Visible = false;
                    return;
                }

                lblAcceso.Visible = false;

                if (!IsPostBack)
                {
                    pnlCliente.Visible = false;
                    pnlEstado.Visible = false;

                    lblAviso.Visible = false;
                    lblError.Visible = false;
                    lblErrorEstado.Visible = false;

                    CargarClientes();
                }
            }
            catch (SqlException)
            {
                autorizado = false;

                pnlContenido.Visible = false;
                pnlCliente.Visible = false;
                pnlEstado.Visible = false;

                MostrarAcceso(
                    "No se pudo consultar la información de clientes.");
            }
        }

        private bool CargarUsuario()
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT u.Nombre,
                       u.Correo,
                       r.Nombre AS Rol

                FROM dbo.Usuarios u

                INNER JOIN dbo.Roles r
                    ON u.IdRol = r.IdRol

                WHERE u.IdUsuario = @Id
                AND u.Estado = 1",

                new SqlParameter("@Id", idUsuario));

            if (tabla.Rows.Count != 1)
            {
                Seguridad.CerrarSesion(this);
                return false;
            }

            DataRow usuario = tabla.Rows[0];

            string nombre =
                usuario["Nombre"].ToString().Trim();

            string correo =
                usuario["Correo"].ToString();

            string rol =
                usuario["Rol"].ToString().Trim();

            if (string.Equals(
                rol,
                "Administrador",
                StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Clientes.aspx");
                return false;
            }

            if (!string.Equals(
                rol,
                "Vendedor",
                StringComparison.OrdinalIgnoreCase))
            {
                MostrarAcceso(
                    "No tiene acceso al módulo de clientes.");

                return false;
            }

            Session["Nombre"] = nombre;
            Session["Correo"] = correo;
            Session["Rol"] = rol;

            string iniciales =
                ObtenerIniciales(nombre);

            lblUsuario.Text =
                Server.HtmlEncode(nombre);

            lblUsuarioMenu.Text =
                Server.HtmlEncode(nombre);

            lblRol.Text = "Vendedor";
            lblRolMenu.Text = "Vendedor";

            lblInicial.Text =
                Server.HtmlEncode(iniciales);

            lblInicialMenu.Text =
                Server.HtmlEncode(iniciales);

            if (!TienePermiso())
            {
                MostrarAcceso(
                    "No tiene permiso para administrar clientes.");

                return false;
            }

            return true;
        }

        private bool TienePermiso()
        {
            object resultado = Conexion.Escalar(@"

                SELECT COUNT(*)

                FROM dbo.Usuarios u

                INNER JOIN dbo.Roles r
                    ON u.IdRol = r.IdRol

                INNER JOIN dbo.RolPermisos rp
                    ON r.IdRol = rp.IdRol

                INNER JOIN dbo.Permisos p
                    ON rp.IdPermiso = p.IdPermiso

                WHERE u.IdUsuario = @Usuario
                AND u.Estado = 1
                AND r.Nombre = N'Vendedor'
                AND p.Nombre = N'AdministrarClientes'",

                new SqlParameter(
                    "@Usuario", idUsuario));

            return Convert.ToInt32(resultado) > 0;
        }

        private string ObtenerIniciales(string nombre)
        {
            string[] partes = nombre.Split(
                new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            if (partes.Length == 0)
            {
                return "U";
            }

            if (partes.Length == 1)
            {
                return partes[0]
                    .Substring(0, 1).ToUpper();
            }

            return (
                partes[0].Substring(0, 1) +
                partes[1].Substring(0, 1)
            ).ToUpper();
        }

        private void CargarClientes()
        {
            string buscar = txtBuscar.Text.Trim();

            if (buscar.Length > 100)
            {
                buscar = buscar.Substring(0, 100);
            }

            DataTable tabla = Conexion.Consultar(@"

                SELECT

                    IdCliente,
                    Nombre,
                    CI,
                    Correo,
                    Telefono,
                    Estado,

                    CASE
                        WHEN Estado = 1
                        THEN 'Activo'
                        ELSE 'Inactivo'
                    END AS TextoEstado,

                    CASE
                        WHEN Estado = 1
                        THEN 'estado-cliente cliente-activo'
                        ELSE 'estado-cliente cliente-inactivo'
                    END AS ClaseEstado,

                    CASE
                        WHEN Estado = 1
                        THEN 'Desactivar cliente'
                        ELSE 'Activar cliente'
                    END AS AccionEstado

                FROM dbo.Clientes

                WHERE @Buscar = N''

                OR CHARINDEX(@Buscar, Nombre) > 0

                OR CHARINDEX(@Buscar, CI) > 0

                OR CHARINDEX(
                    @Buscar, ISNULL(Correo, '')) > 0

                OR CHARINDEX(
                    @Buscar, ISNULL(Telefono, '')) > 0

                ORDER BY IdCliente",

                new SqlParameter("@Buscar", buscar));

            gvClientes.DataSource = tabla;

            gvClientes.DataBind();

            lblTotal.Text = tabla.Rows.Count == 1
                ? "1 registro"
                : tabla.Rows.Count + " registros";
        }

        protected void btnBuscar_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
            {
                return;
            }

            BuscarClientes();
        }

        protected void btnLimpiar_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
            {
                return;
            }

            txtBuscar.Text = "";

            BuscarClientes();
        }

        private void BuscarClientes()
        {
            try
            {
                lblAviso.Visible = false;

                CargarClientes();
            }
            catch (SqlException)
            {
                MostrarAviso(
                    "No se pudieron consultar los clientes.",
                    false);
            }
        }

        protected void btnNuevoCliente_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
            {
                return;
            }

            hfIdCliente.Value = "0";

            lblTituloModal.Text = "Nuevo cliente";

            txtNombre.Text = "";
            txtCI.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";

            lblError.Text = "";
            lblError.Visible = false;

            lblAviso.Visible = false;

            pnlEstado.Visible = false;

            pnlCliente.Visible = true;
        }

        protected void gvClientes_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (!autorizado)
            {
                return;
            }

            int id;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out id) || id <= 0)
            {
                return;
            }

            try
            {
                if (e.CommandName == "EditarCliente")
                {
                    EditarCliente(id);
                }
                else if (e.CommandName == "CambiarEstado")
                {
                    AbrirEstado(id);
                }
            }
            catch (SqlException)
            {
                MostrarAviso(
                    "No se pudo consultar el cliente.",
                    false);
            }
        }

        private void EditarCliente(int id)
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT IdCliente,
                       Nombre,
                       CI,
                       Correo,
                       Telefono

                FROM dbo.Clientes

                WHERE IdCliente = @Id",

                new SqlParameter("@Id", id));

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "El cliente no existe.",
                    false);

                return;
            }

            DataRow cliente = tabla.Rows[0];

            hfIdCliente.Value = id.ToString();

            lblTituloModal.Text = "Editar cliente";

            txtNombre.Text =
                cliente["Nombre"].ToString();

            txtCI.Text =
                cliente["CI"].ToString();

            txtCorreo.Text =
                cliente["Correo"].ToString();

            txtTelefono.Text =
                cliente["Telefono"].ToString();

            lblError.Visible = false;
            lblAviso.Visible = false;

            pnlEstado.Visible = false;

            pnlCliente.Visible = true;
        }

        private bool CorreoValido(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
            {
                return true;
            }

            try
            {
                MailAddress direccion =
                    new MailAddress(correo);

                return string.Equals(
                    direccion.Address,
                    correo,
                    StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        protected void btnGuardar_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlCliente.Visible)
            {
                return;
            }

            lblError.Visible = false;

            string nombre = txtNombre.Text.Trim();

            string ci = txtCI.Text.Trim();

            string correo = txtCorreo.Text.Trim();

            string telefono = txtTelefono.Text.Trim();

            int id;

            if (!int.TryParse(
                hfIdCliente.Value, out id) || id < 0)
            {
                MostrarError(
                    "El cliente no es válido.");

                return;
            }

            if (nombre == "")
            {
                MostrarError(
                    "Ingrese el nombre del cliente.");

                return;
            }

            if (ci == "")
            {
                MostrarError(
                    "Ingrese el CI del cliente.");

                return;
            }

            if (nombre.Length > 100 ||
                ci.Length > 20 ||
                correo.Length > 100 ||
                telefono.Length > 20)
            {
                MostrarError(
                    "Revise la longitud de los campos.");

                return;
            }

            if (!CorreoValido(correo))
            {
                MostrarError(
                    "Ingrese un correo electrónico válido.");

                return;
            }

            try
            {
                Conexion.Ejecutar(@"

                    IF NOT EXISTS
                    (
                        SELECT 1

                        FROM dbo.Usuarios u

                        INNER JOIN dbo.Roles r
                            ON u.IdRol = r.IdRol

                        INNER JOIN dbo.RolPermisos rp
                            ON r.IdRol = rp.IdRol

                        INNER JOIN dbo.Permisos p
                            ON rp.IdPermiso = p.IdPermiso

                        WHERE u.IdUsuario = @Usuario
                        AND u.Estado = 1
                        AND r.Nombre = N'Vendedor'
                        AND p.Nombre = N'AdministrarClientes'
                    )

                    THROW 50300,
                    N'No tiene permiso para administrar clientes.', 1;

                    IF EXISTS
                    (
                        SELECT 1
                        FROM dbo.Clientes
                        WHERE CI = @CI
                        AND IdCliente <> @Id
                    )

                    THROW 50301,
                    N'El CI ya está registrado.', 1;

                    IF @Id = 0
                    BEGIN

                        INSERT INTO dbo.Clientes
                        (
                            Nombre,
                            CI,
                            Correo,
                            Telefono,
                            Estado
                        )
                        VALUES
                        (
                            @Nombre,
                            @CI,
                            @Correo,
                            @Telefono,
                            1
                        );

                    END
                    ELSE
                    BEGIN

                        UPDATE dbo.Clientes

                        SET Nombre = @Nombre,
                            CI = @CI,
                            Correo = @Correo,
                            Telefono = @Telefono

                        WHERE IdCliente = @Id;

                        IF @@ROWCOUNT = 0

                        THROW 50302,
                        N'El cliente no existe.', 1;

                    END",

                    new SqlParameter(
                        "@Usuario", idUsuario),

                    new SqlParameter(
                        "@Id", id),

                    new SqlParameter(
                        "@Nombre", nombre),

                    new SqlParameter(
                        "@CI", ci),

                    new SqlParameter(
                        "@Correo", SqlDbType.NVarChar, 100)
                    {
                        Value = correo == ""
                            ? (object)DBNull.Value
                            : correo
                    },

                    new SqlParameter(
                        "@Telefono", SqlDbType.NVarChar, 20)
                    {
                        Value = telefono == ""
                            ? (object)DBNull.Value
                            : telefono
                    });
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 ||
                    ex.Number == 2627)
                {
                    MostrarError(
                        "El CI ya está registrado.");
                }
                else if (ex.Number >= 50300 &&
                         ex.Number <= 50302)
                {
                    MostrarError(ex.Message);
                }
                else
                {
                    MostrarError(
                        "No se pudo guardar el cliente.");
                }

                return;
            }

            pnlCliente.Visible = false;

            txtBuscar.Text = "";

            try
            {
                CargarClientes();

                MostrarAviso(

                    id == 0
                    ? "Cliente registrado correctamente."
                    : "Cliente actualizado correctamente.",

                    true);
            }
            catch (SqlException)
            {
                MostrarAviso(
                    "El cliente se guardó, pero no se pudo actualizar la lista.",
                    false);
            }
        }

        private void AbrirEstado(int id)
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT Nombre, Estado

                FROM dbo.Clientes

                WHERE IdCliente = @Id",

                new SqlParameter("@Id", id));

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "El cliente no existe.",
                    false);

                return;
            }

            string nombre =
                tabla.Rows[0]["Nombre"].ToString();

            bool estado = Convert.ToBoolean(
                tabla.Rows[0]["Estado"]);

            hfIdEstado.Value = id.ToString();

            hfNuevoEstado.Value =
                estado ? "0" : "1";

            lblTituloEstado.Text =
                estado
                ? "Desactivar cliente"
                : "Activar cliente";

            lblConfirmacion.Text =
                Server.HtmlEncode(

                    estado
                    ? "¿Desea desactivar a " + nombre +
                      "? Sus registros de ventas se conservarán."

                    : "¿Desea activar nuevamente a " +
                      nombre + "?");

            btnConfirmarEstado.Text =
                estado
                ? "Desactivar"
                : "Activar";

            btnConfirmarEstado.CssClass =
                estado
                ? "boton-rojo"
                : "boton-azul";

            lblErrorEstado.Visible = false;
            lblAviso.Visible = false;

            pnlCliente.Visible = false;
            pnlEstado.Visible = true;
        }

        protected void btnConfirmarEstado_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlEstado.Visible)
            {
                return;
            }

            lblErrorEstado.Visible = false;

            int id;

            if (!int.TryParse(
                hfIdEstado.Value, out id) || id <= 0)
            {
                MostrarErrorEstado(
                    "El cliente no es válido.");

                return;
            }

            if (hfNuevoEstado.Value != "0" &&
                hfNuevoEstado.Value != "1")
            {
                MostrarErrorEstado(
                    "El estado no es válido.");

                return;
            }

            bool estado = hfNuevoEstado.Value == "1";

            try
            {
                Conexion.Ejecutar(@"

                    IF NOT EXISTS
                    (
                        SELECT 1

                        FROM dbo.Usuarios u

                        INNER JOIN dbo.Roles r
                            ON u.IdRol = r.IdRol

                        INNER JOIN dbo.RolPermisos rp
                            ON r.IdRol = rp.IdRol

                        INNER JOIN dbo.Permisos p
                            ON rp.IdPermiso = p.IdPermiso

                        WHERE u.IdUsuario = @Usuario
                        AND u.Estado = 1
                        AND r.Nombre = N'Vendedor'
                        AND p.Nombre = N'AdministrarClientes'
                    )

                    THROW 50300,
                    N'No tiene permiso para administrar clientes.', 1;

                    UPDATE dbo.Clientes

                    SET Estado = @Estado

                    WHERE IdCliente = @Id;

                    IF @@ROWCOUNT = 0

                    THROW 50302,
                    N'El cliente no existe.', 1;",

                    new SqlParameter(
                        "@Usuario", idUsuario),

                    new SqlParameter(
                        "@Id", id),

                    new SqlParameter(
                        "@Estado", estado));
            }
            catch (SqlException ex)
            {
                if (ex.Number == 50300 ||
                    ex.Number == 50302)
                {
                    MostrarErrorEstado(ex.Message);
                }
                else
                {
                    MostrarErrorEstado(
                        "No se pudo cambiar el estado del cliente.");
                }

                return;
            }

            pnlEstado.Visible = false;

            try
            {
                CargarClientes();

                MostrarAviso(

                    estado
                    ? "Cliente activado correctamente."
                    : "Cliente desactivado correctamente.",

                    true);
            }
            catch (SqlException)
            {
                MostrarAviso(
                    "El estado cambió, pero no se pudo actualizar la lista.",
                    false);
            }
        }

        protected void btnCancelar_Click(
            object sender, EventArgs e)
        {
            pnlCliente.Visible = false;

            pnlEstado.Visible = false;

            lblError.Visible = false;

            lblErrorEstado.Visible = false;
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text =
                Server.HtmlEncode(mensaje);

            lblError.Visible = true;
        }

        private void MostrarErrorEstado(string mensaje)
        {
            lblErrorEstado.Text =
                Server.HtmlEncode(mensaje);

            lblErrorEstado.Visible = true;
        }

        private void MostrarAcceso(string mensaje)
        {
            lblAcceso.Text =
                Server.HtmlEncode(mensaje);

            lblAcceso.Visible = true;
        }

        private void MostrarAviso(
            string mensaje, bool correcto)
        {
            lblAviso.Text =
                Server.HtmlEncode(mensaje);

            lblAviso.CssClass = correcto
                ? "aviso-correcto"
                : "aviso-error";

            lblAviso.Visible = true;
        }

        protected void btnCerrarSesion_Click(
            object sender, EventArgs e)
        {
            Seguridad.CerrarSesion(this);
        }
    }
}