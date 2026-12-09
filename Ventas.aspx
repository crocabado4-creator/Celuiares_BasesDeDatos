<%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Ventas.aspx.cs" Inherits="Sistema_Tienda_Celulares.Ventas" %>

<!DOCTYPE html>
<html lang="es">

<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Ventas - TecnoPhone</title>
    <link href="Content/Ventas.css?v=2026" rel="stylesheet" />
</head>

<body>

<form id="form1" runat="server">

    <div class="estructura">

        <aside class="menu-lateral">

            <div class="logo">

                <div class="icono-logo">▯</div>

                <div>
                    <strong>TECNO<span>PHONE</span></strong>
                    <p>VENTAS E INVENTARIO</p>
                </div>

            </div>

            <div class="sucursal">

                <div class="icono-sucursal">⌂</div>

                <div>
                    <strong>Sucursal Central</strong>
                    <p>La Paz, Bolivia</p>
                </div>

            </div>

            <nav class="menu">

                <a href="Menu_Principal.aspx">
                    <span>▦</span> Inicio
                </a>

                <a href="Productos.aspx">
                    <span>▯</span> Productos
                </a>

                <a href="Marcas.aspx">
                    <span>◇</span> Marcas
                </a>

                <a href="Categorias.aspx">
                    <span>▦</span> Categorías
                </a>

                <a href="Inventario.aspx">
                    <span>⬡</span> Inventario
                </a>

                <a href="Proveedores.aspx">
                    <span>▣</span> Proveedores
                </a>

                <a href="Compras.aspx">
                    <span>🛒</span> Compras
                </a>

                <a href="Clientes.aspx">
                    <span>♙</span> Clientes
                </a>

                <a href="Ventas.aspx" class="activo">
                    <span>▤</span> Ventas
                </a>

                <a href="Pagos.aspx">
                    <span>▱</span> Pagos
                </a>

                <a href="Usuarios.aspx">
                    <span>♙</span> Usuarios
                </a>

                <a href="Reportes.aspx">
                    <span>▥</span> Reportes
                </a>

            </nav>

            <div class="menu-inferior">

                <asp:Button ID="btnCerrarSesionMenu"
                    runat="server"
                    Text="Cerrar sesión"
                    CssClass="cerrar-sesion"
                    CausesValidation="false"
                    OnClick="btnCerrarSesion_Click" />

                <div class="usuario">

                    <div class="avatar">
                        <asp:Label ID="lblInicialMenu" runat="server" />
                    </div>

                    <div>
                        <strong>
                            <asp:Label ID="lblUsuarioMenu" runat="server" />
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

                    <p>
                        <asp:Label ID="lblTituloPagina"
                            runat="server"
                            Text="Ventas" />
                    </p>

                </div>

                <div class="usuario-superior">

                    <div class="avatar">
                        <asp:Label ID="lblInicial" runat="server" />
                    </div>

                    <div>

                        <strong>
                            <asp:Label ID="lblUsuario" runat="server" />
                        </strong>

                        <p>Administrador</p>

                    </div>

                    <asp:Button ID="btnCerrarSesionSuperior"
                        runat="server"
                        Text="Cerrar sesión"
                        CssClass="boton-blanco"
                        CausesValidation="false"
                        OnClick="btnCerrarSesion_Click" />

                </div>

            </header>

            <div class="contenido">

                <asp:Label ID="lblAviso"
                    runat="server"
                    Visible="false" />

                <asp:Panel ID="pnlVentas"
                    runat="server"
                    Visible="false">

                    <div class="encabezado">

                        <div>

                            <p class="subtitulo">VENTAS</p>

                            <h1>Ventas</h1>

                            <p class="descripcion">
                                Registra, confirma y consulta las ventas realizadas.
                            </p>

                        </div>

                        <asp:Button ID="btnNuevaVenta"
                            runat="server"
                            Text="+ Nueva venta"
                            CssClass="boton-azul"
                            OnClick="btnNuevaVenta_Click" />

                    </div>

                    <div class="panel-tabla">

                        <asp:Panel ID="pnlBusquedaVentas"
                            runat="server"
                            CssClass="barra-busqueda"
                            DefaultButton="btnBuscarVentas">

                            <asp:TextBox ID="txtBuscarVenta"
                                runat="server"
                                CssClass="entrada-buscar"
                                MaxLength="100"
                                placeholder="Buscar venta o cliente..." />

                            <asp:TextBox ID="txtFecha"
                                runat="server"
                                TextMode="Date"
                                CssClass="entrada-fecha" />

                            <asp:Button ID="btnBuscarVentas"
                                runat="server"
                                Text="Buscar"
                                CssClass="boton-blanco"
                                OnClick="btnBuscarVentas_Click" />

                            <asp:Button ID="btnLimpiarVentas"
                                runat="server"
                                Text="Limpiar"
                                CssClass="boton-transparente"
                                OnClick="btnLimpiarVentas_Click" />

                            <asp:Label ID="lblTotalVentas"
                                runat="server"
                                CssClass="total-registros" />

                        </asp:Panel>

                        <div class="contenedor-tabla">

                            <asp:GridView ID="gvVentas"
                                runat="server"
                                AutoGenerateColumns="false"
                                ShowHeaderWhenEmpty="true"
                                GridLines="None"
                                CssClass="tabla"
                                OnRowCommand="gvVentas_RowCommand">

                                <Columns>

                                    <asp:BoundField
                                        DataField="NumeroVenta"
                                        HeaderText="N.° VENTA" />

                                    <asp:BoundField
                                        DataField="Cliente"
                                        HeaderText="CLIENTE" />

                                    <asp:BoundField
                                        DataField="Vendedor"
                                        HeaderText="USUARIO" />

                                    <asp:BoundField
                                        DataField="FechaVenta"
                                        HeaderText="FECHA"
                                        DataFormatString="{0:dd MMM, HH:mm}" />

                                    <asp:BoundField
                                        DataField="Subtotal"
                                        HeaderText="SUBTOTAL"
                                        DataFormatString="Bs {0:N2}" />

                                    <asp:BoundField
                                        DataField="Descuento"
                                        HeaderText="DESCUENTO"
                                        DataFormatString="Bs {0:N2}" />

                                    <asp:BoundField
                                        DataField="Total"
                                        HeaderText="TOTAL"
                                        DataFormatString="Bs {0:N2}" />

                                    <asp:TemplateField HeaderText="ESTADO">

                                        <ItemTemplate>

                                            <span class='<%# Eval("ClaseEstado") %>'>
                                                <%#: Eval("Estado") %>
                                            </span>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ACCIONES">

                                        <ItemTemplate>

                                            <div class="acciones">

                                                <asp:LinkButton
                                                    runat="server"
                                                    CssClass="boton-accion"
                                                    ToolTip="Ver detalle de venta"
                                                    CommandName="VerVenta"
                                                    CausesValidation="false"
                                                    CommandArgument='<%# Eval("IdVenta") %>'>

                                                    <svg viewBox="0 0 24 24">
                                                        <path d="M2 12s4-7 10-7 10 7 10 7-4 7-10 7-10-7-10-7Z" />
                                                        <circle cx="12" cy="12" r="3" />
                                                    </svg>

                                                </asp:LinkButton>

                                                <asp:LinkButton
                                                    runat="server"
                                                    CssClass="boton-accion"
                                                    ToolTip="Confirmar venta"
                                                    CommandName="ConfirmarVenta"
                                                    CommandArgument='<%# Eval("IdVenta") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("PuedeConfirmar")) %>'>

                                                    ✓

                                                </asp:LinkButton>

                                                <asp:LinkButton
                                                    runat="server"
                                                    CssClass="boton-accion boton-anular"
                                                    ToolTip="Cancelar venta"
                                                    CommandName="CancelarVenta"
                                                    CommandArgument='<%# Eval("IdVenta") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("PuedeCancelar")) %>'>

                                                    ×

                                                </asp:LinkButton>

                                                <asp:HyperLink
                                                    runat="server"
                                                    CssClass="boton-accion"
                                                    ToolTip="Registrar pago"
                                                    NavigateUrl='<%# Eval("UrlPago") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("PuedePagar")) %>'>

                                                    <svg viewBox="0 0 24 24">
                                                        <rect x="3" y="4" width="18" height="16" rx="2" />
                                                        <path d="M3 9h18M3 14h5l2 3h4l2-3h5" />
                                                    </svg>

                                                </asp:HyperLink>

                                            </div>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                                <EmptyDataTemplate>

                                    <div class="tabla-vacia">
                                        No hay ventas registradas.
                                    </div>

                                </EmptyDataTemplate>

                            </asp:GridView>

                        </div>

                    </div>

                </asp:Panel>

                <asp:Panel ID="pnlNuevaVenta"
                    runat="server"
                    Visible="false">

                    <div class="encabezado">

                        <div>

                            <p class="subtitulo">VENTAS</p>

                            <h1>Nueva venta</h1>

                            <p class="descripcion">
                                Agrega productos y guarda la venta como pendiente.
                            </p>

                        </div>

                        <asp:Button ID="btnVolverVentas"
                            runat="server"
                            Text="Volver a ventas"
                            CssClass="boton-blanco"
                            OnClick="btnCancelarVenta_Click" />

                    </div>

                    <div class="distribucion-venta">

                        <div class="catalogo">

                            <asp:Panel ID="pnlBuscarProducto"
                                runat="server"
                                CssClass="filtros-productos"
                                DefaultButton="btnBuscarProductos">

                                <asp:TextBox ID="txtBuscarProducto"
                                    runat="server"
                                    CssClass="entrada"
                                    MaxLength="100"
                                    placeholder="Buscar por producto o código..." />

                                <asp:DropDownList ID="ddlCategoria"
                                    runat="server"
                                    CssClass="entrada"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlCategoria_SelectedIndexChanged" />

                                <asp:Button ID="btnBuscarProductos"
                                    runat="server"
                                    Text="Buscar"
                                    CssClass="boton-blanco"
                                    OnClick="btnBuscarProductos_Click" />

                            </asp:Panel>

                            <div class="filtros-marcas">

                                <asp:LinkButton ID="btnTodasMarcas"
                                    runat="server"
                                    Text="Todas"
                                    CssClass="marca-filtro seleccionada"
                                    OnClick="btnTodasMarcas_Click" />

                                <asp:Repeater ID="rptMarcas"
                                    runat="server"
                                    OnItemCommand="rptMarcas_ItemCommand">

                                    <ItemTemplate>

                                        <asp:LinkButton
                                            runat="server"
                                            CssClass='<%# Eval("ClaseMarca") %>'
                                            CommandName="FiltrarMarca"
                                            CommandArgument='<%# Eval("IdMarca") %>'
                                            Text='<%# Server.HtmlEncode(Convert.ToString(Eval("Nombre"))) %>' />

                                    </ItemTemplate>

                                </asp:Repeater>

                            </div>

                            <asp:Label ID="lblSinProductos"
                                runat="server"
                                Text="No hay productos disponibles."
                                CssClass="sin-productos"
                                Visible="false" />

                            <div class="productos">

                                <asp:Repeater ID="rptProductos"
                                    runat="server"
                                    OnItemCommand="rptProductos_ItemCommand">

                                    <ItemTemplate>

                                        <article class="tarjeta-producto">

                                            <div class='<%# Eval("ClaseImagen") %>'>

                                                <span class="disponibles">
                                                    ● <%#: Eval("Stock") %> disponibles
                                                </span>

                                                <asp:Image
                                                    runat="server"
                                                    CssClass="foto-producto"
                                                    ImageUrl='<%# Eval("ImagenUrl") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("TieneImagen")) %>' />

                                                <asp:Panel
                                                    runat="server"
                                                    CssClass="icono-producto"
                                                    Visible='<%# !Convert.ToBoolean(Eval("TieneImagen")) %>'>

                                                    <svg viewBox="0 0 24 24">
                                                        <rect x="6" y="2" width="12" height="20" rx="2" />
                                                        <path d="M11 18h2" />
                                                    </svg>

                                                </asp:Panel>

                                            </div>

                                            <div class="datos-producto">

                                                <p class="marca-categoria">
                                                    <%#: Eval("Marca") %>
                                                    ·
                                                    <%#: Eval("Categoria") %>
                                                </p>

                                                <h3><%#: Eval("Nombre") %></h3>

                                                <p class="modelo">
                                                    <%#: Eval("Modelo") %>
                                                </p>

                                                <strong class="precio">
                                                    Bs <%#: Eval("PrecioVenta", "{0:N2}") %>
                                                </strong>

                                                <div class="botones-producto">

                                                    <asp:LinkButton
                                                        runat="server"
                                                        CssClass="boton-detalle"
                                                        CommandName="VerProducto"
                                                        CommandArgument='<%# Eval("IdProducto") %>'
                                                        Text="Ver detalle" />

                                                    <asp:LinkButton
                                                        runat="server"
                                                        CssClass="boton-agregar"
                                                        CommandName="AgregarProducto"
                                                        CommandArgument='<%# Eval("IdProducto") %>'
                                                        Text="+ Agregar" />

                                                </div>

                                            </div>

                                        </article>

                                    </ItemTemplate>

                                </asp:Repeater>

                            </div>

                        </div>

                        <aside class="carrito">

                            <div class="carrito-encabezado">

                                <div>

                                    <p class="subtitulo">VENTA ACTUAL</p>

                                    <h3>
                                        Carrito
                                        <asp:Label ID="lblCantidadCarrito"
                                            runat="server"
                                            CssClass="cantidad-carrito"
                                            Text="0" />
                                    </h3>

                                </div>

                                <asp:LinkButton ID="btnVaciarCarrito"
                                    runat="server"
                                    Text="Vaciar"
                                    CssClass="vaciar"
                                    OnClick="btnVaciarCarrito_Click" />

                            </div>

                            <div class="cliente-carrito">

                                <small>CLIENTE</small>

                                <strong>
                                    <asp:Label ID="lblClienteCarrito"
                                        runat="server"
                                        Text="Seleccione un cliente al guardar" />
                                </strong>

                            </div>

                            <div class="contenido-carrito">

                                <asp:Panel ID="pnlCarritoVacio"
                                    runat="server"
                                    CssClass="carrito-vacio">

                                    <svg viewBox="0 0 24 24">
                                        <path d="M3 7l3-5h12l3 5v15H3Z" />
                                        <path d="M3 7h18M8 11a4 4 0 0 0 8 0" />
                                    </svg>

                                    <p>Tu carrito está vacío</p>

                                    <small>
                                        Selecciona un producto para comenzar la venta.
                                    </small>

                                </asp:Panel>

                                <asp:Repeater ID="rptCarrito"
                                    runat="server"
                                    OnItemCommand="rptCarrito_ItemCommand">

                                    <ItemTemplate>

                                        <div class="item-carrito">

                                            <div class="imagen-carrito">

                                                <asp:Image
                                                    runat="server"
                                                    ImageUrl='<%# Eval("ImagenUrl") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("TieneImagen")) %>' />

                                                <asp:Label
                                                    runat="server"
                                                    Text="▯"
                                                    Visible='<%# !Convert.ToBoolean(Eval("TieneImagen")) %>' />

                                            </div>

                                            <div class="informacion-carrito">

                                                <strong>
                                                    <%#: Eval("Nombre") %>
                                                </strong>

                                                <p>
                                                    Bs <%#: Eval("PrecioUnitario", "{0:N2}") %>
                                                </p>

                                                <div class="control-cantidad">

                                                    <asp:LinkButton
                                                        runat="server"
                                                        Text="−"
                                                        CssClass="boton-cantidad"
                                                        CommandName="Restar"
                                                        CommandArgument='<%# Eval("IdProducto") %>' />

                                                    <span>
                                                        <%#: Eval("Cantidad") %>
                                                    </span>

                                                    <asp:LinkButton
                                                        runat="server"
                                                        Text="+"
                                                        CssClass="boton-cantidad"
                                                        CommandName="Sumar"
                                                        CommandArgument='<%# Eval("IdProducto") %>' />

                                                </div>

                                            </div>

                                            <div class="importe-carrito">

                                                <strong>
                                                    Bs <%#: Eval("Importe", "{0:N2}") %>
                                                </strong>

                                                <asp:LinkButton
                                                    runat="server"
                                                    CssClass="quitar-producto"
                                                    Text="×"
                                                    ToolTip="Quitar producto"
                                                    CommandName="Quitar"
                                                    CommandArgument='<%# Eval("IdProducto") %>' />

                                            </div>

                                        </div>

                                    </ItemTemplate>

                                </asp:Repeater>

                            </div>

                            <div class="resumen-carrito">

                                <div class="fila-total">

                                    <span>Subtotal</span>

                                    <asp:Label ID="lblSubtotal"
                                        runat="server"
                                        Text="Bs 0,00" />

                                </div>

                                <div class="fila-total">

                                    <span>Descuento</span>

                                    <asp:Label ID="lblDescuento"
                                        runat="server"
                                        Text="Bs 0,00" />

                                </div>

                                <div class="total-final">

                                    <span>Total</span>

                                    <asp:Label ID="lblTotal"
                                        runat="server"
                                        Text="Bs 0,00" />

                                </div>

                            </div>

                            <div class="carrito-botones">

                                <asp:Button ID="btnAbrirGuardar"
                                    runat="server"
                                    Text="✓ Guardar venta"
                                    CssClass="boton-azul ancho-completo"
                                    Enabled="false"
                                    OnClick="btnAbrirGuardar_Click" />

                                <asp:Button ID="btnCancelarVenta"
                                    runat="server"
                                    Text="Cancelar venta"
                                    CssClass="boton-transparente ancho-completo"
                                    OnClick="btnCancelarVenta_Click" />

                            </div>

                        </aside>

                    </div>

                </asp:Panel>

            </div>

        </main>

    </div>

    <asp:Panel ID="pnlGuardarVenta"
        runat="server"
        CssClass="modal-fondo"
        Visible="false">

        <div class="modal modal-guardar">

            <div class="modal-encabezado">

                <div>

                    <p class="subtitulo">TECNOPHONE</p>

                    <h2>Guardar venta pendiente</h2>

                </div>

                <asp:Button ID="btnCerrarGuardar"
                    runat="server"
                    Text="×"
                    CssClass="cerrar-modal"
                    OnClick="btnCerrarModal_Click" />

            </div>

            <div class="monto-destacado">

                <p>SUBTOTAL DE LA VENTA</p>

                <asp:Label ID="lblSubtotalModal" runat="server" />

            </div>

            <asp:Panel ID="pnlBuscarCliente"
                runat="server"
                CssClass="campo"
                DefaultButton="btnBuscarCliente">

                <label>Buscar cliente registrado</label>

                <div class="buscador-cliente">

                    <asp:TextBox ID="txtBuscarCliente"
                        runat="server"
                        CssClass="entrada"
                        MaxLength="100"
                        placeholder="Buscar por nombre, CI, teléfono o correo..." />

                    <asp:Button ID="btnBuscarCliente"
                        runat="server"
                        Text="Buscar"
                        CssClass="boton-blanco"
                        OnClick="btnBuscarCliente_Click" />

                </div>

            </asp:Panel>

            <div class="campo">

                <label>Nombre del cliente *</label>

                <asp:DropDownList ID="ddlCliente"
                    runat="server"
                    CssClass="entrada"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlCliente_SelectedIndexChanged" />

                <asp:Label ID="lblResultadosClientes"
                    runat="server"
                    CssClass="texto-ayuda" />

            </div>

            <asp:Panel ID="pnlDatosCliente"
                runat="server"
                CssClass="datos-cliente"
                Visible="false">

                <p class="subtitulo">CLIENTE SELECCIONADO</p>

                <div class="cliente-nombre">

                    <asp:Label ID="lblNombreCliente" runat="server" />

                </div>

                <div class="datos-cliente-grid">

                    <div>

                        <small>Cédula de identidad</small>

                        <strong>
                            <asp:Label ID="lblCICliente" runat="server" />
                        </strong>

                    </div>

                    <div>

                        <small>Teléfono</small>

                        <strong>
                            <asp:Label ID="lblTelefonoCliente" runat="server" />
                        </strong>

                    </div>

                    <div class="correo-cliente">

                        <small>Correo electrónico</small>

                        <strong>
                            <asp:Label ID="lblCorreoCliente" runat="server" />
                        </strong>

                    </div>

                </div>

            </asp:Panel>

            <div class="campo">

                <label>Descuento (Bs)</label>

                <asp:TextBox ID="txtDescuento"
                    runat="server"
                    Text="0"
                    CssClass="entrada"
                    MaxLength="12" />

            </div>

            <p class="texto-ayuda">
                El stock se descontará cuando la venta sea confirmada.
            </p>

            <asp:Label ID="lblErrorGuardar"
                runat="server"
                CssClass="aviso-error"
                Visible="false" />

            <div class="modal-botones">

                <asp:Button ID="btnCancelarGuardar"
                    runat="server"
                    Text="Cancelar"
                    CssClass="boton-blanco"
                    OnClick="btnCerrarModal_Click" />

                <asp:Button ID="btnGuardarVenta"
                    runat="server"
                    Text="✓ Guardar venta"
                    CssClass="boton-azul"
                    OnClick="btnGuardarVenta_Click" />

            </div>

        </div>

    </asp:Panel>

    <asp:Panel ID="pnlDetalleProducto"
        runat="server"
        CssClass="modal-fondo"
        Visible="false">

        <div class="modal modal-producto">

            <div class="modal-encabezado">

                <div>

                    <p class="subtitulo">TECNOPHONE</p>

                    <h2>Detalle del producto</h2>

                </div>

                <asp:Button ID="btnCerrarProducto"
                    runat="server"
                    Text="×"
                    CssClass="cerrar-modal"
                    OnClick="btnCerrarModal_Click" />

            </div>

            <div class="detalle-imagen">

                <asp:Image ID="imgDetalleProducto"
                    runat="server"
                    CssClass="imagen-detalle" />

                <asp:Panel ID="pnlSinImagen"
                    runat="server"
                    CssClass="icono-producto">

                    <svg viewBox="0 0 24 24">
                        <rect x="6" y="2" width="12" height="20" rx="2" />
                        <path d="M11 18h2" />
                    </svg>

                </asp:Panel>

            </div>

            <h2 class="nombre-detalle">

                <asp:Label ID="lblDetalleNombre" runat="server" />

            </h2>

            <div class="detalle-campos">

                <div class="dato">

                    <small>Código</small>

                    <asp:Label ID="lblDetalleCodigo" runat="server" />

                </div>

                <div class="dato">

                    <small>Marca</small>

                    <asp:Label ID="lblDetalleMarca" runat="server" />

                </div>

                <div class="dato">

                    <small>Categoría</small>

                    <asp:Label ID="lblDetalleCategoria" runat="server" />

                </div>

                <div class="dato">

                    <small>Modelo</small>

                    <asp:Label ID="lblDetalleModelo" runat="server" />

                </div>

                <div class="dato">

                    <small>Precio de compra</small>

                    <asp:Label ID="lblDetallePrecioCompra" runat="server" />

                </div>

                <div class="dato">

                    <small>Precio de venta</small>

                    <asp:Label ID="lblDetallePrecioVenta" runat="server" />

                </div>

                <div class="dato">

                    <small>Stock disponible</small>

                    <asp:Label ID="lblDetalleStock" runat="server" />

                </div>

                <div class="dato">

                    <small>Stock mínimo</small>

                    <asp:Label ID="lblDetalleStockMinimo" runat="server" />

                </div>

                <div class="dato">

                    <small>Estado</small>

                    <asp:Label ID="lblDetalleEstadoProducto" runat="server" />

                </div>

            </div>

            <div class="caracteristicas">

                <h3>Características del producto</h3>

                <asp:Label ID="lblDetalleCaracteristicas" runat="server" />

            </div>

            <div class="modal-botones">

                <asp:Button ID="btnAceptarProducto"
                    runat="server"
                    Text="Cerrar"
                    CssClass="boton-blanco"
                    OnClick="btnCerrarModal_Click" />

                <asp:Button ID="btnAgregarDetalle"
                    runat="server"
                    Text="+ Agregar al carrito"
                    CssClass="boton-azul"
                    OnClick="btnAgregarDetalle_Click" />

            </div>

        </div>

    </asp:Panel>

    <asp:Panel ID="pnlDetalleVenta"
        runat="server"
        CssClass="modal-fondo"
        Visible="false">

        <div class="modal modal-venta">

            <div class="modal-encabezado">

                <div>

                    <p class="subtitulo">TECNOPHONE</p>

                    <h2>Detalle de la venta</h2>

                </div>

                <asp:Button ID="btnCerrarDetalleVenta"
                    runat="server"
                    Text="×"
                    CssClass="cerrar-modal"
                    OnClick="btnCerrarModal_Click" />

            </div>

            <div class="monto-destacado">

                <p>TOTAL DE LA VENTA</p>

                <asp:Label ID="lblDetalleTotalVenta" runat="server" />

            </div>

            <div class="detalle-campos">

                <div class="dato">

                    <small>Número de venta</small>

                    <asp:Label ID="lblDetalleNumeroVenta" runat="server" />

                </div>

                <div class="dato">

                    <small>Cliente</small>

                    <asp:Label ID="lblDetalleClienteVenta" runat="server" />

                </div>

                <div class="dato">

                    <small>CI</small>

                    <asp:Label ID="lblDetalleCIVenta" runat="server" />

                </div>

                <div class="dato">

                    <small>Teléfono</small>

                    <asp:Label ID="lblDetalleTelefonoVenta" runat="server" />

                </div>

                <div class="dato">

                    <small>Correo</small>

                    <asp:Label ID="lblDetalleCorreoVenta" runat="server" />

                </div>

                <div class="dato">

                    <small>Usuario</small>

                    <asp:Label ID="lblDetalleUsuarioVenta" runat="server" />

                </div>

                <div class="dato">

                    <small>Fecha</small>

                    <asp:Label ID="lblDetalleFechaVenta" runat="server" />

                </div>

                <div class="dato">

                    <small>Estado</small>

                    <asp:Label ID="lblDetalleEstadoVenta" runat="server" />

                </div>

            </div>

            <h3>Productos comprados</h3>

            <div class="contenedor-tabla">

                <asp:GridView ID="gvDetalleVenta"
                    runat="server"
                    AutoGenerateColumns="false"
                    CssClass="tabla tabla-detalle"
                    GridLines="None">

                    <Columns>

                        <asp:BoundField
                            DataField="Codigo"
                            HeaderText="CÓDIGO" />

                        <asp:BoundField
                            DataField="Nombre"
                            HeaderText="PRODUCTO" />

                        <asp:BoundField
                            DataField="Cantidad"
                            HeaderText="CANTIDAD" />

                        <asp:BoundField
                            DataField="PrecioUnitario"
                            HeaderText="PRECIO"
                            DataFormatString="Bs {0:N2}" />

                        <asp:BoundField
                            DataField="Importe"
                            HeaderText="IMPORTE"
                            DataFormatString="Bs {0:N2}" />

                    </Columns>

                </asp:GridView>

            </div>

            <div class="resumen-detalle">

                <div class="fila-total">

                    <span>Subtotal</span>

                    <asp:Label ID="lblDetalleSubtotal" runat="server" />

                </div>

                <div class="fila-total">

                    <span>Descuento</span>

                    <asp:Label ID="lblDetalleDescuento" runat="server" />

                </div>

                <div class="fila-total">

                    <span>Total pagado</span>

                    <asp:Label ID="lblDetallePagado" runat="server" />

                </div>

                <div class="fila-total">

                    <span>Saldo pendiente</span>

                    <asp:Label ID="lblDetalleSaldo" runat="server" />

                </div>

            </div>

            <div class="modal-botones">

                <asp:Button ID="btnAceptarDetalleVenta"
                    runat="server"
                    Text="Cerrar"
                    CssClass="boton-blanco"
                    OnClick="btnCerrarModal_Click" />

                <asp:HyperLink ID="lnkRegistrarPago"
                    runat="server"
                    Text="Registrar pago"
                    CssClass="boton-azul"
                    Visible="false" />

            </div>

        </div>

    </asp:Panel>

    <asp:Panel ID="pnlOperacion"
        runat="server"
        CssClass="modal-fondo"
        Visible="false">

        <div class="modal">

            <div class="modal-encabezado">

                <div>

                    <p class="subtitulo">TECNOPHONE</p>

                    <h2>
                        <asp:Label ID="lblTituloOperacion" runat="server" />
                    </h2>

                </div>

                <asp:Button ID="btnCerrarOperacion"
                    runat="server"
                    Text="×"
                    CssClass="cerrar-modal"
                    OnClick="btnCerrarModal_Click" />

            </div>

            <div class="mensaje-operacion">

                <asp:Label ID="lblMensajeOperacion" runat="server" />

            </div>

            <asp:Label ID="lblErrorOperacion"
                runat="server"
                CssClass="aviso-error"
                Visible="false" />

            <div class="modal-botones">

                <asp:Button ID="btnCancelarOperacion"
                    runat="server"
                    Text="Volver"
                    CssClass="boton-blanco"
                    OnClick="btnCerrarModal_Click" />

                <asp:Button ID="btnAceptarOperacion"
                    runat="server"
                    Text="Aceptar"
                    CssClass="boton-azul"
                    OnClick="btnAceptarOperacion_Click" />

            </div>

        </div>

    </asp:Panel>

</form>

</body>
</html>