<%@ Page Title="Productos Financieros" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Productos.aspx.vb" Inherits="ProductosPagina" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="titulo-seccion">Productos financieros</h1>
    <p class="subtitulo">Configuracion de productos, montos, tasas y plazos ofrecidos por la empresa.</p>

    <div id="alertaProducto" class="alerta" runat="server" clientidmode="Static"></div>

    <asp:Panel ID="pnlRegistro" runat="server">
        <div class="panel">
            <div class="panel-cabecera">Datos del producto</div>
            <div class="panel-cuerpo">
                <asp:HiddenField ID="hfProductoId" runat="server" Value="0" />
                <div class="row">
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtNombre">Nombre <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" ClientIDMode="Static"
                                MaxLength="80" placeholder="Ej: Prestamo personal"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-8">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtDescripcion">Descripcion</label>
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" ClientIDMode="Static"
                                MaxLength="250" placeholder="Destino del credito y condiciones generales"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtMontoMinimo">Monto minimo (B/.):</label>
                            <asp:TextBox ID="txtMontoMinimo" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Number" step="0.01" min="0" max="999999999.99"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtMontoMaximo">Monto maximo (B/.):</label>
                            <asp:TextBox ID="txtMontoMaximo" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Number" step="0.01" min="0.01" max="999999999.99"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtTasaBase">Tasa base anual (%):</label>
                            <asp:TextBox ID="txtTasaBase" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Number" step="0.01" min="0.01" max="100"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlEstado">Estado</label>
                            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-control" ClientIDMode="Static">
                                <asp:ListItem Text="Activo" Value="ACTIVO" Selected="True" />
                                <asp:ListItem Text="Inactivo" Value="INACTIVO" />
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtPlazoMinimo">Plazo minimo (meses):</label>
                            <asp:TextBox ID="txtPlazoMinimo" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Number" min="1" max="600"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtPlazoMaximo">Plazo maximo (meses):</label>
                            <asp:TextBox ID="txtPlazoMaximo" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Number" min="1" max="600"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtComisionFija">Comision fija historica (B/.):</label>
                            <asp:TextBox ID="txtComisionFija" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Number" step="0.01" min="0" max="999999999.99" Text="0.00"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtComisionPorcentaje">Comision del producto (%):</label>
                            <asp:TextBox ID="txtComisionPorcentaje" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Number" step="0.01" min="0" max="100" Text="0.00"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtGastosFijos">Gastos fijos (B/.):</label>
                            <asp:TextBox ID="txtGastosFijos" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Number" step="0.01" min="0" max="999999999.99" Text="0.00"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlMetodoProducto">Metodo de calculo contractual</label>
                            <asp:DropDownList ID="ddlMetodoProducto" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                            <p class="subtitulo" style="margin-top: 6px;">
                                La aptitud contractual se determina automaticamente segun la configuracion de cada metodo registrado.
                            </p>
                        </div>
                    </div>
                </div>

                <div class="acciones">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar producto" CssClass="btn btn-primario"
                        OnClick="btnGuardar_Click" OnClientClick="return validarProducto();" />
                    <asp:Button ID="btnLimpiar" runat="server" Text="Nuevo / Limpiar" CssClass="btn btn-oscuro"
                        OnClick="btnLimpiar_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <div class="panel">
        <div class="panel-cabecera">Productos registrados</div>
        <div class="panel-cuerpo">
            <div class="tabla-envoltorio">
                <asp:GridView ID="gvProductos" runat="server" AutoGenerateColumns="False" CssClass="tabla-datos"
                    GridLines="None" DataKeyNames="id" EmptyDataText="Aun no hay productos registrados."
                    OnRowCommand="gvProductos_RowCommand" OnRowDataBound="gvProductos_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="nombre" HeaderText="Producto" />
                        <asp:BoundField DataField="monto_minimo" HeaderText="Minimo" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="monto_maximo" HeaderText="Maximo" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="tasa_base" HeaderText="Tasa %" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="comision_fija" HeaderText="Comision historica" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="comision_porcentaje" HeaderText="Comision %" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="gastos_fijos" HeaderText="Gastos" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="metodo_calculo" HeaderText="Metodo" />
                        <asp:TemplateField HeaderText="Plazo">
                            <ItemTemplate>
                                <%# Eval("plazo_minimo") & " a " & Eval("plazo_maximo") & " meses" %>
                            </ItemTemplate>
                        </asp:TemplateField>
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
