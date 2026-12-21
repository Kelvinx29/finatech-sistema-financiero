<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Login.aspx.vb" Inherits="LoginPagina" %>

<!DOCTYPE html>

<html lang="es">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Iniciar sesion - FINATECH</title>
    <link href="Content/bootstrap.css" rel="stylesheet" />
    <link href="Content/financiero.css" rel="stylesheet" />
    <script src="Scripts/financiero.js"></script>
</head>
<body>
    <form id="formLogin" runat="server">
        <div class="login-envoltorio">
            <div class="login-tarjeta">
                <div class="login-marca">
                    <div class="logo">FINA<strong>TECH</strong></div>
                    <div class="linea">Gestion Financiera</div>
                </div>

                <div id="alertaLogin" class="alerta" runat="server" clientidmode="Static"></div>

                <div class="grupo">
                    <label class="campo-etiqueta" for="txtUsuario">Usuario <span class="requerido">*</span></label>
                    <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" placeholder="Ingrese su usuario"
                        ClientIDMode="Static" autocomplete="username" MaxLength="30"></asp:TextBox>
                </div>

                <div class="grupo">
                    <label class="campo-etiqueta" for="txtClave">Clave <span class="requerido">*</span></label>
                    <asp:TextBox ID="txtClave" runat="server" TextMode="Password" CssClass="form-control"
                        placeholder="Ingrese su clave" ClientIDMode="Static" autocomplete="current-password" MaxLength="80"></asp:TextBox>
                </div>

                <div class="acciones">
                    <asp:Button ID="btnIngresar" runat="server" Text="Ingresar al sistema" CssClass="btn btn-primario"
                        OnClick="btnIngresar_Click" />
                </div>

                <div class="sobre" style="margin-top: 20px">
                    <strong class="texto-purpura">Accesos de demostracion</strong><br />
                    admin - oficial - cajero - consulta<br />
                    Claves: Admin123! - Oficial123! - Cajero123! - Consulta123!
                </div>
            </div>
        </div>
    </form>

    <script src="Scripts/financiero.js"></script>
</body>
</html>
