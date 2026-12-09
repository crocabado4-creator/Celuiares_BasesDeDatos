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
    public partial class Ventas : Page
    {
        private int idUsuario;
        private bool autorizado;
        private bool puedeCancelar;
        private bool puedePagar;

        private int MarcaSeleccionada
        {
            get
            {
                return Convert.ToInt32(
                    ViewState["MarcaSeleccionada"] ?? 0);
            }
            set
            {
                ViewState["MarcaSeleccionada"] = value;
            }
        }

        private int ClienteSeleccionado
        {
            get
            {
                return Convert.ToInt32(
                    ViewState["ClienteSeleccionado"] ?? 0);
            }
            set
            {
                ViewState["ClienteSeleccionado"] = value;
            }
        }

        private int ProductoSeleccionado
        {
            get
            {
                return Convert.ToInt32(
                    ViewState["ProductoSeleccionado"] ?? 0);
            }
            set
            {
                ViewState["ProductoSeleccionado"] = value;
            }
        }

        private int VentaSeleccionada
        {
            get
            {
                return Convert.ToInt32(
                    ViewState["VentaSeleccionada"] ?? 0);
            }
            set
            {
                ViewState["VentaSeleccionada"] = value;
            }
        }

        private string AccionVenta
        {
            get
            {
                return Convert.ToString(
                    ViewState["AccionVenta"]);
            }
            set
            {
                ViewState["AccionVenta"] = value;
            }
        }

        private DataTable Carrito
        {
            get
            {
                if (Session["CarritoAdministrador"] == null)
                {
                    Session["CarritoAdministrador"] =
                        CrearCarrito();
                }

                return (DataTable)
                    Session["CarritoAdministrador"];
            }
            set
            {
                Session["CarritoAdministrador"] = value;
            }
        }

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
                pnlVentas.Visible = false;
                pnlNuevaVenta.Visible = false;

                CerrarModales();

                Redireccionar("~/Inicio_Sesion.aspx");

                return;
            }

            try
            {
                autorizado = CargarUsuario();

                if (!autorizado)
                {
                    pnlVentas.Visible = false;
                    pnlNuevaVenta.Visible = false;

                    CerrarModales();

                    return;
                }

                puedeCancelar =
                    TienePermiso("CancelarVentas");

                puedePagar =
                    TienePermiso("RegistrarPagos");

                if (!IsPostBack)
                {
                    CerrarModales();

                    MostrarVentas();

                    if (Request.QueryString["nueva"] == "1" ||
                        Request.QueryString["accion"] == "nueva")
                    {
                        AbrirNuevaVenta();
                    }

                    if (Session["MensajeVentaAdmin"] != null)
                    {
                        MostrarAviso(
                            Session["MensajeVentaAdmin"].ToString(),
                            true);

                        Session.Remove("MensajeVentaAdmin");
                    }
                }
            }
            catch (Exception ex)
            {
                autorizado = false;

                pnlVentas.Visible = false;
                pnlNuevaVenta.Visible = false;

                CerrarModales();

                MostrarAviso(
                    MensajeError(
                        "No se pudo cargar el módulo de ventas.",
                        ex),
                    false);
            }
        }

        private void Redireccionar(string ruta)
        {
            Response.Redirect(
                ResolveUrl(ruta), false);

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

                new SqlParameter("@Usuario", idUsuario));

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "El usuario no está disponible.",
                    false);

                return false;
            }

            DataRow fila = tabla.Rows[0];

            string rol = fila["Rol"].ToString().Trim();

            if (rol.Equals(
                "Vendedor",
                StringComparison.OrdinalIgnoreCase))
            {
                Redireccionar("~/Ventas_Vendedor.aspx");

                return false;
            }

            if (!rol.Equals(
                "Administrador",
                StringComparison.OrdinalIgnoreCase))
            {
                MostrarAviso(
                    "No tiene acceso a este módulo.",
                    false);

                return false;
            }

            string nombre =
                fila["Nombre"].ToString().Trim();

            Session["Nombre"] = nombre;
            Session["Correo"] = fila["Correo"].ToString();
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

            if (!TienePermiso("RegistrarVentas"))
            {
                MostrarAviso(
                    "No tiene permiso para registrar ventas.",
                    false);

                return false;
            }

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
                return partes[0].Substring(0, 1).ToUpper();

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
                AND Rol = N'Administrador'
                AND Permiso = @Permiso",

                new SqlParameter("@Usuario", idUsuario),

                new SqlParameter("@Permiso", permiso));

            return Convert.ToInt32(resultado) > 0;
        }

        private string Moneda(decimal monto)
        {
            return "Bs " + monto.ToString(
                "N2",
                CultureInfo.GetCultureInfo("es-BO"));
        }

        private string TextoSeguro(object valor)
        {
            string texto = Convert.ToString(valor).Trim();

            return string.IsNullOrWhiteSpace(texto)
                ? "No registrado"
                : texto;
        }

        private decimal DecimalSeguro(object valor)
        {
            if (valor == null || valor == DBNull.Value)
                return 0;

            return Convert.ToDecimal(valor);
        }

        private string NumeroVenta(int venta)
        {
            return "V-" + venta.ToString("D6");
        }

        private string ClaseEstado(string estado)
        {
            if (estado == "Confirmada")
                return "estado confirmada";

            if (estado == "Pendiente")
                return "estado pendiente";

            return "estado cancelada";
        }

        private string MensajeError(
            string mensaje, Exception ex)
        {
            System.Diagnostics.Trace.TraceError(
                ex.ToString());

            SqlException error = ex as SqlException;

            if (error != null && error.Number >= 50000)
            {
                return mensaje + " " + error.Message;
            }

            if (Request.IsLocal)
            {
                return mensaje + " " + ex.Message;
            }

            return mensaje;
        }

        private void MostrarVentas()
        {
            pnlVentas.Visible = true;

            pnlNuevaVenta.Visible = false;

            lblTituloPagina.Text = "Ventas";

            CerrarModales();

            CargarVentas();
        }

        private void CargarVentas()
        {
            DateTime fecha;

            object filtroFecha = DBNull.Value;

            if (!string.IsNullOrWhiteSpace(txtFecha.Text))
            {
                if (!DateTime.TryParseExact(
                    txtFecha.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out fecha))
                {
                    MostrarAviso(
                        "La fecha seleccionada no es válida.",
                        false);

                    return;
                }

                filtroFecha = fecha.Date;
            }

            SqlParameter parametroFecha =
                new SqlParameter("@Fecha", SqlDbType.Date);

            parametroFecha.Value = filtroFecha;

            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    IdVenta,
                    Cliente,
                    Vendedor,
                    FechaVenta,
                    Subtotal,
                    Descuento,
                    Total,
                    Estado,
                    SaldoDisponible

                FROM dbo.VistaVentas

                WHERE
                (
                    @Buscar = N''

                    OR CHARINDEX(@Buscar, Cliente) > 0

                    OR CHARINDEX(@Buscar, Vendedor) > 0

                    OR CHARINDEX(
                        @Buscar,
                        CONVERT(NVARCHAR(20), IdVenta)
                    ) > 0

                    OR CHARINDEX(
                        @Buscar,
                        N'V-' + FORMAT(IdVenta, '000000')
                    ) > 0
                )

                AND
                (
                    @Fecha IS NULL

                    OR CONVERT(DATE, FechaVenta) = @Fecha
                )

                ORDER BY FechaVenta DESC, IdVenta DESC",

                new SqlParameter(
                    "@Buscar",
                    txtBuscarVenta.Text.Trim()),

                parametroFecha);

            tabla.Columns.Add(
                "NumeroVenta", typeof(string));

            tabla.Columns.Add(
                "ClaseEstado", typeof(string));

            tabla.Columns.Add(
                "PuedeConfirmar", typeof(bool));

            tabla.Columns.Add(
                "PuedeCancelar", typeof(bool));

            tabla.Columns.Add(
                "PuedePagar", typeof(bool));

            tabla.Columns.Add(
                "UrlPago", typeof(string));

            foreach (DataRow fila in tabla.Rows)
            {
                int venta =
                    Convert.ToInt32(fila["IdVenta"]);

                string estado =
                    fila["Estado"].ToString();

                fila["NumeroVenta"] =
                    NumeroVenta(venta);

                fila["ClaseEstado"] =
                    ClaseEstado(estado);

                fila["PuedeConfirmar"] =
                    estado == "Pendiente";

                fila["PuedeCancelar"] =
                    puedeCancelar &&
                    (
                        estado == "Pendiente" ||
                        estado == "Confirmada"
                    );

                fila["PuedePagar"] =
                    puedePagar &&
                    estado == "Confirmada" &&
                    DecimalSeguro(fila["SaldoDisponible"]) > 0;

                fila["UrlPago"] =
                    ResolveUrl("~/Pagos.aspx?venta=" + venta);
            }

            gvVentas.DataSource = tabla;

            gvVentas.DataBind();

            lblTotalVentas.Text =
                tabla.Rows.Count + " ventas";
        }

        protected void btnBuscarVentas_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            try
            {
                lblAviso.Visible = false;

                CargarVentas();
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudieron consultar las ventas.",
                        ex),
                    false);
            }
        }

        protected void btnLimpiarVentas_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            txtBuscarVenta.Text = "";

            txtFecha.Text = "";

            btnBuscarVentas_Click(sender, e);
        }

        private DataTable CrearCarrito()
        {
            DataTable tabla = new DataTable();

            tabla.Columns.Add(
                "IdProducto", typeof(int));

            tabla.Columns.Add(
                "Nombre", typeof(string));

            tabla.Columns.Add(
                "PrecioUnitario", typeof(decimal));

            tabla.Columns.Add(
                "Cantidad", typeof(int));

            tabla.Columns.Add(
                "Importe", typeof(decimal));

            tabla.Columns.Add(
                "ImagenUrl", typeof(string));

            tabla.Columns.Add(
                "TieneImagen", typeof(bool));

            tabla.PrimaryKey = new DataColumn[]
            {
                tabla.Columns["IdProducto"]
            };

            return tabla;
        }

        protected void btnNuevaVenta_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            try
            {
                AbrirNuevaVenta();
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudo abrir la nueva venta.",
                        ex),
                    false);
            }
        }

        private void AbrirNuevaVenta()
        {
            CerrarModales();

            Carrito = CrearCarrito();

            ClienteSeleccionado = 0;

            MarcaSeleccionada = 0;

            txtBuscarProducto.Text = "";

            txtBuscarCliente.Text = "";

            txtDescuento.Text = "0";

            lblAviso.Visible = false;

            pnlVentas.Visible = false;

            pnlNuevaVenta.Visible = true;

            lblTituloPagina.Text = "Nueva venta";

            CargarCategorias();

            CargarMarcas();

            CargarProductos();

            ActualizarCarrito();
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

            ddlCategoria.DataSource = tabla;

            ddlCategoria.DataTextField = "Nombre";

            ddlCategoria.DataValueField = "IdCategoria";

            ddlCategoria.DataBind();

            ddlCategoria.Items.Insert(
                0,
                new ListItem("Todas", "0"));
        }

        private void CargarMarcas()
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    IdMarca,
                    Nombre

                FROM dbo.Marcas

                WHERE Estado = 1

                ORDER BY Nombre");

            tabla.Columns.Add(
                "ClaseMarca", typeof(string));

            foreach (DataRow fila in tabla.Rows)
            {
                fila["ClaseMarca"] =
                    Convert.ToInt32(fila["IdMarca"])
                        == MarcaSeleccionada

                    ? "marca-filtro seleccionada"

                    : "marca-filtro";
            }

            btnTodasMarcas.CssClass =
                MarcaSeleccionada == 0

                ? "marca-filtro seleccionada"

                : "marca-filtro";

            rptMarcas.DataSource = tabla;

            rptMarcas.DataBind();
        }

        private string ObtenerImagenUrl(
            object imagen,
            object tipoImagen)
        {
            if (imagen == null || imagen == DBNull.Value)
                return "";

            byte[] datos = imagen as byte[];

            if (datos == null ||
                datos.Length == 0 ||
                datos.Length > 2097152)
            {
                return "";
            }

            string tipo =
                Convert.ToString(tipoImagen)
                    .Trim()
                    .ToLowerInvariant();

            if (tipo == "jpg" ||
                tipo == "jpeg" ||
                tipo == "image/jpg")
            {
                tipo = "image/jpeg";
            }

            if (tipo == "png")
                tipo = "image/png";

            if (tipo != "image/jpeg" &&
                tipo != "image/png")
            {
                return "";
            }

            return "data:" +
                tipo +
                ";base64," +
                Convert.ToBase64String(datos);
        }

        private void CargarProductos()
        {
            int categoria;

            int.TryParse(
                ddlCategoria.SelectedValue,
                out categoria);

            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    p.IdProducto,
                    p.Codigo,
                    p.Nombre,
                    ISNULL(p.Modelo, N'') AS Modelo,
                    p.PrecioVenta,
                    p.Imagen,
                    p.TipoImagen,
                    m.Nombre AS Marca,
                    c.Nombre AS Categoria,
                    ISNULL(s.Stock, 0) AS Stock

                FROM dbo.Productos p

                INNER JOIN dbo.Marcas m
                    ON p.IdMarca = m.IdMarca

                INNER JOIN dbo.Categorias c
                    ON p.IdCategoria = c.IdCategoria

                LEFT JOIN dbo.VistaStock s
                    ON p.IdProducto = s.IdProducto

                WHERE p.Estado = 1
                AND m.Estado = 1
                AND c.Estado = 1
                AND ISNULL(s.Stock, 0) > 0

                AND
                (
                    @Categoria = 0
                    OR p.IdCategoria = @Categoria
                )

                AND
                (
                    @Marca = 0
                    OR p.IdMarca = @Marca
                )

                AND
                (
                    @Buscar = N''

                    OR CHARINDEX(@Buscar, p.Nombre) > 0

                    OR CHARINDEX(@Buscar, p.Codigo) > 0

                    OR CHARINDEX(@Buscar, p.Modelo) > 0

                    OR CHARINDEX(@Buscar, m.Nombre) > 0

                    OR CHARINDEX(
                        @Buscar,
                        p.Caracteristicas
                    ) > 0
                )

                ORDER BY p.IdProducto",

                new SqlParameter(
                    "@Categoria", categoria),

                new SqlParameter(
                    "@Marca", MarcaSeleccionada),

                new SqlParameter(
                    "@Buscar",
                    txtBuscarProducto.Text.Trim()));

            tabla.Columns.Add(
                "ImagenUrl", typeof(string));

            tabla.Columns.Add(
                "TieneImagen", typeof(bool));

            tabla.Columns.Add(
                "ClaseImagen", typeof(string));

            int indice = 0;

            foreach (DataRow fila in tabla.Rows)
            {
                string imagen = ObtenerImagenUrl(
                    fila["Imagen"],
                    fila["TipoImagen"]);

                fila["ImagenUrl"] = imagen;

                fila["TieneImagen"] = imagen != "";

                fila["ClaseImagen"] =
                    imagen != ""

                    ? "producto-imagen con-imagen"

                    : "producto-imagen color-" +
                        (indice % 5);

                indice++;
            }

            rptProductos.DataSource = tabla;

            rptProductos.DataBind();

            lblSinProductos.Visible =
                tabla.Rows.Count == 0;
        }

        protected void btnBuscarProductos_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlNuevaVenta.Visible)
                return;

            try
            {
                lblAviso.Visible = false;

                CargarProductos();
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudieron buscar los productos.",
                        ex),
                    false);
            }
        }

        protected void ddlCategoria_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            btnBuscarProductos_Click(sender, e);
        }

        protected void btnTodasMarcas_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlNuevaVenta.Visible)
                return;

            try
            {
                MarcaSeleccionada = 0;

                CargarMarcas();

                CargarProductos();
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudieron consultar las marcas.",
                        ex),
                    false);
            }
        }

        protected void rptMarcas_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (!autorizado || !pnlNuevaVenta.Visible)
                return;

            int marca;

            if (e.CommandName != "FiltrarMarca" ||
                !int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out marca))
            {
                return;
            }

            try
            {
                MarcaSeleccionada = marca;

                CargarMarcas();

                CargarProductos();
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudo aplicar el filtro.",
                        ex),
                    false);
            }
        }

        private DataTable ObtenerProducto(int producto)
        {
            return Conexion.Consultar(@"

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
                    p.TipoImagen,
                    p.Estado,
                    m.Nombre AS Marca,
                    m.Estado AS MarcaActiva,
                    c.Nombre AS Categoria,
                    c.Estado AS CategoriaActiva,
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
                    "@Producto", producto));
        }

        protected void rptProductos_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (!autorizado || !pnlNuevaVenta.Visible)
                return;

            int producto;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out producto) || producto <= 0)
            {
                return;
            }

            try
            {
                lblAviso.Visible = false;

                if (e.CommandName == "AgregarProducto")
                {
                    AgregarProducto(producto);
                }
                else if (e.CommandName == "VerProducto")
                {
                    VerDetalleProducto(producto);
                }
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudo realizar la operación.",
                        ex),
                    false);
            }
        }

        private void VerDetalleProducto(int producto)
        {
            DataTable tabla = ObtenerProducto(producto);

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "El producto no existe.",
                    false);

                return;
            }

            DataRow fila = tabla.Rows[0];

            CerrarModales();

            ProductoSeleccionado = producto;

            lblDetalleNombre.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Nombre"]));

            lblDetalleCodigo.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Codigo"]));

            lblDetalleMarca.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Marca"]));

            lblDetalleCategoria.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Categoria"]));

            lblDetalleModelo.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Modelo"]));

            lblDetallePrecioCompra.Text =
                Moneda(
                    DecimalSeguro(fila["PrecioCompra"]));

            lblDetallePrecioVenta.Text =
                Moneda(
                    DecimalSeguro(fila["PrecioVenta"]));

            lblDetalleStock.Text =
                fila["Stock"].ToString();

            lblDetalleStockMinimo.Text =
                fila["StockMinimo"].ToString();

            lblDetalleEstadoProducto.Text =
                Convert.ToBoolean(fila["Estado"])

                ? "Activo"

                : "Inactivo";

            lblDetalleCaracteristicas.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Caracteristicas"]));

            string imagen = ObtenerImagenUrl(
                fila["Imagen"],
                fila["TipoImagen"]);

            imgDetalleProducto.ImageUrl = imagen;

            imgDetalleProducto.Visible = imagen != "";

            pnlSinImagen.Visible = imagen == "";

            btnAgregarDetalle.Enabled =
                Convert.ToBoolean(fila["Estado"]) &&
                Convert.ToBoolean(fila["MarcaActiva"]) &&
                Convert.ToBoolean(fila["CategoriaActiva"]) &&
                Convert.ToInt64(fila["Stock"]) > 0;

            pnlDetalleProducto.Visible = true;
        }

        protected void btnAgregarDetalle_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !pnlDetalleProducto.Visible ||
                ProductoSeleccionado <= 0)
            {
                return;
            }

            int producto = ProductoSeleccionado;

            try
            {
                CerrarModales();

                AgregarProducto(producto);
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudo agregar el producto.",
                        ex),
                    false);
            }
        }

        private void AgregarProducto(int producto)
        {
            DataTable tabla = ObtenerProducto(producto);

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "El producto no existe.",
                    false);

                return;
            }

            DataRow datos = tabla.Rows[0];

            if (!Convert.ToBoolean(datos["Estado"]) ||
                !Convert.ToBoolean(datos["MarcaActiva"]) ||
                !Convert.ToBoolean(datos["CategoriaActiva"]))
            {
                MostrarAviso(
                    "El producto no está disponible.",
                    false);

                return;
            }

            long stock = Convert.ToInt64(datos["Stock"]);

            decimal precio =
                DecimalSeguro(datos["PrecioVenta"]);

            if (stock <= 0 || precio <= 0)
            {
                MostrarAviso(
                    "El producto no tiene stock disponible.",
                    false);

                return;
            }

            DataTable carrito = Carrito;

            DataRow fila =
                carrito.Rows.Find(producto);

            int cantidadActual =
                fila == null

                ? 0

                : Convert.ToInt32(fila["Cantidad"]);

            if ((long)cantidadActual + 1 > stock ||
                cantidadActual == int.MaxValue)
            {
                MostrarAviso(
                    "No existe stock suficiente.",
                    false);

                return;
            }

            if (fila == null)
            {
                string imagen = ObtenerImagenUrl(
                    datos["Imagen"],
                    datos["TipoImagen"]);

                fila = carrito.NewRow();

                fila["IdProducto"] = producto;

                fila["Nombre"] =
                    datos["Nombre"].ToString();

                fila["PrecioUnitario"] = precio;

                fila["Cantidad"] = 1;

                fila["Importe"] = precio;

                fila["ImagenUrl"] = imagen;

                fila["TieneImagen"] = imagen != "";

                carrito.Rows.Add(fila);
            }
            else
            {
                int cantidad = cantidadActual + 1;

                fila["Cantidad"] = cantidad;

                fila["PrecioUnitario"] = precio;

                fila["Importe"] = precio * cantidad;
            }

            Carrito = carrito;

            ActualizarCarrito();
        }

        protected void rptCarrito_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (!autorizado || !pnlNuevaVenta.Visible)
                return;

            int producto;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out producto))
            {
                return;
            }

            try
            {
                lblAviso.Visible = false;

                if (e.CommandName == "Sumar")
                {
                    AgregarProducto(producto);

                    return;
                }

                DataTable carrito = Carrito;

                DataRow fila =
                    carrito.Rows.Find(producto);

                if (fila == null)
                    return;

                if (e.CommandName == "Quitar")
                {
                    carrito.Rows.Remove(fila);
                }
                else if (e.CommandName == "Restar")
                {
                    int cantidad =
                        Convert.ToInt32(
                            fila["Cantidad"]) - 1;

                    if (cantidad <= 0)
                    {
                        carrito.Rows.Remove(fila);
                    }
                    else
                    {
                        fila["Cantidad"] = cantidad;

                        fila["Importe"] =
                            cantidad *
                            DecimalSeguro(
                                fila["PrecioUnitario"]);
                    }
                }

                Carrito = carrito;

                ActualizarCarrito();
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudo actualizar el carrito.",
                        ex),
                    false);
            }
        }

        private decimal ObtenerSubtotal()
        {
            decimal subtotal = 0;

            foreach (DataRow fila in Carrito.Rows)
            {
                subtotal += DecimalSeguro(
                    fila["Importe"]);
            }

            return subtotal;
        }

        private void ActualizarCarrito()
        {
            DataTable carrito = Carrito;

            long cantidad = 0;

            foreach (DataRow fila in carrito.Rows)
            {
                cantidad += Convert.ToInt32(
                    fila["Cantidad"]);
            }

            rptCarrito.DataSource = carrito;

            rptCarrito.DataBind();

            lblCantidadCarrito.Text =
                cantidad.ToString();

            pnlCarritoVacio.Visible =
                carrito.Rows.Count == 0;

            btnVaciarCarrito.Visible =
                carrito.Rows.Count > 0;

            btnAbrirGuardar.Enabled =
                carrito.Rows.Count > 0;

            decimal subtotal = ObtenerSubtotal();

            lblSubtotal.Text = Moneda(subtotal);

            lblDescuento.Text = Moneda(0);

            lblTotal.Text = Moneda(subtotal);

            ActualizarClienteCarrito();
        }

        private void ActualizarClienteCarrito()
        {
            lblClienteCarrito.Text =
                "Seleccione un cliente al guardar";

            if (ClienteSeleccionado <= 0)
                return;

            DataTable tabla = ObtenerCliente(
                ClienteSeleccionado);

            if (tabla.Rows.Count == 0)
            {
                ClienteSeleccionado = 0;

                return;
            }

            lblClienteCarrito.Text =
                Server.HtmlEncode(
                    tabla.Rows[0]["Nombre"].ToString());
        }

        protected void btnVaciarCarrito_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlNuevaVenta.Visible)
                return;

            try
            {
                Carrito = CrearCarrito();

                ActualizarCarrito();
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudo vaciar el carrito.",
                        ex),
                    false);
            }
        }

        protected void btnCancelarVenta_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            Session.Remove("CarritoAdministrador");

            ClienteSeleccionado = 0;

            txtDescuento.Text = "0";

            Redireccionar("~/Ventas.aspx");
        }

        protected void btnAbrirGuardar_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !pnlNuevaVenta.Visible)
            {
                return;
            }

            if (Carrito.Rows.Count == 0)
            {
                MostrarAviso(
                    "Agregue productos a la venta.",
                    false);

                return;
            }

            try
            {
                CerrarModales();

                lblSubtotalModal.Text =
                    Moneda(ObtenerSubtotal());

                txtBuscarCliente.Text = "";

                CargarClientes("");

                if (ClienteSeleccionado > 0)
                {
                    ListItem item =
                        ddlCliente.Items.FindByValue(
                            ClienteSeleccionado.ToString());

                    if (item != null)
                    {
                        ddlCliente.SelectedValue =
                            ClienteSeleccionado.ToString();

                        MostrarDatosCliente(
                            ClienteSeleccionado);
                    }
                    else
                    {
                        ClienteSeleccionado = 0;

                        pnlDatosCliente.Visible = false;
                    }
                }
                else
                {
                    pnlDatosCliente.Visible = false;
                }

                pnlGuardarVenta.Visible = true;

                btnGuardarVenta.Enabled =
                    ddlCliente.Items.Count > 1;
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudo abrir el formulario.",
                        ex),
                    false);
            }
        }

        private void CargarClientes(string buscar)
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    IdCliente,
                    Nombre,
                    CI,
                    Telefono,
                    Correo

                FROM dbo.Clientes

                WHERE Estado = 1

                AND
                (
                    @Buscar = N''

                    OR CHARINDEX(@Buscar, Nombre) > 0

                    OR CHARINDEX(@Buscar, CI) > 0

                    OR CHARINDEX(@Buscar, Telefono) > 0

                    OR CHARINDEX(@Buscar, Correo) > 0
                )

                ORDER BY Nombre",

                new SqlParameter(
                    "@Buscar", buscar.Trim()));

            ddlCliente.Items.Clear();

            ddlCliente.Items.Add(
                new ListItem(
                    "Seleccione un cliente registrado",
                    "0"));

            foreach (DataRow fila in tabla.Rows)
            {
                string texto =
                    fila["Nombre"].ToString() +
                    " · CI: " +
                    fila["CI"].ToString();

                ddlCliente.Items.Add(
                    new ListItem(
                        texto,
                        fila["IdCliente"].ToString()));
            }

            lblResultadosClientes.Text =
                tabla.Rows.Count == 0

                ? "No se encontraron clientes registrados."

                : tabla.Rows.Count +
                    " clientes encontrados.";

            btnGuardarVenta.Enabled =
                tabla.Rows.Count > 0;
        }

        private DataTable ObtenerCliente(int cliente)
        {
            return Conexion.Consultar(@"

                SELECT
                    IdCliente,
                    Nombre,
                    CI,
                    Telefono,
                    Correo

                FROM dbo.Clientes

                WHERE IdCliente = @Cliente
                AND Estado = 1",

                new SqlParameter(
                    "@Cliente", cliente));
        }

        protected void btnBuscarCliente_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !pnlGuardarVenta.Visible)
            {
                return;
            }

            try
            {
                lblErrorGuardar.Visible = false;

                int anterior = ClienteSeleccionado;

                CargarClientes(
                    txtBuscarCliente.Text.Trim());

                ListItem item =
                    ddlCliente.Items.FindByValue(
                        anterior.ToString());

                if (anterior > 0 && item != null)
                {
                    ddlCliente.SelectedValue =
                        anterior.ToString();

                    MostrarDatosCliente(anterior);
                }
                else
                {
                    ClienteSeleccionado = 0;

                    pnlDatosCliente.Visible = false;
                }

                ActualizarClienteCarrito();
            }
            catch (Exception ex)
            {
                MostrarErrorGuardar(
                    MensajeError(
                        "No se pudieron buscar los clientes.",
                        ex));
            }
        }

        protected void ddlCliente_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !pnlGuardarVenta.Visible)
            {
                return;
            }

            try
            {
                lblErrorGuardar.Visible = false;

                int cliente;

                if (!int.TryParse(
                    ddlCliente.SelectedValue,
                    out cliente) || cliente <= 0)
                {
                    ClienteSeleccionado = 0;

                    pnlDatosCliente.Visible = false;

                    ActualizarClienteCarrito();

                    return;
                }

                MostrarDatosCliente(cliente);

                ActualizarClienteCarrito();
            }
            catch (Exception ex)
            {
                ClienteSeleccionado = 0;

                pnlDatosCliente.Visible = false;

                MostrarErrorGuardar(
                    MensajeError(
                        "No se pudieron recuperar los datos del cliente.",
                        ex));
            }
        }

        private void MostrarDatosCliente(int cliente)
        {
            DataTable tabla = ObtenerCliente(cliente);

            if (tabla.Rows.Count == 0)
            {
                ClienteSeleccionado = 0;

                pnlDatosCliente.Visible = false;

                MostrarErrorGuardar(
                    "El cliente no existe o está inactivo.");

                return;
            }

            DataRow fila = tabla.Rows[0];

            ClienteSeleccionado = cliente;

            lblNombreCliente.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Nombre"]));

            lblCICliente.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["CI"]));

            lblTelefonoCliente.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Telefono"]));

            lblCorreoCliente.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Correo"]));

            pnlDatosCliente.Visible = true;
        }

        private bool LeerDescuento(out decimal descuento)
        {
            string texto =
                txtDescuento.Text.Trim()
                    .Replace(',', '.');

            if (texto == "")
                texto = "0";

            return decimal.TryParse(
                texto,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out descuento)

                && descuento >= 0

                && descuento <= 99999999.99m

                && decimal.Round(descuento, 2)
                    == descuento;
        }

        private SqlParameter ParametroDecimal(
            string nombre,
            decimal valor)
        {
            SqlParameter parametro =
                new SqlParameter(
                    nombre,
                    SqlDbType.Decimal);

            parametro.Precision = 10;

            parametro.Scale = 2;

            parametro.Value = valor;

            return parametro;
        }

        protected void btnGuardarVenta_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !pnlNuevaVenta.Visible ||
                !pnlGuardarVenta.Visible)
            {
                return;
            }

            lblErrorGuardar.Visible = false;

            int cliente;

            if (!int.TryParse(
                ddlCliente.SelectedValue,
                out cliente) || cliente <= 0)
            {
                MostrarErrorGuardar(
                    "Debe seleccionar un cliente registrado.");

                return;
            }

            if (Carrito.Rows.Count == 0)
            {
                MostrarErrorGuardar(
                    "La venta no contiene productos.");

                return;
            }

            decimal descuento;

            if (!LeerDescuento(out descuento))
            {
                MostrarErrorGuardar(
                    "Ingrese un descuento válido.");

                return;
            }

            decimal subtotal = ObtenerSubtotal();

            if (descuento > subtotal)
            {
                MostrarErrorGuardar(
                    "El descuento no puede superar el subtotal.");

                return;
            }

            try
            {
                if (!TienePermiso("RegistrarVentas"))
                {
                    MostrarErrorGuardar(
                        "No tiene permiso para registrar ventas.");

                    return;
                }

                int venta = RegistrarVenta(
                    cliente,
                    descuento);

                Session.Remove(
                    "CarritoAdministrador");

                ClienteSeleccionado = 0;

                Session["MensajeVentaAdmin"] =
                    "Venta " +
                    NumeroVenta(venta) +
                    " registrada correctamente con su cliente.";

                Redireccionar("~/Ventas.aspx");
            }
            catch (Exception ex)
            {
                MostrarErrorGuardar(
                    MensajeError(
                        "No se pudo guardar la venta.",
                        ex));
            }
        }

        private int RegistrarVenta(
            int cliente,
            decimal descuento)
        {
            DataTable carrito = Carrito.Copy();

            using (SqlConnection conexion =
                Conexion.Conectar())
            {
                if (conexion.State != ConnectionState.Open)
                    conexion.Open();

                using (SqlTransaction transaccion =
                    conexion.BeginTransaction(
                        IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        using (SqlCommand comando =
                            new SqlCommand(
                                "EXEC dbo.BloquearOperaciones",
                                conexion,
                                transaccion))
                        {
                            comando.ExecuteNonQuery();
                        }

                        using (SqlCommand comando =
                            new SqlCommand(@"

                                SELECT COUNT(*)

                                FROM dbo.VistaPermisosUsuario

                                WHERE IdUsuario = @Usuario
                                AND Rol = N'Administrador'
                                AND Permiso = N'RegistrarVentas'",

                                conexion,
                                transaccion))
                        {
                            comando.Parameters.Add(
                                "@Usuario",
                                SqlDbType.Int).Value = idUsuario;

                            if (Convert.ToInt32(
                                comando.ExecuteScalar()) == 0)
                            {
                                throw new InvalidOperationException(
                                    "No tiene permiso para registrar ventas.");
                            }
                        }

                        using (SqlCommand comando =
                            new SqlCommand(@"

                                SELECT COUNT(*)

                                FROM dbo.Clientes
                                WITH (UPDLOCK, HOLDLOCK)

                                WHERE IdCliente = @Cliente
                                AND Estado = 1",

                                conexion,
                                transaccion))
                        {
                            comando.Parameters.Add(
                                "@Cliente",
                                SqlDbType.Int).Value = cliente;

                            if (Convert.ToInt32(
                                comando.ExecuteScalar()) == 0)
                            {
                                throw new InvalidOperationException(
                                    "El cliente seleccionado no está disponible.");
                            }
                        }

                        foreach (DataRow fila in carrito.Rows)
                        {
                            int producto =
                                Convert.ToInt32(
                                    fila["IdProducto"]);

                            int cantidad =
                                Convert.ToInt32(
                                    fila["Cantidad"]);

                            decimal precio =
                                DecimalSeguro(
                                    fila["PrecioUnitario"]);

                            using (SqlCommand comando =
                                new SqlCommand(@"

                                    SELECT
                                        p.PrecioVenta,
                                        ISNULL(s.Stock, 0) AS Stock

                                    FROM dbo.Productos p

                                    INNER JOIN dbo.Marcas m
                                        ON p.IdMarca = m.IdMarca

                                    INNER JOIN dbo.Categorias c
                                        ON p.IdCategoria = c.IdCategoria

                                    LEFT JOIN dbo.VistaStock s
                                        ON p.IdProducto = s.IdProducto

                                    WHERE p.IdProducto = @Producto
                                    AND p.Estado = 1
                                    AND m.Estado = 1
                                    AND c.Estado = 1",

                                    conexion,
                                    transaccion))
                            {
                                comando.Parameters.Add(
                                    "@Producto",
                                    SqlDbType.Int).Value = producto;

                                using (SqlDataReader lector =
                                    comando.ExecuteReader())
                                {
                                    if (!lector.Read())
                                    {
                                        throw new InvalidOperationException(
                                            "Uno de los productos ya no está disponible.");
                                    }

                                    long stock =
                                        Convert.ToInt64(
                                            lector["Stock"]);

                                    decimal precioActual =
                                        DecimalSeguro(
                                            lector["PrecioVenta"]);

                                    if (cantidad <= 0 ||
                                        cantidad > stock)
                                    {
                                        throw new InvalidOperationException(
                                            "Stock insuficiente para " +
                                            fila["Nombre"].ToString());
                                    }

                                    if (precioActual != precio)
                                    {
                                        throw new InvalidOperationException(
                                            "El precio de " +
                                            fila["Nombre"].ToString() +
                                            " cambió. Quite el producto y agréguelo nuevamente.");
                                    }
                                }
                            }
                        }

                        int idVenta;

                        using (SqlCommand comando =
                            new SqlCommand(@"

                                INSERT INTO dbo.Ventas
                                (
                                    IdCliente,
                                    IdUsuario,
                                    FechaVenta,
                                    Descuento,
                                    Estado
                                )

                                VALUES
                                (
                                    @Cliente,
                                    @Usuario,
                                    SYSDATETIME(),
                                    0,
                                    N'Pendiente'
                                );

                                SELECT CAST(
                                    SCOPE_IDENTITY() AS INT
                                );",

                                conexion,
                                transaccion))
                        {
                            comando.Parameters.Add(
                                "@Cliente",
                                SqlDbType.Int).Value = cliente;

                            comando.Parameters.Add(
                                "@Usuario",
                                SqlDbType.Int).Value = idUsuario;

                            idVenta = Convert.ToInt32(
                                comando.ExecuteScalar());
                        }

                        foreach (DataRow fila in carrito.Rows)
                        {
                            using (SqlCommand comando =
                                new SqlCommand(@"

                                    INSERT INTO dbo.DetalleVenta
                                    (
                                        IdVenta,
                                        IdProducto,
                                        Cantidad,
                                        PrecioUnitario
                                    )

                                    VALUES
                                    (
                                        @Venta,
                                        @Producto,
                                        @Cantidad,
                                        @Precio
                                    )",

                                    conexion,
                                    transaccion))
                            {
                                comando.Parameters.Add(
                                    "@Venta",
                                    SqlDbType.Int).Value = idVenta;

                                comando.Parameters.Add(
                                    "@Producto",
                                    SqlDbType.Int).Value =
                                        Convert.ToInt32(
                                            fila["IdProducto"]);

                                comando.Parameters.Add(
                                    "@Cantidad",
                                    SqlDbType.Int).Value =
                                        Convert.ToInt32(
                                            fila["Cantidad"]);

                                comando.Parameters.Add(
                                    ParametroDecimal(
                                        "@Precio",
                                        DecimalSeguro(
                                            fila["PrecioUnitario"])));

                                comando.ExecuteNonQuery();
                            }
                        }

                        using (SqlCommand comando =
                            new SqlCommand(@"

                                UPDATE dbo.Ventas

                                SET Descuento = @Descuento

                                WHERE IdVenta = @Venta",

                                conexion,
                                transaccion))
                        {
                            comando.Parameters.Add(
                                "@Venta",
                                SqlDbType.Int).Value = idVenta;

                            comando.Parameters.Add(
                                ParametroDecimal(
                                    "@Descuento", descuento));

                            comando.ExecuteNonQuery();
                        }

                        using (SqlCommand comando =
                            new SqlCommand(@"

                                SELECT IdCliente

                                FROM dbo.Ventas

                                WHERE IdVenta = @Venta",

                                conexion,
                                transaccion))
                        {
                            comando.Parameters.Add(
                                "@Venta",
                                SqlDbType.Int).Value = idVenta;

                            object resultado =
                                comando.ExecuteScalar();

                            if (resultado == null ||
                                resultado == DBNull.Value ||
                                Convert.ToInt32(resultado) != cliente)
                            {
                                throw new InvalidOperationException(
                                    "No se pudo guardar el cliente de la venta.");
                            }
                        }

                        using (SqlCommand comando =
                            new SqlCommand(
                                "EXEC dbo.ValidarIntegridadOperaciones",
                                conexion,
                                transaccion))
                        {
                            comando.ExecuteNonQuery();
                        }

                        transaccion.Commit();

                        return idVenta;
                    }
                    catch
                    {
                        try
                        {
                            transaccion.Rollback();
                        }
                        catch
                        {
                        }

                        throw;
                    }
                }
            }
        }

        protected void gvVentas_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (!autorizado)
                return;

            int venta;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out venta) || venta <= 0)
            {
                return;
            }

            try
            {
                lblAviso.Visible = false;

                if (e.CommandName == "VerVenta")
                {
                    VerDetalleVenta(venta);
                }
                else if (e.CommandName == "ConfirmarVenta")
                {
                    AbrirOperacion(
                        venta, "Confirmar");
                }
                else if (e.CommandName == "CancelarVenta")
                {
                    AbrirOperacion(
                        venta, "Cancelar");
                }
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudo realizar la operación.",
                        ex),
                    false);
            }
        }

        private DataTable ObtenerVenta(int venta)
        {
            return Conexion.Consultar(@"

                SELECT
                    v.IdVenta,
                    venta.IdCliente,
                    ISNULL(c.Nombre, N'Consumidor final')
                        AS Cliente,
                    c.CI,
                    c.Telefono,
                    c.Correo,
                    v.Vendedor,
                    v.FechaVenta,
                    v.Subtotal,
                    v.Descuento,
                    v.Total,
                    v.Estado,
                    v.Pagado,
                    v.Saldo,
                    v.SaldoDisponible

                FROM dbo.VistaVentas v

                INNER JOIN dbo.Ventas venta
                    ON v.IdVenta = venta.IdVenta

                LEFT JOIN dbo.Clientes c
                    ON venta.IdCliente = c.IdCliente

                WHERE v.IdVenta = @Venta",

                new SqlParameter(
                    "@Venta", venta));
        }

        private void VerDetalleVenta(int venta)
        {
            DataTable tabla = ObtenerVenta(venta);

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "La venta no existe.",
                    false);

                return;
            }

            DataRow fila = tabla.Rows[0];

            CerrarModales();

            lblDetalleNumeroVenta.Text =
                NumeroVenta(venta);

            lblDetalleClienteVenta.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Cliente"]));

            lblDetalleCIVenta.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["CI"]));

            lblDetalleTelefonoVenta.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Telefono"]));

            lblDetalleCorreoVenta.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Correo"]));

            lblDetalleUsuarioVenta.Text =
                Server.HtmlEncode(
                    TextoSeguro(fila["Vendedor"]));

            lblDetalleFechaVenta.Text =
                Convert.ToDateTime(
                    fila["FechaVenta"])
                    .ToString("dd/MM/yyyy HH:mm");

            string estado =
                fila["Estado"].ToString();

            lblDetalleEstadoVenta.Text = estado;

            lblDetalleEstadoVenta.CssClass =
                ClaseEstado(estado);

            lblDetalleSubtotal.Text =
                Moneda(
                    DecimalSeguro(fila["Subtotal"]));

            lblDetalleDescuento.Text =
                Moneda(
                    DecimalSeguro(fila["Descuento"]));

            lblDetalleTotalVenta.Text =
                Moneda(
                    DecimalSeguro(fila["Total"]));

            lblDetallePagado.Text =
                Moneda(
                    DecimalSeguro(fila["Pagado"]));

            lblDetalleSaldo.Text =
                Moneda(
                    DecimalSeguro(fila["Saldo"]));

            DataTable detalle = Conexion.Consultar(@"

                SELECT
                    p.Codigo,
                    p.Nombre,
                    d.Cantidad,
                    d.PrecioUnitario,
                    d.Cantidad * d.PrecioUnitario AS Importe

                FROM dbo.DetalleVenta d

                INNER JOIN dbo.Productos p
                    ON d.IdProducto = p.IdProducto

                WHERE d.IdVenta = @Venta

                ORDER BY d.IdDetalleVenta",

                new SqlParameter(
                    "@Venta", venta));

            gvDetalleVenta.DataSource = detalle;

            gvDetalleVenta.DataBind();

            lnkRegistrarPago.Visible =
                puedePagar &&
                estado == "Confirmada" &&
                DecimalSeguro(
                    fila["SaldoDisponible"]) > 0;

            lnkRegistrarPago.NavigateUrl =
                ResolveUrl(
                    "~/Pagos.aspx?venta=" + venta);

            pnlDetalleVenta.Visible = true;
        }

        private void AbrirOperacion(
            int venta,
            string accion)
        {
            if (accion == "Cancelar" &&
                !TienePermiso("CancelarVentas"))
            {
                MostrarAviso(
                    "No tiene permiso para cancelar ventas.",
                    false);

                return;
            }

            DataTable tabla = ObtenerVenta(venta);

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "La venta no existe.",
                    false);

                return;
            }

            DataRow fila = tabla.Rows[0];

            string estado =
                fila["Estado"].ToString();

            if (accion == "Confirmar" &&
                estado != "Pendiente")
            {
                MostrarAviso(
                    "Solo se pueden confirmar ventas pendientes.",
                    false);

                return;
            }

            if (accion == "Confirmar" &&
                fila["IdCliente"] == DBNull.Value)
            {
                MostrarAviso(
                    "La venta debe tener un cliente asociado antes de confirmarse.",
                    false);

                return;
            }

            if (accion == "Cancelar" &&
                estado == "Cancelada")
            {
                MostrarAviso(
                    "La venta ya está cancelada.",
                    false);

                return;
            }

            CerrarModales();

            VentaSeleccionada = venta;

            AccionVenta = accion;

            if (accion == "Confirmar")
            {
                lblTituloOperacion.Text =
                    "Confirmar venta";

                lblMensajeOperacion.Text =
                    "¿Desea confirmar la venta " +
                    NumeroVenta(venta) +
                    "? Se descontarán los productos del inventario.";

                btnAceptarOperacion.Text =
                    "Confirmar venta";

                btnAceptarOperacion.CssClass =
                    "boton-azul";
            }
            else
            {
                lblTituloOperacion.Text =
                    "Cancelar venta";

                lblMensajeOperacion.Text =
                    "¿Desea cancelar la venta " +
                    NumeroVenta(venta) +
                    "? Si tiene pagos activos, primero deberá anularlos.";

                btnAceptarOperacion.Text =
                    "Cancelar venta";

                btnAceptarOperacion.CssClass =
                    "boton-rojo";
            }

            pnlOperacion.Visible = true;
        }

        protected void btnAceptarOperacion_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !pnlOperacion.Visible)
            {
                return;
            }

            int venta = VentaSeleccionada;

            string accion = AccionVenta;

            if (venta <= 0 ||
                (
                    accion != "Confirmar" &&
                    accion != "Cancelar"
                ))
            {
                return;
            }

            try
            {
                string permiso =
                    accion == "Cancelar"

                    ? "CancelarVentas"

                    : "RegistrarVentas";

                if (!TienePermiso(permiso))
                {
                    throw new InvalidOperationException(
                        "No tiene permiso para esta operación.");
                }

                using (SqlConnection conexion =
                    Conexion.Conectar())
                {
                    if (conexion.State != ConnectionState.Open)
                        conexion.Open();

                    using (SqlTransaction transaccion =
                        conexion.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand comando =
                                new SqlCommand(
                                    "EXEC dbo.BloquearOperaciones",
                                    conexion,
                                    transaccion))
                            {
                                comando.ExecuteNonQuery();
                            }

                            if (accion == "Confirmar")
                            {
                                using (SqlCommand comando =
                                    new SqlCommand(@"

                                        SELECT COUNT(*)

                                        FROM dbo.Ventas v

                                        INNER JOIN dbo.Clientes c
                                            ON v.IdCliente = c.IdCliente

                                        WHERE v.IdVenta = @Venta
                                        AND c.Estado = 1",

                                        conexion,
                                        transaccion))
                                {
                                    comando.Parameters.Add(
                                        "@Venta",
                                        SqlDbType.Int).Value = venta;

                                    if (Convert.ToInt32(
                                        comando.ExecuteScalar()) == 0)
                                    {
                                        throw new InvalidOperationException(
                                            "La venta debe tener un cliente activo asociado.");
                                    }
                                }
                            }

                            using (SqlCommand comando =
                                new SqlCommand(@"

                                    EXEC dbo.ProcesarVenta

                                        @IdVenta = @Venta,

                                        @Accion = @Accion",

                                    conexion,
                                    transaccion))
                            {
                                comando.Parameters.Add(
                                    "@Venta",
                                    SqlDbType.Int).Value = venta;

                                comando.Parameters.Add(
                                    "@Accion",
                                    SqlDbType.NVarChar,
                                    15).Value = accion;

                                comando.ExecuteNonQuery();
                            }

                            transaccion.Commit();
                        }
                        catch
                        {
                            try
                            {
                                transaccion.Rollback();
                            }
                            catch
                            {
                            }

                            throw;
                        }
                    }
                }

                Session["MensajeVentaAdmin"] =
                    accion == "Confirmar"

                    ? "Venta confirmada correctamente."

                    : "Venta cancelada correctamente.";

                Redireccionar("~/Ventas.aspx");
            }
            catch (Exception ex)
            {
                lblErrorOperacion.Text =
                    Server.HtmlEncode(
                        MensajeError(
                            "No se pudo actualizar la venta.",
                            ex));

                lblErrorOperacion.Visible = true;
            }
        }

        private void CerrarModales()
        {
            pnlGuardarVenta.Visible = false;

            pnlDetalleProducto.Visible = false;

            pnlDetalleVenta.Visible = false;

            pnlOperacion.Visible = false;

            lblErrorGuardar.Visible = false;

            lblErrorOperacion.Visible = false;

            ProductoSeleccionado = 0;

            VentaSeleccionada = 0;

            AccionVenta = "";
        }

        protected void btnCerrarModal_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            CerrarModales();
        }

        private void MostrarErrorGuardar(
            string mensaje)
        {
            lblErrorGuardar.Text =
                Server.HtmlEncode(mensaje);

            lblErrorGuardar.Visible = true;
        }

        private void MostrarAviso(
            string mensaje,
            bool correcto)
        {
            lblAviso.Text =
                Server.HtmlEncode(mensaje);

            lblAviso.CssClass =
                correcto

                ? "aviso-correcto"

                : "aviso-error";

            lblAviso.Visible = true;
        }

        protected void btnCerrarSesion_Click(
            object sender, EventArgs e)
        {
            Session.Remove(
                "CarritoAdministrador");

            Session.Remove(
                "MensajeVentaAdmin");

            Seguridad.CerrarSesion(this);
        }
    }
}