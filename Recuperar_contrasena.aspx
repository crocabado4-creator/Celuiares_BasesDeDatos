
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Recuperar_contrasena.aspx.cs" Inherits="Sistema_Tienda_Celulares.Recuperar_contrasena" %>

<!DOCTYPE html>

<html lang="es">
<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Recuperar contraseña - TecnoPhone</title>

    <link href="Content/Recuperar_Contrasena.css" rel="stylesheet" />

</head>
<body>

    <form id="form1" runat="server">

        <div class="contenedor">

            <!-- LOGO -->

            <div class="logo">
                TECNO<span>PHONE</span>
                <p>VENTAS E INVENTARIO</p>
            </div>

            <!-- VOLVER -->

            <div class="volver">
                <a href="Inicio_Sesion.aspx">
                    &lt; Volver
                </a>
            </div>

            <!-- ICONO -->

            <div class="icono">
                &#128274;
            </div>

            <!-- TITULO -->

            <h1>Recuperar contraseña</h1>

            <p class="descripcion">
                Ingresa el correo asociado a tu cuenta.
                Te enviaremos un código de cuatro dígitos.
            </p>

            <!-- CORREO ELECTRONICO -->

            <div class="campo">

                <label for="txtCorreo">
                    Correo electrónico
                </label>

                <asp:TextBox ID="txtCorreo"
                    runat="server"
                    ClientIDMode="Static"
                    TextMode="Email"
                    CssClass="entrada"
                    MaxLength="100"
                    placeholder="Ingresa tu correo electrónico" />

            </div>

            <!-- MENSAJE DE ERROR -->

            <asp:Label ID="lblMensaje"
                runat="server"
                CssClass="mensaje"
                Visible="false" />

            <!-- BOTON ENVIAR CODIGO -->

            <asp:Button ID="btnEnviarCodigo"
                runat="server"
                Text="Enviar código"
                CssClass="boton"
                OnClick="btnEnviarCodigo_Click"
                UseSubmitBehavior="true"
                CausesValidation="false" Height="69px" Width="518px" />

            <!-- INFORMACION -->

            <p class="informacion">
                El código tendrá una duración de 10 minutos.
            </p>

            <!-- PIE DE PAGINA -->

            <p class="pie">
                © 2026 TecnoPhone
            </p>

        </div>

    </form>

</body>
</html>
