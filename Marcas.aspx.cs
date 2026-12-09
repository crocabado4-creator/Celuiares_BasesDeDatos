using Sistema_Tienda_Celulares.Datos;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI.WebControls;
using WebGrease.Activities;

namespace Sistema_Tienda_Celulares
{
    public partial class Marcas : System.Web.UI.Page
    {
        private bool autorizado;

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

            if (!int.TryParse(Convert.ToString(Session["IdUsuario"]), out idUsuario))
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
                pnlMarca.Visible = false;
                lblAviso.Visible = false;
                lblError.Visible = false;

                CargarMarcas();
            }
        }

        private bool CargarUsuario(int idUsuario)
        {
            DataTable tabla = Conexion.Consultar(@"
                SELECT u.Nombre, r.Nombre AS Rol
                FROM Usuarios u
                INNER JOIN Roles r ON u.IdRol = r.IdRol
                WHERE u.IdUsuario = @Id
                AND u.Estado = 1",
                new SqlParameter("@Id", idUsuario));

            if (tabla.Rows.Count != 1)
                return false;

            string nombre = tabla.Rows[0]["Nombre"].ToString();
            string rol = tabla.Rows[0]["Rol"].ToString();

            if (rol != "Administrador")
                return false;

            string inicial = nombre.Length > 0
                ? nombre.Substring(0, 1).ToUpper()
                : "U";

            lblUsuario.Text = Server.HtmlEncode(nombre);
            lblUsuarioMenu.Text = Server.HtmlEncode(nombre);

            lblRol.Text = Server.HtmlEncode(rol);
            lblRolMenu.Text = Server.HtmlEncode(rol);

            lblInicial.Text = Server.HtmlEncode(inicial);
            lblInicialMenu.Text = Server.HtmlEncode(inicial);

            return true;
        }

        private void CargarMarcas()
        {
            string buscar = txtBuscar.Text.Trim();

            DataTable tabla = Conexion.Consultar(@"
                SELECT IdMarca, Nombre, Descripcion, Estado
                FROM Marcas
                WHERE Nombre LIKE @Buscar
                OR ISNULL(Descripcion, '') LIKE @Buscar
                ORDER BY Nombre",
                new SqlParameter("@Buscar", "%" + buscar + "%"));

            gvMarcas.DataSource = tabla;
            gvMarcas.DataBind();

            lblTotal.Text = tabla.Rows.Count + " registros";
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            CargarMarcas();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            txtBuscar.Text = "";
            CargarMarcas();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            hfIdMarca.Value = "";
            txtNombreMarca.Text = "";
            txtDescripcionMarca.Text = "";

            lblTituloModal.Text = "Agregar marca";
            lblError.Visible = false;
            lblAviso.Visible = false;

            pnlMarca.Visible = true;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!autorizado)
                return;

            string nombre = txtNombreMarca.Text.Trim();
            string descripcion = txtDescripcionMarca.Text.Trim();

            lblError.Visible = false;

            if (nombre == "" || nombre.Length > 50)
            {
                MostrarError("Ingrese un nombre válido.");
                return;
            }

            if (descripcion.Length > 150)
            {
                MostrarError("La descripción no puede superar los 150 caracteres.");
                return;
            }

            int idMarca;
            int.TryParse(hfIdMarca.Value, out idMarca);

            try
            {
                if (idMarca == 0)
                {
                    Conexion.Ejecutar(@"
                        INSERT INTO Marcas
                        (Nombre, Descripcion, Estado)
                        VALUES (@Nombre, @Descripcion, 1)",
                        new SqlParameter("@Nombre", nombre),
                        new SqlParameter("@Descripcion",
                            descripcion == ""
                            ? (object)DBNull.Value
                            : descripcion));

                    MostrarAviso("Marca registrada correctamente.");
                }
                else
                {
                    Conexion.Ejecutar(@"
                        UPDATE Marcas
                        SET Nombre = @Nombre,
                            Descripcion = @Descripcion
                        WHERE IdMarca = @Id",
                        new SqlParameter("@Nombre", nombre),
                        new SqlParameter("@Descripcion",
                            descripcion == ""
                            ? (object)DBNull.Value
                            : descripcion),
                        new SqlParameter("@Id", idMarca));

                    MostrarAviso("Marca actualizada correctamente.");
                }

                pnlMarca.Visible = false;
                CargarMarcas();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    MostrarError("Ya existe una marca con ese nombre.");
                else
                    MostrarError("No se pudo guardar la marca.");
            }
        }

        protected void gvMarcas_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (!autorizado)
                return;

            int id;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id))
                return;

            if (e.CommandName == "EditarMarca")
            {
                EditarMarca(id);
            }
            else if (e.CommandName == "CambiarEstado")
            {
                CambiarEstado(id);
            }
        }

        private void EditarMarca(int id)
        {
            DataTable tabla = Conexion.Consultar(@"
                SELECT IdMarca, Nombre, Descripcion
                FROM Marcas
                WHERE IdMarca = @Id",
                new SqlParameter("@Id", id));

            if (tabla.Rows.Count == 0)
                return;

            hfIdMarca.Value = id.ToString();

            txtNombreMarca.Text =
                tabla.Rows[0]["Nombre"].ToString();

            txtDescripcionMarca.Text =
                tabla.Rows[0]["Descripcion"].ToString();

            lblTituloModal.Text = "Editar marca";
            lblError.Visible = false;

            pnlMarca.Visible = true;
        }

        private void CambiarEstado(int id)
        {
            try
            {
                Conexion.Ejecutar(@"
                    UPDATE Marcas
                    SET Estado = CASE
                        WHEN Estado = 1 THEN 0
                        ELSE 1
                    END
                    WHERE IdMarca = @Id",
                    new SqlParameter("@Id", id));

                MostrarAviso("Estado actualizado correctamente.");
                CargarMarcas();
            }
            catch (SqlException)
            {
                MostrarAviso("No se pudo actualizar el estado.");
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            pnlMarca.Visible = false;
            lblError.Visible = false;
        }

        protected void btnCerrarModal_Click(object sender, EventArgs e)
        {
            pnlMarca.Visible = false;
            lblError.Visible = false;
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }

        private void MostrarAviso(string mensaje)
        {
            lblAviso.Text = Server.HtmlEncode(mensaje);
            lblAviso.Visible = true;
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Seguridad.CerrarSesion(this);
        }
    }
}