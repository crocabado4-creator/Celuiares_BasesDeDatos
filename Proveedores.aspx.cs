using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI.WebControls;
using Sistema_Tienda_Celulares.Datos;

namespace Sistema_Tienda_Celulares
{
    public partial class Proveedores : System.Web.UI.Page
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
                pnlModalProveedor.Visible = false;
                CargarProveedores();

                if (Session["ProveedorGuardado"] != null)
                {
                    lblAviso.Text = Session["ProveedorGuardado"].ToString();
                    lblAviso.Visible = true;
                    Session.Remove("ProveedorGuardado");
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

        private void CargarProveedores()
        {
            string buscar = txtBuscar.Text.Trim();
            if (buscar.Length > 100) buscar = buscar.Substring(0, 100);

            string consulta = @"
                SELECT IdProveedor, Nombre, Documento, Correo, Telefono, Direccion, Estado
                FROM dbo.Proveedores
                WHERE (@Buscar = N'' OR CHARINDEX(@Buscar, Nombre) > 0 OR CHARINDEX(@Buscar, Documento) > 0)
                ORDER BY IdProveedor";

            SqlParameter param = new SqlParameter("@Buscar", SqlDbType.NVarChar, 100) { Value = buscar };
            DataTable tabla = Conexion.Consultar(consulta, param);

            gvProveedores.DataSource = tabla;
            gvProveedores.DataBind();
            lblTotalRegistros.Text = tabla.Rows.Count + " registros";
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (autorizado) CargarProveedores();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;
            txtBuscar.Text = "";
            CargarProveedores();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;
            hfIdProveedor.Value = "";
            lblTituloModal.Text = "Nuevo proveedor";
            txtNombre.Text = "";
            txtDocumento.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            txtDireccion.Text = "";
            lblErrorModal.Visible = false;
            pnlModalProveedor.Visible = true;
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;
            pnlModalProveedor.Visible = false;
            lblErrorModal.Visible = false;
        }

        protected void gvProveedores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!autorizado) return;
            int idProveedor;
            if (!int.TryParse(e.CommandArgument.ToString(), out idProveedor)) return;

            if (e.CommandName == "Editar")
            {
                DataTable dt = Conexion.Consultar("SELECT * FROM dbo.Proveedores WHERE IdProveedor = @Id", new SqlParameter("@Id", idProveedor));
                if (dt.Rows.Count == 1)
                {
                    hfIdProveedor.Value = idProveedor.ToString();
                    lblTituloModal.Text = "Editar proveedor";
                    txtNombre.Text = dt.Rows[0]["Nombre"].ToString();
                    txtDocumento.Text = dt.Rows[0]["Documento"].ToString();
                    txtCorreo.Text = dt.Rows[0]["Correo"].ToString();
                    txtTelefono.Text = dt.Rows[0]["Telefono"].ToString();
                    txtDireccion.Text = dt.Rows[0]["Direccion"].ToString();
                    lblErrorModal.Visible = false;
                    pnlModalProveedor.Visible = true;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                string cadena = ConfigurationManager.ConnectionStrings["ConexionTecnoPhone"].ConnectionString;
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Proveedores SET Estado = 0 WHERE IdProveedor = @Id", con))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idProveedor;
                        cmd.ExecuteNonQuery();
                    }
                }
                CargarProveedores();
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;
            string nombre = txtNombre.Text.Trim();
            string documento = txtDocumento.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string direccion = txtDireccion.Text.Trim();

            if (nombre == "" || correo == "")
            {
                lblErrorModal.Text = "Debe ingresar el nombre y correo del proveedor.";
                lblErrorModal.Visible = true;
                pnlModalProveedor.Visible = true;
                return;
            }

            string cadena = ConfigurationManager.ConnectionStrings["ConexionTecnoPhone"].ConnectionString;
            int idEditar;
            bool esEdicion = int.TryParse(hfIdProveedor.Value, out idEditar) && idEditar > 0;

            string sql = esEdicion
                ? @"UPDATE dbo.Proveedores SET Nombre=@Nombre, Documento=@Documento, Correo=@Correo, Telefono=@Telefono, Direccion=@Direccion WHERE IdProveedor=@Id"
                : @"INSERT INTO dbo.Proveedores (Nombre, Documento, Correo, Telefono, Direccion, Estado) VALUES (@Nombre, @Documento, @Correo, @Telefono, @Direccion, 1)";

            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        if (esEdicion) cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idEditar;
                        cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = nombre;
                        cmd.Parameters.Add("@Documento", SqlDbType.NVarChar, 30).Value = documento == "" ? (object)DBNull.Value : documento;
                        cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = correo;
                        cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar, 25).Value = telefono == "" ? (object)DBNull.Value : telefono;
                        cmd.Parameters.Add("@Direccion", SqlDbType.NVarChar, 200).Value = direccion == "" ? (object)DBNull.Value : direccion;
                        cmd.ExecuteNonQuery();
                    }
                }

                Session["ProveedorGuardado"] = esEdicion ? "Proveedor actualizado correctamente." : "Proveedor registrado correctamente.";
                Response.Redirect("~/Proveedores.aspx");
            }
            catch (SqlException)
            {
                lblErrorModal.Text = "No se pudo guardar el proveedor. Verifica que no esté duplicado.";
                lblErrorModal.Visible = true;
                pnlModalProveedor.Visible = true;
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Seguridad.CerrarSesion(this);
        }
    }
}