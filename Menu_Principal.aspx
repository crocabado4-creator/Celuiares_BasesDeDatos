   
<%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Menu_Principal.aspx.cs" Inherits="Sistema_Tienda_Celulares.Menu_Principal" %>

<!DOCTYPE html>
<html lang="es">

<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Inicio - TecnoPhone</title>

    <link href="Content/Menu_Principal.css" rel="stylesheet" />

</head>

<body>

    <form id="form1" runat="server">

        <div class="estructura">

            <!-- MENU LATERAL -->

            <aside class="menu-lateral">

                <div class="logo">
                    TECNO<span>PHONE</span>
                    <p>VENTAS E INVENTARIO</p>
                </div>

                <!-- SUCURSAL -->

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

                <!-- OPCIONES DEL MENU -->

                <nav class="menu">

                    <a href="Menu_Principal.aspx" class="boton-menu activo">

                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <rect x="3" y="3" width="7" height="7" rx="1" />
                            <rect x="14" y="3" width="7" height="7" rx="1" />
                            <rect x="3" y="14" width="7" height="7" rx="1" />
                            <rect x="14" y="14" width="7" height="7" rx="1" />
                        </svg>

                        <span>Inicio</span>

                    </a>

                    <a href="Productos.aspx" class="boton-menu">

                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <rect x="6" y="2" width="12" height="20" rx="2" />
                            <path d="M11 18h2" />
                        </svg>

                        <span>Productos</span>

                    </a>

                    <a href="Marcas.aspx" class="boton-menu">

                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <rect x="7" y="3" width="10" height="18" rx="1" />
                            <path d="M7 9H3v12h4 M17 9h4v12h-4 M10 7h4 M10 11h4 M10 15h4" />
                        </svg>

                        <span>Marcas</span>

                    </a>

                    <a href="Categorias.aspx" class="boton-menu">

                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <path d="M3 3h8l10 10-8 8L3 11Z" />
                            <circle cx="7.5" cy="7.5" r="1.5" />
                        </svg>

                        <span>Categorías</span>

                    </a>

                    <a href="Inventario.aspx" class="boton-menu">

                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <path d="M12 2l5 3-5 3-5-3Z M7 5v6l5 3 5-3V5 M12 8v6" />
                            <path d="M7 11l-5 3v5l5 3 5-3v-5 M2 14l5 3 5-3 M7 17v5" />
                            <path d="M17 11l5 3v5l-5 3-5-3 M12 14l5 3 5-3 M17 17v5" />
                        </svg>

                        <span>Inventario</span>

                    </a>

                    <a href="Proveedores.aspx" class="boton-menu">

                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <path d="M3 9l3-6h12l3 6v3H3Z M5 12v9h14v-9 M9 21v-6h6v6" />
                        </svg>

                        <span>Proveedores</span>

                    </a>

                    <a href="Compras.aspx" class="boton-menu">

                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <rect x="2" y="4" width="13" height="13" rx="1" />
                            <path d="M15 8h4l3 4v5h-7" />
                            <circle cx="6" cy="18" r="2" />
                            <circle cx="18" cy="18" r="2" />
                        </svg>

                        <span>Compras</span>

                    </a>

                    <a href="Clientes.aspx" class="boton-menu">

                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <circle cx="9" cy="7" r="4" />
                            <path d="M2 21v-3a7 7 0 0 1 14 0v3 M17 3a4 4 0 0 1 0 8 M18 14a5 5 0 0 1 4 5v2" />
                        </svg>

                        <span>Clientes</span>

                    </a>

                    <a href="Ventas.aspx" class="boton-menu">

                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <path d="M4 3l4 2 4-2 4 2 4-2v18l-4-2-4 2-4-2-4 2Z M8 9h8 M8 13h8 M8 17h5" />
                        </svg>

                        <span>Ventas</span>

                    </a>

                    <a href="Pagos.aspx" class="boton-menu">

                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <rect x="2" y="4" width="20" height="16" rx="2" />
                            <path d="M2 9h20 M6 15h5" />
                        </svg>

                        <span>Pagos</span>

                    </a>

                    <a href="Usuarios.aspx" class="boton-menu">

                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <circle cx="12" cy="7" r="4" />
                            <path d="M4 22v-3a8 8 0 0 1 16 0v3" />
                        </svg>

                        <span>Usuarios</span>

                    </a>

                    <a href="Reportes.aspx" class="boton-menu">

                        <svg class="icono-menu" viewBox="0 0 24 24">
                            <path d="M4 2h11l5 5v15H4Z M15 2v5h5 M8 18v-4 M12 18v-7 M16 18v-5" />
                        </svg>

                        <span>Reportes</span>

                    </a>

                </nav>

                <!-- PARTE INFERIOR -->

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

                            <asp:Label ID="lblUsuarioMenu"
                                runat="server"
                                CssClass="nombre-usuario" />

                            <p>

                                <asp:Label ID="lblRolMenu"
                                    runat="server" />

                            </p>

                        </div>

                    </div>

                </div>

            </aside>


            <!-- CONTENIDO PRINCIPAL -->

            <main class="principal">

                <!-- BARRA SUPERIOR -->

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

                        <div class="datos-usuario">

                            <asp:Label ID="lblUsuario"
                                runat="server"
                                CssClass="nombre-usuario" />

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

                </header>


                <!-- PANEL PRINCIPAL -->

                <div class="contenido">

                    <div class="encabezado">

                        <div>

                            <p class="subtitulo">
                                PANEL PRINCIPAL
                            </p>

                            <h1>Inicio</h1>

                            <p class="descripcion">
                                Resumen general de ventas e inventario.
                            </p>

                        </div>

                        <!-- ACCESOS RAPIDOS -->

                        <div class="acciones">

                            <a href="Ventas.aspx" class="boton-azul">

                                <svg class="icono-boton" viewBox="0 0 24 24">
                                    <path d="M2 3h3l3 13h12l2-10H6" />
                                    <circle cx="9" cy="21" r="1" />
                                    <circle cx="19" cy="21" r="1" />
                                </svg>

                                Nueva venta

                            </a>

                            <a href="Productos.aspx" class="boton-blanco">

                                <svg class="icono-boton" viewBox="0 0 24 24">
                                    <path d="M12 4v16 M4 12h16" />
                                </svg>

                                Registrar producto

                            </a>

                            <a href="Compras.aspx" class="boton-blanco">

                                <svg class="icono-boton" viewBox="0 0 24 24">
                                    <rect x="2" y="4" width="13" height="13" rx="1" />
                                    <path d="M15 8h4l3 4v5h-7" />
                                    <circle cx="6" cy="18" r="2" />
                                    <circle cx="18" cy="18" r="2" />
                                </svg>

                                Registrar compra

                            </a>

                        </div>

                    </div>


                    <!-- TARJETAS DE INFORMACION -->

                    <div class="tarjetas">

                        <!-- TOTAL PRODUCTOS -->

                        <div class="tarjeta">

                            <div class="tarjeta-icono azul">

                                <svg viewBox="0 0 24 24">
                                    <rect x="6" y="2" width="12" height="20" rx="2" />
                                    <path d="M11 18h2" />
                                </svg>

                            </div>

                            <div class="informacion-tarjeta">

                                <p>Total de productos</p>

                                <asp:Label ID="lblProductos"
                                    runat="server"
                                    CssClass="cantidad" />

                                <asp:Label ID="lblProductosActivos"
                                    runat="server"
                                    CssClass="detalle" />

                            </div>

                        </div>


                        <!-- TOTAL VENTAS -->

                        <div class="tarjeta">

                            <div class="tarjeta-icono verde">

                                <svg viewBox="0 0 24 24">
                                    <path d="M4 3l4 2 4-2 4 2 4-2v18l-4-2-4 2-4-2-4 2Z M8 9h8 M8 13h8 M8 17h5" />
                                </svg>

                            </div>

                            <div class="informacion-tarjeta">

                                <p>Total de ventas</p>

                                <asp:Label ID="lblVentas"
                                    runat="server"
                                    CssClass="cantidad" />

                                <asp:Label ID="lblVentasConfirmadas"
                                    runat="server"
                                    CssClass="detalle" />

                            </div>

                        </div>


                        <!-- TOTAL CLIENTES -->

                        <div class="tarjeta">

                            <div class="tarjeta-icono morado">

                                <svg viewBox="0 0 24 24">
                                    <circle cx="9" cy="7" r="4" />
                                    <path d="M2 21v-3a7 7 0 0 1 14 0v3 M17 3a4 4 0 0 1 0 8 M18 14a5 5 0 0 1 4 5v2" />
                                </svg>

                            </div>

                            <div class="informacion-tarjeta">

                                <p>Total de clientes</p>

                                <asp:Label ID="lblClientes"
                                    runat="server"
                                    CssClass="cantidad" />

                                <span class="detalle">
                                    Clientes registrados
                                </span>

                            </div>

                        </div>


                        <!-- STOCK BAJO -->

                        <div class="tarjeta">

                            <div class="tarjeta-icono amarillo">

                                <svg viewBox="0 0 24 24">
                                    <path d="M12 2l9 5v10l-9 5-9-5V7Z M3 7l9 5 9-5 M12 12v10 M7.5 4.5l9 5" />
                                </svg>

                            </div>

                            <div class="informacion-tarjeta">

                                <p>Stock bajo</p>

                                <asp:Label ID="lblStockBajo"
                                    runat="server"
                                    CssClass="cantidad" />

                                <span class="detalle detalle-stock">
                                    Requieren atención
                                </span>

                            </div>

                        </div>

                    </div>


                    <!-- ULTIMAS VENTAS -->

                    <div class="panel-ventas">

                        <div class="encabezado-tabla">

                            <div>

                                <h2>Últimas ventas</h2>

                                <p>Operaciones más recientes</p>

                            </div>

                            <div class="ver-todas">

                                <a href="Ventas.aspx">
                                    Ver todas &gt;
                                </a>

                            </div>

                        </div>

                        <div class="contenedor-tabla">

                            <asp:GridView ID="gvVentas"
                                runat="server"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                CssClass="tabla-ventas"
                                ShowHeaderWhenEmpty="true"
                                EmptyDataText="No hay ventas para mostrar.">

                                <EmptyDataRowStyle CssClass="sin-datos" />

                                <Columns>

                                    <asp:BoundField
                                        DataField="IdVenta"
                                        HeaderText="VENTA"
                                        DataFormatString="V-{0:D6}" />

                                    <asp:BoundField
                                        DataField="Cliente"
                                        HeaderText="CLIENTE" />

                                    <asp:BoundField
                                        DataField="Vendedor"
                                        HeaderText="USUARIO" />

                                    <asp:BoundField
                                        DataField="FechaVenta"
                                        HeaderText="FECHA"
                                        DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                                    <asp:BoundField
                                        DataField="Total"
                                        HeaderText="TOTAL"
                                        DataFormatString="Bs {0:N2}">

                                        <ItemStyle CssClass="total-venta" />

                                    </asp:BoundField>

                                    <asp:TemplateField HeaderText="ESTADO">

                                        <ItemTemplate>

                                            <span class='<%# ClaseEstado(Eval("Estado")) %>'>

                                                <%#: Eval("Estado") %>

                                            </span>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                            </asp:GridView>

                        </div>

                    </div>

                </div>

            </main>

        </div>

    </form>

</body>

</html>
