using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using Sistema_Tienda_Celulares.Datos;

namespace Sistema_Tienda_Celulares
{
    public partial class Menu_Vendedor : Page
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
                pnlContenido.Visible = false;

                Response.Redirect(
                    "~/Inicio_Sesion.aspx", false);

                Context.ApplicationInstance.CompleteRequest();

                return;
            }

            try
            {
                autorizado = CargarUsuario();

                pnlContenido.Visible = autorizado;

                if (!autorizado)
                    return;

                btnNuevaVenta.Enabled =
                    TienePermiso("RegistrarVentas");

                if (!IsPostBack)
                {
                    CargarResumen();

                    CargarVentas();
                }
            }
            catch (Exception ex)
            {
                MostrarError(
                    "No se pudo cargar la información de inicio.",
                    ex);
            }
        }

        private bool CargarUsuario()
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    u.Nombre,
                    u.Correo,
                    r.Nombre AS Rol

                FROM dbo.Usuarios u

                INNER JOIN dbo.Roles r
                    ON u.IdRol = r.IdRol

                WHERE u.IdUsuario = @Usuario

                AND u.Estado = 1",

                new SqlParameter(
                    "@Usuario", idUsuario));

            if (tabla.Rows.Count != 1)
            {
                lblAviso.Text =
                    "El usuario no está disponible.";

                lblAviso.Visible = true;

                return false;
            }

            string nombre =
                tabla.Rows[0]["Nombre"].ToString().Trim();

            string rol =
                tabla.Rows[0]["Rol"].ToString().Trim();

            if (rol.Equals(
                "Administrador",
                StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect(
                    "~/Menu_Principal.aspx", false);

                Context.ApplicationInstance.CompleteRequest();

                return false;
            }

            if (!rol.Equals(
                "Vendedor",
                StringComparison.OrdinalIgnoreCase))
            {
                lblAviso.Text =
                    "No tiene acceso a este módulo.";

                lblAviso.Visible = true;

                return false;
            }

            Session["Nombre"] = nombre;

            Session["Correo"] =
                tabla.Rows[0]["Correo"].ToString();

            Session["Rol"] = rol;

            lblUsuario.Text =
                Server.HtmlEncode(nombre);

            lblUsuarioMenu.Text =
                Server.HtmlEncode(nombre);

            string iniciales =
                ObtenerIniciales(nombre);

            lblInicial.Text =
                Server.HtmlEncode(iniciales);

            lblInicialMenu.Text =
                Server.HtmlEncode(iniciales);

            return true;
        }

        private string ObtenerIniciales(string nombre)
        {
            string[] partes = nombre.Split(
                new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            if (partes.Length == 0)
                return "U";

            if (partes.Length == 1)
            {
                return partes[0]
                    .Substring(0, 1)
                    .ToUpper();
            }

            return (
                partes[0].Substring(0, 1) +
                partes[1].Substring(0, 1)
            ).ToUpper();
        }

        private bool TienePermiso(string permiso)
        {
            object resultado = Conexion.Escalar(@"

                SELECT COUNT(*)

                FROM dbo.VistaPermisosUsuario

                WHERE IdUsuario = @Usuario

                AND Rol = N'Vendedor'

                AND Permiso = @Permiso",

                new SqlParameter(
                    "@Usuario", idUsuario),

                new SqlParameter(
                    "@Permiso", permiso));

            return Convert.ToInt32(resultado) > 0;
        }

        private void CargarResumen()
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT

                    (
                        SELECT COUNT(*)

                        FROM dbo.Productos
                    ) AS TotalProductos,

                    (
                        SELECT COUNT(*)

                        FROM dbo.Productos

                        WHERE Estado = 1
                    ) AS ProductosActivos,

                    (
                        SELECT COUNT(*)

                        FROM dbo.Ventas
                    ) AS TotalVentas,

                    (
                        SELECT COUNT(*)

                        FROM dbo.Ventas

                        WHERE Estado = N'Confirmada'
                    ) AS VentasConfirmadas,

                    (
                        SELECT COUNT(*)

                        FROM dbo.Clientes
                    ) AS TotalClientes,

                    (
                        SELECT COUNT(*)

                        FROM dbo.Productos p

                        LEFT JOIN dbo.VistaStock s
                            ON p.IdProducto = s.IdProducto

                        WHERE p.Estado = 1

                        AND ISNULL(s.Stock, 0)
                            <= p.StockMinimo

                    ) AS StockBajo");

            if (tabla.Rows.Count == 0)
                return;

            DataRow fila = tabla.Rows[0];

            lblTotalProductos.Text =
                fila["TotalProductos"].ToString();

            lblProductosActivos.Text =
                fila["ProductosActivos"].ToString()
                + " activos";

            lblTotalVentas.Text =
                fila["TotalVentas"].ToString();

            lblVentasConfirmadas.Text =
                fila["VentasConfirmadas"].ToString()
                + " confirmadas";

            lblTotalClientes.Text =
                fila["TotalClientes"].ToString();

            lblStockBajo.Text =
                fila["StockBajo"].ToString();
        }

        private void CargarVentas()
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT TOP 5

                    IdVenta,

                    Cliente,

                    Vendedor,

                    FechaVenta,

                    Total,

                    Estado,

                    CASE Estado

                        WHEN N'Confirmada'
                            THEN 'estado confirmado'

                        WHEN N'Pendiente'
                            THEN 'estado pendiente'

                        ELSE 'estado cancelado'

                    END AS ClaseEstado

                FROM dbo.VistaVentas

                ORDER BY FechaVenta DESC, IdVenta DESC");

            tabla.Columns.Add(
                "NumeroVenta",
                typeof(string));

            foreach (DataRow fila in tabla.Rows)
            {
                fila["NumeroVenta"] =
                    "V-" +

                    Convert.ToInt32(
                        fila["IdVenta"])
                        .ToString("D6");
            }

            gvVentas.DataSource = tabla;

            gvVentas.DataBind();
        }

        protected void btnNuevaVenta_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            try
            {
                if (!TienePermiso("RegistrarVentas"))
                {
                    lblAviso.Text =
                        "No tiene permiso para registrar ventas.";

                    lblAviso.Visible = true;

                    return;
                }

                Response.Redirect(

                    "~/Ventas_Vendedor.aspx?nueva=1",

                    false);

                Context.ApplicationInstance
                    .CompleteRequest();
            }
            catch (Exception ex)
            {
                MostrarError(
                    "No se pudo abrir la nueva venta.",
                    ex);
            }
        }

        private void MostrarError(
            string mensaje,
            Exception ex)
        {
            System.Diagnostics.Trace.TraceError(
                ex.ToString());

            if (Request.IsLocal)
            {
                mensaje += " Detalle: " + ex.Message;
            }

            lblAviso.Text =
                Server.HtmlEncode(mensaje);

            lblAviso.Visible = true;
        }

        protected void btnCerrarSesion_Click(
            object sender, EventArgs e)
        {
            Seguridad.CerrarSesion(this);
        }
    }
}