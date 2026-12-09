using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Sistema_Tienda_Celulares.Datos;

namespace Sistema_Tienda_Celulares
{
    public partial class Productos : Page
    {
        private int idUsuario;
        private bool autorizado;
        private bool respuestaImagen;

        private int IdProducto
        {
            get
            {
                return Convert.ToInt32(
                    ViewState["IdProducto"] ?? 0);
            }
            set
            {
                ViewState["IdProducto"] = value;
            }
        }

        private int IdEstado
        {
            get
            {
                return Convert.ToInt32(
                    ViewState["IdEstado"] ?? 0);
            }
            set
            {
                ViewState["IdEstado"] = value;
            }
        }

        private bool NuevoEstado
        {
            get
            {
                return Convert.ToBoolean(
                    ViewState["NuevoEstado"] ?? false);
            }
            set
            {
                ViewState["NuevoEstado"] = value;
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
                Response.Redirect("~/Inicio_Sesion.aspx");
                return;
            }

            if (Request.QueryString["imagen"] != null)
            {
                MostrarImagen();
                return;
            }

            try
            {
                autorizado = CargarUsuario();
            }
            catch (Exception ex)
            {
                autorizado = false;

                pnlContenido.Visible = false;

                MostrarAcceso(
                    MensajeTecnico(
                        "No se pudo verificar el usuario.", ex));

                return;
            }

            pnlContenido.Visible = autorizado;

            if (!autorizado)
            {
                CerrarModales();
                return;
            }

            lblAcceso.Visible = false;

            if (!IsPostBack)
            {
                CerrarModales();

                try
                {
                    CargarFiltroCategorias();

                    CargarProductos();
                }
                catch (Exception ex)
                {
                    MostrarAviso(
                        MensajeTecnico(
                            "No se pudieron cargar los productos.", ex),
                        false);
                }
            }
        }

        private string MensajeTecnico(
            string mensaje, Exception ex)
        {
            System.Diagnostics.Trace.TraceError(
                ex.ToString());

            if (Request.IsLocal)
            {
                return mensaje + " Detalle: " + ex.Message;
            }

            return mensaje;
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

            if (tabla.Rows.Count == 0)
            {
                MostrarAcceso(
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
                Response.Redirect(
                    "~/Productos_Vendedor.aspx", false);

                Context.ApplicationInstance.CompleteRequest();

                return false;
            }

            if (!rol.Equals(
                "Administrador",
                StringComparison.OrdinalIgnoreCase))
            {
                MostrarAcceso(
                    "No tiene acceso a este módulo.");

                return false;
            }

            Session["Nombre"] = nombre;

            Session["Correo"] =
                fila["Correo"].ToString();

            Session["Rol"] = rol;

            string iniciales =
                ObtenerIniciales(nombre);

            lblUsuario.Text =
                Server.HtmlEncode(nombre);

            lblUsuarioMenu.Text =
                Server.HtmlEncode(nombre);

            lblInicial.Text =
                Server.HtmlEncode(iniciales);

            lblInicialMenu.Text =
                Server.HtmlEncode(iniciales);

            if (!TienePermiso())
            {
                MostrarAcceso(
                    "No tiene permiso para administrar productos.");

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

                AND r.Nombre = N'Administrador'

                AND p.Nombre = N'AdministrarProductos'",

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
                return "U";

            if (partes.Length == 1)
                return partes[0]
                    .Substring(0, 1).ToUpper();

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

        private bool ColumnasDisponibles()
        {
            object resultado = Conexion.Escalar(@"

                SELECT CASE

                    WHEN COL_LENGTH(
                        'dbo.Productos',
                        'Caracteristicas') IS NOT NULL

                    AND COL_LENGTH(
                        'dbo.Productos',
                        'Imagen') IS NOT NULL

                    AND COL_LENGTH(
                        'dbo.Productos',
                        'TipoImagen') IS NOT NULL

                    THEN 1

                    ELSE 0

                END");

            return Convert.ToInt32(resultado) == 1;
        }

        private string UrlImagen(int id)
        {
            return ResolveUrl(

                "~/Productos.aspx?imagen=" +

                id.ToString() +

                "&v=" +

                DateTime.UtcNow.Ticks.ToString());
        }

        protected override void Render(HtmlTextWriter writer)
        {
            if (!respuestaImagen)
            {
                base.Render(writer);
            }
        }

        private void MostrarImagen()
        {
            respuestaImagen = true;

            Response.Clear();

            Response.TrySkipIisCustomErrors = true;

            Response.AddHeader(
                "X-Content-Type-Options", "nosniff");

            try
            {
                if (Request.HttpMethod != "GET")
                {
                    Response.StatusCode = 405;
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
                        "@Usuario", idUsuario));

                if (Convert.ToInt32(acceso) == 0)
                {
                    Response.StatusCode = 403;
                    return;
                }

                int id;

                if (!int.TryParse(
                    Request.QueryString["imagen"],
                    out id) || id <= 0)
                {
                    Response.StatusCode = 404;
                    return;
                }

                if (!ColumnasDisponibles())
                {
                    Response.StatusCode = 404;
                    return;
                }

                DataTable tabla = Conexion.Consultar(@"

                    SELECT Imagen, TipoImagen

                    FROM dbo.Productos

                    WHERE IdProducto = @Id

                    AND Imagen IS NOT NULL

                    AND DATALENGTH(Imagen) > 0",

                    new SqlParameter("@Id", id));

                if (tabla.Rows.Count == 0)
                {
                    Response.StatusCode = 404;
                    return;
                }

                string tipo =
                    tabla.Rows[0]["TipoImagen"].ToString();

                if (tipo != "image/jpeg" &&
                    tipo != "image/png")
                {
                    Response.StatusCode = 415;
                    return;
                }

                byte[] imagen =
                    (byte[])tabla.Rows[0]["Imagen"];

                Response.ContentType = tipo;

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
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        private void CargarFiltroCategorias()
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT IdCategoria, Nombre

                FROM dbo.Categorias

                ORDER BY Nombre");

            ddlFiltroCategoria.Items.Clear();

            ddlFiltroCategoria.DataSource = tabla;

            ddlFiltroCategoria.DataTextField = "Nombre";

            ddlFiltroCategoria.DataValueField =
                "IdCategoria";

            ddlFiltroCategoria.DataBind();

            ddlFiltroCategoria.Items.Insert(
                0,
                new ListItem("Todas", "0"));
        }

        private void CargarListas(
            int idMarca, int idCategoria)
        {
            DataTable marcas = Conexion.Consultar(@"

                SELECT IdMarca, Nombre

                FROM dbo.Marcas

                WHERE Estado = 1

                OR IdMarca = @Marca

                ORDER BY Nombre",

                new SqlParameter("@Marca", idMarca));

            ddlMarca.Items.Clear();

            ddlMarca.DataSource = marcas;

            ddlMarca.DataTextField = "Nombre";

            ddlMarca.DataValueField = "IdMarca";

            ddlMarca.DataBind();

            ddlMarca.Items.Insert(
                0,
                new ListItem(
                    "Seleccione una marca", "0"));

            DataTable categorias = Conexion.Consultar(@"

                SELECT IdCategoria, Nombre

                FROM dbo.Categorias

                WHERE Estado = 1

                OR IdCategoria = @Categoria

                ORDER BY Nombre",

                new SqlParameter(
                    "@Categoria", idCategoria));

            ddlCategoria.Items.Clear();

            ddlCategoria.DataSource = categorias;

            ddlCategoria.DataTextField = "Nombre";

            ddlCategoria.DataValueField =
                "IdCategoria";

            ddlCategoria.DataBind();

            ddlCategoria.Items.Insert(
                0,
                new ListItem(
                    "Seleccione una categoría", "0"));
        }

        private void CargarProductos()
        {
            bool disponibles = ColumnasDisponibles();

            string buscar = txtBuscar.Text.Trim();

            int categoria;

            if (!int.TryParse(
                ddlFiltroCategoria.SelectedValue,
                out categoria))
            {
                categoria = 0;
            }

            string campoImagen = disponibles

                ? @"CASE
                        WHEN p.Imagen IS NOT NULL
                        AND DATALENGTH(p.Imagen) > 0
                        THEN CAST(1 AS BIT)
                        ELSE CAST(0 AS BIT)
                    END"

                : "CAST(0 AS BIT)";

            string buscarCaracteristicas = disponibles

                ? @"OR CHARINDEX(
                        @Buscar,
                        ISNULL(p.Caracteristicas, N'')
                    ) > 0"

                : "";

            string consulta = @"

                SELECT

                    p.IdProducto,
                    p.Codigo,
                    p.Nombre,
                    m.Nombre AS Marca,
                    c.Nombre AS Categoria,
                    p.Modelo,
                    p.PrecioCompra,
                    p.PrecioVenta,
                    p.StockMinimo,
                    p.Estado,

                    ISNULL(s.Stock, 0) AS Stock,

                    " + campoImagen + @" AS TieneImagen,

                    CASE

                        WHEN ISNULL(s.Stock, 0)
                             <= p.StockMinimo

                        THEN 'stock-bajo'

                        ELSE 'stock-normal'

                    END AS ClaseStock,

                    CASE

                        WHEN p.Estado = 1

                        THEN 'Activo'

                        ELSE 'Inactivo'

                    END AS TextoEstado,

                    CASE

                        WHEN p.Estado = 1

                        THEN 'estado-producto producto-activo'

                        ELSE 'estado-producto producto-inactivo'

                    END AS ClaseEstado,

                    CASE

                        WHEN p.Estado = 1

                        THEN 'Desactivar producto'

                        ELSE 'Activar producto'

                    END AS AccionEstado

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

                    OR CHARINDEX(
                        @Buscar, p.Codigo) > 0

                    OR CHARINDEX(
                        @Buscar, p.Nombre) > 0

                    OR CHARINDEX(
                        @Buscar,
                        ISNULL(p.Modelo, N'')) > 0

                    OR CHARINDEX(
                        @Buscar, m.Nombre) > 0

                    OR CHARINDEX(
                        @Buscar, c.Nombre) > 0

                    " + buscarCaracteristicas + @"
                )

                AND
                (
                    @Categoria = 0

                    OR p.IdCategoria = @Categoria
                )

                ORDER BY p.IdProducto DESC";

            DataTable tabla = Conexion.Consultar(

                consulta,

                new SqlParameter(
                    "@Buscar",
                    SqlDbType.NVarChar, 100)
                {
                    Value = buscar.Length > 100
                        ? buscar.Substring(0, 100)
                        : buscar
                },

                new SqlParameter(
                    "@Categoria", categoria));

            tabla.Columns.Add(
                "ImagenUrl", typeof(string));

            foreach (DataRow fila in tabla.Rows)
            {
                bool tieneImagen =
                    Convert.ToBoolean(
                        fila["TieneImagen"]);

                fila["ImagenUrl"] = tieneImagen

                    ? UrlImagen(
                        Convert.ToInt32(
                            fila["IdProducto"]))

                    : "";
            }

            gvProductos.DataSource = tabla;

            gvProductos.DataBind();

            lblTotal.Text = tabla.Rows.Count == 1

                ? "1 producto"

                : tabla.Rows.Count + " productos";

            if (!disponibles)
            {
                MostrarAviso(

                    "Los productos se cargaron correctamente, " +
                    "pero faltan las columnas Caracteristicas, " +
                    "Imagen o TipoImagen en la base de datos. " +
                    "Ejecute la actualización SQL.",

                    false);
            }
        }

        protected void btnBuscar_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            try
            {
                lblAviso.Visible = false;

                CargarProductos();
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeTecnico(
                        "No se pudieron consultar los productos.", ex),
                    false);
            }
        }

        protected void btnLimpiar_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            txtBuscar.Text = "";

            if (ddlFiltroCategoria.Items.FindByValue("0")
                != null)
            {
                ddlFiltroCategoria.SelectedValue = "0";
            }

            btnBuscar_Click(sender, e);
        }

        protected void btnNuevoProducto_Click(
            object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            try
            {
                CerrarModales();

                CargarListas(0, 0);

                IdProducto = 0;

                lblTituloModal.Text = "Nuevo producto";

                txtCodigo.Text = "";

                txtNombre.Text = "";

                txtModelo.Text = "";

                txtPrecioCompra.Text = "";

                txtPrecioVenta.Text = "";

                txtStock.Text = "0";

                txtStockMinimo.Text = "5";

                txtCaracteristicas.Text = "";

                ddlEstado.SelectedValue = "1";

                imgVistaPrevia.ImageUrl = "";

                pnlImagenActual.Visible = false;

                chkQuitarImagen.Checked = false;

                lblAviso.Visible = false;

                pnlProducto.Visible = true;

                if (!ColumnasDisponibles())
                {
                    MostrarError(
                        "Ejecute la actualización SQL para habilitar " +
                        "el registro de características e imágenes.");
                }
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeTecnico(
                        "No se pudo abrir el formulario.", ex),
                    false);
            }
        }

        protected void gvProductos_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (!autorizado)
                return;

            int id;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out id) || id <= 0)
            {
                return;
            }

            try
            {
                switch (e.CommandName)
                {
                    case "EditarProducto":

                        EditarProducto(id);

                        break;

                    case "VerProducto":

                        VerProducto(id);

                        break;

                    case "CambiarEstado":

                        AbrirEstado(id);

                        break;
                }
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeTecnico(
                        "No se pudo consultar el producto.", ex),
                    false);
            }
        }

        private DataTable ObtenerProducto(int id)
        {
            bool disponibles = ColumnasDisponibles();

            string caracteristicas = disponibles

                ? "p.Caracteristicas"

                : "CAST(NULL AS NVARCHAR(2000))";

            string imagen = disponibles

                ? @"CASE
                        WHEN p.Imagen IS NOT NULL
                        AND DATALENGTH(p.Imagen) > 0
                        THEN CAST(1 AS BIT)
                        ELSE CAST(0 AS BIT)
                    END"

                : "CAST(0 AS BIT)";

            string consulta = @"

                SELECT

                    p.IdProducto,
                    p.IdMarca,
                    p.IdCategoria,
                    p.Codigo,
                    p.Nombre,
                    p.Modelo,
                    p.PrecioCompra,
                    p.PrecioVenta,
                    p.StockMinimo,
                    p.Estado,

                    m.Nombre AS Marca,

                    c.Nombre AS Categoria,

                    ISNULL(s.Stock, 0) AS Stock,

                    " + caracteristicas + @" AS Caracteristicas,

                    " + imagen + @" AS TieneImagen

                FROM dbo.Productos p

                INNER JOIN dbo.Marcas m
                    ON p.IdMarca = m.IdMarca

                INNER JOIN dbo.Categorias c
                    ON p.IdCategoria = c.IdCategoria

                LEFT JOIN dbo.VistaStock s
                    ON p.IdProducto = s.IdProducto

                WHERE p.IdProducto = @Id";

            return Conexion.Consultar(

                consulta,

                new SqlParameter("@Id", id));
        }

        private void EditarProducto(int id)
        {
            DataTable tabla = ObtenerProducto(id);

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "El producto no existe.", false);

                return;
            }

            DataRow fila = tabla.Rows[0];

            CerrarModales();

            int marca =
                Convert.ToInt32(fila["IdMarca"]);

            int categoria =
                Convert.ToInt32(fila["IdCategoria"]);

            CargarListas(marca, categoria);

            IdProducto = id;

            lblTituloModal.Text = "Editar producto";

            txtCodigo.Text =
                fila["Codigo"].ToString();

            txtNombre.Text =
                fila["Nombre"].ToString();

            txtModelo.Text =
                fila["Modelo"].ToString();

            ddlMarca.SelectedValue =
                marca.ToString();

            ddlCategoria.SelectedValue =
                categoria.ToString();

            txtPrecioCompra.Text =
                Convert.ToDecimal(
                    fila["PrecioCompra"])
                .ToString(
                    "0.00",
                    CultureInfo.InvariantCulture);

            txtPrecioVenta.Text =
                Convert.ToDecimal(
                    fila["PrecioVenta"])
                .ToString(
                    "0.00",
                    CultureInfo.InvariantCulture);

            txtStock.Text =
                fila["Stock"].ToString();

            txtStockMinimo.Text =
                fila["StockMinimo"].ToString();

            txtCaracteristicas.Text =
                fila["Caracteristicas"].ToString();

            ddlEstado.SelectedValue =
                Convert.ToBoolean(fila["Estado"])

                ? "1"

                : "0";

            bool tieneImagen =
                Convert.ToBoolean(
                    fila["TieneImagen"]);

            pnlImagenActual.Visible =
                tieneImagen;

            imgVistaPrevia.ImageUrl =
                tieneImagen ? UrlImagen(id) : "";

            chkQuitarImagen.Checked = false;

            lblAviso.Visible = false;

            pnlProducto.Visible = true;
        }

        private bool LeerPrecio(
            string texto, out decimal precio)
        {
            return decimal.TryParse(

                texto.Trim().Replace(',', '.'),

                NumberStyles.AllowDecimalPoint,

                CultureInfo.InvariantCulture,

                out precio

            )

            && precio >= 0

            && precio <= 99999999.99m

            && decimal.Round(precio, 2) == precio;
        }

        private SqlParameter ParametroPrecio(
            string nombre, decimal valor)
        {
            SqlParameter parametro =
                new SqlParameter(
                    nombre, SqlDbType.Decimal);

            parametro.Precision = 10;

            parametro.Scale = 2;

            parametro.Value = valor;

            return parametro;
        }

        private bool LeerImagen(
            out byte[] imagen,
            out string tipo,
            out string error)
        {
            imagen = null;

            tipo = null;

            error = "";

            if (!fuImagen.HasFile)
                return true;

            if (fuImagen.PostedFile.ContentLength <= 0 ||
                fuImagen.PostedFile.ContentLength >
                2 * 1024 * 1024)
            {
                error =
                    "La imagen no puede superar los 2 MB.";

                return false;
            }

            string extension =
                Path.GetExtension(fuImagen.FileName)
                .ToLowerInvariant();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png")
            {
                error =
                    "Seleccione una imagen JPG, JPEG o PNG.";

                return false;
            }

            try
            {
                byte[] archivo = fuImagen.FileBytes;

                bool esJpg =
                    archivo.Length >= 4 &&
                    archivo[0] == 255 &&
                    archivo[1] == 216 &&
                    archivo[2] == 255;

                bool esPng =
                    archivo.Length >= 8 &&
                    archivo[0] == 137 &&
                    archivo[1] == 80 &&
                    archivo[2] == 78 &&
                    archivo[3] == 71 &&
                    archivo[4] == 13 &&
                    archivo[5] == 10 &&
                    archivo[6] == 26 &&
                    archivo[7] == 10;

                if ((extension == ".png" && !esPng) ||
                    (extension != ".png" && !esJpg))
                {
                    error =
                        "El archivo seleccionado no corresponde a una imagen válida.";

                    return false;
                }

                using (MemoryStream entrada =
                    new MemoryStream(archivo))
                {
                    using (System.Drawing.Image foto =
                        System.Drawing.Image.FromStream(
                            entrada, false, true))
                    {
                        if (foto.Width <= 0 ||
                            foto.Height <= 0 ||
                            foto.Width > 4000 ||
                            foto.Height > 4000 ||
                            (long)foto.Width * foto.Height >
                            12000000)
                        {
                            error =
                                "Las dimensiones de la imagen son demasiado grandes.";

                            return false;
                        }

                        using (System.Drawing.Bitmap copia =
                            new System.Drawing.Bitmap(foto))
                        {
                            using (MemoryStream salida =
                                new MemoryStream())
                            {
                                if (esPng)
                                {
                                    copia.Save(
                                        salida,
                                        System.Drawing.Imaging.ImageFormat.Png);

                                    tipo = "image/png";
                                }
                                else
                                {
                                    copia.Save(
                                        salida,
                                        System.Drawing.Imaging.ImageFormat.Jpeg);

                                    tipo = "image/jpeg";
                                }

                                if (salida.Length >
                                    2 * 1024 * 1024)
                                {
                                    error =
                                        "Seleccione una imagen más pequeña.";

                                    return false;
                                }

                                imagen = salida.ToArray();
                            }
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    ex.ToString());

                error =
                    "No se pudo procesar la imagen seleccionada.";

                return false;
            }
        }

        protected void btnGuardar_Click(
            object sender, EventArgs e)
        {
            if (!autorizado || !pnlProducto.Visible)
                return;

            lblError.Visible = false;

            string codigo =
                txtCodigo.Text.Trim();

            string nombre =
                txtNombre.Text.Trim();

            string modelo =
                txtModelo.Text.Trim();

            string caracteristicas =
                txtCaracteristicas.Text.Trim();

            int marca;
            int categoria;
            int stockMinimo;

            decimal precioCompra;
            decimal precioVenta;

            if (codigo == "" || nombre == "")
            {
                MostrarError(
                    "Ingrese el código y el nombre.");

                return;
            }

            if (codigo.Length > 30 ||
                nombre.Length > 100 ||
                modelo.Length > 50)
            {
                MostrarError(
                    "Revise la longitud de los campos.");

                return;
            }

            if (!int.TryParse(
                ddlMarca.SelectedValue,
                out marca) || marca <= 0)
            {
                MostrarError("Seleccione una marca.");

                return;
            }

            if (!int.TryParse(
                ddlCategoria.SelectedValue,
                out categoria) || categoria <= 0)
            {
                MostrarError(
                    "Seleccione una categoría.");

                return;
            }

            if (!LeerPrecio(
                txtPrecioCompra.Text,
                out precioCompra))
            {
                MostrarError(
                    "Ingrese un precio de compra válido.");

                return;
            }

            if (!LeerPrecio(
                txtPrecioVenta.Text,
                out precioVenta) ||
                precioVenta <= 0)
            {
                MostrarError(
                    "El precio de venta debe ser mayor a cero.");

                return;
            }

            if (!int.TryParse(
                txtStockMinimo.Text,
                out stockMinimo) ||
                stockMinimo < 0)
            {
                MostrarError(
                    "Ingrese un stock mínimo válido.");

                return;
            }

            if (caracteristicas.Length > 2000)
            {
                MostrarError(
                    "Las características no pueden superar los 2000 caracteres.");

                return;
            }

            if (ddlEstado.SelectedValue != "1" &&
                ddlEstado.SelectedValue != "0")
            {
                MostrarError(
                    "Seleccione un estado válido.");

                return;
            }

            bool estado =
                ddlEstado.SelectedValue == "1";

            byte[] imagen;

            string tipoImagen;

            string errorImagen;

            if (!LeerImagen(
                out imagen,
                out tipoImagen,
                out errorImagen))
            {
                MostrarError(errorImagen);

                return;
            }

            int id = IdProducto;

            bool reemplazar =
                imagen != null;

            bool quitar =
                chkQuitarImagen.Checked &&
                !reemplazar;

            try
            {
                if (!TienePermiso())
                {
                    MostrarError(
                        "No tiene permiso para administrar productos.");

                    return;
                }

                if (!ColumnasDisponibles())
                {
                    MostrarError(
                        "Faltan las columnas de características e imagen. " +
                        "Ejecute primero la actualización SQL.");

                    return;
                }

                Conexion.Ejecutar(@"

                    IF NOT EXISTS
                    (
                        SELECT 1

                        FROM dbo.Usuarios u

                        INNER JOIN dbo.Roles r
                            ON u.IdRol = r.IdRol

                        INNER JOIN dbo.RolPermisos rp
                            ON r.IdRol = rp.IdRol

                        INNER JOIN dbo.Permisos pe
                            ON rp.IdPermiso = pe.IdPermiso

                        WHERE u.IdUsuario = @Usuario
                        AND u.Estado = 1
                        AND r.Nombre = N'Administrador'
                        AND pe.Nombre = N'AdministrarProductos'
                    )
                    BEGIN
                        THROW 50400,
                        N'No tiene permiso para administrar productos.', 1;
                    END;

                    IF EXISTS
                    (
                        SELECT 1

                        FROM dbo.Productos

                        WHERE Codigo = @Codigo

                        AND IdProducto <> @Id
                    )
                    BEGIN
                        THROW 50401,
                        N'El código del producto ya existe.', 1;
                    END;

                    IF NOT EXISTS
                    (
                        SELECT 1

                        FROM dbo.Marcas m

                        WHERE m.IdMarca = @Marca

                        AND
                        (
                            m.Estado = 1

                            OR
                            (
                                @Estado = 0

                                AND EXISTS
                                (
                                    SELECT 1

                                    FROM dbo.Productos p

                                    WHERE p.IdProducto = @Id

                                    AND p.IdMarca = @Marca
                                )
                            )
                        )
                    )
                    BEGIN
                        THROW 50402,
                        N'La marca seleccionada no está disponible.', 1;
                    END;

                    IF NOT EXISTS
                    (
                        SELECT 1

                        FROM dbo.Categorias c

                        WHERE c.IdCategoria = @Categoria

                        AND
                        (
                            c.Estado = 1

                            OR
                            (
                                @Estado = 0

                                AND EXISTS
                                (
                                    SELECT 1

                                    FROM dbo.Productos p

                                    WHERE p.IdProducto = @Id

                                    AND p.IdCategoria = @Categoria
                                )
                            )
                        )
                    )
                    BEGIN
                        THROW 50403,
                        N'La categoría seleccionada no está disponible.', 1;
                    END;

                    IF @Id = 0
                    BEGIN

                        INSERT INTO dbo.Productos
                        (
                            IdMarca,
                            IdCategoria,
                            Codigo,
                            Nombre,
                            Modelo,
                            PrecioCompra,
                            PrecioVenta,
                            StockMinimo,
                            Estado,
                            Caracteristicas,
                            Imagen,
                            TipoImagen
                        )
                        VALUES
                        (
                            @Marca,
                            @Categoria,
                            @Codigo,
                            @Nombre,
                            @Modelo,
                            @PrecioCompra,
                            @PrecioVenta,
                            @StockMinimo,
                            @Estado,
                            @Caracteristicas,
                            @Imagen,
                            @TipoImagen
                        );

                    END
                    ELSE
                    BEGIN

                        UPDATE dbo.Productos

                        SET IdMarca = @Marca,

                            IdCategoria = @Categoria,

                            Codigo = @Codigo,

                            Nombre = @Nombre,

                            Modelo = @Modelo,

                            PrecioCompra = @PrecioCompra,

                            PrecioVenta = @PrecioVenta,

                            StockMinimo = @StockMinimo,

                            Estado = @Estado,

                            Caracteristicas = @Caracteristicas,

                            Imagen =
                                CASE
                                    WHEN @Reemplazar = 1
                                    THEN @Imagen
                                    WHEN @Quitar = 1
                                    THEN NULL
                                    ELSE Imagen
                                END,

                            TipoImagen =
                                CASE
                                    WHEN @Reemplazar = 1
                                    THEN @TipoImagen
                                    WHEN @Quitar = 1
                                    THEN NULL
                                    ELSE TipoImagen
                                END

                        WHERE IdProducto = @Id;

                        IF @@ROWCOUNT = 0
                        BEGIN
                            THROW 50404,
                            N'El producto no existe.', 1;
                        END;

                    END;",

                    new SqlParameter(
                        "@Usuario", idUsuario),

                    new SqlParameter("@Id", id),

                    new SqlParameter("@Marca", marca),

                    new SqlParameter("@Categoria", categoria),

                    new SqlParameter(
                        "@Codigo",
                        SqlDbType.NVarChar, 30)
                    {
                        Value = codigo
                    },

                    new SqlParameter(
                        "@Nombre",
                        SqlDbType.NVarChar, 100)
                    {
                        Value = nombre
                    },

                    new SqlParameter(
                        "@Modelo",
                        SqlDbType.NVarChar, 50)
                    {
                        Value = modelo == ""
                            ? (object)DBNull.Value
                            : modelo
                    },

                    ParametroPrecio(
                        "@PrecioCompra", precioCompra),

                    ParametroPrecio(
                        "@PrecioVenta", precioVenta),

                    new SqlParameter(
                        "@StockMinimo", stockMinimo),

                    new SqlParameter(
                        "@Estado", estado),

                    new SqlParameter(
                        "@Caracteristicas",
                        SqlDbType.NVarChar, 2000)
                    {
                        Value = caracteristicas == ""
                            ? (object)DBNull.Value
                            : caracteristicas
                    },

                    new SqlParameter(
                        "@Imagen",
                        SqlDbType.VarBinary, -1)
                    {
                        Value = imagen == null
                            ? (object)DBNull.Value
                            : imagen
                    },

                    new SqlParameter(
                        "@TipoImagen",
                        SqlDbType.NVarChar, 50)
                    {
                        Value = tipoImagen == null
                            ? (object)DBNull.Value
                            : tipoImagen
                    },

                    new SqlParameter(
                        "@Reemplazar", reemplazar),

                    new SqlParameter(
                        "@Quitar", quitar));
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 ||
                    ex.Number == 2627)
                {
                    MostrarError(
                        "El código del producto ya está registrado.");
                }
                else if (ex.Number >= 50400 &&
                         ex.Number <= 50404)
                {
                    MostrarError(ex.Message);
                }
                else
                {
                    MostrarError(
                        MensajeTecnico(
                            "No se pudo guardar el producto.", ex));
                }

                return;
            }
            catch (Exception ex)
            {
                MostrarError(
                    MensajeTecnico(
                        "No se pudo guardar el producto.", ex));

                return;
            }

            CerrarModales();

            txtBuscar.Text = "";

            if (ddlFiltroCategoria.Items.FindByValue("0")
                != null)
            {
                ddlFiltroCategoria.SelectedValue = "0";
            }

            ActualizarLista(

                id == 0

                ? "Producto registrado correctamente."

                : "Producto actualizado correctamente.");
        }

        private void VerProducto(int id)
        {
            DataTable tabla = ObtenerProducto(id);

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "El producto no existe.", false);

                return;
            }

            DataRow fila = tabla.Rows[0];

            CerrarModales();

            lblNombreDetalle.Text =
                Server.HtmlEncode(
                    fila["Nombre"].ToString());

            lblMarcaDetalle.Text =
                Server.HtmlEncode(

                    fila["Marca"].ToString() +

                    " · " +

                    fila["Categoria"].ToString() +

                    " · " +

                    fila["Modelo"].ToString());

            lblPrecioDetalle.Text =
                Moneda(
                    Convert.ToDecimal(
                        fila["PrecioVenta"]));

            string caracteristicas =
                fila["Caracteristicas"].ToString();

            lblCaracteristicasDetalle.Text =

                string.IsNullOrWhiteSpace(caracteristicas)

                ? "No se registraron características."

                : Server.HtmlEncode(caracteristicas);

            bool tieneImagen =
                Convert.ToBoolean(
                    fila["TieneImagen"]);

            pnlFotoDetalle.Visible = tieneImagen;

            imgDetalle.ImageUrl =
                tieneImagen ? UrlImagen(id) : "";

            lblAviso.Visible = false;

            pnlDetalle.Visible = true;
        }

        private void AbrirEstado(int id)
        {
            DataTable tabla = Conexion.Consultar(@"

                SELECT Nombre, Estado

                FROM dbo.Productos

                WHERE IdProducto = @Id",

                new SqlParameter("@Id", id));

            if (tabla.Rows.Count == 0)
            {
                MostrarAviso(
                    "El producto no existe.", false);

                return;
            }

            string nombre =
                tabla.Rows[0]["Nombre"].ToString();

            bool estado =
                Convert.ToBoolean(
                    tabla.Rows[0]["Estado"]);

            CerrarModales();

            IdEstado = id;

            NuevoEstado = !estado;

            lblTituloEstado.Text = estado

                ? "Desactivar producto"

                : "Activar producto";

            lblMensajeEstado.Text =
                Server.HtmlEncode(

                    estado

                    ? "¿Desea desactivar el producto " +
                      nombre +
                      "? Sus registros se conservarán."

                    : "¿Desea activar el producto " +
                      nombre + "?");

            btnConfirmarEstado.Text = estado

                ? "Desactivar"

                : "Activar";

            btnConfirmarEstado.CssClass = estado

                ? "boton-rojo"

                : "boton-azul";

            lblAviso.Visible = false;

            pnlEstado.Visible = true;
        }

        protected void btnConfirmarEstado_Click(
            object sender, EventArgs e)
        {
            if (!autorizado ||
                !pnlEstado.Visible ||
                IdEstado <= 0)
            {
                return;
            }

            lblErrorEstado.Visible = false;

            int id = IdEstado;

            bool estado = NuevoEstado;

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

                        INNER JOIN dbo.Permisos pe
                            ON rp.IdPermiso = pe.IdPermiso

                        WHERE u.IdUsuario = @Usuario
                        AND u.Estado = 1
                        AND r.Nombre = N'Administrador'
                        AND pe.Nombre = N'AdministrarProductos'
                    )
                    BEGIN
                        THROW 50400,
                        N'No tiene permiso para administrar productos.', 1;
                    END;

                    UPDATE p

                    SET p.Estado = @Estado

                    FROM dbo.Productos p

                    INNER JOIN dbo.Marcas m
                        ON p.IdMarca = m.IdMarca

                    INNER JOIN dbo.Categorias c
                        ON p.IdCategoria = c.IdCategoria

                    WHERE p.IdProducto = @Id

                    AND
                    (
                        @Estado = 0

                        OR
                        (
                            m.Estado = 1

                            AND c.Estado = 1
                        )
                    );

                    IF @@ROWCOUNT = 0
                    BEGIN
                        THROW 50405,
                        N'Verifique que la marca y categoría estén activas.', 1;
                    END;",

                    new SqlParameter(
                        "@Usuario", idUsuario),

                    new SqlParameter("@Id", id),

                    new SqlParameter("@Estado", estado));
            }
            catch (Exception ex)
            {
                lblErrorEstado.Text =
                    Server.HtmlEncode(
                        MensajeTecnico(
                            "No se pudo cambiar el estado.", ex));

                lblErrorEstado.Visible = true;

                return;
            }

            CerrarModales();

            ActualizarLista(

                estado

                ? "Producto activado correctamente."

                : "Producto desactivado correctamente.");
        }

        private void ActualizarLista(string mensaje)
        {
            try
            {
                CargarProductos();

                MostrarAviso(mensaje, true);
            }
            catch (Exception ex)
            {
                MostrarAviso(
                    MensajeTecnico(
                        mensaje +
                        " No se pudo actualizar la lista.", ex),
                    false);
            }
        }

        private void CerrarModales()
        {
            pnlProducto.Visible = false;

            pnlDetalle.Visible = false;

            pnlEstado.Visible = false;

            lblError.Visible = false;

            lblErrorEstado.Visible = false;

            IdProducto = 0;

            IdEstado = 0;

            NuevoEstado = false;
        }

        protected void btnCancelar_Click(
            object sender, EventArgs e)
        {
            CerrarModales();
        }

        private void MostrarAcceso(string mensaje)
        {
            lblAcceso.Text =
                Server.HtmlEncode(mensaje);

            lblAcceso.Visible = true;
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
            Seguridad.CerrarSesion(this);
        }
    }
}