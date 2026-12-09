
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Verificar_Codigo.aspx.cs" Inherits="Sistema_Tienda_Celulares.Verificar_Codigo" %>

<!DOCTYPE html>

<html lang="es">

<head runat="server">

    <meta charset="utf-8" />

    <meta name="viewport"
        content="width=device-width, initial-scale=1.0" />

    <title>Verificar código - TecnoPhone</title>

    <link href="Content/Verificar_Codigo.css" rel="stylesheet" />

</head>

<body>

    <form id="form1" runat="server">

        <div class="contenedor">

            <!-- LOGOTIPO -->

            <div class="logo">

                TECNO<span>PHONE</span>

                <p>VENTAS E INVENTARIO</p>

            </div>


            <!-- VOLVER -->

            <div class="volver">

                <a href="Recuperar_contrasena.aspx">
                    &lt; Volver
                </a>

            </div>


            <!-- ICONO DEL CANDADO -->

            <div class="icono">

                <svg viewBox="0 0 24 24"
                    aria-hidden="true">

                    <rect x="4" y="10"
                        width="16" height="12" rx="2" />

                    <path d="M8 10V6a4 4 0 0 1 8 0v4" />

                    <circle cx="12" cy="16" r="1" />

                </svg>

            </div>


            <!-- PANEL DE VERIFICACION -->

            <asp:Panel ID="pnlCodigo" runat="server">

                <h1>Verifica tu correo</h1>

                <p class="descripcion">

                    Si existe una cuenta activa,
                    enviaremos un código a:

                    <asp:Label ID="lblCorreo"
                        runat="server" />

                </p>


                <!-- CUATRO NUMEROS -->

                <table class="codigo" role="presentation">

                    <tr>

                        <td>

                            <asp:TextBox ID="txtCodigo1"
                                runat="server"
                                MaxLength="1"
                                EnableViewState="false"
                                CssClass="numero"
                                inputmode="numeric"
                                pattern="[0-9]"
                                required="required"
                                aria-label="Primer dígito" />

                        </td>

                        <td>

                            <asp:TextBox ID="txtCodigo2"
                                runat="server"
                                MaxLength="1"
                                EnableViewState="false"
                                CssClass="numero"
                                inputmode="numeric"
                                pattern="[0-9]"
                                required="required"
                                aria-label="Segundo dígito" />

                        </td>

                        <td>

                            <asp:TextBox ID="txtCodigo3"
                                runat="server"
                                MaxLength="1"
                                EnableViewState="false"
                                CssClass="numero"
                                inputmode="numeric"
                                pattern="[0-9]"
                                required="required"
                                aria-label="Tercer dígito" />

                        </td>

                        <td>

                            <asp:TextBox ID="txtCodigo4"
                                runat="server"
                                MaxLength="1"
                                EnableViewState="false"
                                CssClass="numero"
                                inputmode="numeric"
                                pattern="[0-9]"
                                required="required"
                                aria-label="Cuarto dígito" />

                        </td>

                    </tr>

                </table>


                <!-- TIEMPO DEL CODIGO -->

                <p class="tiempo">
                    El código es válido durante 10 minutos.
                </p>


                <!-- VERIFICAR CODIGO -->

                <asp:Button ID="btnVerificar"
                    runat="server"
                    Text="Verificar código"
                    CssClass="boton"
                    CausesValidation="false"
                    UseSubmitBehavior="true"
                    OnClick="btnVerificar_Click" />


                <!-- SOLICITAR OTRO CODIGO -->

                <div class="reenviar">

                    <a href="Recuperar_contrasena.aspx">
                        Solicitar otro código
                    </a>

                </div>

            </asp:Panel>


            <!-- PANEL NUEVA CONTRASENA -->

            <asp:Panel ID="pnlNuevaContrasena"
                runat="server"
                Visible="false">

                <h1>Nueva contraseña</h1>

                <p class="correcto">
                    &#10003; Código verificado correctamente.
                </p>


                <!-- NUEVA CONTRASENA -->

                <div class="campo campo-clave">

                    <label for="txtNuevaContrasena">
                        Nueva contraseña
                    </label>

                    <div class="clave-con-ojo">

                        <input type="checkbox"
                            id="verNueva"
                            class="ojo-control"
                            aria-label="Mostrar nueva contraseña" />

                        <asp:TextBox ID="txtNuevaContrasena"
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
                            pattern="(?=.*[A-Z])(?=.*[a-z])(?=.*[0-9])(?=.*[\x21-\x2F\x3A-\x40\x5B-\x60\x7B-\x7E]).{8,256}"
                            title="La contraseña debe cumplir todos los requisitos."
                            placeholder="Nueva contraseña" />

                        <label for="verNueva"
                            class="ojo-toggle"
                            title="Mostrar u ocultar contraseña">
                        </label>

                    </div>


                    <!-- REQUISITOS DE CONTRASENA -->

                    <div class="requisitos">

                        <p>Tu contraseña debe contener:</p>

                        <ul>

                            <li>Mínimo 8 caracteres.</li>

                            <li>Una letra mayúscula.</li>

                            <li>Una letra minúscula.</li>

                            <li>Al menos un número.</li>

                            <li>Al menos un símbolo (. @ # ! $).</li>

                        </ul>

                        <p class="requisitos-correctos">

                            &#10003; Cumple todos los requisitos.

                        </p>

                    </div>

                </div>


                <!-- CONFIRMAR CONTRASENA -->

                <div class="campo">

                    <label for="txtConfirmar">
                        Confirmar contraseña
                    </label>

                    <div class="clave-con-ojo">

                        <input type="checkbox"
                            id="verConfirmar"
                            class="ojo-control"
                            aria-label="Mostrar confirmación de contraseña" />

                        <asp:TextBox ID="txtConfirmar"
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
                            placeholder="Repite tu contraseña" />

                        <label for="verConfirmar"
                            class="ojo-toggle"
                            title="Mostrar u ocultar contraseña">
                        </label>

                    </div>

                </div>


                <!-- AVISO DE NAVEGADOR -->

                <p class="aviso-navegador">
                    Utiliza Brave o un navegador compatible.
                </p>


                <!-- GUARDAR CONTRASENA -->

                <asp:Button ID="btnGuardar"
                    runat="server"
                    ClientIDMode="Static"
                    Text="Guardar contraseña"
                    CssClass="boton"
                    CausesValidation="false"
                    UseSubmitBehavior="true"
                    OnClick="btnGuardar_Click" />

            </asp:Panel>


            <!-- MENSAJE DE ERROR -->

            <asp:Label ID="lblMensaje"
                runat="server"
                CssClass="mensaje"
                Visible="false" />


            <!-- PIE DE PAGINA -->

            <p class="pie">
                © 2026 TecnoPhone
            </p>

        </div>

    </form>

</body>

</html>
