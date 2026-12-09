<%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Productos_Vendedor.aspx.cs" Inherits="Sistema_Tienda_Celulares.Productos_Vendedor" %>

<!DOCTYPE html>
<html lang="es">

<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Productos - TecnoPhone</title>

    <link href="Content/Productos_Vendedor.css?v=700" rel="stylesheet" />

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

                <a href="Productos_Vendedor.aspx" class="boton-menu activo">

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

                    <p>Productos</p>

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

                <asp:Panel ID="pnlProductos"
                    runat="server"
                    Visible="false">

                    <div class="encabezado">

                        <div>

                            <p class="subtitulo">CATÁLOGO</p>

                            <h1>Productos</h1>

                            <p class="descripcion">
                                Consulta celulares, accesorios, precios y disponibilidad.
                            </p>

                        </div>

                    </div>

                    <div class="panel-productos">

                        <asp:Panel ID="pnlBusqueda"
                            runat="server"
                            CssClass="barra-busqueda"
                            DefaultButton="btnBuscar">

                            <div class="buscador">

                                <svg viewBox="0 0 24 24">
                                    <circle cx="10" cy="10" r="6" />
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
                                CssClass="filtro-categoria"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlFiltroCategoria_SelectedIndexChanged" />

                            <asp:Button ID="btnBuscar"
                                runat="server"
                                Text="Buscar"
                                CssClass="boton-blanco boton-buscar"
                                OnClick="btnBuscar_Click" />

                            <asp:Button ID="btnLimpiar"
                                runat="server"
                                Text="↶ Limpiar búsqueda"
                                CssClass="boton-limpiar"
                                OnClick="btnLimpiar_Click" />

                            <asp:Label ID="lblTotal"
                                runat="server"
                                Text="0 productos"
                                CssClass="total-productos" />

                        </asp:Panel>

                        <div class="contenedor-tabla">

                            <asp:GridView ID="gvProductos"
                                runat="server"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                ShowHeaderWhenEmpty="true"
                                CssClass="tabla-productos"
                                OnRowCommand="gvProductos_RowCommand">

                                <Columns>

                                    <asp:BoundField
                                        DataField="Codigo"
                                        HeaderText="CÓDIGO" />

                                    <asp:TemplateField HeaderText="NOMBRE">

                                        <ItemTemplate>

                                            <div class="producto-nombre">

                                                <div class='<%# Eval("ClaseImagen") %>'>

                                                    <asp:Image runat="server"
                                                        CssClass="imagen-producto"
                                                        ImageUrl='<%# Eval("ImagenUrl") %>'
                                                        AlternateText='<%# Eval("Nombre") %>'
                                                        Visible='<%# Convert.ToBoolean(Eval("TieneImagen")) %>' />

                                                    <asp:Panel runat="server"
                                                        CssClass="icono-producto"
                                                        Visible='<%# !Convert.ToBoolean(Eval("TieneImagen")) %>'>

                                                        <svg viewBox="0 0 24 24">
                                                            <rect x="6" y="2" width="12" height="20" rx="2" />
                                                            <path d="M11 18h2" />
                                                        </svg>

                                                    </asp:Panel>

                                                </div>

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
                                        HeaderText="MODELO" />

                                    <asp:BoundField
                                        DataField="PrecioCompra"
                                        HeaderText="PRECIO COMPRA"
                                        DataFormatString="Bs {0:N2}" />

                                    <asp:TemplateField HeaderText="PRECIO VENTA">

                                        <ItemTemplate>

                                            <strong class="precio-venta">

                                                Bs <%#: Eval("PrecioVenta", "{0:N2}") %>

                                            </strong>

                                        </ItemTemplate>

                                    </asp:TemplateField>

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

                                    <asp:TemplateField HeaderText="DETALLE">

                                        <ItemTemplate>

                                            <asp:Button runat="server"
                                                Text="Ver detalle"
                                                CssClass="boton-detalle"
                                                ToolTip="Consultar información del producto"
                                                CausesValidation="false"
                                                CommandName="VerProducto"
                                                CommandArgument='<%# Eval("IdProducto") %>' />

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                                <EmptyDataTemplate>

                                    <div class="tabla-vacia">

                                        <svg viewBox="0 0 24 24">
                                            <rect x="6" y="2" width="12" height="20" rx="2" />
                                            <path d="M11 18h2" />
                                        </svg>

                                        <p>No hay productos registrados.</p>

                                    </div>

                                </EmptyDataTemplate>

                            </asp:GridView>

                        </div>

                    </div>

                </asp:Panel>

            </div>

        </main>

    </div>

    <asp:Panel ID="pnlDetalleProducto"
        runat="server"
        CssClass="modal-fondo"
        Visible="false">

        <div class="modal-producto">

            <div class="modal-encabezado">

                <div>

                    <p class="subtitulo">
                        TECNOPHONE · CATÁLOGO
                    </p>

                    <h2>Detalle del producto</h2>

                </div>

                <asp:Button ID="btnCerrarDetalle"
                    runat="server"
                    Text="×"
                    CssClass="cerrar-modal"
                    CausesValidation="false"
                    OnClick="btnCerrarDetalle_Click" />

            </div>

            <div class="detalle-distribucion">

                <div class="detalle-imagen">

                    <asp:Image ID="imgDetalle"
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

                    <p class="marca-detalle">

                        <asp:Label ID="lblDetalleMarca"
                            runat="server" />

                        ·

                        <asp:Label ID="lblDetalleCategoria"
                            runat="server" />

                    </p>

                    <h2 class="nombre-detalle">

                        <asp:Label ID="lblDetalleNombre"
                            runat="server" />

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

                                <asp:Label ID="lblDetalleCodigo"
                                    runat="server" />

                            </strong>

                        </div>

                        <div class="dato-producto">

                            <span>Modelo</span>

                            <strong>

                                <asp:Label ID="lblDetalleModelo"
                                    runat="server" />

                            </strong>

                        </div>

                        <div class="dato-producto">

                            <span>Precio de compra</span>

                            <strong>

                                <asp:Label ID="lblDetallePrecioCompra"
                                    runat="server" />

                            </strong>

                        </div>

                        <div class="dato-producto">

                            <span>Stock disponible</span>

                            <strong>

                                <asp:Label ID="lblDetalleStock"
                                    runat="server" />

                            </strong>

                        </div>

                        <div class="dato-producto">

                            <span>Stock mínimo</span>

                            <strong>

                                <asp:Label ID="lblDetalleStockMinimo"
                                    runat="server" />

                            </strong>

                        </div>

                        <div class="dato-producto">

                            <span>Disponibilidad</span>

                            <strong>

                                <asp:Label ID="lblDisponibilidad"
                                    runat="server" />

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

            <div class="modal-botones">

                <asp:Button ID="btnAceptarDetalle"
                    runat="server"
                    Text="Cerrar"
                    CssClass="boton-azul"
                    CausesValidation="false"
                    OnClick="btnCerrarDetalle_Click" />

            </div>

        </div>

    </asp:Panel>

</form>

</body>

</html>