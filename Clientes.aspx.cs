using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI.WebControls;
using Sistema_Tienda_Celulares.Datos;

namespace Sistema_Tienda_Celulares
{
    public partial class Clientes : System.Web.UI.Page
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
                pnlModalCliente.Visible = false;
                CargarClientes();

                if (Session["ClienteGuardado"] != null)
                {
                    lblAviso.Text = Session["ClienteGuardado"].ToString();
                    lblAviso.Visible = true;
                    Session.Remove("ClienteGuardado");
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

        private void CargarClientes()
        {
            string buscar = txtBuscar.Text.Trim();
            if (buscar.Length > 100) buscar = buscar.Substring(0, 100);

            string consulta = @"
                SELECT IdCliente, Nombre, CI, Correo, Telefono, Estado
                FROM dbo.Clientes
                WHERE (@Buscar = N'' OR CHARINDEX(@Buscar, Nombre) > 0 OR CHARINDEX(@Buscar, CI) > 0)
                ORDER BY IdCliente";

            DataTable tabla = Conexion.Consultar(consulta, new SqlParameter("@Buscar", SqlDbType.NVarChar, 100) { Value = buscar });
            gvClientes.DataSource = tabla;
            gvClientes.DataBind();
            lblTotalRegistros.Text = tabla.Rows.Count + " registros";
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (autorizado) CargarClientes();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;
            txtBuscar.Text = "";
            CargarClientes();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;
            hfIdCliente.Value = "";
            lblTituloModal.Text = "Nuevo cliente";
            txtNombre.Text = "";
            txtCI.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            lblErrorModal.Visible = false;
            pnlModalCliente.Visible = true;
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;
            pnlModalCliente.Visible = false;
            lblErrorModal.Visible = false;
        }

        protected void gvClientes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!autorizado) return;
            int idCliente;
            if (!int.TryParse(e.CommandArgument.ToString(), out idCliente)) return;

            if (e.CommandName == "Editar")
            {
                DataTable dt = Conexion.Consultar("SELECT * FROM dbo.Clientes WHERE IdCliente = @Id", new SqlParameter("@Id", idCliente));
                if (dt.Rows.Count == 1)
                {
                    hfIdCliente.Value = idCliente.ToString();
                    lblTituloModal.Text = "Editar cliente";
                    txtNombre.Text = dt.Rows[0]["Nombre"].ToString();
                    txtCI.Text = dt.Rows[0]["CI"].ToString();
                    txtCorreo.Text = dt.Rows[0]["Correo"].ToString();
                    txtTelefono.Text = dt.Rows[0]["Telefono"].ToString();
                    lblErrorModal.Visible = false;
                    pnlModalCliente.Visible = true;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                string cadena = ConfigurationManager.ConnectionStrings["ConexionTecnoPhone"].ConnectionString;
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Clientes SET Estado = 0 WHERE IdCliente = @Id", con))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idCliente;
                        cmd.ExecuteNonQuery();
                    }
                }
                CargarClientes();
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!autorizado) return;
            string nombre = txtNombre.Text.Trim();
            string ci = txtCI.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            if (nombre == "" || correo == "")
            {
                lblErrorModal.Text = "Debe ingresar el nombre y correo del cliente.";
                lblErrorModal.Visible = true;
                pnlModalCliente.Visible = true;
                return;
            }

            string cadena = ConfigurationManager.ConnectionStrings["ConexionTecnoPhone"].ConnectionString;
            int idEditar;
            bool esEdicion = int.TryParse(hfIdCliente.Value, out idEditar) && idEditar > 0;

            string sql = esEdicion
                ? @"UPDATE dbo.Clientes SET Nombre=@Nombre, CI=@CI, Correo=@Correo, Telefono=@Telefono WHERE IdCliente=@Id"
                : @"INSERT INTO dbo.Clientes (Nombre, CI, Correo, Telefono, Estado) VALUES (@Nombre, @CI, @Correo, @Telefono, 1)";

            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        if (esEdicion) cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idEditar;
                        cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = nombre;
                        cmd.Parameters.Add("@CI", SqlDbType.NVarChar, 25).Value = ci == "" ? (object)DBNull.Value : ci;
                        cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = correo;
                        cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar, 25).Value = telefono == "" ? (object)DBNull.Value : telefono;
                        cmd.ExecuteNonQuery();
                    }
                }

                Session["ClienteGuardado"] = esEdicion ? "Cliente actualizado correctamente." : "Cliente registrado correctamente.";
                Response.Redirect("~/Clientes.aspx");
            }
            catch (SqlException)
            {
                lblErrorModal.Text = "No se pudo guardar el cliente. Verifica los datos.";
                lblErrorModal.Visible = true;
                pnlModalCliente.Visible = true;
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Seguridad.CerrarSesion(this);
        }
    }
}