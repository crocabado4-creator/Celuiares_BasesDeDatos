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
    public partial class Ventas_Vendedor : Page
    {
        private int idUsuario;
        private bool autorizado;
        private bool puedeCancelar;
        private bool puedePagar;
        private bool respuestaImagen;

        private int MarcaSeleccionada
        {
            get
            {
                return Convert.ToInt32(ViewState["Marca"] ?? 0);
            }
            set
            {
                ViewState["Marca"] = value;
            }
        }

        private int ProductoSeleccionado
        {
            get
            {
                return Convert.ToInt32(ViewState["Producto"] ?? 0);
            }
            set
            {
                ViewState["Producto"] = value;
            }
        }

        private int ClienteSeleccionado
        {
            get
            {
                return Convert.ToInt32(ViewState["Cliente"] ?? 0);
            }
            set
            {
                ViewState["Cliente"] = value;
            }
        }

        private int VentaSeleccionada
        {
            get
            {
                return Convert.ToInt32(ViewState["Venta"] ?? 0);
            }
            set
            {
                ViewState["Venta"] = value;
            }
        }

        private bool RegresarGuardar
        {
            get
            {
                return Convert.ToBoolean(ViewState["RegresarGuardar"] ?? false);
            }
            set
            {
                ViewState["RegresarGuardar"] = value;
            }
        }

        private string AccionVenta
        {
            get
            {
                return Convert.ToString(ViewState["AccionVenta"]);
            }
            set
            {
                ViewState["AccionVenta"] = value;
            }
        }

        private decimal DescuentoActual
        {
            get
            {
                return Convert.ToDecimal(ViewState["Descuento"] ?? 0m);
            }
            set
            {
                ViewState["Descuento"] = value;
            }
        }

        private string ClaveCarrito
        {
            get
            {
                return "CarritoVendedor800_" + idUsuario;
            }
        }

        private DataTable Carrito
        {
            get
            {
                DataTable tabla = Session[ClaveCarrito] as DataTable;

                if (tabla == null)
                {
                    tabla = new DataTable();

                    tabla.Columns.Add("IdProducto", typeof(int));
                    tabla.Columns.Add("Nombre", typeof(string));
                    tabla.Columns.Add("Precio", typeof(decimal));
                    tabla.Columns.Add("Cantidad", typeof(int));
                    tabla.Columns.Add("TieneImagen", typeof(bool));
                    tabla.Columns.Add("ImagenUrl", typeof(string));

                    tabla.Columns.Add(
                        "Importe",
                        typeof(decimal),
                        "Precio * Cantidad");

                    tabla.PrimaryKey = new DataColumn[]
                    {
                        tabla.Columns["IdProducto"]
                    };

                    Session[ClaveCarrito] = tabla;
                }

                return tabla;
            }
        }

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

            Response.Cache.SetCacheability(HttpCacheability.NoCache);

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

                puedeCancelar = TienePermiso("CancelarVentas");

                puedePagar = TienePermiso("RegistrarPagos");

                if (!IsPostBack)
                {
                    CerrarModales();

                    if (Request.QueryString["nueva"] == "1")
                    {
                        AbrirNuevaVenta();
                    }
                    else
                    {
                        MostrarVentas();
                    }

                    if (Session["MensajeVentaVendedor"] != null)
                    {
                        MostrarAviso(
                            Session["MensajeVentaVendedor"].ToString(),
                            true);

                        Session.Remove("MensajeVentaVendedor");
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

        protected override void Render(HtmlTextWriter writer)
        {
            if (!respuestaImagen)
            {
                base.Render(writer);
            }
        }

        private void Redireccionar(string ruta)
        {
            Response.Redirect(ResolveUrl(ruta), false);

            Context.ApplicationInstance.CompleteRequest();
        }

        private bool CargarUsuario()
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT u.Nombre, u.Correo, r.Nombre AS Rol

                FROM dbo.Usuarios u

                INNER JOIN dbo.Roles r
                    ON u.IdRol = r.IdRol

                WHERE u.IdUsuario = @Usuario

                AND u.Estado = 1",

                new SqlParameter("@Usuario", idUsuario));

            if (tabla.Rows.Count != 1)
            {
                MostrarAviso("El usuario no está disponible.", false);

                return false;
            }

            string nombre = tabla.Rows[0]["Nombre"].ToString().Trim();

            string rol = tabla.Rows[0]["Rol"].ToString().Trim();

            if (rol.Equals(
                "Administrador",
                StringComparison.OrdinalIgnoreCase))
            {
                Redireccionar("~/Ventas.aspx");

                return false;
            }

            if (!rol.Equals(
                "Vendedor",
                StringComparison.OrdinalIgnoreCase))
            {
                MostrarAviso("No tiene acceso a este módulo.", false);

                return false;
            }

            Session["Nombre"] = nombre;

            Session["Correo"] = tabla.Rows[0]["Correo"].ToString();

            Session["Rol"] = rol;

            lblUsuario.Text = Server.HtmlEncode(nombre);

            lblUsuarioMenu.Text = Server.HtmlEncode(nombre);

            string iniciales = ObtenerIniciales(nombre);

            lblInicial.Text = Server.HtmlEncode(iniciales);

            lblInicialMenu.Text = Server.HtmlEncode(iniciales);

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

                FROM dbo.VistaPermisosUsuario p

                INNER JOIN dbo.Usuarios u
                    ON p.IdUsuario = u.IdUsuario

                WHERE p.IdUsuario = @Usuario

                AND p.Rol = N'Vendedor'

                AND p.Permiso = @Permiso

                AND u.Estado = 1",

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

        private string MensajeError(string mensaje, Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());

            SqlException error = ex as SqlException;

            if (error != null && error.Number >= 50000)
            {
                return mensaje + " " + error.Message;
            }

            if (Request.IsLocal)
            {
                return mensaje + " Detalle: " + ex.Message;
            }

            return mensaje;
        }

        private string UrlImagen(int id)
        {
            return ResolveUrl(
                "~/Ventas_Vendedor.aspx?imagen=" + id);
        }

        private string TipoImagen(byte[] imagen)
        {
            if (imagen == null)
                return "";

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

                    new SqlParameter("@Usuario", usuario));

                if (Convert.ToInt32(acceso) == 0)
                {
                    Response.StatusCode = 403;

                    return;
                }

                DataTable tabla = Conexion.Consultar(@"

                    SELECT Imagen

                    FROM dbo.Productos

                    WHERE IdProducto = @Producto

                    AND Estado = 1

                    AND Imagen IS NOT NULL",

                    new SqlParameter("@Producto", producto));

                if (tabla.Rows.Count == 0)
                {
                    Response.StatusCode = 404;

                    return;
                }

                byte[] imagen = tabla.Rows[0]["Imagen"] as byte[];

                string tipo = TipoImagen(imagen);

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
                System.Diagnostics.Trace.TraceError(ex.ToString());

                Response.Clear();

                Response.StatusCode = 500;
            }
            finally
            {
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        private void MostrarVentas()
        {
            CerrarModales();

            pnlNuevaVenta.Visible = false;

            pnlVentas.Visible = true;

            CargarVentas();
        }

        private void CargarVentas()
        {
            DateTime fecha;

            object fechaSql = DBNull.Value;

            if (DateTime.TryParseExact(
                txtFecha.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out fecha))
            {
                fechaSql = fecha.Date;
            }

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
                    SaldoDisponible,

                    CASE Estado

                        WHEN N'Confirmada'
                            THEN 'estado confirmado'

                        WHEN N'Pendiente'
                            THEN 'estado pendiente'

                        ELSE 'estado cancelado'

                    END AS ClaseEstado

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

                    OR CAST(FechaVenta AS DATE) = @Fecha
                )

                ORDER BY FechaVenta DESC, IdVenta DESC",

                new SqlParameter("@Buscar", txtBuscarVenta.Text.Trim()),

                new SqlParameter("@Fecha", SqlDbType.Date)
                {
                    Value = fechaSql
                });

            tabla.Columns.Add("NumeroVenta", typeof(string));

            tabla.Columns.Add("PuedeConfirmar", typeof(bool));

            tabla.Columns.Add("PuedeCancelar", typeof(bool));

            tabla.Columns.Add("PuedePagar", typeof(bool));

            foreach (DataRow fila in tabla.Rows)
            {
                string estado = fila["Estado"].ToString();

                fila["NumeroVenta"] =
                    "V-" + Convert.ToInt32(fila["IdVenta"]).ToString("D6");

                fila["PuedeConfirmar"] =
                    estado == "Pendiente";

                fila["PuedeCancelar"] =
                    puedeCancelar &&
                    (estado == "Pendiente" || estado == "Confirmada");

                fila["PuedePagar"] =
                    puedePagar &&
                    estado == "Confirmada" &&
                    Convert.ToDecimal(fila["SaldoDisponible"]) > 0;
            }

            gvVentas.DataSource = tabla;

            gvVentas.DataBind();
        }

        protected void btnBuscarVenta_Click(object sender, EventArgs e)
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

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            txtBuscarVenta.Text = "";

            txtFecha.Text = "";

            btnBuscarVenta_Click(sender, e);
        }

        protected void btnNuevaVenta_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            Redireccionar("~/Ventas_Vendedor.aspx?nueva=1");
        }

        private void AbrirNuevaVenta()
        {
            CerrarModales();

            Session.Remove(ClaveCarrito);

            MarcaSeleccionada = 0;

            ClienteSeleccionado = 0;

            DescuentoActual = 0;

            txtBuscarProducto.Text = "";

            txtDescuento.Text = "0";

            txtBuscarCliente.Text = "";

            pnlVentas.Visible = false;

            pnlNuevaVenta.Visible = true;

            CargarCategorias();

            CargarMarcas();

            CargarProductos();

            ActualizarCliente();

            CargarCarrito();

            lblAviso.Visible = false;
        }

        private void CargarCategorias()
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT IdCategoria, Nombre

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

                SELECT IdMarca, Nombre

                FROM dbo.Marcas

                WHERE Estado = 1

                ORDER BY Nombre");

            DataRow todas = tabla.NewRow();

            todas["IdMarca"] = 0;

            todas["Nombre"] = "Todas";

            tabla.Rows.InsertAt(todas, 0);

            tabla.Columns.Add("Clase", typeof(string));

            foreach (DataRow fila in tabla.Rows)
            {
                fila["Clase"] =
                    Convert.ToInt32(fila["IdMarca"]) == MarcaSeleccionada

                    ? "boton-marca marca-activa"

                    : "boton-marca";
            }

            rptMarcas.DataSource = tabla;

            rptMarcas.DataBind();
        }

        private void CargarProductos()
        {
            int categoria;

            int.TryParse(ddlCategoria.SelectedValue, out categoria);

            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    p.IdProducto,
                    p.Codigo,
                    p.Nombre,
                    p.Modelo,
                    p.PrecioVenta,
                    m.Nombre AS Marca,
                    c.Nombre AS Categoria,
                    ISNULL(s.Stock, 0) AS Stock,

                    CAST(
                        CASE

                            WHEN SUBSTRING(p.Imagen, 1, 8)
                                = 0x89504E470D0A1A0A
                            THEN 1

                            WHEN SUBSTRING(p.Imagen, 1, 3)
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

                WHERE p.Estado = 1

                AND m.Estado = 1

                AND c.Estado = 1

                AND ISNULL(s.Stock, 0) > 0

                AND
                (
                    @Buscar = N''

                    OR CHARINDEX(@Buscar, p.Nombre) > 0

                    OR CHARINDEX(@Buscar, p.Codigo) > 0

                    OR CHARINDEX(
                        @Buscar,
                        ISNULL(p.Modelo, N'')
                    ) > 0

                    OR CHARINDEX(@Buscar, m.Nombre) > 0
                )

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

                ORDER BY p.IdProducto",

                new SqlParameter(
                    "@Buscar", txtBuscarProducto.Text.Trim()),

                new SqlParameter("@Categoria", categoria),

                new SqlParameter("@Marca", MarcaSeleccionada));

            tabla.Columns.Add("ImagenUrl", typeof(string));

            tabla.Columns.Add("ClaseFoto", typeof(string));

            int color = 0;

            foreach (DataRow fila in tabla.Rows)
            {
                bool tieneImagen =
                    Convert.ToBoolean(fila["TieneImagen"]);

                fila["ImagenUrl"] =
                    tieneImagen

                    ? UrlImagen(Convert.ToInt32(fila["IdProducto"]))

                    : "";

                fila["ClaseFoto"] =
                    tieneImagen

                    ? "foto-producto foto-real"

                    : "foto-producto color-" + (color % 4);

                color++;
            }

            rptProductos.DataSource = tabla;

            rptProductos.DataBind();

            lblCatalogoVacio.Visible = tabla.Rows.Count == 0;
        }

        protected void btnBuscarProducto_Click(object sender, EventArgs e)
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
                        "No se pudieron cargar los productos.",
                        ex),
                    false);
            }
        }

        protected void ddlCategoria_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            btnBuscarProducto_Click(sender, e);
        }

        protected void btnLimpiarProductos_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlNuevaVenta.Visible)
                return;

            try
            {
                MarcaSeleccionada = 0;

                txtBuscarProducto.Text = "";

                if (ddlCategoria.Items.FindByValue("0") != null)
                {
                    ddlCategoria.SelectedValue = "0";
                }

                CargarMarcas();

                CargarProductos();

                lblAviso.Visible = false;
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudo limpiar la búsqueda.",
                        ex),
                    false);
            }
        }

        protected void rptMarcas_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (!autorizado ||
                !pnlNuevaVenta.Visible ||
                e.CommandName != "FiltrarMarca")
                return;

            int marca;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out marca) || marca < 0)
                return;

            try
            {
                MarcaSeleccionada = marca;

                CargarMarcas();

                CargarProductos();

                lblAviso.Visible = false;
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudieron filtrar los productos.",
                        ex),
                    false);
            }
        }

        protected void btnCambiarCliente_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlNuevaVenta.Visible)
                return;

            AbrirBuscadorCliente(false);
        }

        protected void btnBuscarClienteModal_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !pnlNuevaVenta.Visible ||
                !pnlGuardarVenta.Visible)
                return;

            AbrirBuscadorCliente(true);
        }

        private void AbrirBuscadorCliente(bool regresar)
        {
            try
            {
                txtBuscarCliente.Text = "";

                lblErrorCliente.Visible = false;

                CargarClientes();

                RegresarGuardar = regresar;

                pnlGuardarVenta.Visible = false;

                pnlCliente.Visible = true;
            }
            catch (Exception ex)
            {
                string mensaje = MensajeError(
                    "No se pudieron cargar los clientes.",
                    ex);

                if (regresar)
                {
                    MostrarError(mensaje);
                }
                else
                {
                    MostrarAviso(mensaje, false);
                }
            }
        }

        private void CargarClientes()
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    IdCliente,
                    Nombre,
                    ISNULL(CI, N'') AS CI,
                    ISNULL(Correo, N'') AS Correo,
                    ISNULL(Telefono, N'') AS Telefono

                FROM dbo.Clientes

                WHERE Estado = 1

                AND
                (
                    @Buscar = N''

                    OR CHARINDEX(@Buscar, Nombre) > 0

                    OR CHARINDEX(
                        @Buscar,
                        ISNULL(CI, N'')
                    ) > 0

                    OR CHARINDEX(
                        @Buscar,
                        ISNULL(Correo, N'')
                    ) > 0

                    OR CHARINDEX(
                        @Buscar,
                        ISNULL(Telefono, N'')
                    ) > 0
                )

                ORDER BY Nombre",

                new SqlParameter(
                    "@Buscar",
                    txtBuscarCliente.Text.Trim()));

            rptClientes.DataSource = tabla;

            rptClientes.DataBind();

            lblClientesVacio.Visible = tabla.Rows.Count == 0;
        }

        protected void btnBuscarCliente_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlCliente.Visible)
                return;

            try
            {
                lblErrorCliente.Visible = false;

                CargarClientes();
            }
            catch (Exception ex)
            {
                MostrarErrorCliente(
                    MensajeError(
                        "No se pudo realizar la búsqueda.",
                        ex));
            }
        }

        protected void rptClientes_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (!autorizado ||
                !pnlCliente.Visible ||
                e.CommandName != "SeleccionarCliente")
                return;

            int cliente;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out cliente) || cliente <= 0)
                return;

            try
            {
                object existe = Conexion.Escalar(@"

                    SELECT COUNT(*)

                    FROM dbo.Clientes

                    WHERE IdCliente = @Cliente

                    AND Estado = 1",

                    new SqlParameter("@Cliente", cliente));

                if (Convert.ToInt32(existe) == 0)
                {
                    MostrarErrorCliente(
                        "El cliente ya no está disponible.");

                    return;
                }

                ClienteSeleccionado = cliente;

                ActualizarCliente();

                CerrarBuscadorCliente();
            }
            catch (Exception ex)
            {
                MostrarErrorCliente(
                    MensajeError(
                        "No se pudo seleccionar el cliente.",
                        ex));
            }
        }

        protected void btnConsumidorFinal_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlCliente.Visible)
                return;

            ClienteSeleccionado = 0;

            ActualizarCliente();

            CerrarBuscadorCliente();
        }

        private void ActualizarCliente()
        {
            if (ClienteSeleccionado == 0)
            {
                lblClienteCarrito.Text = "Consumidor final";

                lblClienteModal.Text = "Consumidor final";

                lblCiClienteModal.Text = "Sin cliente registrado";

                return;
            }

            DataTable tabla = Conexion.Consultar(@"

                SELECT Nombre, CI

                FROM dbo.Clientes

                WHERE IdCliente = @Cliente

                AND Estado = 1",

                new SqlParameter(
                    "@Cliente", ClienteSeleccionado));

            if (tabla.Rows.Count == 0)
            {
                ClienteSeleccionado = 0;

                lblClienteCarrito.Text = "Consumidor final";

                lblClienteModal.Text = "Consumidor final";

                lblCiClienteModal.Text = "Sin cliente registrado";

                MostrarAviso(
                    "El cliente seleccionado ya no está activo.",
                    false);

                return;
            }

            string nombre =
                tabla.Rows[0]["Nombre"].ToString();

            string ci =
                tabla.Rows[0]["CI"].ToString();

            lblClienteCarrito.Text =
                Server.HtmlEncode(nombre);

            lblClienteModal.Text =
                Server.HtmlEncode(nombre);

            lblCiClienteModal.Text =
                "CI: " + Server.HtmlEncode(ci);
        }

        private void CerrarBuscadorCliente()
        {
            pnlCliente.Visible = false;

            lblErrorCliente.Visible = false;

            pnlGuardarVenta.Visible = RegresarGuardar;

            RegresarGuardar = false;
        }

        protected void btnCerrarCliente_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            CerrarBuscadorCliente();
        }

        private void MostrarErrorCliente(string mensaje)
        {
            lblErrorCliente.Text =
                Server.HtmlEncode(mensaje);

            lblErrorCliente.Visible = true;
        }

        protected void rptProductos_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (!autorizado || !pnlNuevaVenta.Visible)
                return;

            int id;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out id) || id <= 0)
                return;

            try
            {
                if (e.CommandName == "Agregar")
                {
                    AgregarProducto(id);
                }

                if (e.CommandName == "DetalleProducto")
                {
                    VerDetalleProducto(id);
                }
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudo consultar el producto.",
                        ex),
                    false);
            }
        }

        private void VerDetalleProducto(int id)
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    p.IdProducto,
                    p.Codigo,
                    p.Nombre,
                    p.Modelo,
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

                WHERE p.IdProducto = @Id

                AND p.Estado = 1",

                new SqlParameter("@Id", id));

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "El producto no está disponible.",
                    false);

                return;
            }

            DataRow fila = tabla.Rows[0];

            CerrarModales();

            ProductoSeleccionado = id;

            lblDetalleNombre.Text =
                Server.HtmlEncode(fila["Nombre"].ToString());

            lblDetalleCodigo.Text =
                Server.HtmlEncode(fila["Codigo"].ToString());

            lblDetalleMarca.Text =
                Server.HtmlEncode(fila["Marca"].ToString());

            lblDetalleCategoria.Text =
                Server.HtmlEncode(fila["Categoria"].ToString());

            lblMarcaCompleta.Text =
                Server.HtmlEncode(fila["Marca"].ToString());

            lblCategoriaCompleta.Text =
                Server.HtmlEncode(fila["Categoria"].ToString());

            string modelo = fila["Modelo"].ToString();

            lblDetalleModelo.Text =
                string.IsNullOrWhiteSpace(modelo)

                ? "No registrado"

                : Server.HtmlEncode(modelo);

            lblDetallePrecioVenta.Text =
                Moneda(Convert.ToDecimal(fila["PrecioVenta"]));

            long stock = Convert.ToInt64(fila["Stock"]);

            int minimo = Convert.ToInt32(fila["StockMinimo"]);

            lblDetalleStock.Text = stock + " unidades";

            lblDetalleStockMinimo.Text = minimo + " unidades";

            bool activo =
                Convert.ToBoolean(fila["Estado"]) &&
                Convert.ToBoolean(fila["EstadoMarca"]) &&
                Convert.ToBoolean(fila["EstadoCategoria"]);

            lblDetalleEstado.Text =
                activo ? "Activo" : "Inactivo";

            lblDetalleEstado.CssClass =
                activo

                ? "estado confirmado"

                : "estado cancelado";

            if (!activo || stock <= 0)
            {
                lblDisponibilidad.Text = "No disponible";

                lblDisponibilidad.CssClass = "texto-rojo";
            }
            else if (stock <= minimo)
            {
                lblDisponibilidad.Text = "Stock bajo";

                lblDisponibilidad.CssClass = "texto-amarillo";
            }
            else
            {
                lblDisponibilidad.Text = "Disponible";

                lblDisponibilidad.CssClass = "texto-verde";
            }

            string caracteristicas =
                fila["Caracteristicas"].ToString();

            lblDetalleCaracteristicas.Text =
                string.IsNullOrWhiteSpace(caracteristicas)

                ? "No se registraron características para este producto."

                : Server.HtmlEncode(caracteristicas);

            byte[] imagen = fila["Imagen"] as byte[];

            bool tieneImagen =
                !string.IsNullOrEmpty(TipoImagen(imagen));

            imgDetalleProducto.Visible = tieneImagen;

            imgDetalleProducto.ImageUrl =
                tieneImagen ? UrlImagen(id) : "";

            imgDetalleProducto.AlternateText =
                fila["Nombre"].ToString();

            pnlSinImagen.Visible = !tieneImagen;

            DataRow filaCarrito = Carrito.Rows.Find(id);

            int cantidad = filaCarrito == null

                ? 0

                : Convert.ToInt32(filaCarrito["Cantidad"]);

            btnAgregarDetalle.Enabled =
                activo && stock > cantidad;

            lblAviso.Visible = false;

            lblErrorProducto.Visible = false;

            pnlDetalleProducto.Visible = true;
        }

        protected void btnAgregarDetalle_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !pnlDetalleProducto.Visible ||
                ProductoSeleccionado <= 0)
                return;

            try
            {
                if (AgregarProducto(ProductoSeleccionado))
                {
                    CerrarModales();
                }
                else
                {
                    lblErrorProducto.Text = lblAviso.Text;

                    lblErrorProducto.Visible = true;

                    lblAviso.Visible = false;
                }
            }
            catch (Exception ex)
            {
                lblErrorProducto.Text = Server.HtmlEncode(
                    MensajeError(
                        "No se pudo agregar el producto.",
                        ex));

                lblErrorProducto.Visible = true;
            }
        }

        private bool AgregarProducto(int id)
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    p.IdProducto,
                    p.Nombre,
                    p.PrecioVenta,

                    ISNULL(s.Stock, 0) AS Stock,

                    CAST(
                        CASE

                            WHEN SUBSTRING(p.Imagen, 1, 8)
                                = 0x89504E470D0A1A0A
                            THEN 1

                            WHEN SUBSTRING(p.Imagen, 1, 3)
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

                WHERE p.IdProducto = @Id

                AND p.Estado = 1

                AND m.Estado = 1

                AND c.Estado = 1",

                new SqlParameter("@Id", id));

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "El producto no está disponible.",
                    false);

                return false;
            }

            DataRow producto = tabla.Rows[0];

            long stock = Convert.ToInt64(producto["Stock"]);

            decimal precio = Convert.ToDecimal(producto["PrecioVenta"]);

            DataRow fila = Carrito.Rows.Find(id);

            int cantidad = fila == null

                ? 0

                : Convert.ToInt32(fila["Cantidad"]);

            if (stock <= cantidad || cantidad == int.MaxValue)
            {
                MostrarAviso(
                    "No existe stock suficiente.",
                    false);

                return false;
            }

            if (fila != null &&
                Convert.ToDecimal(fila["Precio"]) != precio)
            {
                MostrarAviso(
                    "El precio cambió. Quite el producto y vuelva a agregarlo.",
                    false);

                return false;
            }

            if (fila == null)
            {
                fila = Carrito.NewRow();

                fila["IdProducto"] = id;

                fila["Nombre"] = producto["Nombre"];

                fila["Precio"] = precio;

                fila["Cantidad"] = 1;

                bool tieneImagen =
                    Convert.ToBoolean(producto["TieneImagen"]);

                fila["TieneImagen"] = tieneImagen;

                fila["ImagenUrl"] =
                    tieneImagen ? UrlImagen(id) : "";

                Carrito.Rows.Add(fila);
            }
            else
            {
                fila["Cantidad"] = cantidad + 1;
            }

            Session[ClaveCarrito] = Carrito;

            lblAviso.Visible = false;

            CargarCarrito();

            return true;
        }

        protected void rptCarrito_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (!autorizado || !pnlNuevaVenta.Visible)
                return;

            int id;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out id))
                return;

            DataRow fila = Carrito.Rows.Find(id);

            if (fila == null)
                return;

            try
            {
                if (e.CommandName == "Sumar")
                {
                    AgregarProducto(id);

                    return;
                }

                if (e.CommandName == "Restar")
                {
                    int cantidad =
                        Convert.ToInt32(fila["Cantidad"]);

                    if (cantidad <= 1)
                    {
                        Carrito.Rows.Remove(fila);
                    }
                    else
                    {
                        fila["Cantidad"] = cantidad - 1;
                    }
                }

                if (e.CommandName == "Quitar")
                {
                    Carrito.Rows.Remove(fila);
                }

                Session[ClaveCarrito] = Carrito;

                lblAviso.Visible = false;

                CargarCarrito();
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
                subtotal +=
                    Convert.ToDecimal(fila["Precio"]) *
                    Convert.ToInt32(fila["Cantidad"]);
            }

            return subtotal;
        }

        private void CargarCarrito()
        {
            rptCarrito.DataSource = Carrito;

            rptCarrito.DataBind();

            long cantidad = 0;

            foreach (DataRow fila in Carrito.Rows)
            {
                cantidad += Convert.ToInt32(fila["Cantidad"]);
            }

            decimal subtotal = ObtenerSubtotal();

            if (DescuentoActual > subtotal)
            {
                DescuentoActual = 0;
            }

            lblCantidad.Text = cantidad.ToString();

            lblSubtotal.Text = Moneda(subtotal);

            lblDescuento.Text = Moneda(DescuentoActual);

            lblTotal.Text =
                Moneda(subtotal - DescuentoActual);

            pnlCarritoVacio.Visible =
                Carrito.Rows.Count == 0;

            btnGuardarVenta.Enabled =
                Carrito.Rows.Count > 0;

            btnVaciar.Visible =
                Carrito.Rows.Count > 0;
        }

        protected void btnVaciar_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlNuevaVenta.Visible)
                return;

            Carrito.Clear();

            DescuentoActual = 0;

            Session[ClaveCarrito] = Carrito;

            lblAviso.Visible = false;

            CargarCarrito();
        }

        protected void btnCancelarNuevaVenta_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            Session.Remove(ClaveCarrito);

            ClienteSeleccionado = 0;

            DescuentoActual = 0;

            Redireccionar("~/Ventas_Vendedor.aspx");
        }

        protected void btnGuardarVenta_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlNuevaVenta.Visible)
                return;

            if (Carrito.Rows.Count == 0)
            {
                MostrarAviso("El carrito está vacío.", false);

                return;
            }

            try
            {
                CerrarModales();

                ActualizarCliente();

                txtDescuento.Text =
                    DescuentoActual.ToString(
                        "0.##",
                        CultureInfo.InvariantCulture);

                ActualizarResumenModal();

                pnlGuardarVenta.Visible = true;
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "No se pudo abrir el registro de venta.",
                        ex),
                    false);
            }
        }

        private void ActualizarResumenModal()
        {
            decimal subtotal = ObtenerSubtotal();

            lblTotalModal.Text = Moneda(subtotal);

            lblSubtotalModal.Text = Moneda(subtotal);

            lblDescuentoModal.Text = Moneda(DescuentoActual);

            lblTotalFinalModal.Text =
                Moneda(subtotal - DescuentoActual);
        }

        private bool LeerDescuento(out decimal descuento)
        {
            string texto =
                txtDescuento.Text.Trim().Replace(',', '.');

            if (texto == "")
                texto = "0";

            return decimal.TryParse(
                texto,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out descuento)

                && descuento >= 0

                && descuento <= 99999999.99m

                && decimal.Round(descuento, 2) == descuento

                && descuento <= ObtenerSubtotal();
        }

        protected void btnAplicarDescuento_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlGuardarVenta.Visible)
                return;

            decimal descuento;

            if (!LeerDescuento(out descuento))
            {
                MostrarError(
                    "El descuento debe ser válido y no superar el subtotal.");

                return;
            }

            DescuentoActual = descuento;

            lblError.Visible = false;

            ActualizarResumenModal();

            CargarCarrito();
        }

        private SqlParameter ParametroDecimal(
            string nombre, decimal valor)
        {
            SqlParameter parametro =
                new SqlParameter(nombre, SqlDbType.Decimal);

            parametro.Precision = 10;

            parametro.Scale = 2;

            parametro.Value = valor;

            return parametro;
        }

        protected void btnConfirmarGuardar_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !pnlNuevaVenta.Visible ||
                !pnlGuardarVenta.Visible)
                return;

            lblError.Visible = false;

            if (Carrito.Rows.Count == 0)
            {
                MostrarError("El carrito está vacío.");

                return;
            }

            decimal descuento;

            if (!LeerDescuento(out descuento))
            {
                MostrarError("Ingrese un descuento válido.");

                return;
            }

            try
            {
                if (!TienePermiso("RegistrarVentas"))
                {
                    MostrarError(
                        "No tiene permiso para registrar ventas.");

                    return;
                }

                DescuentoActual = descuento;

                ActualizarResumenModal();

                GuardarVenta(
                    ClienteSeleccionado,
                    descuento);
            }
            catch (InvalidOperationException ex)
            {
                MostrarError(ex.Message);

                return;
            }
            catch (Exception ex)
            {
                MostrarError(
                    MensajeError(
                        "No se pudo guardar la venta.",
                        ex));

                return;
            }

            Session.Remove(ClaveCarrito);

            Session["MensajeVentaVendedor"] =
                "Venta registrada correctamente como pendiente.";

            Redireccionar("~/Ventas_Vendedor.aspx");
        }

        private void GuardarVenta(int cliente, decimal descuento)
        {
            using (SqlConnection conexion = Conexion.Conectar())
            {
                if (conexion.State != ConnectionState.Open)
                {
                    conexion.Open();
                }

                using (SqlTransaction transaccion =
                    conexion.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand bloqueo = new SqlCommand(
                            "EXEC dbo.BloquearOperaciones",
                            conexion,
                            transaccion))
                        {
                            bloqueo.ExecuteNonQuery();
                        }

                        int idVenta;

                        using (SqlCommand comando = new SqlCommand(@"

                            IF NOT EXISTS
                            (
                                SELECT 1

                                FROM dbo.VistaPermisosUsuario p

                                INNER JOIN dbo.Usuarios u
                                    ON p.IdUsuario = u.IdUsuario

                                WHERE p.IdUsuario = @Usuario

                                AND p.Rol = N'Vendedor'

                                AND p.Permiso = N'RegistrarVentas'

                                AND u.Estado = 1
                            )
                            BEGIN
                                THROW 50501,
                                N'No tiene permiso para registrar ventas.', 1;
                            END;

                            IF @Cliente IS NOT NULL

                            AND NOT EXISTS
                            (
                                SELECT 1

                                FROM dbo.Clientes

                                WHERE IdCliente = @Cliente

                                AND Estado = 1
                            )
                            BEGIN
                                THROW 50500,
                                N'El cliente seleccionado no está disponible.', 1;
                            END;

                            INSERT INTO dbo.Ventas
                            (
                                IdCliente,
                                IdUsuario,
                                Descuento,
                                Estado
                            )
                            VALUES
                            (
                                @Cliente,
                                @Usuario,
                                0,
                                N'Pendiente'
                            );

                            SELECT CAST(SCOPE_IDENTITY() AS INT);",

                            conexion,
                            transaccion))
                        {
                            comando.Parameters.Add(
                                "@Cliente",
                                SqlDbType.Int).Value =

                                cliente == 0

                                ? (object)DBNull.Value

                                : cliente;

                            comando.Parameters.AddWithValue(
                                "@Usuario", idUsuario);

                            idVenta = Convert.ToInt32(
                                comando.ExecuteScalar());
                        }

                        decimal subtotalReal = 0;

                        foreach (DataRow fila in Carrito.Rows)
                        {
                            int producto =
                                Convert.ToInt32(fila["IdProducto"]);

                            int cantidad =
                                Convert.ToInt32(fila["Cantidad"]);

                            decimal precio;

                            using (SqlCommand consulta = new SqlCommand(@"

                                SELECT p.PrecioVenta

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

                                AND c.Estado = 1

                                AND ISNULL(s.Stock, 0) >= @Cantidad",

                                conexion,
                                transaccion))
                            {
                                consulta.Parameters.AddWithValue(
                                    "@Producto", producto);

                                consulta.Parameters.AddWithValue(
                                    "@Cantidad", cantidad);

                                object resultado =
                                    consulta.ExecuteScalar();

                                if (resultado == null ||
                                    resultado == DBNull.Value)
                                {
                                    throw new InvalidOperationException(

                                        "No existe stock suficiente para " +

                                        fila["Nombre"].ToString());
                                }

                                precio = Convert.ToDecimal(resultado);
                            }

                            if (precio != Convert.ToDecimal(fila["Precio"]))
                            {
                                throw new InvalidOperationException(

                                    "Cambió el precio de " +

                                    fila["Nombre"].ToString() +

                                    ". Quite el producto y vuelva a agregarlo.");
                            }

                            subtotalReal += precio * cantidad;

                            using (SqlCommand comando = new SqlCommand(@"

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
                                comando.Parameters.AddWithValue(
                                    "@Venta", idVenta);

                                comando.Parameters.AddWithValue(
                                    "@Producto", producto);

                                comando.Parameters.AddWithValue(
                                    "@Cantidad", cantidad);

                                comando.Parameters.Add(
                                    ParametroDecimal("@Precio", precio));

                                comando.ExecuteNonQuery();
                            }
                        }

                        if (descuento > subtotalReal)
                        {
                            throw new InvalidOperationException(
                                "El descuento supera el subtotal.");
                        }

                        using (SqlCommand comando = new SqlCommand(@"

                            UPDATE dbo.Ventas

                            SET Descuento = @Descuento

                            WHERE IdVenta = @Venta",

                            conexion,
                            transaccion))
                        {
                            comando.Parameters.Add(
                                ParametroDecimal(
                                    "@Descuento", descuento));

                            comando.Parameters.AddWithValue(
                                "@Venta", idVenta);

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
                        catch (Exception ex)
                        {
                            System.Diagnostics.Trace.TraceError(
                                ex.ToString());
                        }

                        throw;
                    }
                }
            }
        }

        protected void gvVentas_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (!autorizado || !pnlVentas.Visible)
                return;

            int id;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out id) || id <= 0)
                return;

            try
            {
                switch (e.CommandName)
                {
                    case "VerVenta":

                        VerDetalle(id);

                        break;

                    case "ConfirmarVenta":

                        AbrirOperacion(id, "Confirmar");

                        break;

                    case "CancelarVenta":

                        AbrirOperacion(id, "Cancelar");

                        break;

                    case "RegistrarPago":

                        if (!TienePermiso("RegistrarPagos"))
                        {
                            MostrarAviso(
                                "No tiene permiso para registrar pagos.",
                                false);

                            return;
                        }

                        object resultado = Conexion.Escalar(@"

                            SELECT COUNT(*)

                            FROM dbo.VistaVentas

                            WHERE IdVenta = @Venta

                            AND Estado = N'Confirmada'

                            AND SaldoDisponible > 0",

                            new SqlParameter("@Venta", id));

                        if (Convert.ToInt32(resultado) == 0)
                        {
                            MostrarAviso(
                                "La venta no tiene saldo disponible.",
                                false);

                            return;
                        }

                        Redireccionar(
                            "~/Pagos_Vendedor.aspx?venta=" + id);

                        break;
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

        private void VerDetalle(int id)
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    v.IdVenta,
                    v.Cliente,
                    v.Vendedor,
                    v.FechaVenta,
                    v.Subtotal,
                    v.Descuento,
                    v.Total,
                    v.Estado,
                    v.Pagado,
                    v.Saldo,

                    ISNULL(c.CI, N'') AS CI,

                    ISNULL(c.Telefono, N'') AS Telefono,

                    ISNULL(c.Correo, N'') AS Correo

                FROM dbo.VistaVentas v

                INNER JOIN dbo.Ventas venta
                    ON v.IdVenta = venta.IdVenta

                LEFT JOIN dbo.Clientes c
                    ON venta.IdCliente = c.IdCliente

                WHERE v.IdVenta = @Venta",

                new SqlParameter("@Venta", id));

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso("La venta no existe.", false);

                return;
            }

            DataRow fila = tabla.Rows[0];

            DataTable detalle = Conexion.Consultar(@"

                SELECT
                    p.Nombre,
                    d.Cantidad,
                    d.PrecioUnitario,
                    d.Cantidad * d.PrecioUnitario AS Importe

                FROM dbo.DetalleVenta d

                INNER JOIN dbo.Productos p
                    ON d.IdProducto = p.IdProducto

                WHERE d.IdVenta = @Venta",

                new SqlParameter("@Venta", id));

            gvDetalle.DataSource = detalle;

            gvDetalle.DataBind();

            lblDetalleVenta.Text =

                "<strong>Venta:</strong> V-" +

                id.ToString("D6") +

                "<br /><strong>Cliente:</strong> " +

                Server.HtmlEncode(fila["Cliente"].ToString()) +

                "<br /><strong>CI:</strong> " +

                Server.HtmlEncode(fila["CI"].ToString()) +

                "<br /><strong>Teléfono:</strong> " +

                Server.HtmlEncode(fila["Telefono"].ToString()) +

                "<br /><strong>Correo:</strong> " +

                Server.HtmlEncode(fila["Correo"].ToString()) +

                "<br /><strong>Usuario:</strong> " +

                Server.HtmlEncode(fila["Vendedor"].ToString()) +

                "<br /><strong>Fecha:</strong> " +

                Convert.ToDateTime(fila["FechaVenta"])
                    .ToString("dd/MM/yyyy HH:mm") +

                "<br /><strong>Estado:</strong> " +

                Server.HtmlEncode(fila["Estado"].ToString()) +

                "<br /><strong>Subtotal:</strong> " +

                Moneda(Convert.ToDecimal(fila["Subtotal"])) +

                "<br /><strong>Descuento:</strong> " +

                Moneda(Convert.ToDecimal(fila["Descuento"])) +

                "<br /><strong>Total:</strong> " +

                Moneda(Convert.ToDecimal(fila["Total"])) +

                "<br /><strong>Pagado:</strong> " +

                Moneda(Convert.ToDecimal(fila["Pagado"])) +

                "<br /><strong>Saldo:</strong> " +

                Moneda(Convert.ToDecimal(fila["Saldo"]));

            CerrarModales();

            pnlDetalle.Visible = true;
        }

        private void AbrirOperacion(int id, string accion)
        {
            string permiso = accion == "Cancelar"

                ? "CancelarVentas"

                : "RegistrarVentas";

            if (!TienePermiso(permiso))
            {
                MostrarAviso(
                    "No tiene permiso para realizar esta operación.",
                    false);

                return;
            }

            DataTable tabla = Conexion.Consultar(@"

                SELECT Estado

                FROM dbo.Ventas

                WHERE IdVenta = @Venta",

                new SqlParameter("@Venta", id));

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso("La venta no existe.", false);

                return;
            }

            string estado = tabla.Rows[0]["Estado"].ToString();

            if (accion == "Confirmar" && estado != "Pendiente")
            {
                MostrarAviso(
                    "Solo se pueden confirmar ventas pendientes.",
                    false);

                return;
            }

            if (accion == "Cancelar" && estado == "Cancelada")
            {
                MostrarAviso(
                    "La venta ya está cancelada.",
                    false);

                return;
            }

            CerrarModales();

            VentaSeleccionada = id;

            AccionVenta = accion;

            lblTituloOperacion.Text = accion + " venta";

            lblMensajeOperacion.Text =

                "¿Desea " +

                accion.ToLower() +

                " la venta V-" +

                id.ToString("D6") +

                "?";

            btnAceptarOperacion.Text = accion + " venta";

            btnAceptarOperacion.CssClass =

                accion == "Cancelar"

                ? "boton-rojo"

                : "boton-azul";

            pnlOperacion.Visible = true;
        }

        protected void btnAceptarOperacion_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlOperacion.Visible)
                return;

            int id = VentaSeleccionada;

            string accion = AccionVenta;

            if (id <= 0 ||
                (accion != "Confirmar" && accion != "Cancelar"))
                return;

            lblErrorOperacion.Visible = false;

            try
            {
                string permiso = accion == "Cancelar"

                    ? "CancelarVentas"

                    : "RegistrarVentas";

                if (!TienePermiso(permiso))
                {
                    lblErrorOperacion.Text =
                        "No tiene permiso para realizar esta operación.";

                    lblErrorOperacion.Visible = true;

                    return;
                }

                Conexion.Ejecutar(@"

                    EXEC dbo.ProcesarVenta

                        @IdVenta = @Venta,

                        @Accion = @Accion",

                    new SqlParameter("@Venta", id),

                    new SqlParameter("@Accion", accion));
            }
            catch (Exception ex)
            {
                lblErrorOperacion.Text = Server.HtmlEncode(

                    MensajeError(
                        "No se pudo procesar la venta.",
                        ex));

                lblErrorOperacion.Visible = true;

                return;
            }

            CerrarModales();

            try
            {
                CargarVentas();

                MostrarAviso(

                    accion == "Confirmar"

                    ? "Venta confirmada correctamente."

                    : "Venta cancelada correctamente.",

                    true);
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError(
                        "La operación se realizó, pero no se pudo actualizar la lista.",
                        ex),
                    false);
            }
        }

        private void CerrarModales()
        {
            pnlCliente.Visible = false;

            pnlGuardarVenta.Visible = false;

            pnlDetalleProducto.Visible = false;

            pnlDetalle.Visible = false;

            pnlOperacion.Visible = false;

            lblErrorCliente.Visible = false;

            lblError.Visible = false;

            lblErrorProducto.Visible = false;

            lblErrorOperacion.Visible = false;

            RegresarGuardar = false;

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

        private void MostrarError(string mensaje)
        {
            lblError.Text =
                Server.HtmlEncode(mensaje);

            lblError.Visible = true;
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
            Session.Remove(ClaveCarrito);

            Session.Remove("MensajeVentaVendedor");

            Seguridad.CerrarSesion(this);
        }
    }
}