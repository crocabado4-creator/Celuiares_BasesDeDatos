<%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Clientes_Vendedor.aspx.cs" Inherits="Sistema_Tienda_Celulares.Clientes_Vendedor" %>

<!DOCTYPE html>
<html lang="es">

<head runat="server">

    <meta charset="utf-8" />

    <meta name="viewport"
        content="width=device-width, initial-scale=1.0" />

    <title>Clientes - TecnoPhone</title>

    <link href="Content/Clientes_Vendedor.css?v=40"
        rel="stylesheet" />

</head>

<body>

    <form id="form1" runat="server">

        <div class="estructura">

            <aside class="menu-lateral">

                <div class="logo">

                    <div class="icono-logo">

                        <svg viewBox="0 0 24 24">
                            <rect x="6" y="2" width="12" height="20" rx="2" />
                            <path d="M11 18h2" />
                        </svg>

                    </div>

                    <div class="texto-logo">

                        <strong>TECNO<span>PHONE</span></strong>

                        <p>VENTAS E INVENTARIO</p>

                    </div>

                </div>

                <div class="sucursal">

                    <div class="icono-sucursal">

                        <svg viewBox="0 0 24 24">

                            <path d="M3 9l3-6h12l3 6v3H3Z" />

                            <path d="M5 12v9h14v-9M9 21v-6h6v6" />

                        </svg>

                    </div>

                    <div class="datos-sucursal">

                        <strong>Sucursal Central</strong>

                        <p>La Paz, Bolivia</p>

                    </div>

                </div>

                <nav class="menu">

                    <a runat="server"
                        href="~/Menu_Vendedor.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">

                            <rect x="3" y="3" width="7" height="7" rx="1" />
                            <rect x="14" y="3" width="7" height="7" rx="1" />
                            <rect x="3" y="14" width="7" height="7" rx="1" />
                            <rect x="14" y="14" width="7" height="7" rx="1" />

                        </svg>

                        Inicio

                    </a>

                    <a runat="server"
                        href="~/Productos_Vendedor.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">

                            <rect x="6" y="2" width="12" height="20" rx="2" />

                            <path d="M11 18h2" />

                        </svg>

                        Productos

                    </a>

                    <a runat="server"
                        href="~/Clientes_Vendedor.aspx"
                        class="boton-menu activo">

                        <svg viewBox="0 0 24 24">

                            <circle cx="9" cy="7" r="4" />

                            <path d="M2 21v-3a7 7 0 0 1 14 0v3" />

                            <path d="M17 3a4 4 0 0 1 0 8" />

                            <path d="M18 14a5 5 0 0 1 4 5v2" />

                        </svg>

                        Clientes

                    </a>

                    <a runat="server"
                        href="~/Ventas_Vendedor.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">

                            <path d="M5 3l3 2 4-2 4 2 3-2v18l-3-2-4 2-4-2-3 2Z" />

                            <path d="M9 9h6M9 13h6M9 17h4" />

                        </svg>

                        Ventas

                    </a>

                    <a runat="server"
                        href="~/Pagos_Vendedor.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">

                            <rect x="3" y="4" width="18" height="16" rx="2" />

                            <path d="M3 8h18M3 13h5l2 3h4l2-3h5" />

                        </svg>

                        Pagos

                    </a>

                </nav>

                <div class="menu-inferior">

                    <asp:Button ID="btnCerrarSesionMenu"
                        runat="server"
                        CssClass="cerrar"
                        Text="Cerrar sesión"
                        CausesValidation="false"
                        OnClick="btnCerrarSesion_Click" />

                    <div class="usuario">

                        <div class="avatar">

                            <asp:Label ID="lblInicialMenu"
                                runat="server" />

                        </div>

                        <div class="datos-usuario">

                            <strong>

                                <asp:Label ID="lblUsuarioMenu"
                                    runat="server" />

                            </strong>

                            <p>

                                <asp:Label ID="lblRolMenu"
                                    runat="server" />

                            </p>

                        </div>

                    </div>

                </div>

            </aside>

            <main class="principal">

                <header class="barra-superior">

                    <div class="pagina-actual">

                        <strong>TECNOPHONE</strong>

                        <p>Clientes</p>

                    </div>

                    <div class="usuario-superior">

                        <div class="avatar">

                            <asp:Label ID="lblInicial"
                                runat="server" />

                        </div>

                        <div class="datos-usuario">

                            <strong>

                                <asp:Label ID="lblUsuario"
                                    runat="server" />

                            </strong>

                            <p>

                                <asp:Label ID="lblRol"
                                    runat="server" />

                            </p>

                        </div>

                        <asp:Button ID="btnCerrarSesionSuperior"
                            runat="server"
                            CssClass="boton-cerrar"
                            Text="Cerrar sesión"
                            CausesValidation="false"
                            OnClick="btnCerrarSesion_Click" />

                    </div>

                </header>

                <asp:Label ID="lblAcceso"
                    runat="server"
                    CssClass="aviso-error aviso-acceso"
                    Visible="false" />

                <asp:Panel ID="pnlContenido"
                    runat="server"
                    CssClass="contenido"
                    Visible="false">

                    <div class="encabezado">

                        <div>

                            <p class="subtitulo">ADMINISTRACIÓN</p>

                            <h1>Clientes</h1>

                            <p class="descripcion">
                                Gestiona los registros de clientes.
                            </p>

                        </div>

                        <asp:Button ID="btnNuevoCliente"
                            runat="server"
                            CssClass="boton-azul boton-nuevo"
                            Text="+ Nuevo cliente"
                            CausesValidation="false"
                            OnClick="btnNuevoCliente_Click" />

                    </div>

                    <asp:Label ID="lblAviso"
                        runat="server"
                        Visible="false" />

                    <div class="panel-clientes">

                        <asp:Panel ID="pnlBusqueda"
                            runat="server"
                            CssClass="barra-busqueda"
                            DefaultButton="btnBuscar">

                            <div class="buscador">

                                <svg viewBox="0 0 24 24">

                                    <circle cx="10" cy="10" r="7" />

                                    <path d="M15 15l6 6" />

                                </svg>

                                <asp:TextBox ID="txtBuscar"
                                    runat="server"
                                    CssClass="entrada-buscar"
                                    MaxLength="100"
                                    placeholder="Buscar cliente..." />

                            </div>

                            <asp:Button ID="btnBuscar"
                                runat="server"
                                Text="Buscar"
                                CssClass="boton-buscar"
                                CausesValidation="false"
                                OnClick="btnBuscar_Click" />

                            <asp:Button ID="btnLimpiar"
                                runat="server"
                                Text="Limpiar"
                                CssClass="boton-limpiar"
                                CausesValidation="false"
                                OnClick="btnLimpiar_Click" />

                            <asp:Label ID="lblTotal"
                                runat="server"
                                CssClass="total-registros"
                                Text="0 registros" />

                        </asp:Panel>

                        <div class="contenedor-tabla">

                            <asp:GridView ID="gvClientes"
                                runat="server"
                                CssClass="tabla-clientes"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                ShowHeaderWhenEmpty="true"
                                DataKeyNames="IdCliente"
                                OnRowCommand="gvClientes_RowCommand">

                                <Columns>

                                    <asp:BoundField
                                        DataField="IdCliente"
                                        HeaderText="ID">

                                        <HeaderStyle Width="6%" />

                                    </asp:BoundField>

                                    <asp:BoundField
                                        DataField="Nombre"
                                        HeaderText="NOMBRE">

                                        <HeaderStyle Width="17%" />

                                        <ItemStyle CssClass="nombre-cliente" />

                                    </asp:BoundField>

                                    <asp:BoundField
                                        DataField="CI"
                                        HeaderText="CI">

                                        <HeaderStyle Width="15%" />

                                    </asp:BoundField>

                                    <asp:BoundField
                                        DataField="Correo"
                                        HeaderText="CORREO"
                                        NullDisplayText="—">

                                        <HeaderStyle Width="22%" />

                                    </asp:BoundField>

                                    <asp:BoundField
                                        DataField="Telefono"
                                        HeaderText="TELÉFONO"
                                        NullDisplayText="—">

                                        <HeaderStyle Width="14%" />

                                    </asp:BoundField>

                                    <asp:TemplateField HeaderText="ESTADO">

                                        <HeaderStyle Width="13%" />

                                        <ItemTemplate>

                                            <span class='<%# Eval("ClaseEstado") %>'>

                                                <%#: Eval("TextoEstado") %>

                                            </span>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ACCIONES">

                                        <HeaderStyle Width="13%" />

                                        <ItemTemplate>

                                            <div class="acciones-cliente">

                                                <asp:Button ID="btnEditar"
                                                    runat="server"
                                                    Text=""
                                                    CssClass="boton-editar"
                                                    ToolTip="Editar cliente"
                                                    CommandName="EditarCliente"
                                                    CommandArgument='<%# Eval("IdCliente") %>'
                                                    CausesValidation="false" />

                                                <asp:Button ID="btnEstado"
                                                    runat="server"
                                                    Text=""
                                                    CssClass="boton-estado"
                                                    ToolTip='<%# Eval("AccionEstado") %>'
                                                    CommandName="CambiarEstado"
                                                    CommandArgument='<%# Eval("IdCliente") %>'
                                                    CausesValidation="false" />

                                            </div>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                                <EmptyDataTemplate>

                                    <div class="tabla-vacia">

                                        <svg viewBox="0 0 24 24">

                                            <circle cx="12" cy="7" r="4" />

                                            <path d="M4 22v-3a8 8 0 0 1 16 0v3" />

                                        </svg>

                                        <strong>No se encontraron clientes</strong>

                                        <p>
                                            Los clientes registrados aparecerán aquí.
                                        </p>

                                    </div>

                                </EmptyDataTemplate>

                            </asp:GridView>

                        </div>

                    </div>

                </asp:Panel>

            </main>

        </div>

        <asp:Panel ID="pnlCliente"
            runat="server"
            CssClass="modal-fondo"
            Visible="false">

            <div class="modal-cliente">

                <div class="modal-encabezado">

                    <div>

                        <p class="modal-subtitulo">TECNOPHONE</p>

                        <h2>

                            <asp:Label ID="lblTituloModal"
                                runat="server"
                                Text="Nuevo cliente" />

                        </h2>

                    </div>

                    <asp:Button ID="btnCerrarModal"
                        runat="server"
                        CssClass="cerrar-modal"
                        Text="×"
                        ToolTip="Cerrar"
                        CausesValidation="false"
                        OnClick="btnCancelar_Click" />

                </div>

                <asp:HiddenField ID="hfIdCliente"
                    runat="server" />

                <div class="campos-cliente">

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtNombre"
                            Text="Nombre *" />

                        <asp:TextBox ID="txtNombre"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="100" />

                    </div>

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtCI"
                            Text="CI *" />

                        <asp:TextBox ID="txtCI"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="20" />

                    </div>

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtCorreo"
                            Text="Correo" />

                        <asp:TextBox ID="txtCorreo"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="100" />

                    </div>

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtTelefono"
                            Text="Teléfono" />

                        <asp:TextBox ID="txtTelefono"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="20" />

                    </div>

                </div>

                <asp:Label ID="lblError"
                    runat="server"
                    CssClass="mensaje-error"
                    Visible="false" />

                <div class="modal-botones">

                    <asp:Button ID="btnCancelar"
                        runat="server"
                        Text="Cancelar"
                        CssClass="boton-blanco"
                        CausesValidation="false"
                        OnClick="btnCancelar_Click" />

                    <asp:Button ID="btnGuardar"
                        runat="server"
                        Text="Guardar"
                        CssClass="boton-azul"
                        CausesValidation="false"
                        OnClick="btnGuardar_Click" />

                </div>

            </div>

        </asp:Panel>

        <asp:Panel ID="pnlEstado"
            runat="server"
            CssClass="modal-fondo"
            Visible="false">

            <div class="modal-estado">

                <div class="modal-encabezado">

                    <div>

                        <p class="modal-subtitulo">TECNOPHONE</p>

                        <h2>

                            <asp:Label ID="lblTituloEstado"
                                runat="server" />

                        </h2>

                    </div>

                    <asp:Button ID="btnCerrarEstado"
                        runat="server"
                        CssClass="cerrar-modal"
                        Text="×"
                        CausesValidation="false"
                        OnClick="btnCancelar_Click" />

                </div>

                <asp:HiddenField ID="hfIdEstado"
                    runat="server" />

                <asp:HiddenField ID="hfNuevoEstado"
                    runat="server" />

                <div class="confirmacion-estado">

                    <asp:Label ID="lblConfirmacion"
                        runat="server" />

                </div>

                <asp:Label ID="lblErrorEstado"
                    runat="server"
                    CssClass="mensaje-error"
                    Visible="false" />

                <div class="modal-botones">

                    <asp:Button ID="btnCancelarEstado"
                        runat="server"
                        CssClass="boton-blanco"
                        Text="Cancelar"
                        CausesValidation="false"
                        OnClick="btnCancelar_Click" />

                    <asp:Button ID="btnConfirmarEstado"
                        runat="server"
                        CssClass="boton-azul"
                        Text="Confirmar"
                        CausesValidation="false"
                        OnClick="btnConfirmarEstado_Click" />

                </div>

            </div>

        </asp:Panel>

    </form>

</body>

</html>