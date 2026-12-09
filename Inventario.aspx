<%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Inventario.aspx.cs" Inherits="Sistema_Tienda_Celulares.Inventario" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Inventario - TecnoPhone</title>
    <link href="Content/Productos.css?v=3" rel="stylesheet" />
    <link href="Content/Inventario.css?v=1" rel="stylesheet" />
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
                    <a href="Inventario.aspx" class="boton-menu activo">
                        <svg class="icono-menu" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                            <path d="M12 2l5 3-5 3-5-3Z M7 5v6l5 3 5-3V5 M12 8v6" />
                            <path d="M7 11l-5 3v5l5 3 5-3v-5 M2 14l5 3 5-3 M7 17v5" />
                            <path d="M17 11l5 3v5l-5 3-5-3 M12 14l5 3 5-3 M17 17v5" />
                        </svg>
                        <span>Inventario</span>
                    </a>
                    <a href="Proveedores.aspx" class="boton-menu">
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
                        <p>Inventario</p>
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
                            <p class="subtitulo">INVENTARIO</p>
                            <h1>Inventario</h1>
                            <p class="descripcion">Consulta el stock actualizado por compras y ventas.</p>
                        </div>
                        <div class="acciones">
                            <asp:Button ID="btnActualizar" runat="server" Text="↻ Actualizar lista" CssClass="boton-blanco" CausesValidation="false" OnClick="btnActualizar_Click" />
                            <asp:Button ID="btnStockBajo" runat="server" Text="🔔 Ver stock bajo" CssClass="boton-azul" CausesValidation="false" OnClick="btnStockBajo_Click" />
                        </div>
                    </div>

                    <%-- TARJETAS KPI --%>
                    <div class="tarjetas-kpi">
                        <div class="tarjeta-kpi">
                            <div class="kpi-icono kpi-azul">
                                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                    <path d="M12 2l5 3-5 3-5-3Z M7 5v6l5 3 5-3V5 M7 11l-5 3v5l5 3 5-3v-5 M17 11l5 3v5l-5 3-5-3" />
                                </svg>
                            </div>
                            <div class="kpi-info">
                                <span>Total de productos</span>
                                <strong><asp:Label ID="lblKpiTotal" runat="server" Text="0" /></strong>
                                <small class="texto-azul">Registrados</small>
                            </div>
                        </div>

                        <div class="tarjeta-kpi">
                            <div class="kpi-icono kpi-verde">
                                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                    <path d="M21 16V8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16z" />
                                    <polyline points="9 12 11 14 15 10" />
                                </svg>
                            </div>
                            <div class="kpi-info">
                                <span>Disponibles</span>
                                <strong><asp:Label ID="lblKpiDisponibles" runat="server" Text="0" /></strong>
                                <small class="texto-verde">Stock suficiente</small>
                            </div>
                        </div>

                        <div class="tarjeta-kpi">
                            <div class="kpi-icono kpi-amarillo">
                                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                    <path d="M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9" />
                                    <path d="M13.73 21a2 2 0 0 1-3.46 0" />
                                </svg>
                            </div>
                            <div class="kpi-info">
                                <span>Stock bajo</span>
                                <strong><asp:Label ID="lblKpiStockBajo" runat="server" Text="0" /></strong>
                                <small class="texto-amarillo">Requieren reposición</small>
                            </div>
                        </div>

                        <div class="tarjeta-kpi">
                            <div class="kpi-icono kpi-rojo">
                                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                    <path d="M21 16V8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16z" />
                                    <line x1="9" y1="9" x2="15" y2="15" /><line x1="15" y1="9" x2="9" y2="15" />
                                </svg>
                            </div>
                            <div class="kpi-info">
                                <span>Agotados</span>
                                <strong><asp:Label ID="lblKpiAgotados" runat="server" Text="0" /></strong>
                                <small class="texto-rojo">Sin existencias</small>
                            </div>
                        </div>
                    </div>

                    <%-- PANEL DE INVENTARIO --%>
                    <div class="panel-productos">
                        <div class="barra-busqueda">
                            <div class="buscador">
                                <svg class="icono-buscar" width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor">
                                    <circle cx="10.5" cy="10.5" r="6.5" /><path d="M16 16l5 5" />
                                </svg>
                                <asp:TextBox ID="txtBuscar" runat="server" CssClass="entrada-buscar" MaxLength="100" placeholder="Buscar producto..." />
                            </div>
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar producto" CssClass="boton-buscar" CausesValidation="false" OnClick="btnBuscar_Click" />
                            <asp:Label ID="lblTotalRegistros" runat="server" CssClass="total-registros" />
                        </div>

                        <div class="contenedor-productos">
                            <asp:GridView ID="gvInventario" runat="server" AutoGenerateColumns="false" GridLines="None"
                                CssClass="tabla-productos" ShowHeaderWhenEmpty="true" EmptyDataText="No hay productos en inventario.">
                                <EmptyDataRowStyle CssClass="sin-productos" />
                                <Columns>
                                    <asp:BoundField DataField="Codigo" HeaderText="CÓDIGO" />
                                    <asp:TemplateField HeaderText="NOMBRE">
                                        <ItemTemplate>
                                            <strong><%#: Eval("Nombre") %></strong>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Marca" HeaderText="MARCA" />
                                    <asp:BoundField DataField="Categoria" HeaderText="CATEGORÍA" />
                                    <asp:TemplateField HeaderText="STOCK ACTUAL">
                                        <ItemTemplate>
                                            <strong><%#: Eval("Stock") %></strong>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="StockMinimo" HeaderText="STOCK MÍNIMO" />
                                    <asp:TemplateField HeaderText="ESTADO">
                                        <ItemTemplate>
                                            <span class='<%# Convert.ToInt64(Eval("Stock")) == 0 ? "estado-agotado" : (Convert.ToInt64(Eval("Stock")) <= Convert.ToInt32(Eval("StockMinimo")) ? "estado-bajo" : "estado-suficiente") %>'>
                                                ● <%# Convert.ToInt64(Eval("Stock")) == 0 ? "Agotado" : (Convert.ToInt64(Eval("Stock")) <= Convert.ToInt32(Eval("StockMinimo")) ? "Stock bajo" : "Stock suficiente") %>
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