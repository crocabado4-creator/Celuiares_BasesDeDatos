using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;
using Sistema_Tienda_Celulares.Datos;

namespace Sistema_Tienda_Celulares
{
    public partial class Compras : System.Web.UI.Page
    {
        private bool autorizado = false;

        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session["ClaveVista"] == null)
                Session["ClaveVista"] = Guid.NewGuid().ToString();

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
                pnlModalCompra.Visible = false;
                CargarCompras();

                if (Session["CompraGuardada"] != null)
                {
                    lblAviso.Text = Session["CompraGuardada"].ToString();
                    lblAviso.Visible = true;
                    Session.Remove("CompraGuardada");
                }
            }
            else
            {
                lblAviso.Visible = false;
            }
        }

        private bool CargarUsuario(int idUsuario)
        {
            string consulta = @"
                SELECT u.Nombre, r.Nombre AS Rol
                FROM dbo.Usuarios u
                INNER JOIN dbo.Roles r ON u.IdRol = r.IdRol
                WHERE u.IdUsuario = @IdUsuario AND u.Estado = 1";

            DataTable tabla = Conexion.Consultar(consulta, new SqlParameter("@IdUsuario", idUsuario));
            if (tabla.Rows.Count != 1) return false;

            string nombre = tabla.Rows[0]["Nombre"].ToString().Trim();
            string rol = tabla.Rows[0]["Rol"].ToString().Trim();
            if (!string.Equals(rol, "Administrador", StringComparison.OrdinalIgnoreCase)) return false;

            string inicial = nombre.Length > 0 ? nombre.Substring(0, 1).ToUpper() : "U";
            lblUsuario.Text = lblUsuarioMenu.Text = Server.HtmlEncode(nombre);
            lblRol.Text = lblRolMenu.Text = Server.HtmlEncode(rol);
            lblInicial.Text = lblInicialMenu.Text = Server.HtmlEncode(inicial);
            return true;
        }

        private void CargarCompras()
        {
            string buscar = txtBuscar.Text.Trim();
            if (buscar.Length > 100) buscar = buscar.Substring(0, 100);

            string consulta = @"
                SELECT IdCompra,
                       FechaCompra AS Fecha,
                       Proveedor,
                       Usuario,
                       Total,
                       Estado
                FROM dbo.VistaCompras
                WHERE (@Buscar = N''
                       OR CHARINDEX(@Buscar, Proveedor) > 0
                       OR CHARINDEX(@Buscar, CAST(IdCompra AS NVARCHAR(20))) > 0)
                ORDER BY IdCompra DESC";

            DataTable tabla = Conexion.Consultar(
                consulta,
                new SqlParameter("@Buscar", SqlDbType.NVarChar, 100) { Value = buscar });

            gvCompras.DataSource = tabla;
            gvCompras.DataBind();
            lblTotalRegistros.Text = tabla.Rows.Count + " registros";
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (autorizado) CargarCompras();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;

            DataTable dtProv = Conexion.Consultar(
                "SELECT IdProveedor, Nombre FROM dbo.Proveedores WHERE Estado = 1 ORDER BY Nombre");
            ddlProveedor.DataSource = dtProv;
            ddlProveedor.DataTextField = "Nombre";
            ddlProveedor.DataValueField = "IdProveedor";
            ddlProveedor.DataBind();
            ddlProveedor.Items.Insert(0, new ListItem("Seleccione proveedor", "0"));

            DataTable dtProd = Conexion.Consultar(
                "SELECT IdProducto, Nombre FROM dbo.Productos WHERE Estado = 1 ORDER BY Nombre");
            ddlProducto.DataSource = dtProd;
            ddlProducto.DataTextField = "Nombre";
            ddlProducto.DataValueField = "IdProducto";
            ddlProducto.DataBind();
            ddlProducto.Items.Insert(0, new ListItem("Seleccione producto", "0"));

            txtCantidad.Text = "1";
            txtPrecioUnitario.Text = "0";
            lblResumenProducto.Text = "-";
            lblTotalCompra.Text = "0.00";
            lblErrorModal.Visible = false;
            pnlModalCompra.Visible = true;
        }

        protected void ddlProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idProd;
            if (int.TryParse(ddlProducto.SelectedValue, out idProd) && idProd > 0)
            {
                DataTable dt = Conexion.Consultar(
                    "SELECT PrecioCompra FROM dbo.Productos WHERE IdProducto = @Id",
                    new SqlParameter("@Id", idProd));

                if (dt.Rows.Count == 1)
                {
                    txtPrecioUnitario.Text = Convert.ToDecimal(dt.Rows[0]["PrecioCompra"])
                        .ToString("0.00", CultureInfo.InvariantCulture);
                }
            }
            ActualizarResumen();
            pnlModalCompra.Visible = true;
        }

        protected void CalcularTotal_Changed(object sender, EventArgs e)
        {
            ActualizarResumen();
            pnlModalCompra.Visible = true;
        }

        private void ActualizarResumen()
        {
            int cant = 0;
            decimal precio = 0;
            int.TryParse(txtCantidad.Text, out cant);
            decimal.TryParse(
                txtPrecioUnitario.Text.Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out precio);

            lblResumenProducto.Text = ddlProducto.SelectedIndex > 0
                ? ddlProducto.SelectedItem.Text + " · " + cant + " unidad(es)"
                : "-";
            lblTotalCompra.Text = (cant * precio).ToString("N2");
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            pnlModalCompra.Visible = false;
            lblErrorModal.Visible = false;
        }

        protected void gvCompras_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!autorizado) return;
            int idCompra;
            if (!int.TryParse(e.CommandArgument.ToString(), out idCompra)) return;

            string accion = e.CommandName == "Recibir"
                ? "Recibir"
                : (e.CommandName == "Anular" ? "Cancelar" : "");

            if (string.IsNullOrEmpty(accion)) return;

            string cadena = ConfigurationManager.ConnectionStrings["ConexionTecnoPhone"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("dbo.ProcesarCompra", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@IdCompra", SqlDbType.Int).Value = idCompra;
                        cmd.Parameters.Add("@Accion", SqlDbType.NVarChar, 15).Value = accion;
                        cmd.ExecuteNonQuery();
                    }
                }

                CargarCompras();
            }
            catch (SqlException ex)
            {
                lblAviso.Text = ex.Message;
                lblAviso.Visible = true;
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;

            int idProveedor, idProducto, cantidad;
            decimal precioUnitario;

            if (!int.TryParse(ddlProveedor.SelectedValue, out idProveedor) || idProveedor <= 0)
            {
                MostrarError("Seleccione un proveedor.");
                return;
            }
            if (!int.TryParse(ddlProducto.SelectedValue, out idProducto) || idProducto <= 0)
            {
                MostrarError("Seleccione un producto.");
                return;
            }
            if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad <= 0)
            {
                MostrarError("La cantidad debe ser mayor a cero.");
                return;
            }
            if (!decimal.TryParse(
                txtPrecioUnitario.Text.Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out precioUnitario) || precioUnitario < 0)
            {
                MostrarError("Ingrese un precio unitario válido.");
                return;
            }

            int idUsuario = Convert.ToInt32(Session["IdUsuario"]);
            string cadena = ConfigurationManager.ConnectionStrings["ConexionTecnoPhone"].ConnectionString;

            string sql = @"
                BEGIN TRANSACTION;
                DECLARE @IdCompra INT;

                INSERT INTO dbo.Compras (IdProveedor, IdUsuario, FechaCompra, Estado)
                VALUES (@IdProveedor, @IdUsuario, SYSDATETIME(), N'Pendiente');

                SET @IdCompra = SCOPE_IDENTITY();

                INSERT INTO dbo.DetalleCompra (IdCompra, IdProducto, Cantidad, PrecioUnitario)
                VALUES (@IdCompra, @IdProducto, @Cantidad, @PrecioUnitario);
                COMMIT;";

            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = idProveedor;
                        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                        cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = idProducto;
                        cmd.Parameters.Add("@Cantidad", SqlDbType.Int).Value = cantidad;

                        SqlParameter pPrecio = cmd.Parameters.Add("@PrecioUnitario", SqlDbType.Decimal);
                        pPrecio.Precision = 10;
                        pPrecio.Scale = 2;
                        pPrecio.Value = precioUnitario;

                        cmd.ExecuteNonQuery();
                    }
                }

                Session["CompraGuardada"] = "Compra registrada en estado Pendiente.";
                Response.Redirect("~/Compras.aspx");
            }
            catch (SqlException)
            {
                MostrarError("No se pudo registrar la compra.");
            }
        }

        private void MostrarError(string msg)
        {
            lblErrorModal.Text = msg;
            lblErrorModal.Visible = true;
            pnlModalCompra.Visible = true;
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Seguridad.CerrarSesion(this);
        }
    }
}