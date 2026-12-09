<%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Productos.aspx.cs" Inherits="Sistema_Tienda_Celulares.Productos" %>

<!DOCTYPE html>
<html lang="es">

<head runat="server">
    <meta charset="utf-8" />

    <meta name="viewport"
        content="width=device-width, initial-scale=1.0" />

    <title>Productos - TecnoPhone</title>

    <link href="Content/Productos.css?v=150"
        rel="stylesheet" />
</head>

<body>

    <form id="form1"
        runat="server"
        enctype="multipart/form-data">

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

                    <div>

                        <strong>Sucursal Central</strong>

                        <p>La Paz, Bolivia</p>

                    </div>

                </div>

                <nav class="menu">

                    <a runat="server"
                        href="~/Menu_Principal.aspx"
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
                        href="~/Productos.aspx"
                        class="boton-menu activo">

                        <svg viewBox="0 0 24 24">
                            <rect x="6" y="2" width="12" height="20" rx="2" />
                            <path d="M11 18h2" />
                        </svg>

                        Productos

                    </a>

                    <a runat="server"
                        href="~/Marcas.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <path d="M3 3h9l9 9-9 9-9-9Z" />
                            <circle cx="7" cy="7" r="1" />
                        </svg>

                        Marcas

                    </a>

                    <a runat="server"
                        href="~/Categorias.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <rect x="3" y="3" width="7" height="7" rx="1" />
                            <rect x="14" y="3" width="7" height="7" rx="1" />
                            <rect x="3" y="14" width="7" height="7" rx="1" />
                            <rect x="14" y="14" width="7" height="7" rx="1" />
                        </svg>

                        Categorías

                    </a>

                    <a runat="server"
                        href="~/Inventario.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <path d="M3 7l9-5 9 5v10l-9 5-9-5Z" />
                            <path d="M3 7l9 5 9-5M12 12v10" />
                        </svg>

                        Inventario

                    </a>

                    <a runat="server"
                        href="~/Proveedores.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <rect x="2" y="5" width="13" height="13" rx="1" />
                            <path d="M15 9h4l3 4v5h-7" />
                            <circle cx="6" cy="19" r="2" />
                            <circle cx="18" cy="19" r="2" />
                        </svg>

                        Proveedores

                    </a>

                    <a runat="server"
                        href="~/Compras.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <path d="M3 3h2l3 13h11l3-9H6" />
                            <circle cx="9" cy="21" r="1" />
                            <circle cx="18" cy="21" r="1" />
                        </svg>

                        Compras

                    </a>

                    <a runat="server"
                        href="~/Clientes.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <circle cx="9" cy="7" r="4" />
                            <path d="M2 21v-3a7 7 0 0 1 14 0v3" />
                            <path d="M17 3a4 4 0 0 1 0 8M18 14a5 5 0 0 1 4 5v2" />
                        </svg>

                        Clientes

                    </a>

                    <a runat="server"
                        href="~/Ventas.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <path d="M5 3l3 2 4-2 4 2 3-2v18l-3-2-4 2-4-2-3 2Z" />
                            <path d="M9 9h6M9 13h6M9 17h4" />
                        </svg>

                        Ventas

                    </a>

                    <a runat="server"
                        href="~/Pagos.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <rect x="3" y="4" width="18" height="16" rx="2" />
                            <path d="M3 8h18M3 13h5l2 3h4l2-3h5" />
                        </svg>

                        Pagos

                    </a>

                    <a runat="server"
                        href="~/Usuarios.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <circle cx="12" cy="7" r="4" />
                            <path d="M4 22v-3a8 8 0 0 1 16 0v3" />
                        </svg>

                        Usuarios

                    </a>

                    <a runat="server"
                        href="~/Reportes.aspx"
                        class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <path d="M3 3v18h18M7 16v-5M12 16V7M17 16V4" />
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

                            <strong>

                                <asp:Label ID="lblUsuarioMenu"
                                    runat="server" />

                            </strong>

                            <p>Administrador</p>

                        </div>

                    </div>

                </div>

            </aside>

            <main class="principal">

                <header class="barra-superior">

                    <div class="pagina-actual">

                        <strong>TECNOPHONE</strong>

                        <p>Productos</p>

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

                            <p>Administrador</p>

                        </div>

                        <asp:Button ID="btnCerrarSesionSuperior"
                            runat="server"
                            Text="Cerrar sesión"
                            CssClass="boton-cerrar"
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

                            <p class="subtitulo">CATÁLOGO</p>

                            <h1>Productos</h1>

                            <p class="descripcion">
                                Administra celulares, accesorios, precios y disponibilidad.
                            </p>

                        </div>

                        <asp:Button ID="btnNuevoProducto"
                            runat="server"
                            Text="+ Nuevo producto"
                            CssClass="boton-azul"
                            CausesValidation="false"
                            OnClick="btnNuevoProducto_Click" />

                    </div>

                    <asp:Label ID="lblAviso"
                        runat="server"
                        Visible="false" />

                    <div class="panel-productos">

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
                                    placeholder="Buscar producto o código..." />

                            </div>

                            <asp:DropDownList ID="ddlFiltroCategoria"
                                runat="server"
                                CssClass="filtro-categoria" />

                            <asp:Button ID="btnBuscar"
                                runat="server"
                                Text="Buscar"
                                CssClass="boton-blanco"
                                CausesValidation="false"
                                OnClick="btnBuscar_Click" />

                            <asp:Button ID="btnLimpiar"
                                runat="server"
                                Text="Limpiar búsqueda"
                                CssClass="boton-limpiar"
                                CausesValidation="false"
                                OnClick="btnLimpiar_Click" />

                            <asp:Label ID="lblTotal"
                                runat="server"
                                CssClass="total-productos"
                                Text="0 productos" />

                        </asp:Panel>

                        <div class="contenedor-tabla">

                            <asp:GridView ID="gvProductos"
                                runat="server"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                ShowHeaderWhenEmpty="true"
                                DataKeyNames="IdProducto"
                                CssClass="tabla-productos"
                                OnRowCommand="gvProductos_RowCommand">

                                <Columns>

                                    <asp:BoundField
                                        DataField="Codigo"
                                        HeaderText="CÓDIGO" />

                                    <asp:TemplateField HeaderText="NOMBRE">

                                        <ItemTemplate>

                                            <div class="producto-nombre">

                                                <asp:Image ID="imgProducto"
                                                    runat="server"
                                                    CssClass="imagen-producto"
                                                    ImageUrl='<%# Eval("ImagenUrl") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("TieneImagen")) %>'
                                                    AlternateText="Imagen del producto" />

                                                <asp:Panel runat="server"
                                                    CssClass="icono-producto"
                                                    Visible='<%# !Convert.ToBoolean(Eval("TieneImagen")) %>'>

                                                    <svg viewBox="0 0 24 24">
                                                        <rect x="6" y="2" width="12" height="20" rx="2" />
                                                        <path d="M11 18h2" />
                                                    </svg>

                                                </asp:Panel>

                                                <strong>

                                                    <%#: Eval("Nombre") %>

                                                </strong>

                                            </div>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:BoundField
                                        DataField="Marca"
                                        HeaderText="MARCA" />

                                    <asp:BoundField
                                        DataField="Categoria"
                                        HeaderText="CATEGORÍA" />

                                    <asp:BoundField
                                        DataField="Modelo"
                                        HeaderText="MODELO"
                                        NullDisplayText="—" />

                                    <asp:BoundField
                                        DataField="PrecioCompra"
                                        HeaderText="PRECIO COMPRA"
                                        DataFormatString="Bs {0:N2}" />

                                    <asp:BoundField
                                        DataField="PrecioVenta"
                                        HeaderText="PRECIO VENTA"
                                        DataFormatString="Bs {0:N2}">

                                        <ItemStyle CssClass="precio-venta" />

                                    </asp:BoundField>

                                    <asp:TemplateField HeaderText="STOCK">

                                        <ItemTemplate>

                                            <span class='<%# Eval("ClaseStock") %>'>

                                                <%#: Eval("Stock") %>

                                            </span>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:BoundField
                                        DataField="StockMinimo"
                                        HeaderText="STOCK MÍNIMO" />

                                    <asp:TemplateField HeaderText="ESTADO">

                                        <ItemTemplate>

                                            <span class='<%# Eval("ClaseEstado") %>'>

                                                <%#: Eval("TextoEstado") %>

                                            </span>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ACCIONES">

                                        <ItemTemplate>

                                            <div class="acciones-producto">

                                                <asp:Button ID="btnVer"
                                                    runat="server"
                                                    Text=""
                                                    CssClass="boton-ver"
                                                    ToolTip="Ver características"
                                                    CommandName="VerProducto"
                                                    CommandArgument='<%# Eval("IdProducto") %>'
                                                    CausesValidation="false" />

                                                <asp:Button ID="btnEditar"
                                                    runat="server"
                                                    Text=""
                                                    CssClass="boton-editar"
                                                    ToolTip="Editar producto"
                                                    CommandName="EditarProducto"
                                                    CommandArgument='<%# Eval("IdProducto") %>'
                                                    CausesValidation="false" />

                                                <asp:Button ID="btnEstado"
                                                    runat="server"
                                                    Text=""
                                                    CssClass="boton-estado"
                                                    ToolTip='<%# Eval("AccionEstado") %>'
                                                    CommandName="CambiarEstado"
                                                    CommandArgument='<%# Eval("IdProducto") %>'
                                                    CausesValidation="false" />

                                            </div>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                                <EmptyDataTemplate>

                                    <div class="tabla-vacia">

                                        <svg viewBox="0 0 24 24">
                                            <rect x="6" y="2" width="12" height="20" rx="2" />
                                            <path d="M11 18h2" />
                                        </svg>

                                        <strong>No hay productos registrados</strong>

                                        <p>
                                            Los productos registrados aparecerán aquí.
                                        </p>

                                    </div>

                                </EmptyDataTemplate>

                            </asp:GridView>

                        </div>

                    </div>

                </asp:Panel>

            </main>

        </div>

        <asp:Panel ID="pnlProducto"
            runat="server"
            CssClass="modal-fondo"
            Visible="false">

            <div class="modal-producto">

                <div class="modal-encabezado">

                    <div>

                        <p class="modal-subtitulo">TECNOPHONE</p>

                        <h2>

                            <asp:Label ID="lblTituloModal"
                                runat="server"
                                Text="Nuevo producto" />

                        </h2>

                    </div>

                    <asp:Button ID="btnCerrarModal"
                        runat="server"
                        Text="×"
                        CssClass="cerrar-modal"
                        CausesValidation="false"
                        OnClick="btnCancelar_Click" />

                </div>

                <div class="campos-producto">

                    <div class="campo">

                        <label>Código *</label>

                        <asp:TextBox ID="txtCodigo"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="30" />

                    </div>

                    <div class="campo">

                        <label>Nombre *</label>

                        <asp:TextBox ID="txtNombre"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="100" />

                    </div>

                    <div class="campo">

                        <label>Marca *</label>

                        <asp:DropDownList ID="ddlMarca"
                            runat="server"
                            CssClass="entrada" />

                    </div>

                    <div class="campo">

                        <label>Categoría *</label>

                        <asp:DropDownList ID="ddlCategoria"
                            runat="server"
                            CssClass="entrada" />

                    </div>

                    <div class="campo">

                        <label>Modelo</label>

                        <asp:TextBox ID="txtModelo"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="50" />

                    </div>

                    <div class="campo">

                        <label>Precio de compra (Bs) *</label>

                        <asp:TextBox ID="txtPrecioCompra"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="12" />

                    </div>

                    <div class="campo">

                        <label>Precio de venta (Bs) *</label>

                        <asp:TextBox ID="txtPrecioVenta"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="12" />

                    </div>

                    <div class="campo">

                        <label>Stock actual</label>

                        <asp:TextBox ID="txtStock"
                            runat="server"
                            CssClass="entrada stock-lectura"
                            ReadOnly="true"
                            Text="0" />

                    </div>

                    <div class="campo">

                        <label>Stock mínimo *</label>

                        <asp:TextBox ID="txtStockMinimo"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="9" />

                    </div>

                    <div class="campo">

                        <label>Estado</label>

                        <asp:DropDownList ID="ddlEstado"
                            runat="server"
                            CssClass="entrada">

                            <asp:ListItem
                                Text="Activo"
                                Value="1" />

                            <asp:ListItem
                                Text="Inactivo"
                                Value="0" />

                        </asp:DropDownList>

                    </div>

                    <div class="campo campo-completo">

                        <label>Características del producto</label>

                        <asp:TextBox ID="txtCaracteristicas"
                            runat="server"
                            CssClass="entrada caracteristicas"
                            TextMode="MultiLine"
                            Rows="5"
                            MaxLength="2000"
                            placeholder="Escribe las especificaciones y características del producto..." />

                        <small>
                            Máximo 2000 caracteres.
                        </small>

                    </div>

                    <div class="campo campo-completo">

                        <label>Imagen del producto</label>

                        <div class="zona-imagen">

                            <asp:Panel ID="pnlImagenActual"
                                runat="server"
                                CssClass="imagen-actual"
                                Visible="false">

                                <asp:Image ID="imgVistaPrevia"
                                    runat="server"
                                    CssClass="vista-previa"
                                    AlternateText="Imagen actual del producto" />

                                <p>Imagen actual</p>

                                <asp:CheckBox ID="chkQuitarImagen"
                                    runat="server"
                                    Text="Quitar imagen actual" />

                            </asp:Panel>

                            <svg class="icono-subir"
                                viewBox="0 0 24 24">

                                <rect x="3" y="3" width="18" height="18" rx="2" />

                                <circle cx="8" cy="8" r="2" />

                                <path d="M3 17l6-6 4 4 3-3 5 5" />

                            </svg>

                            <strong>Seleccionar imagen</strong>

                            <p>
                                Selecciona una imagen desde los archivos de tu computadora.
                            </p>

                            <asp:FileUpload ID="fuImagen"
                                runat="server"
                                CssClass="archivo-imagen"
                                accept=".jpg,.jpeg,.png" />

                            <small>
                                Formatos JPG, JPEG o PNG. Máximo 2 MB.
                            </small>

                        </div>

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

        <asp:Panel ID="pnlDetalle"
            runat="server"
            CssClass="modal-fondo"
            Visible="false">

            <div class="modal-detalle">

                <div class="modal-encabezado">

                    <div>

                        <p class="modal-subtitulo">TECNOPHONE</p>

                        <h2>Detalle del producto</h2>

                    </div>

                    <asp:Button ID="btnCerrarDetalle"
                        runat="server"
                        Text="×"
                        CssClass="cerrar-modal"
                        CausesValidation="false"
                        OnClick="btnCancelar_Click" />

                </div>

                <asp:Panel ID="pnlFotoDetalle"
                    runat="server"
                    CssClass="foto-detalle"
                    Visible="false">

                    <asp:Image ID="imgDetalle"
                        runat="server"
                        AlternateText="Imagen del producto" />

                </asp:Panel>

                <div class="detalle-producto">

                    <h3>

                        <asp:Label ID="lblNombreDetalle"
                            runat="server" />

                    </h3>

                    <p>

                        <asp:Label ID="lblMarcaDetalle"
                            runat="server" />

                    </p>

                    <strong class="precio-detalle">

                        <asp:Label ID="lblPrecioDetalle"
                            runat="server" />

                    </strong>

                    <div class="detalle-caracteristicas">

                        <strong>Características</strong>

                        <asp:Label ID="lblCaracteristicasDetalle"
                            runat="server"
                            CssClass="texto-caracteristicas" />

                    </div>

                </div>

                <div class="modal-botones">

                    <asp:Button ID="btnAceptarDetalle"
                        runat="server"
                        Text="Cerrar"
                        CssClass="boton-blanco"
                        CausesValidation="false"
                        OnClick="btnCancelar_Click" />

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
                        Text="×"
                        CssClass="cerrar-modal"
                        CausesValidation="false"
                        OnClick="btnCancelar_Click" />

                </div>

                <div class="confirmacion">

                    <asp:Label ID="lblMensajeEstado"
                        runat="server" />

                </div>

                <asp:Label ID="lblErrorEstado"
                    runat="server"
                    CssClass="mensaje-error"
                    Visible="false" />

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
                        CausesValidation="false"
                        OnClick="btnConfirmarEstado_Click" />

                </div>

            </div>

        </asp:Panel>

    </form>

</body>

</html>