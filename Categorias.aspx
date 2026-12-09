<%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Categorias.aspx.cs" Inherits="Sistema_Tienda_Celulares.Categorias" %>

<!DOCTYPE html>
<html lang="es">

<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Categorías - TecnoPhone</title>
    <link href="Content/Productos.css" rel="stylesheet" />
    <link href="Content/Categorias.css" rel="stylesheet" />
</head>

<body>

    <form id="form1" runat="server">

        <div class="estructura">

            <aside class="menu-lateral">

                <div class="logo">
                    TECNO<span>PHONE</span>
                    <p>VENTAS E INVENTARIO</p>
                </div>

                <div class="sucursal">

                    <div class="icono-sucursal">
                        <svg viewBox="0 0 24 24">
                            <path d="M3 9l3-6h12l3 6v3H3Z M5 12v9h14v-9 M9 21v-6h6v6" />
                        </svg>
                    </div>

                    <div class="datos-sucursal">
                        <strong>Sucursal Central</strong>
                        <p>La Paz, Bolivia</p>
                    </div>

                </div>

                <nav class="menu">

                    <a href="Menu_Principal.aspx" class="boton-menu">
                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <rect x="3" y="3" width="7" height="7" rx="1" />
                            <rect x="14" y="3" width="7" height="7" rx="1" />
                            <rect x="3" y="14" width="7" height="7" rx="1" />
                            <rect x="14" y="14" width="7" height="7" rx="1" />
                        </svg>
                        Inicio
                    </a>

                    <a href="Productos.aspx" class="boton-menu">
                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <rect x="6" y="2" width="12" height="20" rx="2" />
                            <path d="M11 18h2" />
                        </svg>
                        Productos
                    </a>

                    <a href="Marcas.aspx" class="boton-menu">
                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <path d="M3 21V8h7v13 M10 21V3h7v18 M17 21V11h4v10 M2 21h20 M6 11v2 M6 16v2 M13 6v2 M13 11v2 M13 16v2" />
                        </svg>
                        Marcas
                    </a>

                    <a href="Categorias.aspx" class="boton-menu activo">
                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <path d="M3 3h9l9 9-9 9-9-9Z" />
                            <circle cx="8" cy="8" r="1" />
                        </svg>
                        Categorías
                    </a>

                    <a href="Inventario.aspx" class="boton-menu">
                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <path d="M12 2l5 3v6l-5 3-5-3V5Z M7 11l5 3v6l-5 3-5-3v-6Z M17 11l5 3v6l-5 3-5-3v-6Z M7 5l5 3 5-3 M12 8v6" />
                        </svg>
                        Inventario
                    </a>

                    <a href="Proveedores.aspx" class="boton-menu">
                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <path d="M3 9l3-6h12l3 6v3H3Z M5 12v9h14v-9 M9 21v-6h6v6" />
                        </svg>
                        Proveedores
                    </a>

                    <a href="Compras.aspx" class="boton-menu">
                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <rect x="2" y="4" width="13" height="13" rx="1" />
                            <path d="M15 9h4l3 4v4h-7" />
                            <circle cx="6" cy="18" r="2" />
                            <circle cx="18" cy="18" r="2" />
                        </svg>
                        Compras
                    </a>

                    <a href="Clientes.aspx" class="boton-menu">
                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <circle cx="9" cy="7" r="4" />
                            <path d="M2 21v-3a7 7 0 0 1 14 0v3 M17 3a4 4 0 0 1 0 8 M18 14a5 5 0 0 1 4 5v2" />
                        </svg>
                        Clientes
                    </a>

                    <a href="Ventas.aspx" class="boton-menu">
                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <path d="M5 3l3 2 4-2 4 2 3-2v18l-3-2-4 2-4-2-3 2Z M9 9h6 M9 13h6 M9 17h4" />
                        </svg>
                        Ventas
                    </a>

                    <a href="Pagos.aspx" class="boton-menu">
                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <rect x="3" y="4" width="18" height="16" rx="2" />
                            <path d="M3 8h18 M3 13h5l2 3h4l2-3h5" />
                        </svg>
                        Pagos
                    </a>

                    <a href="Usuarios.aspx" class="boton-menu">
                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <circle cx="12" cy="7" r="4" />
                            <path d="M4 22v-3a8 8 0 0 1 16 0v3" />
                        </svg>
                        Usuarios
                    </a>

                    <a href="Reportes.aspx" class="boton-menu">
                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <path d="M5 2h10l4 4v16H5Z M14 2v5h5 M9 18v-4 M12 18v-7 M15 18v-3" />
                        </svg>
                        Reportes
                    </a>

                </nav>

                <div class="menu-inferior">

                    <asp:Button ID="btnCerrarSesionMenu"
                        runat="server"
                        Text="Cerrar sesión"
                        CssClass="cerrar"
                        CausesValidation="false"
                        OnClick="btnCerrarSesion_Click" />

                    <div class="usuario">

                        <div class="avatar">
                            <asp:Label ID="lblInicialMenu" runat="server" />
                        </div>

                        <div class="datos-usuario">

                            <strong class="nombre-usuario">
                                <asp:Label ID="lblUsuarioMenu" runat="server" />
                            </strong>

                            <p>
                                <asp:Label ID="lblRolMenu" runat="server" />
                            </p>

                        </div>

                    </div>

                </div>

            </aside>

            <main class="principal">

                <div class="barra-superior">

                    <div class="pagina-actual">
                        <strong>TECNOPHONE</strong>
                        <p>Categorías</p>
                    </div>

                    <div class="usuario-superior">

                        <div class="avatar">
                            <asp:Label ID="lblInicial" runat="server" />
                        </div>

                        <div class="datos-usuario">

                            <strong class="nombre-usuario">
                                <asp:Label ID="lblUsuario" runat="server" />
                            </strong>

                            <p>
                                <asp:Label ID="lblRol" runat="server" />
                            </p>

                        </div>

                        <asp:Button ID="btnCerrarSesionSuperior"
                            runat="server"
                            Text="Cerrar sesión"
                            CssClass="boton-cerrar"
                            CausesValidation="false"
                            OnClick="btnCerrarSesion_Click" />

                    </div>

                </div>

                <div class="contenido">

                    <div class="encabezado">

                        <div>
                            <p class="subtitulo">CATÁLOGO</p>
                            <h1>Categorías</h1>
                            <p class="descripcion">
                                Organiza y administra las categorías disponibles.
                            </p>
                        </div>

                        <div class="acciones">

                            <button id="btnNuevo"
                                runat="server"
                                type="submit"
                                class="boton-nueva-categoria"
                                onserverclick="btnNuevo_Click">

                                <svg viewBox="0 0 24 24">
                                    <path d="M12 5v14 M5 12h14" />
                                </svg>

                                Nueva categoría

                            </button>

                        </div>

                    </div>

                    <asp:Label ID="lblAviso"
                        runat="server"
                        Visible="false" />

                    <div class="panel-categorias">

                        <div class="barra-busqueda-categorias">

                            <div class="buscador">

                                <svg class="icono-buscar" viewBox="0 0 24 24">
                                    <circle cx="10" cy="10" r="7" />
                                    <path d="M15 15l6 6" />
                                </svg>

                                <asp:TextBox ID="txtBuscar"
                                    runat="server"
                                    CssClass="entrada-buscar"
                                    placeholder="Buscar categoría..."
                                    MaxLength="100" />

                            </div>

                            <asp:Button ID="btnBuscar"
                                runat="server"
                                Text="Buscar"
                                CssClass="boton-blanco"
                                OnClick="btnBuscar_Click" />

                            <asp:Button ID="btnLimpiar"
                                runat="server"
                                Text="Limpiar"
                                CssClass="boton-blanco"
                                OnClick="btnLimpiar_Click" />

                            <asp:Label ID="lblTotal"
                                runat="server"
                                CssClass="total-registros" />

                        </div>

                        <div class="contenedor-categorias">

                            <asp:GridView ID="gvCategorias"
                                runat="server"
                                CssClass="tabla-categorias"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                DataKeyNames="IdCategoria"
                                ShowHeaderWhenEmpty="true"
                                OnRowCommand="gvCategorias_RowCommand">

                                <Columns>

                                    <asp:BoundField DataField="IdCategoria" HeaderText="ID">
                                        <HeaderStyle CssClass="columna-id" />
                                    </asp:BoundField>

                                    <asp:BoundField DataField="Nombre" HeaderText="NOMBRE">
                                        <HeaderStyle CssClass="columna-nombre" />
                                        <ItemStyle CssClass="nombre-categoria" />
                                    </asp:BoundField>

                                    <asp:BoundField DataField="Descripcion"
                                        HeaderText="DESCRIPCIÓN"
                                        NullDisplayText="—">

                                        <HeaderStyle CssClass="columna-descripcion" />

                                    </asp:BoundField>

                                    <asp:TemplateField HeaderText="ESTADO">

                                        <HeaderStyle CssClass="columna-estado" />

                                        <ItemTemplate>

                                            <span class='<%# Convert.ToBoolean(Eval("Estado")) ? "estado-activo" : "estado-inactivo" %>'>
                                                <%# Convert.ToBoolean(Eval("Estado")) ? "Activo" : "Inactivo" %>
                                            </span>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ACCIONES">

                                        <HeaderStyle CssClass="columna-acciones" />

                                        <ItemTemplate>

                                            <div class="botones-acciones">

                                                <asp:LinkButton ID="btnEditar"
                                                    runat="server"
                                                    CssClass="boton-editar"
                                                    CommandName="EditarCategoria"
                                                    CommandArgument='<%# Eval("IdCategoria") %>'
                                                    CausesValidation="false"
                                                    ToolTip="Editar categoría">

                                                    <svg viewBox="0 0 24 24">
                                                        <path d="M4 16l12-12 4 4L8 20H4Z M14 6l4 4" />
                                                    </svg>

                                                </asp:LinkButton>

                                                <asp:LinkButton ID="btnEstado"
                                                    runat="server"
                                                    CssClass="boton-desactivar"
                                                    CommandName="CambiarEstado"
                                                    CommandArgument='<%# Eval("IdCategoria") %>'
                                                    CausesValidation="false"
                                                    ToolTip='<%# Convert.ToBoolean(Eval("Estado")) ? "Desactivar categoría" : "Activar categoría" %>'>

                                                    <svg viewBox="0 0 24 24">
                                                        <path d="M3 6h18 M9 6V3h6v3 M5 6l1 15h12l1-15 M10 10v7 M14 10v7" />
                                                    </svg>

                                                </asp:LinkButton>

                                            </div>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                                <EmptyDataTemplate>
                                    No hay categorías registradas.
                                </EmptyDataTemplate>

                                <EmptyDataRowStyle CssClass="sin-categorias" />

                            </asp:GridView>

                        </div>

                    </div>

                </div>

            </main>

        </div>

        <asp:Panel ID="pnlCategoria"
            runat="server"
            CssClass="modal-fondo modal-categorias"
            Style="display:flex;"
            Visible="false">

            <div class="modal-categoria">

                <div class="modal-encabezado">

                    <div>

                        <p class="modal-subtitulo">TECNOPHONE</p>

                        <h2>
                            <asp:Label ID="lblTituloModal"
                                runat="server"
                                Text="Agregar categoría" />
                        </h2>

                    </div>

                    <button id="btnCerrarModal"
                        runat="server"
                        type="submit"
                        class="cerrar-modal"
                        onserverclick="btnCerrarModal_Click">

                        <svg viewBox="0 0 24 24">
                            <path d="M6 6l12 12 M18 6L6 18" />
                        </svg>

                    </button>

                </div>

                <asp:HiddenField ID="hfIdCategoria" runat="server" />

                <div class="campo campo-categoria">

                    <asp:Label runat="server"
                        AssociatedControlID="txtNombre"
                        Text="Nombre" />

                    <asp:TextBox ID="txtNombre"
                        runat="server"
                        CssClass="entrada"
                        MaxLength="50" />

                </div>

                <div class="campo campo-categoria">

                    <asp:Label runat="server"
                        AssociatedControlID="txtDescripcion"
                        Text="Descripción" />

                    <asp:TextBox ID="txtDescripcion"
                        runat="server"
                        CssClass="entrada entrada-descripcion"
                        TextMode="MultiLine"
                        Rows="4" />

                </div>

                <asp:Label ID="lblError"
                    runat="server"
                    ForeColor="#dc2626"
                    Visible="false" />

                <div class="modal-botones">

                    <asp:Button ID="btnCancelar"
                        runat="server"
                        CssClass="boton-blanco"
                        Text="Cancelar"
                        CausesValidation="false"
                        OnClick="btnCancelar_Click" />

                    <asp:Button ID="btnGuardar"
                        runat="server"
                        CssClass="boton-azul"
                        Text="Guardar"
                        OnClick="btnGuardar_Click" />

                </div>

            </div>

        </asp:Panel>

    </form>

</body>
</html>