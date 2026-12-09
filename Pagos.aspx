<%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Pagos.aspx.cs" Inherits="Sistema_Tienda_Celulares.Pagos" %>

<!DOCTYPE html>
<html lang="es">

<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Pagos - TecnoPhone</title>

    <link href="Content/Pagos.css?v=2027" rel="stylesheet" />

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

                <div>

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

                <a href="Menu_Principal.aspx">

                    <svg viewBox="0 0 24 24">
                        <rect x="3" y="3" width="7" height="7" rx="1" />
                        <rect x="14" y="3" width="7" height="7" rx="1" />
                        <rect x="3" y="14" width="7" height="7" rx="1" />
                        <rect x="14" y="14" width="7" height="7" rx="1" />
                    </svg>

                    Inicio

                </a>

                <a href="Productos.aspx">

                    <svg viewBox="0 0 24 24">
                        <rect x="6" y="2" width="12" height="20" rx="2" />
                        <path d="M11 18h2" />
                    </svg>

                    Productos

                </a>

                <a href="Marcas.aspx">

                    <svg viewBox="0 0 24 24">
                        <path d="M3 3h9l9 9-9 9-9-9Z" />
                        <circle cx="8" cy="8" r="1" />
                    </svg>

                    Marcas

                </a>

                <a href="Categorias.aspx">

                    <svg viewBox="0 0 24 24">
                        <rect x="3" y="3" width="7" height="7" rx="1" />
                        <rect x="14" y="3" width="7" height="7" rx="1" />
                        <rect x="3" y="14" width="7" height="7" rx="1" />
                        <rect x="14" y="14" width="7" height="7" rx="1" />
                    </svg>

                    Categorías

                </a>

                <a href="Inventario.aspx">

                    <svg viewBox="0 0 24 24">
                        <path d="M12 2l9 5v10l-9 5-9-5V7Z" />
                        <path d="M3 7l9 5 9-5M12 12v10" />
                    </svg>

                    Inventario

                </a>

                <a href="Proveedores.aspx">

                    <svg viewBox="0 0 24 24">
                        <path d="M2 4h13v13H2ZM15 9h4l3 4v4h-7" />
                        <circle cx="6" cy="18" r="2" />
                        <circle cx="18" cy="18" r="2" />
                    </svg>

                    Proveedores

                </a>

                <a href="Compras.aspx">

                    <svg viewBox="0 0 24 24">
                        <path d="M2 3h3l4 13h10l3-10H6" />
                        <circle cx="10" cy="21" r="1" />
                        <circle cx="19" cy="21" r="1" />
                    </svg>

                    Compras

                </a>

                <a href="Clientes.aspx">

                    <svg viewBox="0 0 24 24">
                        <circle cx="9" cy="7" r="4" />
                        <path d="M2 21v-3a7 7 0 0 1 14 0v3" />
                        <path d="M17 3a4 4 0 0 1 0 8M18 14a5 5 0 0 1 4 5v2" />
                    </svg>

                    Clientes

                </a>

                <a href="Ventas.aspx">

                    <svg viewBox="0 0 24 24">
                        <path d="M5 3l3 2 4-2 4 2 3-2v18l-3-2-4 2-4-2-3 2Z" />
                        <path d="M9 9h6M9 13h6M9 17h4" />
                    </svg>

                    Ventas

                </a>

                <a href="Pagos.aspx" class="activo">

                    <svg viewBox="0 0 24 24">
                        <rect x="3" y="4" width="18" height="16" rx="2" />
                        <path d="M3 8h18M3 13h5l2 3h4l2-3h5" />
                    </svg>

                    Pagos

                </a>

                <a href="Usuarios.aspx">

                    <svg viewBox="0 0 24 24">
                        <circle cx="12" cy="7" r="4" />
                        <path d="M4 22v-3a8 8 0 0 1 16 0v3" />
                    </svg>

                    Usuarios

                </a>

                <a href="Reportes.aspx">

                    <svg viewBox="0 0 24 24">
                        <path d="M3 3v18h18M7 17V9M12 17V5M17 17v-6" />
                    </svg>

                    Reportes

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

                    <p>Pagos</p>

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

                <asp:Panel ID="pnlPagos"
                    runat="server"
                    Visible="false">

                    <div class="encabezado">

                        <div>

                            <p class="subtitulo">PAGOS</p>

                            <h1>Pagos</h1>

                            <p class="descripcion">
                                Registra pagos en efectivo o QR, consulta sus estados y genera comprobantes.
                            </p>

                        </div>

                        <asp:Button ID="btnNuevoPago"
                            runat="server"
                            Text="+ Registrar pago"
                            CssClass="boton-azul"
                            OnClick="btnNuevoPago_Click" />

                    </div>

                    <div class="panel-tabla">

                        <asp:Panel ID="pnlBuscar"
                            runat="server"
                            CssClass="barra-busqueda"
                            DefaultButton="btnBuscar">

                            <asp:TextBox ID="txtBuscar"
                                runat="server"
                                CssClass="entrada-buscar"
                                MaxLength="100"
                                placeholder="Buscar pago, venta o cliente..." />

                            <asp:Button ID="btnBuscar"
                                runat="server"
                                Text="Buscar"
                                CssClass="boton-blanco"
                                OnClick="btnBuscar_Click" />

                            <asp:Button ID="btnLimpiar"
                                runat="server"
                                Text="Limpiar"
                                CssClass="boton-transparente"
                                OnClick="btnLimpiar_Click" />

                            <asp:Label ID="lblTotalPagos"
                                runat="server"
                                CssClass="total-registros" />

                        </asp:Panel>

                        <div class="contenedor-tabla">

                            <asp:GridView ID="gvPagos"
                                runat="server"
                                AutoGenerateColumns="false"
                                ShowHeaderWhenEmpty="true"
                                GridLines="None"
                                CssClass="tabla-pagos"
                                OnRowCommand="gvPagos_RowCommand">

                                <Columns>

                                    <asp:BoundField
                                        DataField="NumeroPago"
                                        HeaderText="N.° PAGO" />

                                    <asp:BoundField
                                        DataField="NumeroVenta"
                                        HeaderText="N.° VENTA" />

                                    <asp:BoundField
                                        DataField="Cliente"
                                        HeaderText="CLIENTE" />

                                    <asp:BoundField
                                        DataField="Usuario"
                                        HeaderText="USUARIO" />

                                    <asp:BoundField
                                        DataField="FechaPago"
                                        HeaderText="FECHA"
                                        DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                                    <asp:BoundField
                                        DataField="Monto"
                                        HeaderText="MONTO"
                                        DataFormatString="Bs {0:N2}" />

                                    <asp:BoundField
                                        DataField="MetodoPago"
                                        HeaderText="MÉTODO" />

                                    <asp:BoundField
                                        DataField="Referencia"
                                        HeaderText="REFERENCIA" />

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
                                                    ToolTip="Ver detalle del pago"
                                                    CausesValidation="false"
                                                    CommandName="VerPago"
                                                    CommandArgument='<%# Eval("IdPago") %>'>

                                                    <svg viewBox="0 0 24 24">
                                                        <path d="M2 12s4-7 10-7 10 7 10 7-4 7-10 7-10-7-10-7Z" />
                                                        <circle cx="12" cy="12" r="3" />
                                                    </svg>

                                                </asp:LinkButton>

                                                <asp:LinkButton
                                                    runat="server"
                                                    CssClass="boton-accion"
                                                    ToolTip="Confirmar pago"
                                                    CausesValidation="false"
                                                    CommandName="ConfirmarPago"
                                                    CommandArgument='<%# Eval("IdPago") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("PuedeConfirmar")) %>'>

                                                    ✓

                                                </asp:LinkButton>

                                                <asp:LinkButton
                                                    runat="server"
                                                    CssClass="boton-accion boton-anular"
                                                    ToolTip="Anular pago"
                                                    CausesValidation="false"
                                                    CommandName="AnularPago"
                                                    CommandArgument='<%# Eval("IdPago") %>'
                                                    Visible='<%# Convert.ToBoolean(Eval("PuedeAnular")) %>'>

                                                    ×

                                                </asp:LinkButton>

                                                <asp:HyperLink
                                                    runat="server"
                                                    CssClass="boton-pdf"
                                                    Text="PDF"
                                                    ToolTip="Generar comprobante PDF"
                                                    NavigateUrl='<%# Eval("UrlPdf") %>'
                                                    Target="_blank"
                                                    Visible='<%# Convert.ToBoolean(Eval("PuedeGenerarPdf")) %>' />

                                            </div>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                                <EmptyDataTemplate>

                                    <div class="tabla-vacia">
                                        No hay pagos registrados.
                                    </div>

                                </EmptyDataTemplate>

                            </asp:GridView>

                        </div>

                    </div>

                </asp:Panel>

            </div>

        </main>

    </div>

    <asp:Panel ID="pnlRegistrarPago"
        runat="server"
        CssClass="modal-fondo"
        Visible="false">

        <div class="modal modal-registro">

            <div class="modal-encabezado">

                <div>

                    <p class="subtitulo">TECNOPHONE</p>

                    <h2>Registrar pago</h2>

                </div>

                <asp:Button ID="btnCerrarRegistro"
                    runat="server"
                    Text="×"
                    CssClass="cerrar-modal"
                    OnClick="btnCerrarModal_Click" />

            </div>

            <asp:Panel ID="pnlBuscarVenta"
                runat="server"
                CssClass="campo"
                DefaultButton="btnBuscarVenta">

                <label>Buscar venta</label>

                <div class="buscador">

                    <asp:TextBox ID="txtBuscarVenta"
                        runat="server"
                        CssClass="entrada"
                        MaxLength="100"
                        placeholder="Cliente, CI, celular o número de venta..." />

                    <asp:Button ID="btnBuscarVenta"
                        runat="server"
                        Text="Buscar"
                        CssClass="boton-blanco"
                        OnClick="btnBuscarVenta_Click" />

                </div>

            </asp:Panel>

            <div class="campo">

                <label>Venta</label>

                <asp:DropDownList ID="ddlVenta"
                    runat="server"
                    CssClass="entrada"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlVenta_SelectedIndexChanged" />

                <asp:Label ID="lblVentasDisponibles"
                    runat="server"
                    CssClass="texto-ayuda" />

            </div>

            <asp:Panel ID="pnlInformacionVenta"
                runat="server"
                CssClass="informacion-venta"
                Visible="false">

                <p class="subtitulo">DATOS DEL CLIENTE</p>

                <div class="cliente-nombre">

                    <asp:Label ID="lblNombreCliente" runat="server" />

                </div>

                <div class="datos-cliente">

                    <div>

                        <small>CI</small>

                        <asp:Label ID="lblCICliente" runat="server" />

                    </div>

                    <div>

                        <small>Teléfono</small>

                        <asp:Label ID="lblTelefonoCliente" runat="server" />

                    </div>

                    <div class="correo-cliente">

                        <small>Correo electrónico</small>

                        <asp:Label ID="lblCorreoCliente" runat="server" />

                    </div>

                </div>

                <asp:Panel ID="pnlClienteRegistro"
                    runat="server"
                    CssClass="panel-cliente"
                    Visible="false">

                    <p class="aviso-cliente">

                        Esta venta no tiene cliente asociado.
                        Seleccione al comprador registrado.

                    </p>

                    <div class="buscador">

                        <asp:TextBox ID="txtBuscarClienteRegistro"
                            runat="server"
                            CssClass="entrada"
                            MaxLength="100"
                            placeholder="Buscar cliente por nombre o CI..." />

                        <asp:Button ID="btnBuscarClienteRegistro"
                            runat="server"
                            Text="Buscar"
                            CssClass="boton-blanco"
                            OnClick="btnBuscarClienteRegistro_Click" />

                    </div>

                    <asp:DropDownList ID="ddlClienteRegistro"
                        runat="server"
                        CssClass="entrada espacio-superior" />

                    <asp:Button ID="btnAsignarClienteRegistro"
                        runat="server"
                        Text="Asignar cliente"
                        CssClass="boton-azul espacio-superior"
                        OnClick="btnAsignarClienteRegistro_Click" />

                </asp:Panel>

                <h3>Productos de la venta</h3>

                <asp:Repeater ID="rptProductosVenta" runat="server">

                    <ItemTemplate>

                        <div class="producto-venta">

                            <div class="imagen-producto">

                                <asp:Image
                                    runat="server"
                                    ImageUrl='<%# Eval("ImagenUrl") %>'
                                    Visible='<%# Convert.ToBoolean(Eval("TieneImagen")) %>' />

                                <asp:Panel
                                    runat="server"
                                    Visible='<%# !Convert.ToBoolean(Eval("TieneImagen")) %>'>

                                    <svg viewBox="0 0 24 24">
                                        <rect x="6" y="2" width="12" height="20" rx="2" />
                                        <path d="M11 18h2" />
                                    </svg>

                                </asp:Panel>

                            </div>

                            <div class="producto-datos">

                                <strong><%#: Eval("Nombre") %></strong>

                                <p>

                                    <%#: Eval("Marca") %>
                                    ·
                                    <%#: Eval("Modelo") %>

                                </p>

                                <small>
                                    Cantidad: <%#: Eval("Cantidad") %>
                                </small>

                            </div>

                            <strong>

                                Bs <%#: Eval("Importe", "{0:N2}") %>

                            </strong>

                        </div>

                    </ItemTemplate>

                </asp:Repeater>

                <div class="fila-resumen">

                    <span>Total de la venta</span>

                    <asp:Label ID="lblTotalVenta" runat="server" />

                </div>

                <div class="fila-resumen">

                    <span>Pagos confirmados</span>

                    <asp:Label ID="lblTotalPagado" runat="server" />

                </div>

                <div class="fila-resumen">

                    <span>Pagos pendientes</span>

                    <asp:Label ID="lblPagoPendiente" runat="server" />

                </div>

            </asp:Panel>

            <div class="campo">

                <label>Saldo disponible</label>

                <asp:TextBox ID="txtSaldo"
                    runat="server"
                    CssClass="entrada entrada-lectura"
                    ReadOnly="true"
                    Text="Bs 0,00" />

            </div>

            <div class="campo">

                <label>Monto (Bs)</label>

                <asp:TextBox ID="txtMonto"
                    runat="server"
                    CssClass="entrada"
                    MaxLength="12"
                    placeholder="Ingrese el monto" />

            </div>

            <div class="campo">

                <label>Método de pago</label>

                <asp:DropDownList ID="ddlMetodoPago"
                    runat="server"
                    CssClass="entrada">

                    <asp:ListItem Value="Efectivo">Efectivo</asp:ListItem>

                    <asp:ListItem Value="QR">QR</asp:ListItem>

                </asp:DropDownList>

            </div>

            <div class="campo">

                <label>Referencia</label>

                <asp:TextBox ID="txtReferencia"
                    runat="server"
                    CssClass="entrada"
                    MaxLength="50"
                    placeholder="Número de operación" />

            </div>

            <div class="campo">

                <label>Estado del pago</label>

                <asp:DropDownList ID="ddlEstadoPago"
                    runat="server"
                    CssClass="entrada">

                    <asp:ListItem Value="Confirmado">Confirmado</asp:ListItem>

                    <asp:ListItem Value="Pendiente">Pendiente</asp:ListItem>

                </asp:DropDownList>

            </div>

            <asp:Label ID="lblErrorRegistro"
                runat="server"
                CssClass="aviso-error"
                Visible="false" />

            <div class="modal-botones">

                <asp:Button ID="btnCancelarRegistro"
                    runat="server"
                    Text="Cancelar"
                    CssClass="boton-blanco"
                    OnClick="btnCerrarModal_Click" />

                <asp:Button ID="btnGuardarPago"
                    runat="server"
                    Text="Registrar pago"
                    CssClass="boton-azul"
                    Enabled="false"
                    OnClick="btnGuardarPago_Click" />

            </div>

        </div>

    </asp:Panel>

    <asp:Panel ID="pnlDetallePago"
        runat="server"
        CssClass="modal-fondo"
        Visible="false">

        <div class="modal modal-detalle">

            <div class="modal-encabezado">

                <div>

                    <p class="subtitulo">TECNOPHONE</p>

                    <h2>Detalle del pago</h2>

                </div>

                <asp:Button ID="btnCerrarDetalle"
                    runat="server"
                    Text="×"
                    CssClass="cerrar-modal"
                    OnClick="btnCerrarModal_Click" />

            </div>

            <div class="monto-destacado">

                <p>MONTO DEL PAGO</p>

                <asp:Label ID="lblDetalleMonto" runat="server" />

            </div>

            <div class="detalle-campos">

                <div class="dato">

                    <small>Número de pago</small>

                    <asp:Label ID="lblDetalleNumeroPago" runat="server" />

                </div>

                <div class="dato">

                    <small>Número de venta</small>

                    <asp:Label ID="lblDetalleNumeroVenta" runat="server" />

                </div>

                <div class="dato">

                    <small>Cliente</small>

                    <asp:Label ID="lblDetalleCliente" runat="server" />

                </div>

                <div class="dato">

                    <small>CI</small>

                    <asp:Label ID="lblDetalleCI" runat="server" />

                </div>

                <div class="dato">

                    <small>Teléfono</small>

                    <asp:Label ID="lblDetalleTelefono" runat="server" />

                </div>

                <div class="dato">

                    <small>Correo</small>

                    <asp:Label ID="lblDetalleCorreo" runat="server" />

                </div>

                <div class="dato">

                    <small>Atendido por</small>

                    <asp:Label ID="lblDetalleUsuario" runat="server" />

                </div>

                <div class="dato">

                    <small>Fecha</small>

                    <asp:Label ID="lblDetalleFecha" runat="server" />

                </div>

                <div class="dato">

                    <small>Método de pago</small>

                    <asp:Label ID="lblDetalleMetodo" runat="server" />

                </div>

                <div class="dato">

                    <small>Referencia</small>

                    <asp:Label ID="lblDetalleReferencia" runat="server" />

                </div>

                <div class="dato">

                    <small>Estado</small>

                    <asp:Label ID="lblDetalleEstado" runat="server" />

                </div>

                <div class="dato">

                    <small>Saldo pendiente</small>

                    <asp:Label ID="lblDetalleSaldo" runat="server" />

                </div>

            </div>

            <asp:Panel ID="pnlAsignarCliente"
                runat="server"
                CssClass="panel-cliente"
                Visible="false">

                <h3>Asignar cliente a la venta</h3>

                <p class="aviso-cliente">

                    Seleccione al cliente que realizó esta compra
                    para generar el comprobante con sus datos.

                </p>

                <div class="buscador">

                    <asp:TextBox ID="txtBuscarCliente"
                        runat="server"
                        CssClass="entrada"
                        MaxLength="100"
                        placeholder="Buscar cliente por nombre o CI..." />

                    <asp:Button ID="btnBuscarCliente"
                        runat="server"
                        Text="Buscar"
                        CssClass="boton-blanco"
                        OnClick="btnBuscarCliente_Click" />

                </div>

                <asp:DropDownList ID="ddlCliente"
                    runat="server"
                    CssClass="entrada espacio-superior" />

                <asp:Button ID="btnAsignarCliente"
                    runat="server"
                    Text="Guardar cliente de la venta"
                    CssClass="boton-azul espacio-superior"
                    OnClick="btnAsignarCliente_Click" />

                <asp:Label ID="lblErrorCliente"
                    runat="server"
                    CssClass="aviso-error"
                    Visible="false" />

            </asp:Panel>

            <h3 class="titulo-productos">

                Productos comprados

            </h3>

            <div class="contenedor-tabla">

                <asp:GridView ID="gvDetalleProductos"
                    runat="server"
                    AutoGenerateColumns="false"
                    GridLines="None"
                    CssClass="tabla-detalle">

                    <Columns>

                        <asp:BoundField
                            DataField="Nombre"
                            HeaderText="PRODUCTO" />

                        <asp:BoundField
                            DataField="Modelo"
                            HeaderText="MODELO" />

                        <asp:BoundField
                            DataField="Cantidad"
                            HeaderText="CANTIDAD" />

                        <asp:BoundField
                            DataField="PrecioUnitario"
                            HeaderText="PRECIO"
                            DataFormatString="Bs {0:N2}" />

                        <asp:BoundField
                            DataField="Importe"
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

                <asp:HyperLink ID="lnkGenerarPdf"
                    runat="server"
                    Text="Generar comprobante PDF"
                    CssClass="boton-azul"
                    Target="_blank"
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
                    Text="Cancelar"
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