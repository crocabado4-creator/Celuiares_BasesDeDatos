<%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Usuarios.aspx.cs" Inherits="Sistema_Tienda_Celulares.Usuarios" %>

<!DOCTYPE html>
<html lang="es">

<head runat="server">

    <meta charset="utf-8" />

    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Usuarios - TecnoPhone</title>

    <link href="Content/Productos.css" rel="stylesheet" />
    <link href="Content/Usuarios.css" rel="stylesheet" />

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

                        <p>Cochabamba, Bolivia</p>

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

                    <a href="Categorias.aspx" class="boton-menu">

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

                    <a href="Usuarios.aspx" class="boton-menu activo">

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

                            <asp:Label ID="lblInicialMenu"
                                runat="server" />

                        </div>

                        <div class="datos-usuario">

                            <strong class="nombre-usuario">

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

                <div class="barra-superior">

                    <div class="pagina-actual">

                        <strong>TECNOPHONE</strong>

                        <p>Usuarios</p>

                    </div>

                    <div class="usuario-superior">

                        <div class="avatar">

                            <asp:Label ID="lblInicial"
                                runat="server" />

                        </div>

                        <div class="datos-usuario">

                            <strong class="nombre-usuario">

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
                            Text="Cerrar sesión"
                            CssClass="boton-cerrar"
                            CausesValidation="false"
                            OnClick="btnCerrarSesion_Click" />

                    </div>

                </div>

                <div class="contenido">

                    <div class="encabezado">

                        <div>

                            <p class="subtitulo">ADMINISTRACIÓN</p>

                            <h1>Usuarios</h1>

                            <p class="descripcion">

                                Gestiona los registros de usuarios.

                            </p>

                        </div>

                        <div class="acciones">

                            <button id="btnNuevo"
                                runat="server"
                                type="submit"
                                class="boton-nuevo-usuario"
                                onserverclick="btnNuevo_Click">

                                <svg viewBox="0 0 24 24">
                                    <path d="M12 5v14 M5 12h14" />
                                </svg>

                                Nuevo usuario

                            </button>

                        </div>

                    </div>

                    <asp:Label ID="lblAviso"
                        runat="server"
                        Visible="false"
                        ForeColor="#334155" />

                    <asp:Label ID="lblError"
                        runat="server"
                        Visible="false"
                        ForeColor="#dc2626" />

                    <asp:HiddenField ID="hfIdUsuario"
                        runat="server" />

                    <div class="panel-usuarios">

                        <div class="barra-busqueda-usuarios">

                            <div class="buscador buscador-usuarios">

                                <svg class="icono-buscar"
                                    viewBox="0 0 24 24">

                                    <circle cx="10" cy="10" r="7" />

                                    <path d="M15 15l6 6" />

                                </svg>

                                <asp:TextBox ID="txtBuscarUsuario"
                                    runat="server"
                                    CssClass="entrada-buscar"
                                    placeholder="Buscar usuario..."
                                    MaxLength="100" />

                            </div>

                            <button id="btnBuscar"
                                runat="server"
                                type="submit"
                                class="boton-buscar-usuario"
                                onserverclick="btnBuscar_Click">

                                <svg viewBox="0 0 24 24">
                                    <circle cx="10" cy="10" r="7" />
                                    <path d="M15 15l6 6" />
                                </svg>

                                Buscar

                            </button>

                            <button id="btnLimpiar"
                                runat="server"
                                type="submit"
                                class="boton-limpiar-usuario"
                                onserverclick="btnLimpiar_Click">

                                <svg viewBox="0 0 24 24">
                                    <path d="M3 4v6h6 M3 10a9 9 0 1 1 2 8" />
                                </svg>

                                Limpiar

                            </button>

                            <asp:Label ID="lblTotal"
                                runat="server"
                                CssClass="total-registros" />

                        </div>

                        <div class="contenedor-usuarios">

                            <asp:GridView ID="gvUsuarios"
                                runat="server"
                                CssClass="tabla-usuarios"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                ShowHeaderWhenEmpty="true"
                                DataKeyNames="IdUsuario"
                                OnRowCommand="gvUsuarios_RowCommand">

                                <Columns>

                                    <asp:BoundField DataField="IdUsuario"
                                        HeaderText="ID">

                                        <HeaderStyle CssClass="columna-id" />

                                    </asp:BoundField>

                                    <asp:BoundField DataField="Nombre"
                                        HeaderText="NOMBRE">

                                        <HeaderStyle CssClass="columna-nombre" />

                                        <ItemStyle CssClass="nombre-tabla-usuario" />

                                    </asp:BoundField>

                                    <asp:BoundField DataField="Correo"
                                        HeaderText="CORREO">

                                        <HeaderStyle CssClass="columna-correo" />

                                    </asp:BoundField>

                                    <asp:BoundField DataField="NombreUsuario"
                                        HeaderText="USUARIO">

                                        <HeaderStyle CssClass="columna-usuario" />

                                    </asp:BoundField>

                                    <asp:BoundField DataField="Telefono"
                                        HeaderText="TELÉFONO"
                                        NullDisplayText="—">

                                        <HeaderStyle CssClass="columna-telefono" />

                                    </asp:BoundField>

                                    <asp:BoundField DataField="Rol"
                                        HeaderText="ROL">

                                        <HeaderStyle CssClass="columna-rol" />

                                    </asp:BoundField>

                                    <asp:TemplateField HeaderText="ESTADO">

                                        <HeaderStyle CssClass="columna-estado" />

                                        <ItemTemplate>

                                            <span class='<%# Convert.ToBoolean(Eval("Estado")) ? "estado-usuario usuario-activo" : "estado-usuario usuario-inactivo" %>'>

                                                <%# Convert.ToBoolean(Eval("Estado")) ? "Activo" : "Inactivo" %>

                                            </span>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ACCIONES">

                                        <HeaderStyle CssClass="columna-acciones" />

                                        <ItemTemplate>

                                            <div class="acciones-usuario">

                                                <asp:LinkButton ID="btnEditar"
                                                    runat="server"
                                                    CssClass="boton-accion-usuario boton-editar-usuario"
                                                    CommandName="EditarUsuario"
                                                    CommandArgument='<%# Eval("IdUsuario") %>'
                                                    CausesValidation="false"
                                                    ToolTip="Editar usuario">

                                                    <svg viewBox="0 0 24 24">
                                                        <path d="M4 16l12-12 4 4L8 20H4Z M14 6l4 4" />
                                                    </svg>

                                                </asp:LinkButton>

                                                <asp:LinkButton ID="btnContrasena"
                                                    runat="server"
                                                    CssClass="boton-accion-usuario boton-contrasena-usuario"
                                                    CommandName="CambiarContrasena"
                                                    CommandArgument='<%# Eval("IdUsuario") %>'
                                                    CausesValidation="false"
                                                    ToolTip="Cambiar contraseña">

                                                    <svg viewBox="0 0 24 24">
                                                        <rect x="5" y="10" width="14" height="11" rx="2" />
                                                        <path d="M8 10V7a4 4 0 0 1 8 0v3 M12 14v3" />
                                                    </svg>

                                                </asp:LinkButton>

                                                <asp:LinkButton ID="btnEstado"
                                                    runat="server"
                                                    CssClass='<%# Convert.ToBoolean(Eval("Estado")) ? "boton-accion-usuario boton-desactivar-usuario" : "boton-accion-usuario boton-activar-usuario" %>'
                                                    CommandName="CambiarEstado"
                                                    CommandArgument='<%# Eval("IdUsuario") %>'
                                                    CausesValidation="false"
                                                    ToolTip='<%# Convert.ToBoolean(Eval("Estado")) ? "Desactivar usuario" : "Activar usuario" %>'>

                                                    <svg viewBox="0 0 24 24">
                                                        <path d="M3 6h18 M9 6V3h6v3 M5 6l1 15h12l1-15 M10 10v7 M14 10v7" />
                                                    </svg>

                                                </asp:LinkButton>

                                            </div>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                                <EmptyDataTemplate>

                                    No hay usuarios registrados.

                                </EmptyDataTemplate>

                                <EmptyDataRowStyle CssClass="sin-usuarios" />

                            </asp:GridView>

                        </div>

                    </div>

                </div>

            </main>

        </div>

        <asp:Panel ID="pnlNuevoUsuario"
            runat="server"
            CssClass="modal-fondo modal-nuevo-usuario"
            Style="display:flex;"
            Visible="false">

            <div class="modal-usuario modal-registro">

                <div class="encabezado-registro">

                    <div>

                        <h2>Nuevo usuario</h2>

                        <p>Registrar una nueva cuenta en TecnoPhone.</p>

                    </div>

                    <div class="icono-nuevo-usuario">

                        <svg viewBox="0 0 24 24">
                            <circle cx="9" cy="7" r="4" />
                            <path d="M2 21v-3a7 7 0 0 1 14 0v3 M19 8v6 M16 11h6" />
                        </svg>

                    </div>

                </div>

                <div class="campos-usuario">

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtNombre"
                            Text="Nombre completo" />

                        <asp:TextBox ID="txtNombre"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="100" />

                    </div>

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtUsuario"
                            Text="Nombre de usuario" />

                        <asp:TextBox ID="txtUsuario"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="50" />

                    </div>

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtCorreo"
                            Text="Correo electrónico" />

                        <asp:TextBox ID="txtCorreo"
                            runat="server"
                            CssClass="entrada"
                            TextMode="Email"
                            MaxLength="100" />

                    </div>

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtTelefono"
                            Text="Teléfono" />

                        <asp:TextBox ID="txtTelefono"
                            runat="server"
                            CssClass="entrada"
                            TextMode="Phone"
                            MaxLength="20" />

                    </div>

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtContrasena"
                            Text="Contraseña" />

                        <div class="contenedor-contrasena">

                            <input type="checkbox"
                                id="verContrasena"
                                class="control-ver-contrasena"
                                aria-label="Mostrar contraseña"
                                autocomplete="off" />

                            <asp:TextBox ID="txtContrasena"
                                runat="server"
                                CssClass="entrada entrada-contrasena"
                                TextMode="SingleLine"
                                EnableViewState="false"
                                autocomplete="new-password"
                                spellcheck="false"
                                MaxLength="256" />

                            <label for="verContrasena"
                                class="boton-ver-contrasena"
                                title="Mostrar u ocultar contraseña">

                                <svg class="ojo-abierto"
                                    viewBox="0 0 24 24">

                                    <path d="M2 12s4-7 10-7 10 7 10 7-4 7-10 7-10-7-10-7Z" />

                                    <circle cx="12" cy="12" r="3" />

                                </svg>

                                <svg class="ojo-cerrado"
                                    viewBox="0 0 24 24">

                                    <path d="M3 3l18 18 M10.5 10.5a2 2 0 0 0 3 3 M9 5.5A11 11 0 0 1 12 5c6 0 10 7 10 7a17 17 0 0 1-3 4 M6 6C3.5 8.5 2 12 2 12s4 7 10 7a11 11 0 0 0 5-1.3" />

                                </svg>

                            </label>

                        </div>

                    </div>

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtConfirmarContrasena"
                            Text="Confirmar contraseña" />

                        <div class="contenedor-contrasena">

                            <input type="checkbox"
                                id="verConfirmarContrasena"
                                class="control-ver-contrasena"
                                aria-label="Mostrar confirmación de contraseña"
                                autocomplete="off" />

                            <asp:TextBox ID="txtConfirmarContrasena"
                                runat="server"
                                CssClass="entrada entrada-contrasena"
                                TextMode="SingleLine"
                                EnableViewState="false"
                                autocomplete="new-password"
                                spellcheck="false"
                                MaxLength="256" />

                            <label for="verConfirmarContrasena"
                                class="boton-ver-contrasena"
                                title="Mostrar u ocultar contraseña">

                                <svg class="ojo-abierto"
                                    viewBox="0 0 24 24">

                                    <path d="M2 12s4-7 10-7 10 7 10 7-4 7-10 7-10-7-10-7Z" />

                                    <circle cx="12" cy="12" r="3" />

                                </svg>

                                <svg class="ojo-cerrado"
                                    viewBox="0 0 24 24">

                                    <path d="M3 3l18 18 M10.5 10.5a2 2 0 0 0 3 3 M9 5.5A11 11 0 0 1 12 5c6 0 10 7 10 7a17 17 0 0 1-3 4 M6 6C3.5 8.5 2 12 2 12s4 7 10 7a11 11 0 0 0 5-1.3" />

                                </svg>

                            </label>

                        </div>

                    </div>

                    <div class="campo campo-completo">

                        <asp:Label runat="server"
                            AssociatedControlID="ddlRol"
                            Text="Rol del usuario" />

                        <asp:DropDownList ID="ddlRol"
                            runat="server"
                            CssClass="entrada" />

                    </div>

                    <div class="campo-completo estado-nuevo-usuario">

                        <asp:CheckBox ID="chkUsuarioActivo"
                            runat="server"
                            Checked="true"
                            Text="Usuario activo" />

                    </div>

                </div>

                <div style="margin-top:15px;">

                    <asp:Label ID="lblErrorNuevo"
                        runat="server"
                        ForeColor="#dc2626" />

                </div>

                <div class="modal-botones">

                    <asp:Button ID="btnCancelarNuevo"
                        runat="server"
                        CssClass="boton-blanco"
                        Text="Cancelar"
                        CausesValidation="false"
                        formnovalidate="formnovalidate"
                        OnClick="btnCancelar_Click" />

                    <asp:Button ID="btnGuardarUsuario"
                        runat="server"
                        CssClass="boton-azul"
                        Text="Guardar usuario"
                        OnClick="btnGuardarUsuario_Click" />

                </div>

            </div>

        </asp:Panel>

        <asp:Panel ID="pnlEditarUsuario"
            runat="server"
            CssClass="modal-fondo modal-editar-usuario"
            Style="display:flex;"
            Visible="false">

            <div class="modal-usuario modal-edicion">

                <div class="modal-encabezado">

                    <div>

                        <p class="modal-subtitulo">TECNOPHONE</p>

                        <h2>Editar usuario</h2>

                    </div>

                    <button id="btnCerrarEditar"
                        runat="server"
                        type="submit"
                        class="cerrar-modal"
                        formnovalidate="formnovalidate"
                        onserverclick="btnCerrarModal_Click">

                        <svg viewBox="0 0 24 24">
                            <path d="M6 6l12 12 M18 6L6 18" />
                        </svg>

                    </button>

                </div>

                <div class="campos-usuario">

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtEditarNombre"
                            Text="Nombre *" />

                        <asp:TextBox ID="txtEditarNombre"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="100" />

                    </div>

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtEditarCorreo"
                            Text="Correo *" />

                        <asp:TextBox ID="txtEditarCorreo"
                            runat="server"
                            CssClass="entrada"
                            TextMode="Email"
                            MaxLength="100" />

                    </div>

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtEditarTelefono"
                            Text="Teléfono" />

                        <asp:TextBox ID="txtEditarTelefono"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="20" />

                    </div>

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="txtEditarUsuario"
                            Text="Nombre de usuario" />

                        <asp:TextBox ID="txtEditarUsuario"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="50" />

                    </div>

                    <div class="campo">

                        <asp:Label runat="server"
                            AssociatedControlID="ddlEditarRol"
                            Text="Rol" />

                        <asp:DropDownList ID="ddlEditarRol"
                            runat="server"
                            CssClass="entrada" />

                    </div>

                </div>

                <div style="margin-top:15px;">

                    <asp:Label ID="lblErrorEditar"
                        runat="server"
                        ForeColor="#dc2626" />

                </div>

                <div class="modal-botones">

                    <asp:Button ID="btnCancelarEditar"
                        runat="server"
                        Text="Cancelar"
                        CssClass="boton-blanco"
                        CausesValidation="false"
                        formnovalidate="formnovalidate"
                        OnClick="btnCancelar_Click" />

                    <asp:Button ID="btnGuardarEdicion"
                        runat="server"
                        Text="Guardar"
                        CssClass="boton-azul"
                        OnClick="btnGuardarEdicion_Click" />

                </div>

            </div>

        </asp:Panel>

        <asp:Panel ID="pnlContrasena"
            runat="server"
            CssClass="modal-fondo modal-contrasena-usuario"
            Style="display:flex;"
            Visible="false">

            <div class="modal-usuario modal-contrasena">

                <div class="modal-encabezado">

                    <div>

                        <p class="modal-subtitulo">TECNOPHONE</p>

                        <h2>Cambiar contraseña</h2>

                    </div>

                    <button id="btnCerrarContrasena"
                        runat="server"
                        type="submit"
                        class="cerrar-modal"
                        formnovalidate="formnovalidate"
                        onserverclick="btnCerrarModal_Click">

                        <svg viewBox="0 0 24 24">
                            <path d="M6 6l12 12 M18 6L6 18" />
                        </svg>

                    </button>

                </div>

                <p class="descripcion-modal">

                    Establece una nueva contraseña para el usuario.

                </p>

                <div class="campo campo-contrasena">

                    <asp:Label runat="server"
                        AssociatedControlID="txtNuevaContrasena"
                        Text="Nueva contraseña" />

                    <div class="contenedor-contrasena">

                        <input type="checkbox"
                            id="verNuevaContrasena"
                            class="control-ver-contrasena"
                            aria-label="Mostrar nueva contraseña"
                            autocomplete="off" />

                        <asp:TextBox ID="txtNuevaContrasena"
                            runat="server"
                            CssClass="entrada entrada-contrasena"
                            TextMode="SingleLine"
                            EnableViewState="false"
                            autocomplete="new-password"
                            spellcheck="false"
                            MaxLength="256" />

                        <label for="verNuevaContrasena"
                            class="boton-ver-contrasena"
                            title="Mostrar u ocultar contraseña">

                            <svg class="ojo-abierto"
                                viewBox="0 0 24 24">

                                <path d="M2 12s4-7 10-7 10 7 10 7-4 7-10 7-10-7-10-7Z" />

                                <circle cx="12" cy="12" r="3" />

                            </svg>

                            <svg class="ojo-cerrado"
                                viewBox="0 0 24 24">

                                <path d="M3 3l18 18 M10.5 10.5a2 2 0 0 0 3 3 M9 5.5A11 11 0 0 1 12 5c6 0 10 7 10 7a17 17 0 0 1-3 4 M6 6C3.5 8.5 2 12 2 12s4 7 10 7a11 11 0 0 0 5-1.3" />

                            </svg>

                        </label>

                    </div>

                </div>

                <div class="campo campo-contrasena">

                    <asp:Label runat="server"
                        AssociatedControlID="txtConfirmarNueva"
                        Text="Confirmar contraseña" />

                    <div class="contenedor-contrasena">

                        <input type="checkbox"
                            id="verConfirmarNueva"
                            class="control-ver-contrasena"
                            aria-label="Mostrar confirmación de nueva contraseña"
                            autocomplete="off" />

                        <asp:TextBox ID="txtConfirmarNueva"
                            runat="server"
                            CssClass="entrada entrada-contrasena"
                            TextMode="SingleLine"
                            EnableViewState="false"
                            autocomplete="new-password"
                            spellcheck="false"
                            MaxLength="256" />

                        <label for="verConfirmarNueva"
                            class="boton-ver-contrasena"
                            title="Mostrar u ocultar contraseña">

                            <svg class="ojo-abierto"
                                viewBox="0 0 24 24">

                                <path d="M2 12s4-7 10-7 10 7 10 7-4 7-10 7-10-7-10-7Z" />

                                <circle cx="12" cy="12" r="3" />

                            </svg>

                            <svg class="ojo-cerrado"
                                viewBox="0 0 24 24">

                                <path d="M3 3l18 18 M10.5 10.5a2 2 0 0 0 3 3 M9 5.5A11 11 0 0 1 12 5c6 0 10 7 10 7a17 17 0 0 1-3 4 M6 6C3.5 8.5 2 12 2 12s4 7 10 7a11 11 0 0 0 5-1.3" />

                            </svg>

                        </label>

                    </div>

                </div>

                <div class="requisitos-contrasena">

                    <strong>Requisitos de la contraseña:</strong>

                    <ul>

                        <li>Mínimo 8 caracteres.</li>

                        <li>Una letra mayúscula.</li>

                        <li>Una letra minúscula.</li>

                        <li>Un número.</li>

                        <li>Un carácter especial.</li>

                    </ul>

                </div>

                <div style="margin-top:15px;">

                    <asp:Label ID="lblErrorContrasena"
                        runat="server"
                        ForeColor="#dc2626" />

                </div>

                <div class="modal-botones">

                    <asp:Button ID="btnCancelarContrasena"
                        runat="server"
                        Text="Cancelar"
                        CssClass="boton-blanco"
                        CausesValidation="false"
                        OnClick="btnCancelar_Click" />

                    <asp:Button ID="btnCambiarContrasena"
                        runat="server"
                        Text="Cambiar contraseña"
                        CssClass="boton-azul"
                        OnClick="btnCambiarContrasena_Click" />

                </div>

            </div>

        </asp:Panel>

        <asp:Panel ID="pnlEstadoUsuario"
            runat="server"
            CssClass="modal-fondo modal-estado-usuario"
            Style="display:flex;"
            Visible="false">

            <div class="modal-usuario modal-estado">

                <div class="modal-encabezado">

                    <div>

                        <p class="modal-subtitulo">TECNOPHONE</p>

                        <h2>Cambiar estado del usuario</h2>

                    </div>

                    <button id="btnCerrarEstado"
                        runat="server"
                        type="submit"
                        class="cerrar-modal"
                        onserverclick="btnCerrarModal_Click">

                        <svg viewBox="0 0 24 24">
                            <path d="M6 6l12 12 M18 6L6 18" />
                        </svg>

                    </button>

                </div>

                <p class="descripcion-modal">

                    Selecciona el estado del usuario.

                </p>

                <div class="campo">

                    <asp:Label runat="server"
                        AssociatedControlID="ddlEstadoUsuario"
                        Text="Estado" />

                    <asp:DropDownList ID="ddlEstadoUsuario"
                        runat="server"
                        CssClass="entrada">

                        <asp:ListItem Value="1">Activo</asp:ListItem>

                        <asp:ListItem Value="0">Inactivo</asp:ListItem>

                    </asp:DropDownList>

                </div>

                <div class="aviso-estado">

                    Al desactivar un usuario se restringirá su acceso
                    al sistema, pero se conservarán sus datos y registros.

                </div>

                <div style="margin-top:15px;">

                    <asp:Label ID="lblErrorEstado"
                        runat="server"
                        ForeColor="#dc2626" />

                </div>

                <div class="modal-botones">

                    <asp:Button ID="btnCancelarEstado"
                        runat="server"
                        Text="Cancelar"
                        CssClass="boton-blanco"
                        CausesValidation="false"
                        OnClick="btnCancelar_Click" />

                    <asp:Button ID="btnConfirmarEstado"
                        runat="server"
                        Text="Confirmar"
                        CssClass="boton-azul"
                        OnClick="btnConfirmarEstado_Click" />

                </div>

            </div>

        </asp:Panel>

    </form>

</body>

</html>