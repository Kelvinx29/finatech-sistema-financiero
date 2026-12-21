<%@ Page Title="Gestion de Clientes" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Clientes.aspx.vb" Inherits="ClientesPagina" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="titulo-seccion">Gestion de clientes</h1>
    <p class="subtitulo">Registro de clientes con validacion de cedula panamena y ubicacion geografica.</p>

    <div id="alertaCliente" class="alerta" runat="server" clientidmode="Static"></div>

    <asp:Panel ID="pnlRegistro" runat="server">
        <div class="panel">
            <div class="panel-cabecera" id="tituloFormulario" runat="server" clientidmode="Static">Registro de cliente</div>
            <div class="panel-cuerpo">
                <asp:HiddenField ID="hfClienteId" runat="server" Value="0" />
                <div class="row">
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlTipoPersona">Tipo de persona <span class="requerido">*</span></label>
                            <asp:DropDownList ID="ddlTipoPersona" runat="server" CssClass="form-control" ClientIDMode="Static">
                                <asp:ListItem Text="Natural" Value="NATURAL" Selected="True" />
                                <asp:ListItem Text="Juridica" Value="JURIDICA" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtCedula">Cedula <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtCedula" runat="server" CssClass="form-control" ClientIDMode="Static"
                                MaxLength="13" placeholder="00-0000-00000" inputmode="numeric" data-formato="panama"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCedula" runat="server" ControlToValidate="txtCedula"
                                CssClass="mensaje-error" Display="Dynamic" ErrorMessage="La cedula es obligatoria."></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revCedula" runat="server" ControlToValidate="txtCedula"
                                CssClass="mensaje-error" Display="Dynamic" ErrorMessage="Formato de cedula invalido. Use 00-0000-00000."
                                ValidationExpression="^\d{1,2}-\d{1,4}-\d{1,5}$"></asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtNombre">Primer nombre <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" ClientIDMode="Static"
                                MaxLength="30" placeholder="Primer nombre (max. 30)"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtSegundoNombre">Segundo nombre</label>
                            <asp:TextBox ID="txtSegundoNombre" runat="server" CssClass="form-control" ClientIDMode="Static"
                                MaxLength="30" placeholder="Opcional (max. 30)"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtApellidos">Primer apellido <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control" ClientIDMode="Static"
                                MaxLength="30" placeholder="Primer apellido (max. 30)"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtSegundoApellido">Segundo apellido</label>
                            <asp:TextBox ID="txtSegundoApellido" runat="server" CssClass="form-control" ClientIDMode="Static"
                                MaxLength="30" placeholder="Opcional (max. 30)"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlSexo">Sexo</label>
                            <asp:DropDownList ID="ddlSexo" runat="server" CssClass="form-control" ClientIDMode="Static">
                                <asp:ListItem Text="No indica" Value="NO_INDICA" Selected="True" />
                                <asp:ListItem Text="Masculino" Value="M" />
                                <asp:ListItem Text="Femenino" Value="F" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlEstadoCivil">Estado civil</label>
                            <asp:DropDownList ID="ddlEstadoCivil" runat="server" CssClass="form-control" ClientIDMode="Static">
                                <asp:ListItem Text="No indica" Value="NO_INDICA" Selected="True" />
                                <asp:ListItem Text="Soltero" Value="SOLTERO" />
                                <asp:ListItem Text="Casado" Value="CASADO" />
                                <asp:ListItem Text="Unido" Value="UNIDO" />
                                <asp:ListItem Text="Divorciado" Value="DIVORCIADO" />
                                <asp:ListItem Text="Viudo" Value="VIUDO" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtFechaNacimiento">Fecha de nacimiento <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtFechaNacimiento" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Date" min="1900-01-01" max="2007-12-31"></asp:TextBox>
                            <p class="subtitulo" style="margin: 4px 0 0; font-size: 12px;">Debe ser del 31/12/2007 o anterior (edad minima para pedir un prestamo).</p>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtEmail">Correo electronico</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Email" MaxLength="120" placeholder="cliente@correo.com"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtTelefono">Telefono</label>
                            <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" ClientIDMode="Static"
                                MaxLength="9" placeholder="0000-0000" inputmode="numeric" data-formato="panama"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revTelefono" runat="server" ControlToValidate="txtTelefono"
                                CssClass="mensaje-error" Display="Dynamic" ErrorMessage="Formato de telefono invalido. Use 0000-0000."
                                ValidationExpression="^\d{4}-\d{4}$"></asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtIngresos">Ingresos mensuales (B/.)</label>
                            <asp:TextBox ID="txtIngresos" runat="server" CssClass="form-control" ClientIDMode="Static"
                                inputmode="decimal" MaxLength="12" placeholder="Ej: 1200.00"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlProvincia">Provincia <span class="requerido">*</span></label>
                            <asp:DropDownList ID="ddlProvincia" runat="server" CssClass="form-control" ClientIDMode="Static"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlProvincia_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlDistrito">Distrito <span class="requerido">*</span></label>
                            <asp:DropDownList ID="ddlDistrito" runat="server" CssClass="form-control" ClientIDMode="Static"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlDistrito_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlCorregimiento">Corregimiento <span class="requerido">*</span></label>
                            <asp:DropDownList ID="ddlCorregimiento" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtDireccion">Direccion</label>
                            <asp:TextBox ID="txtDireccion" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="MultiLine" MaxLength="200" placeholder="Direccion completa"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtInformacionLaboral">Informacion laboral</label>
                            <asp:TextBox ID="txtInformacionLaboral" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="MultiLine" MaxLength="200" placeholder="Ocupacion, empresa o actividad economica"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtReferencias">Referencias</label>
                            <asp:TextBox ID="txtReferencias" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="MultiLine" MaxLength="300" placeholder="Referencias personales o comerciales"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="acciones">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar cliente" CssClass="btn btn-primario"
                        OnClick="btnGuardar_Click" OnClientClick="return validarFormularioCliente();" />
                    <asp:Button ID="btnLimpiar" runat="server" Text="Nuevo / Limpiar" CssClass="btn btn-oscuro"
                        OnClick="btnLimpiar_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <div class="panel">
        <div class="panel-cabecera">Clientes registrados</div>
        <div class="panel-cuerpo">
            <div class="tabla-envoltorio">
                <asp:GridView ID="gvClientes" runat="server" AutoGenerateColumns="False" CssClass="tabla-datos"
                    GridLines="None" DataKeyNames="id" EmptyDataText="Aun no hay clientes registrados."
                    AllowPaging="True" PageSize="15"
                    OnRowCommand="gvClientes_RowCommand" OnRowDataBound="gvClientes_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="cedula" HeaderText="Cedula" />
                        <asp:BoundField DataField="tipo_persona" HeaderText="Tipo" />
                        <asp:TemplateField HeaderText="Nombre completo">
                            <ItemTemplate>
                                <%# NombreCompletoCliente(Eval("nombre"), Eval("segundo_nombre"), Eval("apellidos"), Eval("segundo_apellido")) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Ubicacion">
                            <ItemTemplate>
                                <%# Eval("distrito") & ", " & Eval("provincia") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="telefono" HeaderText="Telefono" />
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
