<%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Ventas_Vendedor.aspx.cs" Inherits="Sistema_Tienda_Celulares.Ventas_Vendedor" %>

<!DOCTYPE html>
<html lang="es">

<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Ventas - TecnoPhone</title>

    <link href="Content/Ventas_Vendedor.css?v=800" rel="stylesheet" />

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

                <div>
                    <strong>Sucursal Central</strong>
                    <p>La Paz, Bolivia</p>
                </div>

            </div>

            <nav class="menu">

                <a href="Menu_Vendedor.aspx" class="boton-menu">

                    <svg viewBox="0 0 24 24">
                        <rect x="3" y="3" width="7" height="7" rx="1" />
                        <rect x="14" y="3" width="7" height="7" rx="1" />
                        <rect x="3" y="14" width="7" height="7" rx="1" />
                        <rect x="14" y="14" width="7" height="7" rx="1" />
                    </svg>

                    Inicio

                </a>

                <a href="Productos_Vendedor.aspx" class="boton-menu">

                    <svg viewBox="0 0 24 24">
                        <rect x="6" y="2" width="12" height="20" rx="2" />
                        <path d="M11 18h2" />
                    </svg>

                    Productos

                </a>

                <a href="Clientes_Vendedor.aspx" class="boton-menu">

                    <svg viewBox="0 0 24 24">
                        <circle cx="9" cy="7" r="4" />
                        <path d="M2 21v-3a7 7 0 0 1 14 0v3" />
                        <path d="M17 3a4 4 0 0 1 0 8M18 14a5 5 0 0 1 4 5v2" />
                    </svg>

                    Clientes

                </a>

                <a href="Ventas_Vendedor.aspx" class="boton-menu activo">

                    <svg viewBox="0 0 24 24">
                        <path d="M5 3l3 2 4-2 4 2 3-2v18l-3-2-4 2-4-2-3 2Z" />
                        <path d="M9 9h6M9 13h6M9 17h4" />
                    </svg>

                    Ventas

                </a>

                <a href="Pagos_Vendedor.aspx" class="boton-menu">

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
                    Text="Cerrar sesión"
                    CssClass="cerrar"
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
                        <p>Vendedor</p>
                    </div>

                </div>

            </div>

        </aside>

        <main class="principal">

            <header class="barra-superior">

                <div class="pagina-actual">
                    <strong>TECNOPHONE</strong>
                    <p>Ventas</p>
                </div>

                <div class="usuario-superior">

                    <div class="avatar">
                        <asp:Label ID="lblInicial" runat="server" />
                    </div>

                    <div>
                        <strong>
                            <asp:Label ID="lblUsuario" runat="server" />
                        </strong>
                        <p>Vendedor</p>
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

                        <asp:Panel ID="pnlBuscarVenta"
                            runat="server"
                            CssClass="barra-busqueda"
                            DefaultButton="btnBuscarVenta">

                            <asp:TextBox ID="txtBuscarVenta"
                                runat="server"
                                CssClass="entrada buscar-venta"
                                MaxLength="100"
                                placeholder="Buscar venta o cliente..." />

                            <asp:TextBox ID="txtFecha"
                                runat="server"
                                TextMode="Date"
                                CssClass="entrada fecha" />

                            <asp:Button ID="btnBuscarVenta"
                                runat="server"
                                Text="Buscar"
                                CssClass="boton-blanco"
                                OnClick="btnBuscarVenta_Click" />

                            <asp:Button ID="btnLimpiar"
                                runat="server"
                                Text="Limpiar"
                                CssClass="boton-transparente"
                                OnClick="btnLimpiar_Click" />

                        </asp:Panel>

                        <div class="contenedor-tabla">

                            <asp:GridView ID="gvVentas"
                                runat="server"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                ShowHeaderWhenEmpty="true"
                                CssClass="tabla-ventas"
                                OnRowCommand="gvVentas_RowCommand">

                                <Columns>

                                    <asp:BoundField DataField="NumeroVenta"
                                        HeaderText="N.° VENTA" />

                                    <asp:BoundField DataField="Cliente"
                                        HeaderText="CLIENTE" />

                                    <asp:BoundField DataField="Vendedor"
                                        HeaderText="USUARIO" />

                                    <asp:BoundField DataField="FechaVenta"
                                        HeaderText="FECHA"
                                        DataFormatString="{0:dd MMM, HH:mm}" />

                                    <asp:BoundField DataField="Subtotal"
                                        HeaderText="SUBTOTAL"
                                        DataFormatString="Bs {0:N2}" />

                                    <asp:BoundField DataField="Descuento"
                                        HeaderText="DESCUENTO"
                                        DataFormatString="Bs {0:N2}" />

                                    <asp:BoundField DataField="Total"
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

                                                <asp:Button runat="server"
                                                    Text="◉"
                                                    CssClass="boton-accion"
                                                    ToolTip="Ver venta"
                                                    CommandName="VerVenta"
                                                    CommandArgument='<%# Eval("IdVenta") %>' />

                                                <asp:Button runat="server"
                                                    Text="✓"
                                                    CssClass="boton-accion"
                                                    ToolTip="Confirmar venta"
                                                    CommandName="ConfirmarVenta"
                                                    CommandArgument='<%# Eval("IdVenta") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("PuedeConfirmar")) %>' />

                                                <asp:Button runat="server"
                                                    Text="×"
                                                    CssClass="boton-accion"
                                                    ToolTip="Cancelar venta"
                                                    CommandName="CancelarVenta"
                                                    CommandArgument='<%# Eval("IdVenta") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("PuedeCancelar")) %>' />

                                                <asp:Button runat="server"
                                                    Text="▣"
                                                    CssClass="boton-accion"
                                                    ToolTip="Registrar pago"
                                                    CommandName="RegistrarPago"
                                                    CommandArgument='<%# Eval("IdVenta") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("PuedePagar")) %>' />

                                            </div>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                                <EmptyDataTemplate>

                                    <div class="vacio">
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

                        <a href="Ventas_Vendedor.aspx"
                            class="boton-blanco enlace">

                            ‹ Volver a ventas

                        </a>

                    </div>

                    <div class="distribucion-venta">

                        <section class="catalogo">

                            <asp:Panel ID="pnlBuscarProducto"
                                runat="server"
                                CssClass="filtros-productos"
                                DefaultButton="btnBuscarProducto">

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

                                <asp:Button ID="btnBuscarProducto"
                                    runat="server"
                                    Text="Buscar"
                                    CssClass="boton-blanco"
                                    OnClick="btnBuscarProducto_Click" />

                            </asp:Panel>

                            <div class="marcas">

                                <asp:Repeater ID="rptMarcas"
                                    runat="server"
                                    OnItemCommand="rptMarcas_ItemCommand">

                                    <ItemTemplate>

                                        <asp:Button runat="server"
                                            Text='<%# Eval("Nombre") %>'
                                            CssClass='<%# Eval("Clase") %>'
                                            CommandName="FiltrarMarca"
                                            CommandArgument='<%# Eval("IdMarca") %>' />

                                    </ItemTemplate>

                                </asp:Repeater>

                                <asp:Button ID="btnLimpiarProductos"
                                    runat="server"
                                    Text="Limpiar"
                                    CssClass="boton-marca"
                                    OnClick="btnLimpiarProductos_Click" />

                            </div>

                            <div class="lista-productos">

                                <asp:Repeater ID="rptProductos"
                                    runat="server"
                                    OnItemCommand="rptProductos_ItemCommand">

                                    <ItemTemplate>

                                        <article class="tarjeta-producto">

                                            <div class='<%# Eval("ClaseFoto") %>'>

                                                <asp:Image runat="server"
                                                    CssClass="imagen-catalogo"
                                                    ImageUrl='<%# Eval("ImagenUrl") %>'
                                                    AlternateText='<%# Eval("Nombre") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("TieneImagen")) %>' />

                                                <asp:Panel runat="server"
                                                    CssClass="icono-producto"
                                                    Visible='<%# !Convert.ToBoolean(Eval("TieneImagen")) %>'>

                                                    <svg viewBox="0 0 24 24">
                                                        <rect x="5" y="2" width="14" height="20" rx="2" />
                                                        <path d="M11 18h2" />
                                                    </svg>

                                                </asp:Panel>

                                                <span class="disponibilidad">
                                                    <%#: Eval("Stock") %> disponibles
                                                </span>

                                            </div>

                                            <div class="informacion-producto">

                                                <p class="marca-producto">
                                                    <%#: Eval("Marca") %> ·
                                                    <%#: Eval("Categoria") %>
                                                </p>

                                                <h3>
                                                    <%#: Eval("Nombre") %>
                                                </h3>

                                                <p class="modelo-producto">
                                                    <%#: Eval("Modelo") %>
                                                </p>

                                                <strong class="precio-producto">
                                                    Bs <%#: Eval("PrecioVenta", "{0:N2}") %>
                                                </strong>

                                                <div class="botones-producto">

                                                    <asp:Button runat="server"
                                                        Text="Ver detalle"
                                                        CssClass="boton-detalle-producto"
                                                        CommandName="DetalleProducto"
                                                        CommandArgument='<%# Eval("IdProducto") %>' />

                                                    <asp:Button runat="server"
                                                        Text="+ Agregar"
                                                        CssClass="boton-agregar"
                                                        CommandName="Agregar"
                                                        CommandArgument='<%# Eval("IdProducto") %>' />

                                                </div>

                                            </div>

                                        </article>

                                    </ItemTemplate>

                                </asp:Repeater>

                            </div>

                            <asp:Label ID="lblCatalogoVacio"
                                runat="server"
                                Text="No hay productos disponibles."
                                CssClass="vacio"
                                Visible="false" />

                        </section>

                        <aside class="carrito-venta">

                            <div class="carrito-encabezado">

                                <div>

                                    <p class="subtitulo">VENTA ACTUAL</p>

                                    <h3>

                                        Carrito

                                        <asp:Label ID="lblCantidad"
                                            runat="server"
                                            CssClass="cantidad"
                                            Text="0" />

                                    </h3>

                                </div>

                                <asp:Button ID="btnVaciar"
                                    runat="server"
                                    Text="Vaciar"
                                    CssClass="boton-vaciar"
                                    OnClick="btnVaciar_Click" />

                            </div>

                            <div class="cliente">

                                <div class="icono-cliente">

                                    <svg viewBox="0 0 24 24">
                                        <circle cx="12" cy="7" r="4" />
                                        <path d="M5 22v-3a7 7 0 0 1 14 0v3" />
                                    </svg>

                                </div>

                                <div class="seleccion-cliente">

                                    <label>CLIENTE</label>

                                    <asp:Label ID="lblClienteCarrito"
                                        runat="server"
                                        CssClass="nombre-cliente"
                                        Text="Consumidor final" />

                                </div>

                                <asp:Button ID="btnCambiarCliente"
                                    runat="server"
                                    Text="Cambiar"
                                    CssClass="boton-cambiar-cliente"
                                    OnClick="btnCambiarCliente_Click" />

                            </div>

                            <div class="contenido-carrito">

                                <asp:Panel ID="pnlCarritoVacio"
                                    runat="server"
                                    CssClass="carrito-vacio">

                                    <svg viewBox="0 0 24 24">
                                        <path d="M3 7h18v14H3ZM3 7l3-5h12l3 5M8 11a4 4 0 0 0 8 0" />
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

                                        <div class="producto-carrito">

                                            <div class="foto-carrito">

                                                <asp:Image runat="server"
                                                    ImageUrl='<%# Eval("ImagenUrl") %>'
                                                    AlternateText='<%# Eval("Nombre") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("TieneImagen")) %>' />

                                                <asp:Panel runat="server"
                                                    Visible='<%# !Convert.ToBoolean(Eval("TieneImagen")) %>'>

                                                    <svg viewBox="0 0 24 24">
                                                        <rect x="6" y="2" width="12" height="20" rx="2" />
                                                        <path d="M11 18h2" />
                                                    </svg>

                                                </asp:Panel>

                                            </div>

                                            <div class="datos-carrito">

                                                <strong>
                                                    <%#: Eval("Nombre") %>
                                                </strong>

                                                <p>
                                                    Bs <%#: Eval("Precio", "{0:N2}") %>
                                                </p>

                                                <div class="control-cantidad">

                                                    <asp:Button runat="server"
                                                        Text="−"
                                                        CssClass="boton-cantidad"
                                                        CommandName="Restar"
                                                        CommandArgument='<%# Eval("IdProducto") %>' />

                                                    <span>
                                                        <%#: Eval("Cantidad") %>
                                                    </span>

                                                    <asp:Button runat="server"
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

                                                <asp:Button runat="server"
                                                    Text="×"
                                                    CssClass="boton-quitar"
                                                    ToolTip="Quitar producto"
                                                    CommandName="Quitar"
                                                    CommandArgument='<%# Eval("IdProducto") %>' />

                                            </div>

                                        </div>

                                    </ItemTemplate>

                                </asp:Repeater>

                            </div>

                            <div class="resumen-carrito">

                                <div class="fila-resumen">

                                    <span>Subtotal</span>

                                    <asp:Label ID="lblSubtotal"
                                        runat="server"
                                        Text="Bs 0,00" />

                                </div>

                                <div class="fila-resumen">

                                    <span>Descuento</span>

                                    <asp:Label ID="lblDescuento"
                                        runat="server"
                                        Text="Bs 0,00" />

                                </div>

                                <div class="fila-total">

                                    <span>Total</span>

                                    <asp:Label ID="lblTotal"
                                        runat="server"
                                        Text="Bs 0,00" />

                                </div>

                            </div>

                            <div class="botones-carrito">

                                <asp:Button ID="btnGuardarVenta"
                                    runat="server"
                                    Text="✓ Guardar venta"
                                    CssClass="boton-azul"
                                    Enabled="false"
                                    OnClick="btnGuardarVenta_Click" />

                                <asp:Button ID="btnCancelarNuevaVenta"
                                    runat="server"
                                    Text="Cancelar venta"
                                    CssClass="boton-transparente"
                                    OnClick="btnCancelarNuevaVenta_Click" />

                            </div>

                        </aside>

                    </div>

                </asp:Panel>

            </div>

        </main>

    </div>

    <asp:Panel ID="pnlCliente"
        runat="server"
        CssClass="modal-fondo"
        Visible="false">

        <div class="modal modal-clientes">

            <div class="modal-encabezado">

                <div>

                    <p class="subtitulo">TECNOPHONE</p>

                    <h2>Seleccionar cliente</h2>

                </div>

                <asp:Button ID="btnCerrarCliente"
                    runat="server"
                    Text="×"
                    CssClass="cerrar-modal"
                    OnClick="btnCerrarCliente_Click" />

            </div>

            <asp:Panel ID="pnlBuscarCliente"
                runat="server"
                CssClass="busqueda-cliente"
                DefaultButton="btnBuscarCliente">

                <asp:TextBox ID="txtBuscarCliente"
                    runat="server"
                    CssClass="entrada"
                    MaxLength="100"
                    placeholder="Buscar nombre, CI, correo o teléfono..." />

                <asp:Button ID="btnBuscarCliente"
                    runat="server"
                    Text="Buscar"
                    CssClass="boton-azul"
                    OnClick="btnBuscarCliente_Click" />

            </asp:Panel>

            <asp:Button ID="btnConsumidorFinal"
                runat="server"
                Text="Usar consumidor final"
                CssClass="boton-consumidor"
                OnClick="btnConsumidorFinal_Click" />

            <div class="lista-clientes">

                <asp:Repeater ID="rptClientes"
                    runat="server"
                    OnItemCommand="rptClientes_ItemCommand">

                    <ItemTemplate>

                        <div class="cliente-resultado">

                            <div class="icono-cliente">

                                <svg viewBox="0 0 24 24">
                                    <circle cx="12" cy="7" r="4" />
                                    <path d="M5 22v-3a7 7 0 0 1 14 0v3" />
                                </svg>

                            </div>

                            <div class="datos-cliente-resultado">

                                <strong>
                                    <%#: Eval("Nombre") %>
                                </strong>

                                <p>CI: <%#: Eval("CI") %></p>

                                <p><%#: Eval("Correo") %></p>

                                <p><%#: Eval("Telefono") %></p>

                            </div>

                            <asp:Button runat="server"
                                Text="Seleccionar"
                                CssClass="boton-blanco"
                                CommandName="SeleccionarCliente"
                                CommandArgument='<%# Eval("IdCliente") %>' />

                        </div>

                    </ItemTemplate>

                </asp:Repeater>

                <asp:Label ID="lblClientesVacio"
                    runat="server"
                    CssClass="vacio"
                    Text="No se encontraron clientes."
                    Visible="false" />

            </div>

            <asp:Label ID="lblErrorCliente"
                runat="server"
                CssClass="aviso-error"
                Visible="false" />

            <div class="modal-botones">

                <asp:Button ID="btnCancelarCliente"
                    runat="server"
                    Text="Cancelar"
                    CssClass="boton-blanco"
                    OnClick="btnCerrarCliente_Click" />

            </div>

        </div>

    </asp:Panel>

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

            <div class="total-modal">

                <p>SUBTOTAL DE LA VENTA</p>

                <asp:Label ID="lblTotalModal"
                    runat="server" />

            </div>

            <div class="campo">

                <label>Nombre del cliente</label>

                <div class="cliente-modal">

                    <div class="icono-cliente">

                        <svg viewBox="0 0 24 24">
                            <circle cx="12" cy="7" r="4" />
                            <path d="M5 22v-3a7 7 0 0 1 14 0v3" />
                        </svg>

                    </div>

                    <div class="informacion-cliente-modal">

                        <asp:Label ID="lblClienteModal"
                            runat="server"
                            CssClass="nombre-cliente"
                            Text="Consumidor final" />

                        <asp:Label ID="lblCiClienteModal"
                            runat="server"
                            CssClass="ci-cliente" />

                    </div>

                    <asp:Button ID="btnBuscarClienteModal"
                        runat="server"
                        Text="Buscar cliente"
                        CssClass="boton-blanco"
                        OnClick="btnBuscarClienteModal_Click" />

                </div>

            </div>

            <div class="campo">

                <label>Descuento (Bs)</label>

                <div class="entrada-descuento">

                    <asp:TextBox ID="txtDescuento"
                        runat="server"
                        CssClass="entrada"
                        MaxLength="12"
                        Text="0" />

                    <asp:Button ID="btnAplicarDescuento"
                        runat="server"
                        Text="Aplicar"
                        CssClass="boton-blanco"
                        OnClick="btnAplicarDescuento_Click" />

                </div>

            </div>

            <div class="resumen-modal">

                <div class="fila-resumen">

                    <span>Subtotal</span>

                    <asp:Label ID="lblSubtotalModal"
                        runat="server" />

                </div>

                <div class="fila-resumen">

                    <span>Descuento</span>

                    <asp:Label ID="lblDescuentoModal"
                        runat="server" />

                </div>

                <div class="fila-total">

                    <strong>Total a pagar</strong>

                    <asp:Label ID="lblTotalFinalModal"
                        runat="server" />

                </div>

            </div>

            <p class="descripcion">
                El stock se descontará cuando la venta sea confirmada.
            </p>

            <asp:Label ID="lblError"
                runat="server"
                CssClass="aviso-error"
                Visible="false" />

            <div class="modal-botones">

                <asp:Button ID="btnCancelarGuardar"
                    runat="server"
                    Text="Cancelar"
                    CssClass="boton-blanco"
                    OnClick="btnCerrarModal_Click" />

                <asp:Button ID="btnConfirmarGuardar"
                    runat="server"
                    Text="✓ Guardar venta"
                    CssClass="boton-azul"
                    OnClick="btnConfirmarGuardar_Click" />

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

                    <p class="subtitulo">TECNOPHONE · CATÁLOGO</p>

                    <h2>Detalle del producto</h2>

                </div>

                <asp:Button ID="btnCerrarProducto"
                    runat="server"
                    Text="×"
                    CssClass="cerrar-modal"
                    OnClick="btnCerrarModal_Click" />

            </div>

            <div class="detalle-distribucion">

                <div class="detalle-imagen">

                    <asp:Image ID="imgDetalleProducto"
                        runat="server"
                        CssClass="imagen-ampliada"
                        AlternateText="Imagen del producto" />

                    <asp:Panel ID="pnlSinImagen"
                        runat="server"
                        CssClass="sin-imagen">

                        <svg viewBox="0 0 24 24">
                            <rect x="5" y="2" width="14" height="20" rx="2" />
                            <path d="M11 18h2" />
                        </svg>

                        <p>Sin imagen registrada</p>

                    </asp:Panel>

                </div>

                <div class="detalle-informacion">

                    <p class="marca-producto">

                        <asp:Label ID="lblDetalleMarca" runat="server" />

                        ·

                        <asp:Label ID="lblDetalleCategoria" runat="server" />

                    </p>

                    <h2 class="nombre-detalle">

                        <asp:Label ID="lblDetalleNombre" runat="server" />

                    </h2>

                    <asp:Label ID="lblDetalleEstado"
                        runat="server" />

                    <div class="precio-destacado">

                        <small>PRECIO DE VENTA</small>

                        <asp:Label ID="lblDetallePrecioVenta"
                            runat="server" />

                    </div>

                    <div class="detalle-campos">

                        <div class="dato-producto">

                            <span>Código</span>

                            <strong>
                                <asp:Label ID="lblDetalleCodigo" runat="server" />
                            </strong>

                        </div>

                        <div class="dato-producto">

                            <span>Modelo</span>

                            <strong>
                                <asp:Label ID="lblDetalleModelo" runat="server" />
                            </strong>

                        </div>

                        <div class="dato-producto">

                            <span>Marca</span>

                            <strong>
                                <asp:Label ID="lblMarcaCompleta" runat="server" />
                            </strong>

                        </div>

                        <div class="dato-producto">

                            <span>Categoría</span>

                            <strong>
                                <asp:Label ID="lblCategoriaCompleta" runat="server" />
                            </strong>

                        </div>

                        <div class="dato-producto">

                            <span>Stock disponible</span>

                            <strong>
                                <asp:Label ID="lblDetalleStock" runat="server" />
                            </strong>

                        </div>

                        <div class="dato-producto">

                            <span>Stock mínimo</span>

                            <strong>
                                <asp:Label ID="lblDetalleStockMinimo" runat="server" />
                            </strong>

                        </div>

                        <div class="dato-producto">

                            <span>Disponibilidad</span>

                            <strong>
                                <asp:Label ID="lblDisponibilidad" runat="server" />
                            </strong>

                        </div>

                    </div>

                </div>

            </div>

            <div class="seccion-caracteristicas">

                <h3>Características y especificaciones técnicas</h3>

                <asp:Label ID="lblDetalleCaracteristicas"
                    runat="server"
                    CssClass="texto-caracteristicas" />

            </div>

            <asp:Label ID="lblErrorProducto"
                runat="server"
                CssClass="aviso-error"
                Visible="false" />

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

    <asp:Panel ID="pnlDetalle"
        runat="server"
        CssClass="modal-fondo"
        Visible="false">

        <div class="modal modal-detalle">

            <div class="modal-encabezado">

                <div>

                    <p class="subtitulo">TECNOPHONE</p>

                    <h2>Detalle de venta</h2>

                </div>

                <asp:Button ID="btnCerrarDetalle"
                    runat="server"
                    Text="×"
                    CssClass="cerrar-modal"
                    OnClick="btnCerrarModal_Click" />

            </div>

            <asp:Label ID="lblDetalleVenta"
                runat="server"
                CssClass="detalle-venta" />

            <div class="contenedor-tabla">

                <asp:GridView ID="gvDetalle"
                    runat="server"
                    AutoGenerateColumns="false"
                    GridLines="None"
                    CssClass="tabla-detalle">

                    <Columns>

                        <asp:BoundField DataField="Nombre"
                            HeaderText="PRODUCTO" />

                        <asp:BoundField DataField="Cantidad"
                            HeaderText="CANTIDAD" />

                        <asp:BoundField DataField="PrecioUnitario"
                            HeaderText="PRECIO"
                            DataFormatString="Bs {0:N2}" />

                        <asp:BoundField DataField="Importe"
                            HeaderText="TOTAL"
                            DataFormatString="Bs {0:N2}" />

                    </Columns>

                </asp:GridView>

            </div>

            <div class="modal-botones">

                <asp:Button ID="btnAceptarDetalle"
                    runat="server"
                    Text="Cerrar"
                    CssClass="boton-blanco"
                    OnClick="btnCerrarModal_Click" />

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

            <p class="mensaje-operacion">

                <asp:Label ID="lblMensajeOperacion" runat="server" />

            </p>

            <asp:Label ID="lblErrorOperacion"
                runat="server"
                CssClass="aviso-error"
                Visible="false" />

            <div class="modal-botones">

                <asp:Button ID="btnCancelarOperacion"
                    runat="server"
                    Text="Cancelar"
                    CssClass="boton-blanco"
                    OnClick="btnCerrarModal_Click" />

                <asp:Button ID="btnAceptarOperacion"
                    runat="server"
                    Text="Confirmar"
                    CssClass="boton-azul"
                    OnClick="btnAceptarOperacion_Click" />

            </div>

        </div>

    </asp:Panel>

</form>

</body>
</html>