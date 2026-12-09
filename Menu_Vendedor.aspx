<%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Menu_Vendedor.aspx.cs" Inherits="Sistema_Tienda_Celulares.Menu_Vendedor" %>

<!DOCTYPE html>
<html lang="es">

<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Inicio - TecnoPhone</title>

    <link href="Content/Menu_Vendedor.css?v=500" rel="stylesheet" />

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

                <a href="Menu_Vendedor.aspx" class="boton-menu activo">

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

                <a href="Ventas_Vendedor.aspx" class="boton-menu">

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

                        <asp:Label ID="lblInicialMenu"
                            runat="server" />

                    </div>

                    <div>

                        <strong>

                            <asp:Label ID="lblUsuarioMenu"
                                runat="server" />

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

                    <p>Inicio</p>

                </div>

                <div class="usuario-superior">

                    <div class="avatar">

                        <asp:Label ID="lblInicial"
                            runat="server" />

                    </div>

                    <div>

                        <strong>

                            <asp:Label ID="lblUsuario"
                                runat="server" />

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
                    CssClass="aviso-error"
                    Visible="false" />

                <asp:Panel ID="pnlContenido"
                    runat="server"
                    Visible="false">

                    <div class="encabezado">

                        <div>

                            <p class="subtitulo">PANEL PRINCIPAL</p>

                            <h1>Inicio</h1>

                            <p class="descripcion">
                                Resumen general de ventas e inventario.
                            </p>

                        </div>

                        <asp:Button ID="btnNuevaVenta"
                            runat="server"
                            Text="+ Nueva venta"
                            CssClass="boton-azul"
                            CausesValidation="false"
                            OnClick="btnNuevaVenta_Click" />

                    </div>

                    <div class="tarjetas">

                        <div class="tarjeta">

                            <div class="icono-tarjeta azul">

                                <svg viewBox="0 0 24 24">
                                    <rect x="6" y="2" width="12" height="20" rx="2" />
                                    <path d="M11 18h2" />
                                </svg>

                            </div>

                            <div class="datos-tarjeta">

                                <p>Total de productos</p>

                                <h2>

                                    <asp:Label ID="lblTotalProductos"
                                        runat="server"
                                        Text="0" />

                                </h2>

                                <small>

                                    <asp:Label ID="lblProductosActivos"
                                        runat="server"
                                        Text="0 activos" />

                                </small>

                            </div>

                        </div>

                        <div class="tarjeta">

                            <div class="icono-tarjeta verde">

                                <svg viewBox="0 0 24 24">
                                    <path d="M5 3l3 2 4-2 4 2 3-2v18l-3-2-4 2-4-2-3 2Z" />
                                    <path d="M9 9h6M9 13h6M9 17h4" />
                                </svg>

                            </div>

                            <div class="datos-tarjeta">

                                <p>Total de ventas</p>

                                <h2>

                                    <asp:Label ID="lblTotalVentas"
                                        runat="server"
                                        Text="0" />

                                </h2>

                                <small>

                                    <asp:Label ID="lblVentasConfirmadas"
                                        runat="server"
                                        Text="0 confirmadas" />

                                </small>

                            </div>

                        </div>

                        <div class="tarjeta">

                            <div class="icono-tarjeta morado">

                                <svg viewBox="0 0 24 24">
                                    <circle cx="9" cy="7" r="4" />
                                    <path d="M2 21v-3a7 7 0 0 1 14 0v3" />
                                    <path d="M17 3a4 4 0 0 1 0 8M18 14a5 5 0 0 1 4 5v2" />
                                </svg>

                            </div>

                            <div class="datos-tarjeta">

                                <p>Total de clientes</p>

                                <h2>

                                    <asp:Label ID="lblTotalClientes"
                                        runat="server"
                                        Text="0" />

                                </h2>

                                <small>Clientes registrados</small>

                            </div>

                        </div>

                        <div class="tarjeta">

                            <div class="icono-tarjeta amarillo">

                                <svg viewBox="0 0 24 24">
                                    <path d="M3 7l9-5 9 5v10l-9 5-9-5Z" />
                                    <path d="M3 7l9 5 9-5M12 12v10" />
                                </svg>

                            </div>

                            <div class="datos-tarjeta">

                                <p>Stock bajo</p>

                                <h2>

                                    <asp:Label ID="lblStockBajo"
                                        runat="server"
                                        Text="0" />

                                </h2>

                                <small>Requieren atención</small>

                            </div>

                        </div>

                    </div>

                    <section class="panel-ventas">

                        <div class="encabezado-tabla">

                            <div>

                                <h3>Últimas ventas</h3>

                                <p>Operaciones más recientes</p>

                            </div>

                            <asp:HyperLink ID="lnkVerTodas"
                                runat="server"
                                NavigateUrl="~/Ventas_Vendedor.aspx"
                                CssClass="ver-todas"
                                Text="Ver todas ›" />

                        </div>

                        <div class="contenedor-tabla">

                            <asp:GridView ID="gvVentas"
                                runat="server"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                ShowHeaderWhenEmpty="true"
                                CssClass="tabla-ventas">

                                <Columns>

                                    <asp:BoundField
                                        DataField="NumeroVenta"
                                        HeaderText="VENTA" />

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

                                </Columns>

                                <EmptyDataTemplate>

                                    <div class="tabla-vacia">
                                        No hay ventas registradas.
                                    </div>

                                </EmptyDataTemplate>

                            </asp:GridView>

                        </div>

                    </section>

                </asp:Panel>

            </div>

        </main>

    </div>

</form>

</body>
</html>