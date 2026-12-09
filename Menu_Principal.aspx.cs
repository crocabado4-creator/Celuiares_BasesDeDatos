
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using Sistema_Tienda_Celulares.Datos;

namespace Sistema_Tienda_Celulares
{
    public partial class Menu_Principal : System.Web.UI.Page
    {
        // PROTEGER FORMULARIO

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
            Response.Cache.SetCacheability(HttpCacheability.NoCache);

            // COMPROBAR SESION

            int idUsuario;

            if (Session["IdUsuario"] == null ||
                !int.TryParse(Session["IdUsuario"].ToString(), out idUsuario))
            {
                Seguridad.CerrarSesion(this);
                return;
            }

            // CARGAR USUARIO

            if (!CargarUsuario(idUsuario))
            {
                Seguridad.CerrarSesion(this);
                return;
            }

            // CARGAR INFORMACION DE LA BASE DE DATOS

            if (!IsPostBack)
            {
                CargarResumen();
                CargarVentas();
            }
        }


        // CARGAR DATOS DEL USUARIO

        private bool CargarUsuario(int idUsuario)
        {
            string consulta = @"
                SELECT u.Nombre,
                       u.Correo,
                       r.Nombre AS Rol
                FROM dbo.Usuarios u
                INNER JOIN dbo.Roles r
                    ON u.IdRol = r.IdRol
                WHERE u.IdUsuario = @IdUsuario
                AND u.Estado = 1";

            DataTable tabla = Conexion.Consultar(
                consulta,
                new SqlParameter("@IdUsuario", idUsuario));

            if (tabla.Rows.Count != 1)
            {
                return false;
            }

            string nombre = tabla.Rows[0]["Nombre"].ToString().Trim();
            string correo = tabla.Rows[0]["Correo"].ToString();
            string rol = tabla.Rows[0]["Rol"].ToString().Trim();

            // COMPROBAR ROL

            if (!string.Equals(rol, "Administrador",
                StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // OBTENER INICIAL

            string inicial = "U";

            if (nombre.Length > 0)
            {
                inicial = nombre.Substring(0, 1).ToUpper();
            }

            // GUARDAR DATOS EN LA SESION

            Session["Nombre"] = nombre;
            Session["Correo"] = correo;
            Session["Rol"] = rol;

            // MOSTRAR USUARIO SUPERIOR

            lblUsuario.Text = Server.HtmlEncode(nombre);
            lblRol.Text = Server.HtmlEncode(rol);
            lblInicial.Text = Server.HtmlEncode(inicial);

            // MOSTRAR USUARIO LATERAL

            lblUsuarioMenu.Text = Server.HtmlEncode(nombre);
            lblRolMenu.Text = Server.HtmlEncode(rol);
            lblInicialMenu.Text = Server.HtmlEncode(inicial);

            return true;
        }


        // CARGAR RESUMEN DEL PANEL

        private void CargarResumen()
        {
            string consulta = @"
                SELECT

                (SELECT COUNT(*)
                 FROM dbo.Productos) AS TotalProductos,

                (SELECT COUNT(*)
                 FROM dbo.Productos
                 WHERE Estado = 1) AS ProductosActivos,

                (SELECT COUNT(*)
                 FROM dbo.Ventas) AS TotalVentas,

                (SELECT COUNT(*)
                 FROM dbo.Ventas
                 WHERE Estado = N'Confirmada') AS VentasConfirmadas,

                (SELECT COUNT(*)
                 FROM dbo.Clientes) AS TotalClientes,

                (SELECT COUNT(*)
                 FROM dbo.Productos p
                 INNER JOIN dbo.VistaStock s
                    ON p.IdProducto = s.IdProducto
                 WHERE p.Estado = 1
                 AND s.Stock <= p.StockMinimo) AS StockBajo";

            DataTable tabla = Conexion.Consultar(consulta);

            DataRow fila = tabla.Rows[0];

            // TOTAL DE PRODUCTOS

            lblProductos.Text =
                fila["TotalProductos"].ToString();

            lblProductosActivos.Text =
                fila["ProductosActivos"].ToString() + " activos";

            // TOTAL DE VENTAS

            lblVentas.Text =
                fila["TotalVentas"].ToString();

            lblVentasConfirmadas.Text =
                fila["VentasConfirmadas"].ToString() + " confirmadas";

            // TOTAL DE CLIENTES

            lblClientes.Text =
                fila["TotalClientes"].ToString();

            // STOCK BAJO

            lblStockBajo.Text =
                fila["StockBajo"].ToString();
        }


        // CARGAR ULTIMAS CINCO VENTAS

        private void CargarVentas()
        {
            string consulta = @"
                SELECT TOP 5
                    IdVenta,
                    Cliente,
                    Vendedor,
                    FechaVenta,
                    Total,
                    Estado
                FROM dbo.VistaVentas
                ORDER BY FechaVenta DESC, IdVenta DESC";

            DataTable tabla = Conexion.Consultar(consulta);

            gvVentas.DataSource = tabla;
            gvVentas.DataBind();
        }


        // COLOR DE LOS ESTADOS

        protected string ClaseEstado(object valor)
        {
            string estado = Convert.ToString(valor);

            if (estado == "Confirmada")
            {
                return "estado confirmada";
            }

            if (estado == "Pendiente")
            {
                return "estado pendiente";
            }

            if (estado == "Cancelada")
            {
                return "estado cancelada";
            }

            return "estado";
        }


        // CERRAR SESION

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Seguridad.CerrarSesion(this);
        }
    }
}
