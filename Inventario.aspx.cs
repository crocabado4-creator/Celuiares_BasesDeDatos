using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using Sistema_Tienda_Celulares.Datos;

namespace Sistema_Tienda_Celulares
{
    public partial class Inventario : System.Web.UI.Page
    {
        private bool autorizado = false;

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
            Response.Cache.SetCacheability(HttpCacheability.NoCache);

            int idUsuario;
            if (Session["IdUsuario"] == null || !int.TryParse(Session["IdUsuario"].ToString(), out idUsuario))
            {
                Seguridad.CerrarSesion(this);
                return;
            }

            autorizado = CargarUsuario(idUsuario);
            if (!autorizado)
            {
                Seguridad.CerrarSesion(this);
                return;
            }

            if (!IsPostBack)
            {
                CargarKPIs();
                CargarInventario(false);
            }
        }

        private bool CargarUsuario(int idUsuario)
        {
            string consulta = @"
                SELECT u.Nombre, u.Correo, r.Nombre AS Rol
                FROM dbo.Usuarios u
                INNER JOIN dbo.Roles r ON u.IdRol = r.IdRol
                WHERE u.IdUsuario = @IdUsuario AND u.Estado = 1";

            DataTable tabla = Conexion.Consultar(consulta, new SqlParameter("@IdUsuario", idUsuario));
            if (tabla.Rows.Count != 1) return false;

            string nombre = tabla.Rows[0]["Nombre"].ToString().Trim();
            string rol = tabla.Rows[0]["Rol"].ToString().Trim();

            if (!string.Equals(rol, "Administrador", StringComparison.OrdinalIgnoreCase))
                return false;

            string inicial = nombre.Length > 0 ? nombre.Substring(0, 1).ToUpper() : "U";

            lblUsuario.Text = Server.HtmlEncode(nombre);
            lblRol.Text = Server.HtmlEncode(rol);
            lblInicial.Text = Server.HtmlEncode(inicial);

            lblUsuarioMenu.Text = Server.HtmlEncode(nombre);
            lblRolMenu.Text = Server.HtmlEncode(rol);
            lblInicialMenu.Text = Server.HtmlEncode(inicial);

            return true;
        }

        private void CargarKPIs()
        {
            string consulta = @"
                SELECT
                    COUNT(*) AS Total,
                    ISNULL(SUM(CASE WHEN s.Stock > p.StockMinimo THEN 1 ELSE 0 END), 0) AS Disponibles,
                    ISNULL(SUM(CASE WHEN s.Stock > 0 AND s.Stock <= p.StockMinimo THEN 1 ELSE 0 END), 0) AS StockBajo,
                    ISNULL(SUM(CASE WHEN s.Stock = 0 THEN 1 ELSE 0 END), 0) AS Agotados
                FROM dbo.Productos p
                INNER JOIN dbo.VistaStock s ON p.IdProducto = s.IdProducto
                WHERE p.Estado = 1";

            DataTable dt = Conexion.Consultar(consulta);
            if (dt.Rows.Count > 0)
            {
                lblKpiTotal.Text = dt.Rows[0]["Total"].ToString();
                lblKpiDisponibles.Text = dt.Rows[0]["Disponibles"].ToString();
                lblKpiStockBajo.Text = dt.Rows[0]["StockBajo"].ToString();
                lblKpiAgotados.Text = dt.Rows[0]["Agotados"].ToString();
            }
        }

        private void CargarInventario(bool soloStockBajo)
        {
            string buscar = txtBuscar.Text.Trim();
            if (buscar.Length > 100) buscar = buscar.Substring(0, 100);

            string consulta = @"
                SELECT
                    p.IdProducto,
                    p.Codigo,
                    p.Nombre,
                    m.Nombre AS Marca,
                    c.Nombre AS Categoria,
                    s.Stock,
                    p.StockMinimo
                FROM dbo.Productos p
                INNER JOIN dbo.Marcas m ON p.IdMarca = m.IdMarca
                INNER JOIN dbo.Categorias c ON p.IdCategoria = c.IdCategoria
                INNER JOIN dbo.VistaStock s ON p.IdProducto = s.IdProducto
                WHERE p.Estado = 1
                AND (@Buscar = N'' OR CHARINDEX(@Buscar, p.Nombre) > 0 OR CHARINDEX(@Buscar, p.Codigo) > 0)
                AND (@SoloBajo = 0 OR s.Stock <= p.StockMinimo)
                ORDER BY p.IdProducto";

            SqlParameter paramBuscar = new SqlParameter("@Buscar", SqlDbType.NVarChar, 100) { Value = buscar };
            SqlParameter paramBajo = new SqlParameter("@SoloBajo", soloStockBajo ? 1 : 0);

            DataTable tabla = Conexion.Consultar(consulta, paramBuscar, paramBajo);
            gvInventario.DataSource = tabla;
            gvInventario.DataBind();
            lblTotalRegistros.Text = tabla.Rows.Count + " registros";
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;
            CargarInventario(false);
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;
            txtBuscar.Text = "";
            CargarKPIs();
            CargarInventario(false);
        }

        protected void btnStockBajo_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;
            CargarInventario(true);
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Seguridad.CerrarSesion(this);
        }
    }
}