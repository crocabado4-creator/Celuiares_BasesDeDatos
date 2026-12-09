
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio_Sesion.aspx.cs" Inherits="Sistema_Tienda_Celulares.Inicio_Sesion" %>

<!DOCTYPE html>

<html lang="es">

<head runat="server">

    <meta charset="utf-8" />

    <meta name="viewport"
        content="width=device-width, initial-scale=1.0" />

    <title>Inicio de sesión - TecnoPhone</title>

    <link href="Content/Inicio_Sesion.css" rel="stylesheet" />

</head>

<body>

    <form id="form1" runat="server">

        <div class="contenedor">

            <!-- LOGOTIPO -->

            <div class="logo">

                TECNO<span>PHONE</span>

                <p>VENTAS E INVENTARIO</p>

            </div>


            <!-- TITULO -->

            <h1>Bienvenido de nuevo</h1>

            <p class="descripcion">
                Ingresa tus credenciales para continuar.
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
                    autocomplete="username"
                    required="required"
                    placeholder="Ingresa tu correo" />

            </div>


            <!-- CONTRASENA -->

            <div class="campo">

                <label for="txtContrasena">
                    Contraseña
                </label>

                <div class="clave-con-ojo">

                    <input type="checkbox"
                        id="verContrasena"
                        class="ojo-control"
                        aria-label="Mostrar contraseña" />

                    <asp:TextBox ID="txtContrasena"
                        runat="server"
                        ClientIDMode="Static"
                        TextMode="SingleLine"
                        EnableViewState="false"
                        ValidateRequestMode="Disabled"
                        CssClass="entrada clave"
                        MaxLength="256"
                        autocomplete="off"
                        spellcheck="false"
                        autocapitalize="none"
                        autocorrect="off"
                        required="required"
                        placeholder="Ingresa tu contraseña" />

                    <label for="verContrasena"
                        class="ojo-toggle"
                        title="Mostrar u ocultar contraseña">
                    </label>

                </div>

            </div>


            <!-- OPCIONES -->

            <table class="opciones" role="presentation">

                <tr>

                    <td class="recordar">

                        <asp:CheckBox ID="chkRecordarme"
                            runat="server"
                            Text="Recordarme" />

                    </td>

                    <td class="recuperar">

                        <a href="Recuperar_contrasena.aspx">
                            ¿Olvidaste tu contraseña?
                        </a>

                    </td>

                </tr>

            </table>


            <!-- MENSAJE DE ERROR -->

            <asp:Label ID="lblMensaje"
                runat="server"
                CssClass="mensaje-error"
                Visible="false" />


            <!-- AVISO DE NAVEGADOR -->

            <p class="aviso-navegador">
                Utiliza Brave o un navegador compatible.
            </p>

            <!-- BOTON INICIAR SESION -->
            <asp:Button ID="btnIniciarSesion"
                runat="server"
                Text="Iniciar sesión"
                CssClass="boton"
                CausesValidation="false"
                UseSubmitBehavior="true"
                OnClick="btnIniciarSesion_Click" />

            <!-- PIE DE PAGINA -->
            <p class="pie">
                © 2026 TecnoPhone
            </p>
        </div>
    </form>
</body>
</html>
