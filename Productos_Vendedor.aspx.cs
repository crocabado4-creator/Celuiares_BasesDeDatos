using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Sistema_Tienda_Celulares.Datos;

namespace Sistema_Tienda_Celulares
{
    public partial class Productos_Vendedor : Page
    {
        private int idUsuario;
        private bool autorizado;
        private bool respuestaImagen;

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

            if (Request.QueryString["imagen"] != null)
            {
                respuestaImagen = true;

                MostrarImagen();

                return;
            }

            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            if (!int.TryParse(
                Convert.ToString(Session["IdUsuario"]),
                out idUsuario) || idUsuario <= 0)
            {
                pnlProductos.Visible = false;
                pnlDetalleProducto.Visible = false;

                Redireccionar("~/Inicio_Sesion.aspx");

                return;
            }

            try
            {
                autorizado = CargarUsuario();

                pnlProductos.Visible = autorizado;

                if (!autorizado)
                {
                    pnlDetalleProducto.Visible = false;

                    return;
                }

                if (!IsPostBack)
                {
                    pnlDetalleProducto.Visible = false;

                    CargarCategorias();

                    CargarProductos();
                }
            }
            catch (Exception ex)
            {
                MostrarError(
                    "No se pudo cargar la información de productos.",
                    ex);
            }
        }

        protected override void Render(HtmlTextWriter writer)
        {
            if (!respuestaImagen)
            {
                base.Render(writer);
            }
        }

        private void Redireccionar(string ruta)
        {
            Response.Redirect(
                ResolveUrl(ruta),
                false);

            Context.ApplicationInstance.CompleteRequest();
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
                MostrarAviso(
                    "El usuario no está disponible.");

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
                Redireccionar("~/Productos.aspx");

                return false;
            }

            if (!rol.Equals(
                "Vendedor",
                StringComparison.OrdinalIgnoreCase))
            {
                MostrarAviso(
                    "No tiene acceso a este módulo.");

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
            {
                return "U";
            }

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

        private string Moneda(decimal monto)
        {
            return "Bs " + monto.ToString(
                "N2",
                CultureInfo.GetCultureInfo("es-BO"));
        }

        private string UrlImagen(int idProducto)
        {
            return ResolveUrl(

                "~/Productos_Vendedor.aspx?imagen=" +

                idProducto.ToString());
        }

        private void MostrarImagen()
        {
            Response.Clear();

            Response.TrySkipIisCustomErrors = true;

            Response.SuppressFormsAuthenticationRedirect = true;

            Response.Cache.SetNoStore();

            try
            {
                int usuario;
                int producto;

                if (!int.TryParse(
                    Convert.ToString(Session["IdUsuario"]),
                    out usuario) || usuario <= 0)
                {
                    Response.StatusCode = 401;

                    return;
                }

                if (!int.TryParse(
                    Request.QueryString["imagen"],
                    out producto) || producto <= 0)
                {
                    Response.StatusCode = 400;

                    return;
                }

                object acceso = Conexion.Escalar(@"

                    SELECT COUNT(*)

                    FROM dbo.Usuarios u

                    INNER JOIN dbo.Roles r
                        ON u.IdRol = r.IdRol

                    WHERE u.IdUsuario = @Usuario

                    AND u.Estado = 1

                    AND r.Nombre IN
                    (
                        N'Administrador',
                        N'Vendedor'
                    )",

                    new SqlParameter(
                        "@Usuario", usuario));

                if (Convert.ToInt32(acceso) == 0)
                {
                    Response.StatusCode = 403;

                    return;
                }

                DataTable tabla = Conexion.Consultar(@"

                    SELECT
                        Imagen,
                        TipoImagen

                    FROM dbo.Productos

                    WHERE IdProducto = @Producto

                    AND Imagen IS NOT NULL",

                    new SqlParameter(
                        "@Producto", producto));

                if (tabla.Rows.Count == 0)
                {
                    Response.StatusCode = 404;

                    return;
                }

                byte[] imagen =
                    tabla.Rows[0]["Imagen"] as byte[];

                if (imagen == null || imagen.Length == 0)
                {
                    Response.StatusCode = 404;

                    return;
                }

                string tipo = ObtenerTipoImagen(imagen);

                if (string.IsNullOrEmpty(tipo))
                {
                    Response.StatusCode = 415;

                    return;
                }

                Response.ContentType = tipo;

                Response.AddHeader(
                    "X-Content-Type-Options",
                    "nosniff");

                Response.BinaryWrite(imagen);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    ex.ToString());

                Response.Clear();

                Response.StatusCode = 500;
            }
            finally
            {
                Context.ApplicationInstance
                    .CompleteRequest();
            }
        }

        private string ObtenerTipoImagen(byte[] imagen)
        {
            if (imagen == null)
            {
                return "";
            }

            if (imagen.Length >= 8 &&

                imagen[0] == 137 &&
                imagen[1] == 80 &&
                imagen[2] == 78 &&
                imagen[3] == 71 &&
                imagen[4] == 13 &&
                imagen[5] == 10 &&
                imagen[6] == 26 &&
                imagen[7] == 10)
            {
                return "image/png";
            }

            if (imagen.Length >= 3 &&

                imagen[0] == 255 &&
                imagen[1] == 216 &&
                imagen[2] == 255)
            {
                return "image/jpeg";
            }

            return "";
        }

        private void CargarCategorias()
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    IdCategoria,
                    Nombre

                FROM dbo.Categorias

                WHERE Estado = 1

                ORDER BY Nombre");

            ddlFiltroCategoria.Items.Clear();

            ddlFiltroCategoria.DataSource = tabla;

            ddlFiltroCategoria.DataTextField = "Nombre";

            ddlFiltroCategoria.DataValueField = "IdCategoria";

            ddlFiltroCategoria.DataBind();

            ddlFiltroCategoria.Items.Insert(
                0,
                new ListItem("Todas", "0"));
        }

        private void CargarProductos()
        {
            int categoria;

            if (!int.TryParse(
                ddlFiltroCategoria.SelectedValue,
                out categoria))
            {
                categoria = 0;
            }

            DataTable tabla = Conexion.Consultar(@"

                SELECT

                    p.IdProducto,

                    p.Codigo,

                    p.Nombre,

                    m.Nombre AS Marca,

                    c.Nombre AS Categoria,

                    ISNULL(p.Modelo, N'') AS Modelo,

                    p.PrecioCompra,

                    p.PrecioVenta,

                    ISNULL(s.Stock, 0) AS Stock,

                    p.StockMinimo,

                    p.Estado,

                    CAST(

                        CASE

                            WHEN p.Imagen IS NOT NULL

                            AND DATALENGTH(p.Imagen) >= 8

                            AND SUBSTRING(p.Imagen, 1, 8)
                                = 0x89504E470D0A1A0A

                            THEN 1

                            WHEN p.Imagen IS NOT NULL

                            AND DATALENGTH(p.Imagen) >= 3

                            AND SUBSTRING(p.Imagen, 1, 3)
                                = 0xFFD8FF

                            THEN 1

                            ELSE 0

                        END AS BIT

                    ) AS TieneImagen

                FROM dbo.Productos p

                INNER JOIN dbo.Marcas m
                    ON p.IdMarca = m.IdMarca

                INNER JOIN dbo.Categorias c
                    ON p.IdCategoria = c.IdCategoria

                LEFT JOIN dbo.VistaStock s
                    ON p.IdProducto = s.IdProducto

                WHERE
                (
                    @Buscar = N''

                    OR CHARINDEX(@Buscar, p.Nombre) > 0

                    OR CHARINDEX(@Buscar, p.Codigo) > 0

                    OR CHARINDEX(@Buscar, m.Nombre) > 0

                    OR CHARINDEX(
                        @Buscar,
                        ISNULL(p.Modelo, N'')
                    ) > 0

                    OR CHARINDEX(@Buscar, c.Nombre) > 0
                )

                AND
                (
                    @Categoria = 0

                    OR p.IdCategoria = @Categoria
                )

                ORDER BY p.IdProducto",

                new SqlParameter(
                    "@Buscar",
                    txtBuscar.Text.Trim()),

                new SqlParameter(
                    "@Categoria",
                    categoria));

            tabla.Columns.Add(
                "ImagenUrl",
                typeof(string));

            tabla.Columns.Add(
                "ClaseImagen",
                typeof(string));

            tabla.Columns.Add(
                "ClaseStock",
                typeof(string));

            tabla.Columns.Add(
                "ClaseEstado",
                typeof(string));

            tabla.Columns.Add(
                "TextoEstado",
                typeof(string));

            int color = 0;

            foreach (DataRow fila in tabla.Rows)
            {
                int idProducto =
                    Convert.ToInt32(
                        fila["IdProducto"]);

                bool tieneImagen =
                    Convert.ToBoolean(
                        fila["TieneImagen"]);

                fila["ImagenUrl"] =
                    tieneImagen

                    ? UrlImagen(idProducto)

                    : "";

                fila["ClaseImagen"] =
                    tieneImagen

                    ? "foto-producto foto-real"

                    : "foto-producto color-" + (color % 5);

                long stock =
                    Convert.ToInt64(
                        fila["Stock"]);

                int stockMinimo =
                    Convert.ToInt32(
                        fila["StockMinimo"]);

                fila["ClaseStock"] =
                    stock <= stockMinimo

                    ? "stock-bajo"

                    : "stock-normal";

                bool activo =
                    Convert.ToBoolean(
                        fila["Estado"]);

                fila["TextoEstado"] =
                    activo

                    ? "Activo"

                    : "Inactivo";

                fila["ClaseEstado"] =
                    activo

                    ? "estado-producto producto-activo"

                    : "estado-producto producto-inactivo";

                color++;
            }

            gvProductos.DataSource = tabla;

            gvProductos.DataBind();

            lblTotal.Text =

                tabla.Rows.Count.ToString() +

                (tabla.Rows.Count == 1

                ? " producto"

                : " productos");
        }

        protected void btnBuscar_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            try
            {
                lblAviso.Visible = false;

                pnlDetalleProducto.Visible = false;

                CargarProductos();
            }
            catch (Exception ex)
            {
                MostrarError(
                    "No se pudieron consultar los productos.",
                    ex);
            }
        }

        protected void ddlFiltroCategoria_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            btnBuscar_Click(sender, e);
        }

        protected void btnLimpiar_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            txtBuscar.Text = "";

            if (ddlFiltroCategoria.Items.FindByValue("0") != null)
            {
                ddlFiltroCategoria.SelectedValue = "0";
            }

            btnBuscar_Click(sender, e);
        }

        protected void gvProductos_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (!autorizado ||
                e.CommandName != "VerProducto")
            {
                return;
            }

            int idProducto;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out idProducto) || idProducto <= 0)
            {
                return;
            }

            try
            {
                VerDetalleProducto(idProducto);
            }
            catch (Exception ex)
            {
                MostrarError(
                    "No se pudo consultar el detalle del producto.",
                    ex);
            }
        }

        private void VerDetalleProducto(int idProducto)
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT

                    p.IdProducto,

                    p.Codigo,

                    p.Nombre,

                    p.Modelo,

                    p.PrecioCompra,

                    p.PrecioVenta,

                    p.StockMinimo,

                    p.Caracteristicas,

                    p.Imagen,

                    p.Estado,

                    m.Nombre AS Marca,

                    c.Nombre AS Categoria,

                    m.Estado AS EstadoMarca,

                    c.Estado AS EstadoCategoria,

                    ISNULL(s.Stock, 0) AS Stock

                FROM dbo.Productos p

                INNER JOIN dbo.Marcas m
                    ON p.IdMarca = m.IdMarca

                INNER JOIN dbo.Categorias c
                    ON p.IdCategoria = c.IdCategoria

                LEFT JOIN dbo.VistaStock s
                    ON p.IdProducto = s.IdProducto

                WHERE p.IdProducto = @Producto",

                new SqlParameter(
                    "@Producto",
                    idProducto));

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "El producto no existe.");

                return;
            }

            DataRow fila = tabla.Rows[0];

            lblDetalleNombre.Text =
                Server.HtmlEncode(
                    fila["Nombre"].ToString());

            lblDetalleCodigo.Text =
                Server.HtmlEncode(
                    fila["Codigo"].ToString());

            lblDetalleMarca.Text =
                Server.HtmlEncode(
                    fila["Marca"].ToString());

            lblDetalleCategoria.Text =
                Server.HtmlEncode(
                    fila["Categoria"].ToString());

            string modelo =
                fila["Modelo"].ToString();

            lblDetalleModelo.Text =
                string.IsNullOrWhiteSpace(modelo)

                ? "No registrado"

                : Server.HtmlEncode(modelo);

            lblDetallePrecioCompra.Text =
                Moneda(
                    Convert.ToDecimal(
                        fila["PrecioCompra"]));

            lblDetallePrecioVenta.Text =
                Moneda(
                    Convert.ToDecimal(
                        fila["PrecioVenta"]));

            long stock =
                Convert.ToInt64(
                    fila["Stock"]);

            int stockMinimo =
                Convert.ToInt32(
                    fila["StockMinimo"]);

            lblDetalleStock.Text =
                stock.ToString() + " unidades";

            lblDetalleStockMinimo.Text =
                stockMinimo.ToString() + " unidades";

            lblDetalleStock.CssClass =
                stock <= stockMinimo

                ? "texto-rojo"

                : "texto-verde";

            bool activo =
                Convert.ToBoolean(
                    fila["Estado"]);

            bool marcaActiva =
                Convert.ToBoolean(
                    fila["EstadoMarca"]);

            bool categoriaActiva =
                Convert.ToBoolean(
                    fila["EstadoCategoria"]);

            lblDetalleEstado.Text =
                activo

                ? "Activo"

                : "Inactivo";

            lblDetalleEstado.CssClass =
                activo

                ? "estado-producto producto-activo"

                : "estado-producto producto-inactivo";

            if (!activo || !marcaActiva || !categoriaActiva)
            {
                lblDisponibilidad.Text =
                    "No disponible";

                lblDisponibilidad.CssClass =
                    "texto-rojo";
            }
            else if (stock <= 0)
            {
                lblDisponibilidad.Text =
                    "Agotado";

                lblDisponibilidad.CssClass =
                    "texto-rojo";
            }
            else if (stock <= stockMinimo)
            {
                lblDisponibilidad.Text =
                    "Stock bajo";

                lblDisponibilidad.CssClass =
                    "texto-amarillo";
            }
            else
            {
                lblDisponibilidad.Text =
                    "Disponible";

                lblDisponibilidad.CssClass =
                    "texto-verde";
            }

            string caracteristicas =
                fila["Caracteristicas"].ToString();

            lblDetalleCaracteristicas.Text =

                string.IsNullOrWhiteSpace(caracteristicas)

                ? "No se registraron características para este producto."

                : Server.HtmlEncode(caracteristicas);

            byte[] imagen =
                fila["Imagen"] as byte[];

            bool tieneImagen =
                !string.IsNullOrEmpty(
                    ObtenerTipoImagen(imagen));

            imgDetalle.Visible =
                tieneImagen;

            imgDetalle.ImageUrl =
                tieneImagen

                ? UrlImagen(idProducto)

                : "";

            imgDetalle.AlternateText =
                fila["Nombre"].ToString();

            pnlSinImagen.Visible =
                !tieneImagen;

            lblAviso.Visible = false;

            pnlDetalleProducto.Visible = true;
        }

        protected void btnCerrarDetalle_Click(
            object sender, EventArgs e)
        {
            pnlDetalleProducto.Visible = false;
        }

        private void MostrarAviso(string mensaje)
        {
            lblAviso.Text =
                Server.HtmlEncode(mensaje);

            lblAviso.CssClass =
                "aviso-error";

            lblAviso.Visible = true;
        }

        private void MostrarError(
            string mensaje, Exception ex)
        {
            System.Diagnostics.Trace.TraceError(
                ex.ToString());

            if (Request.IsLocal)
            {
                mensaje += " Detalle: " + ex.Message;
            }

            MostrarAviso(mensaje);
        }

        protected void btnCerrarSesion_Click(
            object sender, EventArgs e)
        {
            Seguridad.CerrarSesion(this);
        }
    }
}