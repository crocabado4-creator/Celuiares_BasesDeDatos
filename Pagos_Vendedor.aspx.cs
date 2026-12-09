using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Sistema_Tienda_Celulares.Datos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ListItem = System.Web.UI.WebControls.ListItem;
using PdfFont = iTextSharp.text.Font;
using PdfRectangle = iTextSharp.text.Rectangle;

namespace Sistema_Tienda_Celulares
{
    public partial class Pagos_Vendedor : Page
    {
        private int idUsuario;
        private bool autorizado;
        private bool puedeAnular;
        private bool puedeAsignarCliente;
        private bool respuestaPdf;

        private int PagoSeleccionado
        {
            get
            {
                return Convert.ToInt32(ViewState["PagoSeleccionado"] ?? 0);
            }
            set
            {
                ViewState["PagoSeleccionado"] = value;
            }
        }

        private string AccionPago
        {
            get
            {
                return Convert.ToString(ViewState["AccionPago"]);
            }
            set
            {
                ViewState["AccionPago"] = value;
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
            Response.Cache.SetCacheability(HttpCacheability.NoCache);

            if (!int.TryParse(
                Convert.ToString(Session["IdUsuario"]),
                out idUsuario) || idUsuario <= 0)
            {
                Redireccionar("~/Inicio_Sesion.aspx");
                return;
            }

            try
            {
                autorizado = CargarUsuario();

                pnlPagos.Visible = autorizado;

                if (!autorizado)
                {
                    CerrarModales();
                    return;
                }

                puedeAnular = TienePermiso("AnularPagos");

                puedeAsignarCliente = TienePermiso("RegistrarVentas");

                if (Request.QueryString["factura"] != null)
                {
                    respuestaPdf = true;
                    ProcesarSolicitudPdf();
                    return;
                }

                if (!IsPostBack)
                {
                    CerrarModales();

                    CargarPagos();

                    int venta;

                    if (int.TryParse(
                        Request.QueryString["venta"],
                        out venta) && venta > 0)
                    {
                        AbrirRegistroPago(venta);
                    }

                    if (Session["MensajePagoVendedor"] != null)
                    {
                        MostrarAviso(
                            Session["MensajePagoVendedor"].ToString(),
                            true);

                        Session.Remove("MensajePagoVendedor");
                    }
                }
            }
            catch (Exception ex)
            {
                autorizado = false;

                CerrarModales();

                pnlPagos.Visible = false;

                MostrarAviso(
                    MensajeError("No se pudo cargar el módulo de pagos.", ex),
                    false);
            }
        }

        protected override void Render(HtmlTextWriter writer)
        {
            if (!respuestaPdf)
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
                MostrarAviso("El usuario no está disponible.", false);

                return false;
            }

            DataRow fila = tabla.Rows[0];

            string rol = fila["Rol"].ToString();

            if (rol.Equals(
                "Administrador",
                StringComparison.OrdinalIgnoreCase))
            {
                Redireccionar("~/Pagos.aspx");
                return false;
            }

            if (!rol.Equals(
                "Vendedor",
                StringComparison.OrdinalIgnoreCase))
            {
                MostrarAviso("No tiene acceso a este módulo.", false);

                return false;
            }

            string nombre = fila["Nombre"].ToString().Trim();

            Session["Nombre"] = nombre;

            Session["Correo"] = fila["Correo"].ToString();

            Session["Rol"] = rol;

            lblUsuario.Text = Server.HtmlEncode(nombre);

            lblUsuarioMenu.Text = Server.HtmlEncode(nombre);

            string iniciales = ObtenerIniciales(nombre);

            lblInicial.Text = Server.HtmlEncode(iniciales);

            lblInicialMenu.Text = Server.HtmlEncode(iniciales);

            if (!TienePermiso("RegistrarPagos"))
            {
                MostrarAviso(
                    "No tiene permiso para registrar pagos.",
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
                AND Permiso = @Permiso
                AND Rol = N'Vendedor'",

                new SqlParameter("@Usuario", idUsuario),

                new SqlParameter("@Permiso", permiso));

            return Convert.ToInt32(resultado) > 0;
        }

        private decimal DecimalSeguro(object valor)
        {
            if (valor == null || valor == DBNull.Value)
                return 0;

            return Convert.ToDecimal(valor);
        }

        private string TextoSeguro(object valor)
        {
            string texto = Convert.ToString(valor);

            return string.IsNullOrWhiteSpace(texto)
                ? "No registrado"
                : texto.Trim();
        }

        private string Moneda(decimal monto)
        {
            return "Bs " + monto.ToString(
                "N2",
                CultureInfo.GetCultureInfo("es-BO"));
        }

        private string NumeroPago(int id)
        {
            return "P-" + id.ToString("D5");
        }

        private string NumeroVenta(int id)
        {
            return "V-" + id.ToString("D6");
        }

        private string UrlFactura(int pago)
        {
            return ResolveUrl(
                "~/Pagos_Vendedor.aspx?factura=" + pago);
        }

        private string ClaseEstado(string estado)
        {
            if (estado == "Confirmado")
                return "estado confirmado";

            if (estado == "Pendiente")
                return "estado pendiente";

            return "estado anulado";
        }

        private string MensajeError(string mensaje, Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());

            SqlException error = ex as SqlException;

            if (error != null && error.Number >= 50000)
                return mensaje + " " + error.Message;

            if (Request.IsLocal)
                return mensaje + " " + ex.Message;

            return mensaje;
        }

        private void CargarPagos()
        {
            DataTable tabla = Conexion.Consultar(@"
                SELECT
                    p.IdPago,
                    p.IdVenta,
                    ISNULL(c.Nombre, N'Consumidor final') AS Cliente,
                    u.Nombre AS Usuario,
                    p.FechaPago,
                    p.Monto,
                    p.MetodoPago,
                    ISNULL(NULLIF(p.Referencia, N''), N'—') AS Referencia,
                    p.Estado
                FROM dbo.Pagos p
                INNER JOIN dbo.Usuarios u
                    ON p.IdUsuario = u.IdUsuario
                INNER JOIN dbo.Ventas v
                    ON p.IdVenta = v.IdVenta
                LEFT JOIN dbo.Clientes c
                    ON v.IdCliente = c.IdCliente
                WHERE
                (
                    @Buscar = N''
                    OR CHARINDEX(@Buscar, c.Nombre) > 0
                    OR CHARINDEX(@Buscar, c.CI) > 0
                    OR CHARINDEX(@Buscar, u.Nombre) > 0
                    OR CHARINDEX(@Buscar, p.Referencia) > 0
                    OR CHARINDEX(@Buscar, p.MetodoPago) > 0
                    OR CHARINDEX(
                        @Buscar,
                        CONVERT(NVARCHAR(20), p.IdPago)
                    ) > 0
                    OR CHARINDEX(
                        @Buscar,
                        CONVERT(NVARCHAR(20), p.IdVenta)
                    ) > 0
                    OR CHARINDEX(
                        @Buscar,
                        N'P-' + FORMAT(p.IdPago, '00000')
                    ) > 0
                    OR CHARINDEX(
                        @Buscar,
                        N'V-' + FORMAT(p.IdVenta, '000000')
                    ) > 0
                )
                ORDER BY p.FechaPago DESC, p.IdPago DESC",

                new SqlParameter("@Buscar", txtBuscar.Text.Trim()));

            tabla.Columns.Add("NumeroPago", typeof(string));
            tabla.Columns.Add("NumeroVenta", typeof(string));
            tabla.Columns.Add("ClaseEstado", typeof(string));
            tabla.Columns.Add("PuedeConfirmar", typeof(bool));
            tabla.Columns.Add("PuedeAnular", typeof(bool));
            tabla.Columns.Add("PuedeFacturar", typeof(bool));
            tabla.Columns.Add("UrlFactura", typeof(string));

            foreach (DataRow fila in tabla.Rows)
            {
                int pago = Convert.ToInt32(fila["IdPago"]);

                int venta = Convert.ToInt32(fila["IdVenta"]);

                string estado = fila["Estado"].ToString();

                fila["NumeroPago"] = NumeroPago(pago);

                fila["NumeroVenta"] = NumeroVenta(venta);

                fila["ClaseEstado"] = ClaseEstado(estado);

                fila["PuedeConfirmar"] = estado == "Pendiente";

                fila["PuedeAnular"] =
                    puedeAnular &&
                    (estado == "Pendiente" || estado == "Confirmado");

                fila["PuedeFacturar"] = estado == "Confirmado";

                fila["UrlFactura"] = UrlFactura(pago);
            }

            gvPagos.DataSource = tabla;

            gvPagos.DataBind();

            lblTotalPagos.Text = tabla.Rows.Count + " registros";
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            try
            {
                lblAviso.Visible = false;

                CargarPagos();
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError("No se pudieron buscar los pagos.", ex),
                    false);
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            txtBuscar.Text = "";

            btnBuscar_Click(sender, e);
        }

        protected void btnNuevoPago_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            try
            {
                AbrirRegistroPago(0);
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError("No se pudo abrir el registro.", ex),
                    false);
            }
        }

        private void AbrirRegistroPago(int venta)
        {
            CerrarModales();

            txtBuscarVenta.Text = "";
            txtBuscarClienteRegistro.Text = "";
            txtMonto.Text = "";
            txtReferencia.Text = "";
            txtSaldo.Text = Moneda(0);

            ddlMetodoPago.SelectedValue = "Efectivo";

            ddlEstadoPago.SelectedValue = "Confirmado";

            pnlInformacionVenta.Visible = false;

            pnlClienteRegistro.Visible = false;

            btnGuardarPago.Enabled = false;

            CargarVentasDisponibles();

            pnlRegistrarPago.Visible = true;

            if (venta > 0)
            {
                ListItem item = ddlVenta.Items.FindByValue(
                    venta.ToString());

                if (item != null)
                {
                    ddlVenta.SelectedValue = venta.ToString();

                    CargarInformacionVenta(true);
                }
                else
                {
                    MostrarErrorRegistro(
                        "La venta no está confirmada o no tiene saldo disponible.");
                }
            }
        }

        private void CargarVentasDisponibles()
        {
            DataTable tabla = Conexion.Consultar(@"
                SELECT
                    v.IdVenta,
                    v.Cliente,
                    v.SaldoDisponible
                FROM dbo.VistaVentas v
                INNER JOIN dbo.Ventas venta
                    ON v.IdVenta = venta.IdVenta
                LEFT JOIN dbo.Clientes c
                    ON venta.IdCliente = c.IdCliente
                WHERE v.Estado = N'Confirmada'
                AND v.SaldoDisponible > 0
                AND
                (
                    @Buscar = N''
                    OR CHARINDEX(@Buscar, v.Cliente) > 0
                    OR CHARINDEX(@Buscar, c.CI) > 0
                    OR CHARINDEX(
                        @Buscar,
                        CONVERT(NVARCHAR(20), v.IdVenta)
                    ) > 0
                    OR CHARINDEX(
                        @Buscar,
                        N'V-' + FORMAT(v.IdVenta, '000000')
                    ) > 0
                    OR EXISTS
                    (
                        SELECT 1
                        FROM dbo.DetalleVenta d
                        INNER JOIN dbo.Productos p
                            ON d.IdProducto = p.IdProducto
                        WHERE d.IdVenta = v.IdVenta
                        AND
                        (
                            CHARINDEX(@Buscar, p.Nombre) > 0
                            OR CHARINDEX(@Buscar, p.Codigo) > 0
                            OR CHARINDEX(@Buscar, p.Modelo) > 0
                        )
                    )
                )
                ORDER BY v.FechaVenta DESC, v.IdVenta DESC",

                new SqlParameter(
                    "@Buscar",
                    txtBuscarVenta.Text.Trim()));

            ddlVenta.Items.Clear();

            ddlVenta.Items.Add(
                new ListItem("Seleccione una venta", "0"));

            foreach (DataRow fila in tabla.Rows)
            {
                int venta = Convert.ToInt32(fila["IdVenta"]);

                DataTable productos = ObtenerProductosVenta(venta);

                string nombres = "";

                foreach (DataRow producto in productos.Rows)
                {
                    if (nombres != "")
                        nombres += ", ";

                    nombres += producto["Nombre"].ToString() +
                        " x" + producto["Cantidad"].ToString();
                }

                string texto =
                    NumeroVenta(venta) +
                    " · " + fila["Cliente"].ToString() +
                    " · " + nombres +
                    " · Saldo " +
                    Moneda(DecimalSeguro(fila["SaldoDisponible"]));

                ddlVenta.Items.Add(
                    new ListItem(texto, venta.ToString()));
            }

            lblVentasDisponibles.Text =
                tabla.Rows.Count == 0
                ? "No hay ventas confirmadas con saldo disponible."
                : tabla.Rows.Count + " ventas disponibles.";
        }

        protected void btnBuscarVenta_Click(object sender, EventArgs e)
        {
            if (!autorizado || !pnlRegistrarPago.Visible)
                return;

            try
            {
                lblErrorRegistro.Visible = false;

                string seleccion = ddlVenta.SelectedValue;

                CargarVentasDisponibles();

                if (seleccion != "0" &&
                    ddlVenta.Items.FindByValue(seleccion) != null)
                {
                    ddlVenta.SelectedValue = seleccion;

                    CargarInformacionVenta(false);
                }
                else
                {
                    LimpiarInformacionVenta();
                }
            }
            catch (Exception ex)
            {
                MostrarErrorRegistro(
                    MensajeError("No se pudieron buscar las ventas.", ex));
            }
        }

        protected void ddlVenta_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlRegistrarPago.Visible)
                return;

            try
            {
                lblErrorRegistro.Visible = false;

                txtBuscarClienteRegistro.Text = "";

                CargarInformacionVenta(true);
            }
            catch (Exception ex)
            {
                LimpiarInformacionVenta();

                MostrarErrorRegistro(
                    MensajeError("No se pudo cargar la venta.", ex));
            }
        }

        private DataTable ObtenerProductosVenta(int venta)
        {
            return Conexion.Consultar(@"
                SELECT
                    p.IdProducto,
                    p.Codigo,
                    p.Nombre,
                    ISNULL(p.Modelo, N'') AS Modelo,
                    m.Nombre AS Marca,
                    c.Nombre AS Categoria,
                    d.Cantidad,
                    d.PrecioUnitario,
                    d.Cantidad * d.PrecioUnitario AS Importe
                FROM dbo.DetalleVenta d
                INNER JOIN dbo.Productos p
                    ON d.IdProducto = p.IdProducto
                INNER JOIN dbo.Marcas m
                    ON p.IdMarca = m.IdMarca
                INNER JOIN dbo.Categorias c
                    ON p.IdCategoria = c.IdCategoria
                WHERE d.IdVenta = @Venta
                ORDER BY d.IdDetalleVenta",

                new SqlParameter("@Venta", venta));
        }

        private void CargarInformacionVenta(bool asignarMonto)
        {
            int venta;

            if (!int.TryParse(
                ddlVenta.SelectedValue,
                out venta) || venta <= 0)
            {
                LimpiarInformacionVenta();

                return;
            }

            DataTable tabla = Conexion.Consultar(@"
                SELECT
                    v.IdVenta,
                    venta.IdCliente,
                    ISNULL(c.Nombre, N'Consumidor final') AS Cliente,
                    c.CI,
                    c.Telefono,
                    c.Correo,
                    v.Total,
                    v.Pagado,
                    v.PagoPendiente,
                    v.SaldoDisponible
                FROM dbo.VistaVentas v
                INNER JOIN dbo.Ventas venta
                    ON v.IdVenta = venta.IdVenta
                LEFT JOIN dbo.Clientes c
                    ON venta.IdCliente = c.IdCliente
                WHERE v.IdVenta = @Venta
                AND v.Estado = N'Confirmada'
                AND v.SaldoDisponible > 0",

                new SqlParameter("@Venta", venta));

            if (tabla.Rows.Count == 0)
            {
                LimpiarInformacionVenta();

                MostrarErrorRegistro(
                    "La venta no tiene saldo disponible.");

                return;
            }

            DataRow fila = tabla.Rows[0];

            decimal saldo = DecimalSeguro(fila["SaldoDisponible"]);

            lblNombreCliente.Text =
                Server.HtmlEncode(TextoSeguro(fila["Cliente"]));

            lblCiCliente.Text =
                "CI: " +
                Server.HtmlEncode(TextoSeguro(fila["CI"])) +
                "<br />Teléfono: " +
                Server.HtmlEncode(TextoSeguro(fila["Telefono"])) +
                "<br />Correo: " +
                Server.HtmlEncode(TextoSeguro(fila["Correo"]));

            lblTotalVenta.Text =
                Moneda(DecimalSeguro(fila["Total"]));

            lblTotalPagado.Text =
                Moneda(DecimalSeguro(fila["Pagado"]));

            lblPagoPendiente.Text =
                Moneda(DecimalSeguro(fila["PagoPendiente"]));

            txtSaldo.Text = Moneda(saldo);

            if (asignarMonto)
            {
                txtMonto.Text = saldo.ToString(
                    "0.##",
                    CultureInfo.InvariantCulture);
            }

            rptProductosVenta.DataSource =
                ObtenerProductosVenta(venta);

            rptProductosVenta.DataBind();

            pnlInformacionVenta.Visible = true;

            pnlClienteRegistro.Visible =
                fila["IdCliente"] == DBNull.Value &&
                puedeAsignarCliente;

            if (pnlClienteRegistro.Visible)
            {
                CargarClientes(
                    ddlClienteRegistro,
                    txtBuscarClienteRegistro.Text);
            }

            btnGuardarPago.Enabled = saldo > 0;
        }

        private void LimpiarInformacionVenta()
        {
            pnlInformacionVenta.Visible = false;

            pnlClienteRegistro.Visible = false;

            lblNombreCliente.Text = "";

            lblCiCliente.Text = "";

            lblTotalVenta.Text = Moneda(0);

            lblTotalPagado.Text = Moneda(0);

            lblPagoPendiente.Text = Moneda(0);

            txtSaldo.Text = Moneda(0);

            txtMonto.Text = "";

            btnGuardarPago.Enabled = false;

            rptProductosVenta.DataSource = null;

            rptProductosVenta.DataBind();
        }

        private void CargarClientes(
            DropDownList lista,
            string buscar)
        {
            DataTable tabla = Conexion.Consultar(@"
                SELECT
                    IdCliente,
                    Nombre,
                    CI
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

                new SqlParameter("@Buscar", buscar.Trim()));

            lista.Items.Clear();

            lista.Items.Add(
                new ListItem("Seleccione un cliente", "0"));

            foreach (DataRow fila in tabla.Rows)
            {
                string texto =
                    fila["Nombre"].ToString() +
                    " · CI: " +
                    fila["CI"].ToString();

                lista.Items.Add(
                    new ListItem(
                        texto,
                        fila["IdCliente"].ToString()));
            }
        }

        private void AsignarClienteVenta(int venta, int cliente)
        {
            if (!autorizado ||
                !TienePermiso("RegistrarVentas"))
            {
                throw new InvalidOperationException(
                    "No tiene permiso para asignar clientes.");
            }

            if (venta <= 0 || cliente <= 0)
            {
                throw new InvalidOperationException(
                    "Seleccione un cliente registrado.");
            }

            Conexion.Ejecutar(@"
                EXEC dbo.AsignarClienteVenta
                    @IdVenta = @Venta,
                    @IdCliente = @Cliente,
                    @IdUsuario = @Usuario",

                new SqlParameter("@Venta", venta),

                new SqlParameter("@Cliente", cliente),

                new SqlParameter("@Usuario", idUsuario));
        }

        protected void btnBuscarClienteRegistro_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !puedeAsignarCliente ||
                !pnlRegistrarPago.Visible ||
                !pnlClienteRegistro.Visible)
                return;

            try
            {
                lblErrorRegistro.Visible = false;

                CargarClientes(
                    ddlClienteRegistro,
                    txtBuscarClienteRegistro.Text);
            }
            catch (Exception ex)
            {
                MostrarErrorRegistro(
                    MensajeError("No se pudieron buscar los clientes.", ex));
            }
        }

        protected void btnAsignarClienteRegistro_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !puedeAsignarCliente ||
                !pnlRegistrarPago.Visible ||
                !pnlClienteRegistro.Visible)
                return;

            int venta;
            int cliente;

            if (!int.TryParse(
                ddlVenta.SelectedValue,
                out venta) ||
                !int.TryParse(
                    ddlClienteRegistro.SelectedValue,
                    out cliente) ||
                venta <= 0 || cliente <= 0)
            {
                MostrarErrorRegistro(
                    "Seleccione un cliente registrado.");

                return;
            }

            try
            {
                AsignarClienteVenta(venta, cliente);

                txtBuscarVenta.Text = "";

                CargarVentasDisponibles();

                if (ddlVenta.Items.FindByValue(
                    venta.ToString()) != null)
                {
                    ddlVenta.SelectedValue = venta.ToString();

                    CargarInformacionVenta(false);
                }
                else
                {
                    LimpiarInformacionVenta();
                }

                CargarPagos();

                lblErrorRegistro.Visible = false;

                MostrarAviso(
                    "Cliente asignado correctamente.",
                    true);
            }
            catch (Exception ex)
            {
                MostrarErrorRegistro(
                    MensajeError("No se pudo asignar el cliente.", ex));
            }
        }

        protected void btnBuscarCliente_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !puedeAsignarCliente ||
                !pnlDetallePago.Visible ||
                !pnlAsignarCliente.Visible)
                return;

            try
            {
                lblErrorCliente.Visible = false;

                CargarClientes(
                    ddlCliente,
                    txtBuscarCliente.Text);
            }
            catch (Exception ex)
            {
                MostrarErrorCliente(
                    MensajeError("No se pudieron buscar los clientes.", ex));
            }
        }

        protected void btnAsignarCliente_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !puedeAsignarCliente ||
                !pnlDetallePago.Visible ||
                !pnlAsignarCliente.Visible)
                return;

            int pago = PagoSeleccionado;

            int cliente;

            if (pago <= 0 ||
                !int.TryParse(
                    ddlCliente.SelectedValue,
                    out cliente) ||
                cliente <= 0)
            {
                MostrarErrorCliente(
                    "Seleccione el cliente que realizó la compra.");

                return;
            }

            try
            {
                DataTable tabla = ObtenerDetallePago(pago);

                if (tabla.Rows.Count == 0)
                {
                    MostrarErrorCliente("El pago no existe.");

                    return;
                }

                int venta =
                    Convert.ToInt32(tabla.Rows[0]["IdVenta"]);

                AsignarClienteVenta(venta, cliente);

                CargarPagos();

                VerDetallePago(pago);

                MostrarAviso(
                    "Cliente asignado correctamente. Genere nuevamente el PDF.",
                    true);
            }
            catch (Exception ex)
            {
                MostrarErrorCliente(
                    MensajeError("No se pudo asignar el cliente.", ex));
            }
        }

        private bool LeerMonto(out decimal monto)
        {
            string texto =
                txtMonto.Text.Trim().Replace(',', '.');

            return decimal.TryParse(
                texto,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out monto)
                && monto > 0
                && monto <= 99999999.99m
                && decimal.Round(monto, 2) == monto;
        }

        private SqlParameter ParametroDecimal(
            string nombre,
            decimal valor)
        {
            SqlParameter parametro =
                new SqlParameter(nombre, SqlDbType.Decimal);

            parametro.Precision = 10;

            parametro.Scale = 2;

            parametro.Value = valor;

            return parametro;
        }

        protected void btnGuardarPago_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlRegistrarPago.Visible)
                return;

            lblErrorRegistro.Visible = false;

            int venta;

            if (!int.TryParse(
                ddlVenta.SelectedValue,
                out venta) || venta <= 0)
            {
                MostrarErrorRegistro("Seleccione una venta.");

                return;
            }

            decimal monto;

            if (!LeerMonto(out monto))
            {
                MostrarErrorRegistro("Ingrese un monto válido.");

                return;
            }

            string metodo = ddlMetodoPago.SelectedValue;

            string estado = ddlEstadoPago.SelectedValue;

            string referencia = txtReferencia.Text.Trim();

            if (metodo != "Efectivo" && metodo != "QR")
            {
                MostrarErrorRegistro(
                    "Solo se permiten pagos en efectivo o QR.");

                return;
            }

            if (estado != "Confirmado" && estado != "Pendiente")
            {
                MostrarErrorRegistro("Estado de pago inválido.");

                return;
            }

            if (referencia.Length > 50)
            {
                MostrarErrorRegistro(
                    "La referencia no puede superar 50 caracteres.");

                return;
            }

            try
            {
                if (!TienePermiso("RegistrarPagos"))
                {
                    MostrarErrorRegistro(
                        "No tiene permiso para registrar pagos.");

                    return;
                }

                object saldoSql = Conexion.Escalar(@"
                    SELECT SaldoDisponible
                    FROM dbo.VistaVentas
                    WHERE IdVenta = @Venta
                    AND Estado = N'Confirmada'",

                    new SqlParameter("@Venta", venta));

                decimal saldo = DecimalSeguro(saldoSql);

                if (saldo <= 0)
                {
                    MostrarErrorRegistro(
                        "La venta no tiene saldo disponible.");

                    return;
                }

                if (monto > saldo)
                {
                    MostrarErrorRegistro(
                        "El monto no puede superar " + Moneda(saldo));

                    return;
                }

                SqlParameter parametroReferencia =
                    new SqlParameter(
                        "@Referencia",
                        SqlDbType.NVarChar,
                        50);

                parametroReferencia.Value =
                    string.IsNullOrWhiteSpace(referencia)
                    ? (object)DBNull.Value
                    : referencia;

                Conexion.Ejecutar(@"
                    EXEC dbo.RegistrarPago
                        @IdVenta = @Venta,
                        @IdUsuario = @Usuario,
                        @Monto = @Monto,
                        @MetodoPago = @Metodo,
                        @Referencia = @Referencia,
                        @Estado = @Estado",

                    new SqlParameter("@Venta", venta),

                    new SqlParameter("@Usuario", idUsuario),

                    ParametroDecimal("@Monto", monto),

                    new SqlParameter("@Metodo", metodo),

                    parametroReferencia,

                    new SqlParameter("@Estado", estado));

                Session["MensajePagoVendedor"] =
                    "Pago registrado correctamente.";

                Redireccionar("~/Pagos_Vendedor.aspx");
            }
            catch (Exception ex)
            {
                MostrarErrorRegistro(
                    MensajeError("No se pudo registrar el pago.", ex));
            }
        }

        protected void gvPagos_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (!autorizado)
                return;

            int pago;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out pago) || pago <= 0)
                return;

            try
            {
                lblAviso.Visible = false;

                switch (e.CommandName)
                {
                    case "VerPago":
                        VerDetallePago(pago);
                        break;

                    case "ConfirmarPago":
                        AbrirOperacion(pago, "Confirmado");
                        break;

                    case "AnularPago":
                        AbrirOperacion(pago, "Anulado");
                        break;
                }
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeError("No se pudo realizar la operación.", ex),
                    false);
            }
        }

        private DataTable ObtenerDetallePago(int pago)
        {
            return Conexion.Consultar(@"
                SELECT
                    p.IdPago,
                    p.IdVenta,
                    p.FechaPago,
                    p.Monto,
                    p.MetodoPago,
                    p.Referencia,
                    p.Estado,
                    venta.IdCliente,
                    venta.Estado AS EstadoVenta,
                    ISNULL(c.Nombre, N'Consumidor final') AS Cliente,
                    c.CI,
                    c.Telefono,
                    c.Correo,
                    u.Nombre AS Usuario,
                    v.Subtotal,
                    v.Descuento,
                    v.Total,
                    v.Pagado,
                    v.Saldo,
                    v.SaldoDisponible
                FROM dbo.Pagos p
                INNER JOIN dbo.Ventas venta
                    ON p.IdVenta = venta.IdVenta
                INNER JOIN dbo.Usuarios u
                    ON p.IdUsuario = u.IdUsuario
                INNER JOIN dbo.VistaVentas v
                    ON p.IdVenta = v.IdVenta
                LEFT JOIN dbo.Clientes c
                    ON venta.IdCliente = c.IdCliente
                WHERE p.IdPago = @Pago",

                new SqlParameter("@Pago", pago));
        }

        private void VerDetallePago(int pago)
        {
            DataTable tabla = ObtenerDetallePago(pago);

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso("El pago no existe.", false);

                return;
            }

            DataRow fila = tabla.Rows[0];

            int venta = Convert.ToInt32(fila["IdVenta"]);

            string estado = fila["Estado"].ToString();

            CerrarModales();

            PagoSeleccionado = pago;

            lblDetalleNumeroPago.Text =
                NumeroPago(pago);

            lblDetalleNumeroVenta.Text =
                NumeroVenta(venta);

            lblDetalleMonto.Text =
                Moneda(DecimalSeguro(fila["Monto"]));

            lblDetalleCliente.Text =
                Server.HtmlEncode(TextoSeguro(fila["Cliente"]));

            lblDetalleCI.Text =
                Server.HtmlEncode(TextoSeguro(fila["CI"]));

            lblDetalleTelefono.Text =
                Server.HtmlEncode(TextoSeguro(fila["Telefono"]));

            lblDetalleCorreo.Text =
                Server.HtmlEncode(TextoSeguro(fila["Correo"]));

            lblDetalleUsuario.Text =
                Server.HtmlEncode(TextoSeguro(fila["Usuario"]));

            lblDetalleFecha.Text =
                Convert.ToDateTime(fila["FechaPago"])
                    .ToString("dd/MM/yyyy HH:mm");

            lblDetalleMetodo.Text =
                Server.HtmlEncode(TextoSeguro(fila["MetodoPago"]));

            lblDetalleReferencia.Text =
                Server.HtmlEncode(TextoSeguro(fila["Referencia"]));

            lblDetalleEstado.Text =
                Server.HtmlEncode(estado);

            lblDetalleEstado.CssClass =
                ClaseEstado(estado);

            lblDetalleSaldo.Text =
                Moneda(DecimalSeguro(fila["Saldo"]));

            gvDetalleProductos.DataSource =
                ObtenerProductosVenta(venta);

            gvDetalleProductos.DataBind();

            pnlDetallePago.Visible = true;

            pnlAsignarCliente.Visible =
                fila["IdCliente"] == DBNull.Value &&
                fila["EstadoVenta"].ToString() != "Cancelada" &&
                puedeAsignarCliente;

            if (pnlAsignarCliente.Visible)
            {
                txtBuscarCliente.Text = "";

                CargarClientes(ddlCliente, "");
            }

            lnkFacturaDetalle.Visible =
                estado == "Confirmado";

            lnkFacturaDetalle.NavigateUrl =
                UrlFactura(pago);
        }

        private void AbrirOperacion(
            int pago,
            string nuevoEstado)
        {
            if (nuevoEstado == "Anulado" &&
                !TienePermiso("AnularPagos"))
            {
                MostrarAviso(
                    "No tiene permiso para anular pagos.",
                    false);

                return;
            }

            DataTable tabla = ObtenerDetallePago(pago);

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso("El pago no existe.", false);

                return;
            }

            string estado = tabla.Rows[0]["Estado"].ToString();

            if (nuevoEstado == "Confirmado" &&
                estado != "Pendiente")
            {
                MostrarAviso(
                    "Solo puede confirmar pagos pendientes.",
                    false);

                return;
            }

            if (nuevoEstado == "Anulado" &&
                estado != "Confirmado" &&
                estado != "Pendiente")
            {
                MostrarAviso(
                    "El pago no puede anularse.",
                    false);

                return;
            }

            CerrarModales();

            PagoSeleccionado = pago;

            AccionPago = nuevoEstado;

            string monto = Moneda(
                DecimalSeguro(tabla.Rows[0]["Monto"]));

            if (nuevoEstado == "Anulado")
            {
                lblTituloOperacion.Text = "Anular pago";

                lblMensajeOperacion.Text =
                    "¿Desea anular el pago " +
                    NumeroPago(pago) +
                    " por " + monto +
                    "? Si el dinero fue recibido, gestione la devolución por separado.";

                btnAceptarOperacion.Text = "Anular pago";

                btnAceptarOperacion.CssClass = "boton-rojo";
            }
            else
            {
                lblTituloOperacion.Text = "Confirmar pago";

                lblMensajeOperacion.Text =
                    "¿Desea confirmar el pago " +
                    NumeroPago(pago) +
                    " por " + monto + "?";

                btnAceptarOperacion.Text = "Confirmar pago";

                btnAceptarOperacion.CssClass = "boton-azul";
            }

            pnlOperacion.Visible = true;
        }

        protected void btnAceptarOperacion_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlOperacion.Visible)
                return;

            int pago = PagoSeleccionado;

            string estado = AccionPago;

            if (pago <= 0 ||
                (estado != "Confirmado" && estado != "Anulado"))
                return;

            try
            {
                string permiso =
                    estado == "Anulado"
                    ? "AnularPagos"
                    : "RegistrarPagos";

                if (!TienePermiso(permiso))
                {
                    throw new InvalidOperationException(
                        "No tiene permiso para esta operación.");
                }

                Conexion.Ejecutar(@"
                    EXEC dbo.CambiarEstadoPago
                        @IdPago = @Pago,
                        @NuevoEstado = @Estado",

                    new SqlParameter("@Pago", pago),

                    new SqlParameter("@Estado", estado));

                Session["MensajePagoVendedor"] =
                    estado == "Anulado"
                    ? "Pago anulado correctamente."
                    : "Pago confirmado correctamente.";

                Redireccionar("~/Pagos_Vendedor.aspx");
            }
            catch (Exception ex)
            {
                lblErrorOperacion.Text =
                    Server.HtmlEncode(
                        MensajeError("No se pudo actualizar el pago.", ex));

                lblErrorOperacion.Visible = true;
            }
        }

        private void ProcesarSolicitudPdf()
        {
            try
            {
                int pago;

                if (!int.TryParse(
                    Request.QueryString["factura"],
                    out pago) || pago <= 0)
                {
                    ResponderErrorPdf(
                        400,
                        "Número de pago inválido.");

                    return;
                }

                if (!autorizado ||
                    !TienePermiso("RegistrarPagos"))
                {
                    ResponderErrorPdf(
                        403,
                        "No tiene permiso para generar comprobantes.");

                    return;
                }

                DataTable tabla = ObtenerDetallePago(pago);

                if (tabla.Rows.Count == 0)
                {
                    ResponderErrorPdf(
                        404,
                        "El pago no existe.");

                    return;
                }

                DataRow fila = tabla.Rows[0];

                if (fila["Estado"].ToString() != "Confirmado")
                {
                    ResponderErrorPdf(
                        400,
                        "El pago debe estar confirmado.");

                    return;
                }

                byte[] archivo = GenerarFacturaPdf(fila);

                Response.Clear();

                Response.BufferOutput = true;

                Response.ContentType = "application/pdf";

                Response.AddHeader(
                    "Content-Disposition",
                    "inline; filename=Comprobante_" +
                    NumeroPago(pago) + ".pdf");

                Response.AddHeader(
                    "X-Content-Type-Options",
                    "nosniff");

                Response.BinaryWrite(archivo);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                ResponderErrorPdf(
                    500,
                    MensajeError("No se pudo generar el PDF.", ex));
            }
        }

        private void ResponderErrorPdf(
            int codigo,
            string mensaje)
        {
            respuestaPdf = true;

            Response.Clear();

            Response.StatusCode = codigo;

            Response.TrySkipIisCustomErrors = true;

            Response.SuppressFormsAuthenticationRedirect = true;

            Response.ContentType = "text/plain";

            Response.Write(mensaje);

            Context.ApplicationInstance.CompleteRequest();
        }

        private byte[] GenerarFacturaPdf(DataRow pago)
        {
            int idPago = Convert.ToInt32(pago["IdPago"]);

            int idVenta = Convert.ToInt32(pago["IdVenta"]);

            DataTable productos = ObtenerProductosVenta(idVenta);

            BaseColor azul = new BaseColor(37, 99, 235);

            BaseColor oscuro = new BaseColor(30, 41, 59);

            BaseColor gris = new BaseColor(100, 116, 139);

            BaseColor fondo = new BaseColor(241, 245, 249);

            PdfFont logo = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD, 23, azul);

            PdfFont titulo = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD, 15, oscuro);

            PdfFont negrita = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD, 10, oscuro);

            PdfFont normal = FontFactory.GetFont(
                FontFactory.HELVETICA, 9, oscuro);

            PdfFont pequena = FontFactory.GetFont(
                FontFactory.HELVETICA, 8, gris);

            PdfFont blanca = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD, 9, BaseColor.WHITE);

            PdfFont grande = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD, 20, azul);

            using (MemoryStream memoria = new MemoryStream())
            {
                Document documento = new Document(
                    PageSize.A4,
                    32, 32, 28, 28);

                PdfWriter escritor =
                    PdfWriter.GetInstance(documento, memoria);

                escritor.CloseStream = false;

                documento.AddTitle(
                    "TecnoPhone - Comprobante " +
                    NumeroPago(idPago));

                documento.AddAuthor("TecnoPhone");

                documento.Open();

                PdfPTable encabezado = new PdfPTable(2);

                encabezado.WidthPercentage = 100;

                encabezado.SetWidths(
                    new float[] { 52, 48 });

                PdfPCell izquierda = new PdfPCell();

                izquierda.Border = PdfRectangle.NO_BORDER;

                izquierda.AddElement(
                    new Paragraph("TECNOPHONE", logo));

                izquierda.AddElement(
                    new Paragraph("VENTAS E INVENTARIO", pequena));

                izquierda.AddElement(
                    new Paragraph("Sucursal Central", normal));

                izquierda.AddElement(
                    new Paragraph("La Paz, Bolivia", normal));

                encabezado.AddCell(izquierda);

                PdfPCell derecha = new PdfPCell();

                derecha.Border = PdfRectangle.NO_BORDER;

                Paragraph tituloPago = new Paragraph(
                    "COMPROBANTE DE PAGO",
                    titulo);

                tituloPago.Alignment = Element.ALIGN_RIGHT;

                derecha.AddElement(tituloPago);

                Paragraph numero = new Paragraph(
                    "N.° " + NumeroPago(idPago),
                    negrita);

                numero.Alignment = Element.ALIGN_RIGHT;

                derecha.AddElement(numero);

                Paragraph fecha = new Paragraph(
                    Convert.ToDateTime(pago["FechaPago"])
                        .ToString("dd/MM/yyyy HH:mm"),
                    normal);

                fecha.Alignment = Element.ALIGN_RIGHT;

                derecha.AddElement(fecha);

                encabezado.AddCell(derecha);

                documento.Add(encabezado);

                AgregarTituloPdf(
                    documento,
                    "DATOS DEL CLIENTE",
                    negrita);

                PdfPTable cliente = new PdfPTable(2);

                cliente.WidthPercentage = 100;

                cliente.SetWidths(
                    new float[] { 25, 75 });

                AgregarDatoPdf(
                    cliente,
                    "Cliente",
                    TextoSeguro(pago["Cliente"]),
                    normal,
                    fondo);

                AgregarDatoPdf(
                    cliente,
                    "CI",
                    TextoSeguro(pago["CI"]),
                    normal,
                    fondo);

                AgregarDatoPdf(
                    cliente,
                    "Teléfono",
                    TextoSeguro(pago["Telefono"]),
                    normal,
                    fondo);

                AgregarDatoPdf(
                    cliente,
                    "Correo",
                    TextoSeguro(pago["Correo"]),
                    normal,
                    fondo);

                AgregarDatoPdf(
                    cliente,
                    "Número de venta",
                    NumeroVenta(idVenta),
                    normal,
                    fondo);

                AgregarDatoPdf(
                    cliente,
                    "Atendido por",
                    TextoSeguro(pago["Usuario"]),
                    normal,
                    fondo);

                documento.Add(cliente);

                AgregarTituloPdf(
                    documento,
                    "DETALLE DE PRODUCTOS",
                    negrita);

                PdfPTable detalle = new PdfPTable(5);

                detalle.WidthPercentage = 100;

                detalle.SetWidths(
                    new float[] { 15, 35, 10, 20, 20 });

                detalle.HeaderRows = 1;

                string[] cabeceras =
                {
                    "Código",
                    "Producto",
                    "Cant.",
                    "Precio",
                    "Importe"
                };

                foreach (string cabecera in cabeceras)
                {
                    PdfPCell celda = new PdfPCell(
                        new Phrase(cabecera, blanca));

                    celda.BackgroundColor = azul;

                    celda.Padding = 6;

                    celda.Border = PdfRectangle.NO_BORDER;

                    detalle.AddCell(celda);
                }

                int indice = 0;

                foreach (DataRow producto in productos.Rows)
                {
                    BaseColor color =
                        indice % 2 == 0
                        ? BaseColor.WHITE
                        : fondo;

                    AgregarCeldaPdf(
                        detalle,
                        TextoSeguro(producto["Codigo"]),
                        normal,
                        color,
                        Element.ALIGN_LEFT);

                    AgregarCeldaPdf(
                        detalle,
                        TextoSeguro(producto["Nombre"]) +
                        "\nModelo: " +
                        TextoSeguro(producto["Modelo"]),
                        normal,
                        color,
                        Element.ALIGN_LEFT);

                    AgregarCeldaPdf(
                        detalle,
                        producto["Cantidad"].ToString(),
                        normal,
                        color,
                        Element.ALIGN_CENTER);

                    AgregarCeldaPdf(
                        detalle,
                        Moneda(
                            DecimalSeguro(producto["PrecioUnitario"])),
                        normal,
                        color,
                        Element.ALIGN_RIGHT);

                    AgregarCeldaPdf(
                        detalle,
                        Moneda(
                            DecimalSeguro(producto["Importe"])),
                        normal,
                        color,
                        Element.ALIGN_RIGHT);

                    indice++;
                }

                documento.Add(detalle);

                PdfPTable totales = new PdfPTable(2);

                totales.WidthPercentage = 65;

                totales.HorizontalAlignment = Element.ALIGN_RIGHT;

                totales.SpacingBefore = 8;

                totales.SetWidths(
                    new float[] { 58, 42 });

                AgregarTotalPdf(
                    totales,
                    "Subtotal",
                    Moneda(DecimalSeguro(pago["Subtotal"])),
                    normal);

                AgregarTotalPdf(
                    totales,
                    "Descuento",
                    Moneda(DecimalSeguro(pago["Descuento"])),
                    normal);

                AgregarTotalPdf(
                    totales,
                    "Total de la venta",
                    Moneda(DecimalSeguro(pago["Total"])),
                    negrita);

                AgregarTotalPdf(
                    totales,
                    "Monto de este pago",
                    Moneda(DecimalSeguro(pago["Monto"])),
                    negrita);

                AgregarTotalPdf(
                    totales,
                    "Total pagado actual",
                    Moneda(DecimalSeguro(pago["Pagado"])),
                    normal);

                AgregarTotalPdf(
                    totales,
                    "Saldo pendiente actual",
                    Moneda(DecimalSeguro(pago["Saldo"])),
                    normal);

                documento.Add(totales);

                AgregarTituloPdf(
                    documento,
                    "INFORMACIÓN DEL PAGO",
                    negrita);

                PdfPTable informacion = new PdfPTable(2);

                informacion.WidthPercentage = 100;

                informacion.SetWidths(
                    new float[] { 35, 65 });

                AgregarDatoPdf(
                    informacion,
                    "Método de pago",
                    TextoSeguro(pago["MetodoPago"]),
                    normal,
                    fondo);

                AgregarDatoPdf(
                    informacion,
                    "Referencia",
                    TextoSeguro(pago["Referencia"]),
                    normal,
                    fondo);

                AgregarDatoPdf(
                    informacion,
                    "Estado",
                    "CONFIRMADO",
                    normal,
                    fondo);

                documento.Add(informacion);

                PdfPTable montoFinal = new PdfPTable(1);

                montoFinal.WidthPercentage = 100;

                montoFinal.SpacingBefore = 12;

                montoFinal.KeepTogether = true;

                PdfPCell celdaMonto = new PdfPCell();

                celdaMonto.BackgroundColor =
                    new BaseColor(239, 246, 255);

                celdaMonto.Border = PdfRectangle.NO_BORDER;

                celdaMonto.Padding = 10;

                Paragraph etiqueta = new Paragraph(
                    "MONTO RECIBIDO EN ESTE PAGO",
                    pequena);

                etiqueta.Alignment = Element.ALIGN_CENTER;

                celdaMonto.AddElement(etiqueta);

                Paragraph importe = new Paragraph(
                    Moneda(DecimalSeguro(pago["Monto"])),
                    grande);

                importe.Alignment = Element.ALIGN_CENTER;

                celdaMonto.AddElement(importe);

                montoFinal.AddCell(celdaMonto);

                documento.Add(montoFinal);

                Paragraph gracias = new Paragraph(
                    "Gracias por su compra.",
                    negrita);

                gracias.Alignment = Element.ALIGN_CENTER;

                gracias.SpacingBefore = 10;

                documento.Add(gracias);

                documento.Close();

                return memoria.ToArray();
            }
        }

        private void AgregarTituloPdf(
            Document documento,
            string texto,
            PdfFont fuente)
        {
            Paragraph parrafo = new Paragraph(texto, fuente);

            parrafo.SpacingBefore = 12;

            parrafo.SpacingAfter = 6;

            parrafo.KeepTogether = true;

            documento.Add(parrafo);
        }

        private void AgregarDatoPdf(
            PdfPTable tabla,
            string etiqueta,
            string valor,
            PdfFont fuente,
            BaseColor fondo)
        {
            AgregarCeldaPdf(
                tabla,
                etiqueta,
                fuente,
                fondo,
                Element.ALIGN_LEFT);

            AgregarCeldaPdf(
                tabla,
                valor,
                fuente,
                BaseColor.WHITE,
                Element.ALIGN_LEFT);
        }

        private void AgregarCeldaPdf(
            PdfPTable tabla,
            string texto,
            PdfFont fuente,
            BaseColor fondo,
            int alineacion)
        {
            PdfPCell celda = new PdfPCell(
                new Phrase(texto, fuente));

            celda.BackgroundColor = fondo;

            celda.BorderColor =
                new BaseColor(226, 232, 240);

            celda.Padding = 5;

            celda.HorizontalAlignment = alineacion;

            celda.VerticalAlignment = Element.ALIGN_MIDDLE;

            tabla.AddCell(celda);
        }

        private void AgregarTotalPdf(
            PdfPTable tabla,
            string etiqueta,
            string valor,
            PdfFont fuente)
        {
            PdfPCell izquierda = new PdfPCell(
                new Phrase(etiqueta, fuente));

            izquierda.Border = PdfRectangle.NO_BORDER;

            izquierda.Padding = 3;

            tabla.AddCell(izquierda);

            PdfPCell derecha = new PdfPCell(
                new Phrase(valor, fuente));

            derecha.Border = PdfRectangle.NO_BORDER;

            derecha.HorizontalAlignment = Element.ALIGN_RIGHT;

            derecha.Padding = 3;

            tabla.AddCell(derecha);
        }

        private void CerrarModales()
        {
            pnlRegistrarPago.Visible = false;

            pnlDetallePago.Visible = false;

            pnlOperacion.Visible = false;

            pnlAsignarCliente.Visible = false;

            pnlClienteRegistro.Visible = false;

            lblErrorRegistro.Visible = false;

            lblErrorCliente.Visible = false;

            lblErrorOperacion.Visible = false;

            PagoSeleccionado = 0;

            AccionPago = "";
        }

        protected void btnCerrarModal_Click(
            object sender,
            EventArgs e)
        {
            if (!autorizado)
                return;

            CerrarModales();
        }

        private void MostrarErrorRegistro(string mensaje)
        {
            lblErrorRegistro.Text =
                Server.HtmlEncode(mensaje);

            lblErrorRegistro.Visible = true;
        }

        private void MostrarErrorCliente(string mensaje)
        {
            lblErrorCliente.Text =
                Server.HtmlEncode(mensaje);

            lblErrorCliente.Visible = true;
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
            object sender,
            EventArgs e)
        {
            Session.Remove("MensajePagoVendedor");

            Seguridad.CerrarSesion(this);
        }
    }
}