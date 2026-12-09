using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using Sistema_Tienda_Celulares.Datos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfFont = iTextSharp.text.Font;
using PdfRectangle = iTextSharp.text.Rectangle;

namespace Sistema_Tienda_Celulares
{
    public partial class Reportes : System.Web.UI.Page
    {
        private bool autorizado;
        private bool respuestaPdf;
        private int idUsuario;
        private string nombreAdministrador;

        private readonly CultureInfo cultura =
            CultureInfo.GetCultureInfo("es-BO");

        private readonly BaseColor azul =
            new BaseColor(37, 99, 235);

        private readonly BaseColor oscuro =
            new BaseColor(30, 41, 59);

        private readonly BaseColor gris =
            new BaseColor(100, 116, 139);

        private readonly BaseColor fondo =
            new BaseColor(241, 245, 249);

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

            pnlContenido.Visible = false;

            if (!int.TryParse(
                Convert.ToString(Session["IdUsuario"]),
                out idUsuario) || idUsuario <= 0)
            {
                Redireccionar("~/Inicio_Sesion.aspx");

                return;
            }

            try
            {
                autorizado = CargarUsuario(idUsuario);

                if (!autorizado)
                    return;

                pnlContenido.Visible = true;

                if (!IsPostBack)
                {
                    DateTime hoy = ObtenerFechaActual();

                    txtFechaInicial.Text =
                        hoy.AddDays(1 - hoy.Day)
                            .ToString("yyyy-MM-dd");

                    txtFechaFinal.Text =
                        hoy.ToString("yyyy-MM-dd");

                    ddlTipoReporte.SelectedValue = "Ventas";

                    lblAviso.Visible = false;

                    GenerarReporte();
                }
            }
            catch (Exception ex)
            {
                autorizado = false;

                pnlContenido.Visible = false;

                MostrarAviso(
                    ObtenerMensajeError(
                        "No se pudo cargar el módulo de reportes.",
                        ex));
            }
        }

        private DateTime ObtenerFechaActual()
        {
            return DateTime.UtcNow.AddHours(-4).Date;
        }

        private DateTime ObtenerHoraActual()
        {
            return DateTime.UtcNow.AddHours(-4);
        }

        private void Redireccionar(string ruta)
        {
            respuestaPdf = true;

            Response.Redirect(
                ResolveUrl(ruta),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }

        private bool CargarUsuario(int usuario)
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    u.Nombre,
                    r.Nombre AS Rol

                FROM dbo.Usuarios u

                INNER JOIN dbo.Roles r
                    ON u.IdRol = r.IdRol

                WHERE u.IdUsuario = @Id
                AND u.Estado = 1",

                new SqlParameter("@Id", usuario));

            if (tabla.Rows.Count != 1)
            {
                MostrarAviso(
                    "El usuario no está disponible.");

                return false;
            }

            DataRow fila = tabla.Rows[0];

            string nombre =
                fila["Nombre"].ToString().Trim();

            string rol =
                fila["Rol"].ToString().Trim();

            if (rol.Equals(
                "Vendedor",
                StringComparison.OrdinalIgnoreCase))
            {
                Redireccionar("~/Menu_Vendedor.aspx");

                return false;
            }

            if (!rol.Equals(
                "Administrador",
                StringComparison.OrdinalIgnoreCase))
            {
                MostrarAviso(
                    "No tiene acceso a este módulo.");

                return false;
            }

            if (!TienePermiso())
            {
                MostrarAviso(
                    "No tiene permiso para consultar reportes.");

                return false;
            }

            nombreAdministrador = nombre;

            string inicial =
                ObtenerIniciales(nombre);

            lblUsuario.Text =
                Server.HtmlEncode(nombre);

            lblUsuarioMenu.Text =
                Server.HtmlEncode(nombre);

            lblRol.Text =
                Server.HtmlEncode(rol);

            lblRolMenu.Text =
                Server.HtmlEncode(rol);

            lblInicial.Text =
                Server.HtmlEncode(inicial);

            lblInicialMenu.Text =
                Server.HtmlEncode(inicial);

            return true;
        }

        private bool TienePermiso()
        {
            object resultado = Conexion.Escalar(@"

                SELECT COUNT(*)

                FROM dbo.VistaPermisosUsuario

                WHERE IdUsuario = @Usuario

                AND Rol = N'Administrador'

                AND Permiso = N'ConsultarReportes'",

                new SqlParameter(
                    "@Usuario",
                    idUsuario));

            return Convert.ToInt32(resultado) > 0;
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

        private string Moneda(decimal monto)
        {
            return "Bs " +
                monto.ToString("N2", cultura);
        }

        private decimal ObtenerDecimal(object valor)
        {
            if (valor == null ||
                valor == DBNull.Value)
            {
                return 0;
            }

            return Convert.ToDecimal(valor);
        }

        private string ObtenerTexto(object valor)
        {
            string texto =
                Convert.ToString(valor).Trim();

            if (string.IsNullOrWhiteSpace(texto))
                return "No registrado";

            return texto;
        }

        private string ObtenerTitulo(string tipo)
        {
            switch (tipo)
            {
                case "Ventas":

                    return "Reporte de ventas";

                case "Compras":

                    return "Reporte de compras";

                case "Pagos":

                    return "Reporte de pagos";

                case "Inventario":

                    return "Reporte de inventario";

                default:

                    throw new InvalidOperationException(
                        "Seleccione un tipo de reporte válido.");
            }
        }

        private bool EstadoConfirmado(string estado)
        {
            return estado == "Confirmada" ||
                   estado == "Confirmado" ||
                   estado == "Recibida";
        }

        private bool EstadoCancelado(string estado)
        {
            return estado == "Cancelada" ||
                   estado == "Anulado" ||
                   estado == "Rechazado";
        }

        private string ObtenerClaseEstado(string estado)
        {
            if (EstadoConfirmado(estado) ||
                estado == "Stock suficiente")
            {
                return "estado-reporte reporte-confirmado";
            }

            if (estado == "Pendiente" ||
                estado == "Stock bajo")
            {
                return "estado-reporte reporte-pendiente";
            }

            return "estado-reporte reporte-cancelado";
        }

        private string ObtenerMensajeError(
            string mensaje,
            Exception ex)
        {
            System.Diagnostics.Trace.TraceError(
                ex.ToString());

            if (Request.IsLocal)
            {
                return mensaje + " " + ex.Message;
            }

            return mensaje;
        }

        protected void btnGenerar_Click(
            object sender,
            EventArgs e)
        {
            if (!autorizado)
                return;

            GenerarReporte();
        }

        private bool ObtenerFechas(
            out DateTime inicio,
            out DateTime fin)
        {
            bool inicioValido =
                DateTime.TryParseExact(
                    txtFechaInicial.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out inicio);

            bool finValido =
                DateTime.TryParseExact(
                    txtFechaFinal.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out fin);

            if (!inicioValido || !finValido)
            {
                MostrarAviso(
                    "Seleccione las fechas del reporte.");

                return false;
            }

            if (inicio.Date > fin.Date ||
                fin.Date == DateTime.MaxValue.Date)
            {
                MostrarAviso(
                    "El rango de fechas no es válido.");

                return false;
            }

            return true;
        }

        private void GenerarReporte()
        {
            lblAviso.Visible = false;

            string tipo =
                ddlTipoReporte.SelectedValue;

            try
            {
                if (tipo == "Inventario")
                {
                    CargarInventario();

                    return;
                }

                DateTime inicio;
                DateTime fin;

                if (!ObtenerFechas(
                    out inicio,
                    out fin))
                {
                    return;
                }

                DataTable tabla =
                    ConsultarReporte(
                        tipo,
                        inicio,
                        fin);

                lblTituloReporte.Text =
                    ObtenerTitulo(tipo);

                lblPeriodo.Text =
                    "Periodo: " +
                    inicio.ToString("dd/MM/yyyy") +
                    " al " +
                    fin.ToString("dd/MM/yyyy");

                gvReportes.Visible = true;

                gvInventario.Visible = false;

                pnlResumen.Visible = true;

                gvReportes.DataSource = tabla;

                gvReportes.DataBind();

                lblTotalRegistros.Text =
                    tabla.Rows.Count + " registros";

                ActualizarResumen(tabla);
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    ObtenerMensajeError(
                        "No se pudo generar el reporte.",
                        ex));
            }
        }

        private DataTable ConsultarReporte(
            string tipo,
            DateTime inicio,
            DateTime fin)
        {
            string consulta;

            switch (tipo)
            {
                case "Ventas":

                    consulta = @"

                        SELECT
                            v.FechaVenta AS Fecha,

                            N'V-' +
                            CASE
                                WHEN LEN(
                                    CONVERT(NVARCHAR(20), v.IdVenta)
                                ) < 6

                                THEN RIGHT(
                                    N'000000' +
                                    CONVERT(NVARCHAR(20), v.IdVenta),
                                    6
                                )

                                ELSE CONVERT(
                                    NVARCHAR(20), v.IdVenta
                                )
                            END AS Documento,

                            N'Venta a ' +
                            ISNULL(
                                c.Nombre,
                                N'Consumidor final'
                            ) AS Descripcion,

                            v.Estado,

                            v.Total

                        FROM dbo.VistaVentas v

                        INNER JOIN dbo.Ventas venta
                            ON v.IdVenta = venta.IdVenta

                        LEFT JOIN dbo.Clientes c
                            ON venta.IdCliente = c.IdCliente

                        WHERE v.FechaVenta >= @Inicio

                        AND v.FechaVenta < @Fin

                        ORDER BY
                            v.FechaVenta DESC,
                            v.IdVenta DESC";

                    break;

                case "Compras":

                    consulta = @"

                        SELECT
                            FechaCompra AS Fecha,

                            N'C-' +
                            CASE
                                WHEN LEN(
                                    CONVERT(NVARCHAR(20), IdCompra)
                                ) < 6

                                THEN RIGHT(
                                    N'000000' +
                                    CONVERT(NVARCHAR(20), IdCompra),
                                    6
                                )

                                ELSE CONVERT(
                                    NVARCHAR(20), IdCompra
                                )
                            END AS Documento,

                            N'Compra a ' +
                            ISNULL(
                                Proveedor,
                                N'No registrado'
                            ) AS Descripcion,

                            Estado,

                            Total

                        FROM dbo.VistaCompras

                        WHERE FechaCompra >= @Inicio

                        AND FechaCompra < @Fin

                        ORDER BY
                            FechaCompra DESC,
                            IdCompra DESC";

                    break;

                case "Pagos":

                    consulta = @"

                        SELECT
                            p.FechaPago AS Fecha,

                            N'P-' +
                            CASE
                                WHEN LEN(
                                    CONVERT(NVARCHAR(20), p.IdPago)
                                ) < 6

                                THEN RIGHT(
                                    N'000000' +
                                    CONVERT(NVARCHAR(20), p.IdPago),
                                    6
                                )

                                ELSE CONVERT(
                                    NVARCHAR(20), p.IdPago
                                )
                            END AS Documento,

                            N'Pago de ' +

                            ISNULL(
                                c.Nombre,
                                N'Consumidor final'
                            ) +

                            N' mediante ' +

                            p.MetodoPago AS Descripcion,

                            p.Estado,

                            p.Monto AS Total

                        FROM dbo.Pagos p

                        INNER JOIN dbo.Ventas v
                            ON p.IdVenta = v.IdVenta

                        LEFT JOIN dbo.Clientes c
                            ON v.IdCliente = c.IdCliente

                        WHERE p.FechaPago >= @Inicio

                        AND p.FechaPago < @Fin

                        ORDER BY
                            p.FechaPago DESC,
                            p.IdPago DESC";

                    break;

                default:

                    throw new InvalidOperationException(
                        "El tipo de reporte no es válido.");
            }

            SqlParameter parametroInicio =
                new SqlParameter(
                    "@Inicio",
                    SqlDbType.DateTime2);

            parametroInicio.Value =
                inicio.Date;

            SqlParameter parametroFin =
                new SqlParameter(
                    "@Fin",
                    SqlDbType.DateTime2);

            parametroFin.Value =
                fin.Date.AddDays(1);

            DataTable tabla = Conexion.Consultar(
                consulta,
                parametroInicio,
                parametroFin);

            tabla.Columns.Add(
                "ClaseEstado",
                typeof(string));

            foreach (DataRow fila in tabla.Rows)
            {
                fila["ClaseEstado"] =
                    ObtenerClaseEstado(
                        fila["Estado"].ToString());
            }

            return tabla;
        }

        private DataTable ConsultarInventario()
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT
                    Codigo,
                    Nombre,
                    Marca,
                    Categoria,
                    Stock,
                    StockMinimo,
                    EstadoInventario

                FROM dbo.VistaInventario

                ORDER BY Nombre");

            tabla.Columns.Add(
                "ClaseEstado",
                typeof(string));

            foreach (DataRow fila in tabla.Rows)
            {
                fila["ClaseEstado"] =
                    ObtenerClaseEstado(
                        fila["EstadoInventario"].ToString());
            }

            return tabla;
        }

        private void CargarInventario()
        {
            DataTable tabla =
                ConsultarInventario();

            lblTituloReporte.Text =
                "Reporte de inventario";

            lblPeriodo.Text =
                "Existencias actuales al " +
                ObtenerHoraActual()
                    .ToString("dd/MM/yyyy HH:mm");

            gvReportes.Visible = false;

            gvInventario.Visible = true;

            pnlResumen.Visible = false;

            gvInventario.DataSource = tabla;

            gvInventario.DataBind();

            lblTotalRegistros.Text =
                tabla.Rows.Count + " productos";
        }

        private void CalcularTotales(
            DataTable tabla,
            out decimal confirmados,
            out decimal pendientes,
            out decimal cancelados)
        {
            confirmados = 0;

            pendientes = 0;

            cancelados = 0;

            foreach (DataRow fila in tabla.Rows)
            {
                string estado =
                    fila["Estado"].ToString();

                decimal total =
                    ObtenerDecimal(fila["Total"]);

                if (EstadoConfirmado(estado))
                {
                    confirmados += total;
                }
                else if (estado == "Pendiente")
                {
                    pendientes += total;
                }
                else if (EstadoCancelado(estado))
                {
                    cancelados += total;
                }
            }
        }

        private void ActualizarResumen(
            DataTable tabla)
        {
            decimal confirmados;
            decimal pendientes;
            decimal cancelados;

            CalcularTotales(
                tabla,
                out confirmados,
                out pendientes,
                out cancelados);

            lblCantidadRegistros.Text =
                tabla.Rows.Count.ToString();

            lblConfirmados.Text =
                Moneda(confirmados);

            lblPendientes.Text =
                Moneda(pendientes);

            lblCancelados.Text =
                Moneda(cancelados);
        }

        protected void btnImprimir_Click(
            object sender,
            EventArgs e)
        {
            if (!autorizado)
                return;

            try
            {
                if (!TienePermiso())
                {
                    MostrarAviso(
                        "No tiene permiso para generar reportes.");

                    return;
                }

                string tipo =
                    ddlTipoReporte.SelectedValue;

                DateTime fecha =
                    ObtenerFechaActual();

                DataTable tabla;

                if (tipo == "Inventario")
                {
                    tabla = ConsultarInventario();
                }
                else
                {
                    tabla = ConsultarReporte(
                        tipo,
                        fecha,
                        fecha);
                }

                byte[] archivo =
                    GenerarPdf(
                        tipo,
                        fecha,
                        tabla);

                string nombreArchivo =
                    "Reporte_" +

                    tipo +

                    "_" +

                    fecha.ToString("yyyy-MM-dd") +

                    ".pdf";

                respuestaPdf = true;

                Response.Clear();

                Response.BufferOutput = true;

                Response.ContentType =
                    "application/pdf";

                Response.AddHeader(
                    "Content-Disposition",
                    "inline; filename=" +
                    nombreArchivo);

                Response.AddHeader(
                    "X-Content-Type-Options",
                    "nosniff");

                Response.BinaryWrite(archivo);

                Context.ApplicationInstance
                    .CompleteRequest();
            }
            catch (Exception ex)
            {
                respuestaPdf = false;

                MostrarAviso(
                    ObtenerMensajeError(
                        "No se pudo generar el archivo PDF.",
                        ex));
            }
        }

        protected override void Render(
            HtmlTextWriter writer)
        {
            if (!respuestaPdf)
            {
                base.Render(writer);
            }
        }

        private byte[] GenerarPdf(
            string tipo,
            DateTime fecha,
            DataTable tabla)
        {
            PdfFont fuenteLogo =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    24,
                    azul);

            PdfFont fuenteTitulo =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    17,
                    oscuro);

            PdfFont fuenteNormal =
                FontFactory.GetFont(
                    FontFactory.HELVETICA,
                    10,
                    oscuro);

            PdfFont fuenteNegrita =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    10,
                    oscuro);

            PdfFont fuentePequena =
                FontFactory.GetFont(
                    FontFactory.HELVETICA,
                    8,
                    gris);

            PdfFont fuenteBlanca =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    9,
                    BaseColor.WHITE);

            using (MemoryStream memoria =
                new MemoryStream())
            {
                PdfRectangle pagina =
                    tipo == "Inventario"

                    ? PageSize.A4.Rotate()

                    : PageSize.A4;

                Document documento =
                    new Document(
                        pagina,
                        30,
                        30,
                        35,
                        45);

                PdfWriter escritor =
                    PdfWriter.GetInstance(
                        documento,
                        memoria);

                escritor.CloseStream = false;

                escritor.PageEvent =
                    new PiePaginaReporte();

                documento.AddTitle(
                    "TecnoPhone - " +
                    ObtenerTitulo(tipo));

                documento.AddAuthor(
                    nombreAdministrador);

                documento.AddSubject(
                    "Reporte diario");

                documento.Open();

                PdfPTable encabezado =
                    new PdfPTable(2);

                encabezado.WidthPercentage = 100;

                encabezado.SetWidths(
                    new float[] { 50, 50 });

                PdfPCell izquierda =
                    new PdfPCell();

                izquierda.Border =
                    PdfRectangle.NO_BORDER;

                izquierda.AddElement(
                    new Paragraph(
                        "TECNOPHONE",
                        fuenteLogo));

                izquierda.AddElement(
                    new Paragraph(
                        "VENTAS E INVENTARIO",
                        fuentePequena));

                izquierda.AddElement(
                    new Paragraph(
                        "Sucursal Central",
                        fuenteNormal));

                izquierda.AddElement(
                    new Paragraph(
                        "La Paz, Bolivia",
                        fuenteNormal));

                encabezado.AddCell(izquierda);

                PdfPCell derecha =
                    new PdfPCell();

                derecha.Border =
                    PdfRectangle.NO_BORDER;

                Paragraph titulo =
                    new Paragraph(
                        tipo == "Inventario"

                        ? "REPORTE DE INVENTARIO"

                        : "REPORTE DIARIO DE " +
                            tipo.ToUpperInvariant(),

                        fuenteTitulo);

                titulo.Alignment =
                    Element.ALIGN_RIGHT;

                derecha.AddElement(titulo);

                Paragraph fechaReporte =
                    new Paragraph(
                        "Fecha: " +
                        fecha.ToString("dd/MM/yyyy"),
                        fuenteNormal);

                fechaReporte.Alignment =
                    Element.ALIGN_RIGHT;

                derecha.AddElement(fechaReporte);

                Paragraph hora =
                    new Paragraph(
                        "Hora de emisión: " +
                        ObtenerHoraActual()
                            .ToString("HH:mm:ss"),
                        fuentePequena);

                hora.Alignment =
                    Element.ALIGN_RIGHT;

                derecha.AddElement(hora);

                encabezado.AddCell(derecha);

                documento.Add(encabezado);

                AgregarSeparador(
                    documento);

                PdfPTable informacion =
                    new PdfPTable(2);

                informacion.WidthPercentage = 100;

                informacion.SetWidths(
                    new float[] { 30, 70 });

                informacion.SpacingBefore = 10;

                AgregarDato(
                    informacion,
                    "Tipo de reporte",
                    ObtenerTitulo(tipo),
                    fuenteNormal);

                AgregarDato(
                    informacion,
                    "Fecha del reporte",
                    fecha.ToString("dd/MM/yyyy"),
                    fuenteNormal);

                AgregarDato(
                    informacion,
                    "Generado por",
                    nombreAdministrador,
                    fuenteNormal);

                AgregarDato(
                    informacion,
                    "Cargo",
                    "Administrador",
                    fuenteNormal);

                AgregarDato(
                    informacion,
                    "Total de registros",
                    tabla.Rows.Count.ToString(),
                    fuenteNormal);

                documento.Add(informacion);

                Paragraph tituloDetalle =
                    new Paragraph(
                        tipo == "Inventario"

                        ? "DETALLE DE EXISTENCIAS"

                        : "DETALLE DE OPERACIONES",

                        fuenteNegrita);

                tituloDetalle.SpacingBefore = 18;

                tituloDetalle.SpacingAfter = 8;

                documento.Add(tituloDetalle);

                if (tipo == "Inventario")
                {
                    AgregarTablaInventario(
                        documento,
                        tabla,
                        fuenteNormal,
                        fuenteBlanca);

                    AgregarResumenInventario(
                        documento,
                        tabla,
                        fuenteNormal,
                        fuenteNegrita);
                }
                else
                {
                    AgregarTablaOperaciones(
                        documento,
                        tabla,
                        fuenteNormal,
                        fuenteBlanca);

                    AgregarResumenOperaciones(
                        documento,
                        tipo,
                        tabla,
                        fuenteNormal,
                        fuenteNegrita);
                }

                Paragraph cierre =
                    new Paragraph(
                        "Reporte generado por el sistema TecnoPhone.",
                        fuentePequena);

                cierre.Alignment =
                    Element.ALIGN_CENTER;

                cierre.SpacingBefore = 20;

                documento.Add(cierre);

                documento.Close();

                return memoria.ToArray();
            }
        }

        private void AgregarSeparador(
            Document documento)
        {
            PdfPTable separador =
                new PdfPTable(1);

            separador.WidthPercentage = 100;

            separador.SpacingBefore = 12;

            PdfPCell celda =
                new PdfPCell();

            celda.Border =
                PdfRectangle.NO_BORDER;

            celda.BackgroundColor =
                azul;

            celda.FixedHeight = 3;

            separador.AddCell(celda);

            documento.Add(separador);
        }

        private void AgregarTablaOperaciones(
            Document documento,
            DataTable tabla,
            PdfFont normal,
            PdfFont blanca)
        {
            PdfPTable detalle =
                new PdfPTable(5);

            detalle.WidthPercentage = 100;

            detalle.SetWidths(
                new float[]
                {
                    20,
                    17,
                    33,
                    15,
                    15
                });

            detalle.HeaderRows = 1;

            AgregarCabecera(
                detalle, "FECHA", blanca);

            AgregarCabecera(
                detalle, "DOCUMENTO", blanca);

            AgregarCabecera(
                detalle, "DESCRIPCIÓN", blanca);

            AgregarCabecera(
                detalle, "ESTADO", blanca);

            AgregarCabecera(
                detalle, "TOTAL", blanca);

            if (tabla.Rows.Count == 0)
            {
                PdfPCell vacio =
                    new PdfPCell(
                        new Phrase(
                            "No existen operaciones registradas durante este día.",
                            normal));

                vacio.Colspan = 5;

                vacio.Padding = 18;

                vacio.HorizontalAlignment =
                    Element.ALIGN_CENTER;

                vacio.BorderColor =
                    new BaseColor(226, 232, 240);

                detalle.AddCell(vacio);
            }

            int indice = 0;

            foreach (DataRow fila in tabla.Rows)
            {
                BaseColor colorFondo =
                    indice % 2 == 0

                    ? BaseColor.WHITE

                    : fondo;

                string estado =
                    ObtenerTexto(fila["Estado"]);

                AgregarCelda(
                    detalle,

                    Convert.ToDateTime(
                        fila["Fecha"])
                        .ToString("dd/MM/yyyy HH:mm"),

                    normal,

                    colorFondo,

                    Element.ALIGN_LEFT);

                AgregarCelda(
                    detalle,

                    ObtenerTexto(
                        fila["Documento"]),

                    normal,

                    colorFondo,

                    Element.ALIGN_LEFT);

                AgregarCelda(
                    detalle,

                    ObtenerTexto(
                        fila["Descripcion"]),

                    normal,

                    colorFondo,

                    Element.ALIGN_LEFT);

                AgregarEstadoPdf(
                    detalle,
                    estado);

                AgregarCelda(
                    detalle,

                    Moneda(
                        ObtenerDecimal(
                            fila["Total"])),

                    normal,

                    colorFondo,

                    Element.ALIGN_RIGHT);

                indice++;
            }

            documento.Add(detalle);
        }

        private void AgregarTablaInventario(
            Document documento,
            DataTable tabla,
            PdfFont normal,
            PdfFont blanca)
        {
            PdfPTable detalle =
                new PdfPTable(7);

            detalle.WidthPercentage = 100;

            detalle.SetWidths(
                new float[]
                {
                    13,
                    24,
                    14,
                    15,
                    10,
                    10,
                    14
                });

            detalle.HeaderRows = 1;

            string[] cabeceras =
            {
                "CÓDIGO",
                "PRODUCTO",
                "MARCA",
                "CATEGORÍA",
                "STOCK",
                "STOCK MÍN.",
                "ESTADO"
            };

            foreach (string texto in cabeceras)
            {
                AgregarCabecera(
                    detalle,
                    texto,
                    blanca);
            }

            if (tabla.Rows.Count == 0)
            {
                PdfPCell vacio =
                    new PdfPCell(
                        new Phrase(
                            "No hay productos en el inventario.",
                            normal));

                vacio.Colspan = 7;

                vacio.Padding = 18;

                vacio.HorizontalAlignment =
                    Element.ALIGN_CENTER;

                detalle.AddCell(vacio);
            }

            int indice = 0;

            foreach (DataRow fila in tabla.Rows)
            {
                BaseColor colorFondo =
                    indice % 2 == 0

                    ? BaseColor.WHITE

                    : fondo;

                AgregarCelda(
                    detalle,
                    ObtenerTexto(fila["Codigo"]),
                    normal,
                    colorFondo,
                    Element.ALIGN_LEFT);

                AgregarCelda(
                    detalle,
                    ObtenerTexto(fila["Nombre"]),
                    normal,
                    colorFondo,
                    Element.ALIGN_LEFT);

                AgregarCelda(
                    detalle,
                    ObtenerTexto(fila["Marca"]),
                    normal,
                    colorFondo,
                    Element.ALIGN_LEFT);

                AgregarCelda(
                    detalle,
                    ObtenerTexto(fila["Categoria"]),
                    normal,
                    colorFondo,
                    Element.ALIGN_LEFT);

                AgregarCelda(
                    detalle,
                    fila["Stock"].ToString(),
                    normal,
                    colorFondo,
                    Element.ALIGN_CENTER);

                AgregarCelda(
                    detalle,
                    fila["StockMinimo"].ToString(),
                    normal,
                    colorFondo,
                    Element.ALIGN_CENTER);

                AgregarEstadoPdf(
                    detalle,
                    fila["EstadoInventario"].ToString());

                indice++;
            }

            documento.Add(detalle);
        }

        private void AgregarResumenOperaciones(
            Document documento,
            string tipo,
            DataTable tabla,
            PdfFont normal,
            PdfFont negrita)
        {
            decimal confirmados;
            decimal pendientes;
            decimal cancelados;

            CalcularTotales(
                tabla,
                out confirmados,
                out pendientes,
                out cancelados);

            int cantidadConfirmados = 0;
            int cantidadPendientes = 0;
            int cantidadCancelados = 0;

            foreach (DataRow fila in tabla.Rows)
            {
                string estado =
                    fila["Estado"].ToString();

                if (EstadoConfirmado(estado))
                    cantidadConfirmados++;

                else if (estado == "Pendiente")
                    cantidadPendientes++;

                else if (EstadoCancelado(estado))
                    cantidadCancelados++;
            }

            Paragraph titulo =
                new Paragraph(
                    "RESUMEN DEL DÍA",
                    negrita);

            titulo.SpacingBefore = 18;

            titulo.SpacingAfter = 8;

            documento.Add(titulo);

            PdfPTable resumen =
                new PdfPTable(2);

            resumen.WidthPercentage = 100;

            resumen.SetWidths(
                new float[] { 65, 35 });

            resumen.KeepTogether = true;

            AgregarDato(
                resumen,
                "Cantidad total de operaciones",
                tabla.Rows.Count.ToString(),
                normal);

            AgregarDato(
                resumen,
                "Operaciones confirmadas o recibidas",
                cantidadConfirmados.ToString(),
                normal);

            AgregarDato(
                resumen,
                "Operaciones pendientes",
                cantidadPendientes.ToString(),
                normal);

            AgregarDato(
                resumen,
                "Operaciones canceladas, anuladas o rechazadas",
                cantidadCancelados.ToString(),
                normal);

            AgregarDato(
                resumen,
                "Importe pendiente",
                Moneda(pendientes),
                normal);

            AgregarDato(
                resumen,
                "Importe cancelado, anulado o rechazado",
                Moneda(cancelados),
                normal);

            documento.Add(resumen);

            string etiquetaTotal;

            if (tipo == "Ventas")
            {
                etiquetaTotal =
                    "TOTAL DE VENTAS CONFIRMADAS";
            }
            else if (tipo == "Compras")
            {
                etiquetaTotal =
                    "TOTAL DE COMPRAS RECIBIDAS";
            }
            else
            {
                etiquetaTotal =
                    "TOTAL DE PAGOS CONFIRMADOS";
            }

            AgregarTotalDestacado(
                documento,
                etiquetaTotal,
                Moneda(confirmados));
        }

        private void AgregarResumenInventario(
            Document documento,
            DataTable tabla,
            PdfFont normal,
            PdfFont negrita)
        {
            long unidades = 0;

            int agotados = 0;

            int stockBajo = 0;

            int stockSuficiente = 0;

            foreach (DataRow fila in tabla.Rows)
            {
                if (fila["Stock"] != DBNull.Value)
                {
                    unidades +=
                        Convert.ToInt64(
                            fila["Stock"]);
                }

                string estado =
                    fila["EstadoInventario"].ToString();

                if (estado == "Agotado")
                {
                    agotados++;
                }
                else if (estado == "Stock bajo")
                {
                    stockBajo++;
                }
                else if (estado == "Stock suficiente")
                {
                    stockSuficiente++;
                }
            }

            Paragraph titulo =
                new Paragraph(
                    "RESUMEN DEL INVENTARIO",
                    negrita);

            titulo.SpacingBefore = 18;

            titulo.SpacingAfter = 8;

            documento.Add(titulo);

            PdfPTable resumen =
                new PdfPTable(2);

            resumen.WidthPercentage = 100;

            resumen.SetWidths(
                new float[] { 65, 35 });

            resumen.KeepTogether = true;

            AgregarDato(
                resumen,
                "Productos registrados en el inventario",
                tabla.Rows.Count.ToString(),
                normal);

            AgregarDato(
                resumen,
                "Productos con stock suficiente",
                stockSuficiente.ToString(),
                normal);

            AgregarDato(
                resumen,
                "Productos con stock bajo",
                stockBajo.ToString(),
                normal);

            AgregarDato(
                resumen,
                "Productos agotados",
                agotados.ToString(),
                normal);

            documento.Add(resumen);

            AgregarTotalDestacado(
                documento,

                "TOTAL DE UNIDADES DISPONIBLES",

                unidades.ToString(
                    "N0",
                    cultura));
        }

        private void AgregarTotalDestacado(
            Document documento,
            string etiqueta,
            string valor)
        {
            PdfFont fuenteEtiqueta =
                FontFactory.GetFont(
                    FontFactory.HELVETICA,
                    10,
                    gris);

            PdfFont fuenteValor =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    24,
                    azul);

            PdfPTable tabla =
                new PdfPTable(1);

            tabla.WidthPercentage = 100;

            tabla.SpacingBefore = 15;

            tabla.KeepTogether = true;

            PdfPCell celda =
                new PdfPCell();

            celda.Border =
                PdfRectangle.NO_BORDER;

            celda.BackgroundColor =
                new BaseColor(
                    239, 246, 255);

            celda.Padding = 16;

            Paragraph titulo =
                new Paragraph(
                    etiqueta,
                    fuenteEtiqueta);

            titulo.Alignment =
                Element.ALIGN_CENTER;

            titulo.SpacingAfter = 7;

            celda.AddElement(titulo);

            Paragraph total =
                new Paragraph(
                    valor,
                    fuenteValor);

            total.Alignment =
                Element.ALIGN_CENTER;

            celda.AddElement(total);

            tabla.AddCell(celda);

            documento.Add(tabla);
        }

        private void AgregarCabecera(
            PdfPTable tabla,
            string texto,
            PdfFont fuente)
        {
            PdfPCell celda =
                new PdfPCell(
                    new Phrase(
                        texto,
                        fuente));

            celda.BackgroundColor =
                azul;

            celda.Border =
                PdfRectangle.NO_BORDER;

            celda.Padding = 8;

            celda.VerticalAlignment =
                Element.ALIGN_MIDDLE;

            tabla.AddCell(celda);
        }

        private void AgregarDato(
            PdfPTable tabla,
            string etiqueta,
            string valor,
            PdfFont fuente)
        {
            AgregarCelda(
                tabla,
                etiqueta,
                fuente,
                fondo,
                Element.ALIGN_LEFT);

            AgregarCelda(
                tabla,
                valor,
                fuente,
                BaseColor.WHITE,
                Element.ALIGN_LEFT);
        }

        private void AgregarCelda(
            PdfPTable tabla,
            string texto,
            PdfFont fuente,
            BaseColor colorFondo,
            int alineacion)
        {
            PdfPCell celda =
                new PdfPCell(
                    new Phrase(
                        texto,
                        fuente));

            celda.BackgroundColor =
                colorFondo;

            celda.BorderColor =
                new BaseColor(
                    226, 232, 240);

            celda.BorderWidth = 0.5f;

            celda.Padding = 7;

            celda.HorizontalAlignment =
                alineacion;

            celda.VerticalAlignment =
                Element.ALIGN_MIDDLE;

            tabla.AddCell(celda);
        }

        private void AgregarEstadoPdf(
            PdfPTable tabla,
            string estado)
        {
            BaseColor colorTexto;

            BaseColor colorFondo;

            if (EstadoConfirmado(estado) ||
                estado == "Stock suficiente")
            {
                colorTexto =
                    new BaseColor(
                        21, 128, 61);

                colorFondo =
                    new BaseColor(
                        220, 252, 231);
            }
            else if (estado == "Pendiente" ||
                     estado == "Stock bajo")
            {
                colorTexto =
                    new BaseColor(
                        180, 83, 9);

                colorFondo =
                    new BaseColor(
                        254, 243, 199);
            }
            else
            {
                colorTexto =
                    new BaseColor(
                        185, 28, 28);

                colorFondo =
                    new BaseColor(
                        254, 226, 226);
            }

            PdfFont fuente =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    8,
                    colorTexto);

            AgregarCelda(
                tabla,
                estado,
                fuente,
                colorFondo,
                Element.ALIGN_CENTER);
        }

        protected void btnVolver_Click(
            object sender,
            EventArgs e)
        {
            if (!autorizado)
                return;

            Redireccionar(
                "~/Menu_Principal.aspx");
        }

        private void MostrarAviso(
            string mensaje)
        {
            lblAviso.Text =
                Server.HtmlEncode(mensaje);

            lblAviso.Visible = true;
        }

        protected void btnCerrarSesion_Click(
            object sender,
            EventArgs e)
        {
            Seguridad.CerrarSesion(this);
        }

        private class PiePaginaReporte :
            PdfPageEventHelper
        {
            public override void OnEndPage(
                PdfWriter writer,
                Document document)
            {
                PdfFont fuente =
                    FontFactory.GetFont(
                        FontFactory.HELVETICA,
                        8,
                        new BaseColor(
                            100, 116, 139));

                ColumnText.ShowTextAligned(

                    writer.DirectContent,

                    Element.ALIGN_LEFT,

                    new Phrase(
                        "TECNOPHONE | Ventas e inventario",
                        fuente),

                    document.Left,

                    document.Bottom - 20,

                    0);

                ColumnText.ShowTextAligned(

                    writer.DirectContent,

                    Element.ALIGN_RIGHT,

                    new Phrase(
                        "Página " +
                        writer.PageNumber,
                        fuente),

                    document.Right,

                    document.Bottom - 20,

                    0);
            }
        }
    }
}