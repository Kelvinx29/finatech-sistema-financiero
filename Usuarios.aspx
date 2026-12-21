<%@ Page Title="Gestion de Usuarios" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Usuarios.aspx.vb" Inherits="UsuariosPagina" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="titulo-seccion">Gestion de usuarios</h1>
    <p class="subtitulo">Alta, modificacion y control de acceso de los usuarios del sistema.</p>

    <div id="alertaUsuario" class="alerta" runat="server" clientidmode="Static"></div>

    <asp:Panel ID="pnlRegistro" runat="server">
        <div class="panel">
            <div class="panel-cabecera">Datos del usuario</div>
            <div class="panel-cuerpo">
                <asp:HiddenField ID="hfUsuarioId" runat="server" Value="0" />
                <div class="row">
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtUsuario">Usuario <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" ClientIDMode="Static"
                                MaxLength="30" placeholder="Nombre de acceso (max. 30)"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtNombreCompleto">Nombre completo <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtNombreCompleto" runat="server" CssClass="form-control" ClientIDMode="Static"
                                MaxLength="120" placeholder="Nombre y apellidos"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtEmail">Correo electronico</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Email" MaxLength="120" placeholder="usuario@financiera.local"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlRol">Rol</label>
                            <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-control" ClientIDMode="Static">
                                <asp:ListItem Text="Administrador" Value="ADMINISTRADOR" />
                                <asp:ListItem Text="Oficial de credito" Value="OFICIAL_CREDITO" />
                                <asp:ListItem Text="Cajero" Value="CAJERO" />
                                <asp:ListItem Text="Consulta" Value="CONSULTA" Selected="True" />
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtClave">Clave <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtClave" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Password" MaxLength="80" placeholder="Minimo 6 caracteres"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlEstadoUsuario">Estado</label>
                            <asp:DropDownList ID="ddlEstadoUsuario" runat="server" CssClass="form-control" ClientIDMode="Static">
                                <asp:ListItem Text="Activo" Value="ACTIVO" Selected="True" />
                                <asp:ListItem Text="Inactivo" Value="INACTIVO" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="grupo">
                            <label class="campo-etiqueta">&nbsp;</label>
                            <p class="subtitulo">La clave se almacena con hash SHA-256, nunca en texto plano. Al editar, deje la clave vacia para conservarla.</p>
                        </div>
                    </div>
                </div>

                <div class="acciones">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar usuario" CssClass="btn btn-primario"
                        OnClick="btnGuardar_Click" OnClientClick="return validarUsuario();" />
                    <asp:Button ID="btnLimpiar" runat="server" Text="Nuevo / Limpiar" CssClass="btn btn-oscuro"
                        OnClick="btnLimpiar_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <div class="panel">
        <div class="panel-cabecera">Usuarios del sistema</div>
        <div class="panel-cuerpo">
            <div class="tabla-envoltorio">
                <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="False" CssClass="tabla-datos"
                    GridLines="None" DataKeyNames="id" EmptyDataText="Aun no hay usuarios registrados."
                    OnRowCommand="gvUsuarios_RowCommand" OnRowDataBound="gvUsuarios_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="usuario" HeaderText="Usuario" />
                        <asp:BoundField DataField="nombre_completo" HeaderText="Nombre" />
                        <asp:BoundField DataField="email" HeaderText="Correo" />
                        <asp:BoundField DataField="rol" HeaderText="Rol" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class="insignia insignia-<%# LCase(CStr(Eval("estado"))) %>"><%# Eval("estado") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEditar" runat="server" CommandName="Editar"
                                    CommandArgument='<%# Eval("id") %>' CssClass="enlace-tabla">Editar</asp:LinkButton>
                                <asp:LinkButton ID="lnkEstado" runat="server" CommandName="Estado"
                                    CommandArgument='<%# Eval("id") %>' CssClass="enlace-tabla"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

</asp:Content>
