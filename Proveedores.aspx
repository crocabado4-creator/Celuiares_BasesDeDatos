<%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Proveedores.aspx.cs" Inherits="Sistema_Tienda_Celulares.Proveedores" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Proveedores - TecnoPhone</title>
    <link href="Content/Productos.css?v=3" rel="stylesheet" />
    <style>
        .btn-icono-accion {
            background: #ffffff;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            padding: 6px 10px;
            cursor: pointer;
            color: #475569;
            font-size: 13px;
            margin-right: 4px;
            text-decoration: none;
            display: inline-block;
        }
        .btn-icono-accion:hover { background: #f1f5f9; color: #0f172a; }
        .btn-icono-eliminar:hover { background: #fee2e2; color: #b91c1c; border-color: #fca5a5; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="estructura">

            <%-- MENU LATERAL --%>
            <aside class="menu-lateral">
                <div class="logo">
                    TECNO<span>PHONE</span>
                    <p>VENTAS E INVENTARIO</p>
                </div>

                <div class="sucursal">
                    <div class="icono-sucursal">
                        <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <path d="M3 9l3-6h12l3 6v3H3Z M5 12v9h14v-9 M9 21v-6h6v6" />
                        </svg>
                    </div>
                    <div class="datos-sucursal">
                        <strong>Sucursal Central</strong>
                        <p>Cochabamba, Bolivia</p>
                    </div>
                </div>

                <nav class="menu">
                    <a href="Menu_Principal.aspx" class="boton-menu">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <rect x="3" y="3" width="7" height="7" rx="1" /><rect x="14" y="3" width="7" height="7" rx="1" />
                            <rect x="3" y="14" width="7" height="7" rx="1" /><rect x="14" y="14" width="7" height="7" rx="1" />
                        </svg>
                        <span>Inicio</span>
                    </a>
                    <a href="Productos.aspx" class="boton-menu">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <rect x="6" y="2" width="12" height="20" rx="2" /><path d="M11 18h2" />
                        </svg>
                        <span>Productos</span>
                    </a>
                    <a href="Marcas.aspx" class="boton-menu">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <rect x="7" y="3" width="10" height="18" rx="1" />
                            <path d="M7 9H3v12h4 M17 9h4v12h-4 M10 7h4 M10 11h4 M10 15h4" />
                        </svg>
                        <span>Marcas</span>
                    </a>
                    <a href="Categorias.aspx" class="boton-menu">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <path d="M3 3h8l10 10-8 8L3 11Z" /><circle cx="7.5" cy="7.5" r="1.5" />
                        </svg>
                        <span>Categorías</span>
                    </a>
                    <a href="Inventario.aspx" class="boton-menu">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <path d="M12 2l5 3-5 3-5-3Z M7 5v6l5 3 5-3V5 M12 8v6" />
                            <path d="M7 11l-5 3v5l5 3 5-3v-5 M2 14l5 3 5-3 M7 17v5" />
                            <path d="M17 11l5 3v5l-5 3-5-3 M12 14l5 3 5-3 M17 17v5" />
                        </svg>
                        <span>Inventario</span>
                    </a>
                    <a href="Proveedores.aspx" class="boton-menu activo">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <path d="M3 9l3-6h12l3 6v3H3Z M5 12v9h14v-9 M9 21v-6h6v6" />
                        </svg>
                        <span>Proveedores</span>
                    </a>
                    <a href="Compras.aspx" class="boton-menu">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <rect x="2" y="4" width="13" height="13" rx="1" /><path d="M15 8h4l3 4v5h-7" />
                            <circle cx="6" cy="18" r="2" /><circle cx="18" cy="18" r="2" />
                        </svg>
                        <span>Compras</span>
                    </a>
                    <a href="Clientes.aspx" class="boton-menu">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <circle cx="9" cy="7" r="4" /><path d="M2 21v-3a7 7 0 0 1 14 0v3 M17 3a4 4 0 0 1 0 8 M18 14a5 5 0 0 1 4 5v2" />
                        </svg>
                        <span>Clientes</span>
                    </a>
                    <a href="Ventas.aspx" class="boton-menu">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <path d="M4 3l4 2 4-2 4 2 4-2v18l-4-2-4 2-4-2-4 2Z M8 9h8 M8 13h8 M8 17h5" />
                        </svg>
                        <span>Ventas</span>
                    </a>
                    <a href="Pagos.aspx" class="boton-menu">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <rect x="2" y="4" width="20" height="16" rx="2" /><path d="M2 9h20 M6 15h5" />
                        </svg>
                        <span>Pagos</span>
                    </a>
                    <a href="Usuarios.aspx" class="boton-menu">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <circle cx="12" cy="7" r="4" /><path d="M4 22v-3a8 8 0 0 1 16 0v3" />
                        </svg>
                        <span>Usuarios</span>
                    </a>
                    <a href="Reportes.aspx" class="boton-menu">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <path d="M4 2h11l5 5v15H4Z M15 2v5h5 M8 18v-4 M12 18v-7 M16 18v-5" />
                        </svg>
                        <span>Reportes</span>
                    </a>
                </nav>

                <div class="menu-inferior">
                    <asp:Button ID="btnCerrarSesionMenu" runat="server" Text="Cerrar sesión" CssClass="cerrar" CausesValidation="false" OnClick="btnCerrarSesion_Click" />
                    <div class="usuario">
                        <div class="avatar"><asp:Label ID="lblInicialMenu" runat="server" /></div>
                        <div class="datos-usuario">
                            <asp:Label ID="lblUsuarioMenu" runat="server" CssClass="nombre-usuario" />
                            <p><asp:Label ID="lblRolMenu" runat="server" /></p>
                        </div>
                    </div>
                </div>
            </aside>

            <%-- CONTENIDO PRINCIPAL --%>
            <main class="principal">
                <header class="barra-superior">
                    <div class="pagina-actual">
                        <strong>TECNOPHONE</strong>
                        <p>Proveedores</p>
                    </div>
                    <div class="usuario-superior">
                        <div class="avatar"><asp:Label ID="lblInicial" runat="server" /></div>
                        <div class="datos-usuario">
                            <asp:Label ID="lblUsuario" runat="server" CssClass="nombre-usuario" />
                            <p><asp:Label ID="lblRol" runat="server" /></p>
                        </div>
                        <asp:Button ID="btnCerrarSesionSuperior" runat="server" Text="Cerrar sesión" CssClass="boton-cerrar" CausesValidation="false" OnClick="btnCerrarSesion_Click" />
                    </div>
                </header>

                <div class="contenido">
                    <div class="encabezado">
                        <div>
                            <p class="subtitulo">ADMINISTRACIÓN</p>
                            <h1>Proveedores</h1>
                            <p class="descripcion">Gestiona los registros de proveedores.</p>
                        </div>
                        <div class="acciones">
                            <asp:Button ID="btnNuevo" runat="server" Text="+ Nuevo proveedor" CssClass="boton-azul boton-nuevo" CausesValidation="false" OnClick="btnNuevo_Click" />
                        </div>
                    </div>

                    <asp:Label ID="lblAviso" runat="server" CssClass="mensaje-exito" Visible="false" />

                    <div class="panel-productos">
                        <div class="barra-busqueda">
                            <div class="buscador">
                                <svg class="icono-buscar" width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                                    <circle cx="10.5" cy="10.5" r="6.5" /><path d="M16 16l5 5" />
                                </svg>
                                <asp:TextBox ID="txtBuscar" runat="server" CssClass="entrada-buscar" MaxLength="100" placeholder="Buscar proveedor..." />
                            </div>
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="boton-buscar" CausesValidation="false" OnClick="btnBuscar_Click" />
                            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="boton-limpiar" CausesValidation="false" OnClick="btnLimpiar_Click" />
                            <asp:Label ID="lblTotalRegistros" runat="server" CssClass="total-registros" />
                        </div>

                        <div class="contenedor-productos">
                            <asp:GridView ID="gvProveedores" runat="server" AutoGenerateColumns="false" GridLines="None"
                                CssClass="tabla-productos" ShowHeaderWhenEmpty="true" EmptyDataText="No hay proveedores registrados."
                                OnRowCommand="gvProveedores_RowCommand">
                                <EmptyDataRowStyle CssClass="sin-productos" />
                                <Columns>
                                    <asp:BoundField DataField="IdProveedor" HeaderText="ID" />
                                    <asp:TemplateField HeaderText="NOMBRE">
                                        <ItemTemplate><strong><%#: Eval("Nombre") %></strong></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Documento" HeaderText="DOCUMENTO" />
                                    <asp:BoundField DataField="Correo" HeaderText="CORREO" />
                                    <asp:BoundField DataField="Telefono" HeaderText="TELÉFONO" />
                                    <asp:BoundField DataField="Direccion" HeaderText="DIRECCIÓN" />
                                    <asp:TemplateField HeaderText="ESTADO">
                                        <ItemTemplate>
                                            <span class='<%# Convert.ToBoolean(Eval("Estado")) ? "estado producto-activo" : "estado producto-inactivo" %>'>
                                                ● <%# Convert.ToBoolean(Eval("Estado")) ? "Activo" : "Inactivo" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ACCIONES">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnEditar" runat="server" CommandName="Editar" CommandArgument='<%# Eval("IdProveedor") %>' CssClass="btn-icono-accion" CausesValidation="false" ToolTip="Editar">✏️</asp:LinkButton>
                                            <asp:LinkButton ID="btnEliminar" runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("IdProveedor") %>' CssClass="btn-icono-accion btn-icono-eliminar" CausesValidation="false" ToolTip="Desactivar" OnClientClick="return confirm('¿Deseas desactivar este proveedor?');">🗑️</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </main>
        </div>

        <%-- MODAL NUEVO / EDITAR PROVEEDOR --%>
        <asp:Panel ID="pnlModalProveedor" runat="server" CssClass="modal-fondo" Visible="false">
            <div class="modal-producto" role="dialog" aria-modal="true">
                <div class="modal-encabezado">
                    <div>
                        <p class="modal-subtitulo">TECNOPHONE</p>
                        <h2><asp:Label ID="lblTituloModal" runat="server" Text="Nuevo proveedor" /></h2>
                    </div>
                    <asp:Button ID="btnCerrarModal" runat="server" Text="×" CssClass="boton-x" CausesValidation="false" OnClick="btnCancelar_Click" />
                </div>

                <asp:HiddenField ID="hfIdProveedor" runat="server" />

                <div class="campos-producto">
                    <div class="campo">
                        <asp:Label runat="server" AssociatedControlID="txtNombre" Text="Nombre *" />
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="entrada" MaxLength="100" />
                    </div>
                    <div class="campo">
                        <asp:Label runat="server" AssociatedControlID="txtDocumento" Text="Documento" />
                        <asp:TextBox ID="txtDocumento" runat="server" CssClass="entrada" MaxLength="30" />
                    </div>
                    <div class="campo">
                        <asp:Label runat="server" AssociatedControlID="txtCorreo" Text="Correo *" />
                        <asp:TextBox ID="txtCorreo" runat="server" CssClass="entrada" MaxLength="100" TextMode="Email" />
                    </div>
                    <div class="campo">
                        <asp:Label runat="server" AssociatedControlID="txtTelefono" Text="Teléfono" />
                        <asp:TextBox ID="txtTelefono" runat="server" CssClass="entrada" MaxLength="25" />
                    </div>
                    <div class="campo" style="grid-column: 1 / -1;">
                        <asp:Label runat="server" AssociatedControlID="txtDireccion" Text="Dirección" />
                        <asp:TextBox ID="txtDireccion" runat="server" CssClass="entrada" MaxLength="200" />
                    </div>
                </div>

                <asp:Label ID="lblErrorModal" runat="server" CssClass="mensaje-error" Visible="false" />

                <div class="modal-botones">
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="boton-blanco" CausesValidation="false" OnClick="btnCancelar_Click" />
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="boton-azul" CausesValidation="false" OnClick="btnGuardar_Click" />
                </div>
            </div>
        </asp:Panel>
    </form>
</body>
</html>