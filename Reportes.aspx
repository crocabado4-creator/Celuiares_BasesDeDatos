    <%@ Page Language="C#" AutoEventWireup="true" Culture="es-BO" CodeBehind="Reportes.aspx.cs" Inherits="Sistema_Tienda_Celulares.Reportes" %>

<!DOCTYPE html>
<html lang="es">

<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Reportes - TecnoPhone</title>

    <link href="Content/Reportes.css?v=2028" rel="stylesheet" />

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

                    <div class="datos-sucursal">

                        <strong>Sucursal Central</strong>

                        <p>La Paz, Bolivia</p>

                    </div>

                </div>

                <nav class="menu">

                    <a href="Menu_Principal.aspx" class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <rect x="3" y="3" width="7" height="7" rx="1" />
                            <rect x="14" y="3" width="7" height="7" rx="1" />
                            <rect x="3" y="14" width="7" height="7" rx="1" />
                            <rect x="14" y="14" width="7" height="7" rx="1" />
                        </svg>

                        Inicio

                    </a>

                    <a href="Productos.aspx" class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <rect x="6" y="2" width="12" height="20" rx="2" />
                            <path d="M11 18h2" />
                        </svg>

                        Productos

                    </a>

                    <a href="Marcas.aspx" class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <path d="M3 21V8h7v13M10 21V3h7v18M17 21V11h4v10M2 21h20" />
                        </svg>

                        Marcas

                    </a>

                    <a href="Categorias.aspx" class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <path d="M3 3h9l9 9-9 9-9-9Z" />
                            <circle cx="8" cy="8" r="1" />
                        </svg>

                        Categorías

                    </a>

                    <a href="Inventario.aspx" class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <path d="M12 2l9 5v10l-9 5-9-5V7Z" />
                            <path d="M3 7l9 5 9-5M12 12v10" />
                        </svg>

                        Inventario

                    </a>

                    <a href="Proveedores.aspx" class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <path d="M3 9l3-6h12l3 6v3H3Z" />
                            <path d="M5 12v9h14v-9M9 21v-6h6v6" />
                        </svg>

                        Proveedores

                    </a>

                    <a href="Compras.aspx" class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <rect x="2" y="4" width="13" height="13" rx="1" />
                            <path d="M15 9h4l3 4v4h-7" />
                            <circle cx="6" cy="18" r="2" />
                            <circle cx="18" cy="18" r="2" />
                        </svg>

                        Compras

                    </a>

                    <a href="Clientes.aspx" class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <circle cx="9" cy="7" r="4" />
                            <path d="M2 21v-3a7 7 0 0 1 14 0v3M17 3a4 4 0 0 1 0 8M18 14a5 5 0 0 1 4 5v2" />
                        </svg>

                        Clientes

                    </a>

                    <a href="Ventas.aspx" class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <path d="M5 3l3 2 4-2 4 2 3-2v18l-3-2-4 2-4-2-3 2Z" />
                            <path d="M9 9h6M9 13h6M9 17h4" />
                        </svg>

                        Ventas

                    </a>

                    <a href="Pagos.aspx" class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <rect x="3" y="4" width="18" height="16" rx="2" />
                            <path d="M3 8h18M3 13h5l2 3h4l2-3h5" />
                        </svg>

                        Pagos

                    </a>

                    <a href="Usuarios.aspx" class="boton-menu">

                        <svg viewBox="0 0 24 24">
                            <circle cx="12" cy="7" r="4" />
                            <path d="M4 22v-3a8 8 0 0 1 16 0v3" />
                        </svg>

                        Usuarios

                    </a>

                    <a href="Reportes.aspx" class="boton-menu activo">

                        <svg viewBox="0 0 24 24">
                            <path d="M5 2h10l4 4v16H5Z" />
                            <path d="M14 2v5h5M9 18v-4M12 18v-7M15 18v-3" />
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

                        <p>Reportes</p>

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
                            Text="Cerrar sesión"
                            CssClass="boton-cerrar"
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

                                <p class="subtitulo">REPORTES</p>

                                <h1>Reportes</h1>

                                <p class="descripcion">
                                    Genera consultas y reportes en PDF.
                                </p>

                            </div>

                            <div class="acciones-reportes">

                                <button ID="btnVolver"
                                    runat="server"
                                    type="submit"
                                    class="boton-reporte boton-volver"
                                    onserverclick="btnVolver_Click">

                                    <svg viewBox="0 0 24 24">
                                        <path d="M15 5l-7 7 7 7" />
                                    </svg>

                                    Volver

                                </button>

                                <button ID="btnImprimir"
                                    runat="server"
                                    type="submit"
                                    class="boton-reporte boton-imprimir"
                                    title="Generar PDF del día actual"
                                    onserverclick="btnImprimir_Click">

                                    <svg viewBox="0 0 24 24">
                                        <path d="M6 8V3h12v5M6 17H3V8h18v9h-3M6 14h12v8H6Z" />
                                        <path d="M17 11h1" />
                                    </svg>

                                    Imprimir

                                </button>

                                <button ID="btnGenerar"
                                    runat="server"
                                    type="submit"
                                    class="boton-reporte boton-generar"
                                    onserverclick="btnGenerar_Click">

                                    <svg viewBox="0 0 24 24">
                                        <path d="M5 2h10l4 4v16H5Z" />
                                        <path d="M14 2v5h5M9 18v-4M12 18v-7M15 18v-3" />
                                    </svg>

                                    Generar reporte

                                </button>

                            </div>

                        </div>

                        <div class="panel-filtros-reportes">

                            <div class="filtros-reportes">

                                <div class="campo-reporte">

                                    <asp:Label
                                        runat="server"
                                        AssociatedControlID="ddlTipoReporte"
                                        Text="Tipo de reporte" />

                                    <asp:DropDownList ID="ddlTipoReporte"
                                        runat="server"
                                        CssClass="entrada">

                                        <asp:ListItem Value="Ventas">
                                            Reporte de ventas
                                        </asp:ListItem>

                                        <asp:ListItem Value="Compras">
                                            Reporte de compras
                                        </asp:ListItem>

                                        <asp:ListItem Value="Pagos">
                                            Reporte de pagos
                                        </asp:ListItem>

                                        <asp:ListItem Value="Inventario">
                                            Reporte de inventario
                                        </asp:ListItem>

                                    </asp:DropDownList>

                                </div>

                                <div class="campo-reporte">

                                    <asp:Label
                                        runat="server"
                                        AssociatedControlID="txtFechaInicial"
                                        Text="Fecha inicial" />

                                    <asp:TextBox ID="txtFechaInicial"
                                        runat="server"
                                        CssClass="entrada"
                                        TextMode="Date" />

                                </div>

                                <div class="campo-reporte">

                                    <asp:Label
                                        runat="server"
                                        AssociatedControlID="txtFechaFinal"
                                        Text="Fecha final" />

                                    <asp:TextBox ID="txtFechaFinal"
                                        runat="server"
                                        CssClass="entrada"
                                        TextMode="Date" />

                                </div>

                            </div>

                            <div class="informacion-impresion">

                                El botón Imprimir genera el PDF del día actual
                                según el tipo de reporte seleccionado.
                                El inventario muestra las existencias actuales.

                            </div>

                        </div>

                        <asp:Panel ID="pnlResumen"
                            runat="server"
                            CssClass="tarjetas-resumen">

                            <div class="tarjeta-resumen">

                                <p>Total de registros</p>

                                <asp:Label ID="lblCantidadRegistros"
                                    runat="server"
                                    CssClass="valor-resumen" />

                            </div>

                            <div class="tarjeta-resumen">

                                <p>Importe confirmado o recibido</p>

                                <asp:Label ID="lblConfirmados"
                                    runat="server"
                                    CssClass="valor-resumen verde" />

                            </div>

                            <div class="tarjeta-resumen">

                                <p>Importe pendiente</p>

                                <asp:Label ID="lblPendientes"
                                    runat="server"
                                    CssClass="valor-resumen amarillo" />

                            </div>

                            <div class="tarjeta-resumen">

                                <p>Importe cancelado o anulado</p>

                                <asp:Label ID="lblCancelados"
                                    runat="server"
                                    CssClass="valor-resumen rojo" />

                            </div>

                        </asp:Panel>

                        <div class="panel-reportes">

                            <div class="encabezado-reporte">

                                <h2>

                                    <asp:Label ID="lblTituloReporte"
                                        runat="server"
                                        Text="Reporte de ventas" />

                                </h2>

                                <p>Vista previa del reporte</p>

                                <asp:Label ID="lblPeriodo"
                                    runat="server"
                                    CssClass="periodo-reporte" />

                                <asp:Label ID="lblTotalRegistros"
                                    runat="server"
                                    CssClass="total-registros" />

                            </div>

                            <div class="contenedor-reportes">

                                <asp:GridView ID="gvReportes"
                                    runat="server"
                                    CssClass="tabla-reportes"
                                    AutoGenerateColumns="false"
                                    GridLines="None"
                                    ShowHeaderWhenEmpty="true">

                                    <Columns>

                                        <asp:BoundField
                                            DataField="Fecha"
                                            HeaderText="FECHA"
                                            DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                                        <asp:BoundField
                                            DataField="Documento"
                                            HeaderText="DOCUMENTO" />

                                        <asp:BoundField
                                            DataField="Descripcion"
                                            HeaderText="DESCRIPCIÓN" />

                                        <asp:TemplateField HeaderText="ESTADO">

                                            <ItemTemplate>

                                                <span class='<%# Eval("ClaseEstado") %>'>

                                                    <%#: Eval("Estado") %>

                                                </span>

                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:BoundField
                                            DataField="Total"
                                            HeaderText="TOTAL"
                                            DataFormatString="Bs {0:N2}">

                                            <ItemStyle CssClass="total-reporte" />

                                        </asp:BoundField>

                                    </Columns>

                                    <EmptyDataTemplate>

                                        <div class="sin-reportes">
                                            No hay información para mostrar.
                                        </div>

                                    </EmptyDataTemplate>

                                </asp:GridView>

                                <asp:GridView ID="gvInventario"
                                    runat="server"
                                    CssClass="tabla-reportes tabla-inventario"
                                    AutoGenerateColumns="false"
                                    GridLines="None"
                                    ShowHeaderWhenEmpty="true"
                                    Visible="false">

                                    <Columns>

                                        <asp:BoundField
                                            DataField="Codigo"
                                            HeaderText="CÓDIGO" />

                                        <asp:BoundField
                                            DataField="Nombre"
                                            HeaderText="PRODUCTO" />

                                        <asp:BoundField
                                            DataField="Marca"
                                            HeaderText="MARCA" />

                                        <asp:BoundField
                                            DataField="Categoria"
                                            HeaderText="CATEGORÍA" />

                                        <asp:BoundField
                                            DataField="Stock"
                                            HeaderText="STOCK" />

                                        <asp:BoundField
                                            DataField="StockMinimo"
                                            HeaderText="STOCK MÍNIMO" />

                                        <asp:TemplateField HeaderText="ESTADO">

                                            <ItemTemplate>

                                                <span class='<%# Eval("ClaseEstado") %>'>

                                                    <%#: Eval("EstadoInventario") %>

                                                </span>

                                            </ItemTemplate>

                                        </asp:TemplateField>

                                    </Columns>

                                    <EmptyDataTemplate>

                                        <div class="sin-reportes">
                                            No hay productos en el inventario.
                                        </div>

                                    </EmptyDataTemplate>

                                </asp:GridView>

                            </div>

                        </div>

                    </asp:Panel>

                </div>

            </main>

        </div>

    </form>

</body>

</html>