<%@ Page Title="Prestamos" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Prestamos.aspx.vb" Inherits="PrestamosPagina" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="titulo-seccion">Prestamos y desembolsos</h1>
    <p class="subtitulo">Consulta de prestamos por cliente o estado, registro de desembolsos, cuotas y refinanciamientos.</p>

    <div id="alertaPrestamo" class="alerta" runat="server" clientidmode="Static"></div>

    <div class="panel">
        <div class="panel-cabecera">Filtros de consulta</div>
        <div class="panel-cuerpo">
            <div class="row">
                <div class="col-md-3">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="ddlEstadoFiltro">Estado</label>
                        <asp:DropDownList ID="ddlEstadoFiltro" runat="server" CssClass="form-control" ClientIDMode="Static"
                            AutoPostBack="true" OnSelectedIndexChanged="Filtro_Changed">
                            <asp:ListItem Text="Todos" Value="" Selected="True" />
                            <asp:ListItem Text="Aprobado (sin desembolsar)" Value="APROBADO" />
                            <asp:ListItem Text="Vigente" Value="VIGENTE" />
                            <asp:ListItem Text="En mora" Value="EN_MORA" />
                            <asp:ListItem Text="Cancelado" Value="CANCELADO" />
                            <asp:ListItem Text="Pagado" Value="PAGADO" />
                            <asp:ListItem Text="Refinanciado" Value="REFINANCIADO" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="txtCedula">Cedula del cliente</label>
                        <asp:TextBox ID="txtCedula" runat="server" CssClass="form-control" ClientIDMode="Static"
                            MaxLength="15" placeholder="Ej: 8-578-1439"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="grupo">
                        <label class="campo-etiqueta">&nbsp;</label>
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar prestamos" CssClass="btn btn-secundario"
                            OnClick="btnBuscar_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="panel">
        <div class="panel-cabecera">Resultado</div>
        <div class="panel-cuerpo">
            <div class="tabla-envoltorio">
                <asp:GridView ID="gvPrestamos" runat="server" AutoGenerateColumns="False" CssClass="tabla-datos"
                    GridLines="None" DataKeyNames="id" AllowPaging="True" PageSize="15"
                    EmptyDataText="No se encontraron prestamos con el filtro indicado."
                    OnRowCommand="gvPrestamos_RowCommand" OnRowDataBound="gvPrestamos_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="numero_prestamo" HeaderText="Numero" />
                        <asp:BoundField DataField="cedula" HeaderText="Cedula" />
                        <asp:BoundField DataField="cliente_nombre" HeaderText="Cliente" />
                        <asp:BoundField DataField="producto_financiero" HeaderText="Producto" />
                        <asp:BoundField DataField="monto_solicitado" HeaderText="Solicitado" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="monto_aprobado" HeaderText="Aprobado" DataFormatString="{0:N2}" NullDisplayText="-" />
                        <asp:BoundField DataField="saldo_pendiente" HeaderText="Saldo total" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="saldo_capital" HeaderText="Capital" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="tasa_efectiva" HeaderText="TIE %" DataFormatString="{0:N2}" NullDisplayText="-" />
                        <asp:BoundField DataField="fecha_solicitud" HeaderText="F. solicitud" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="fecha_aprobacion" HeaderText="F. aprobacion" DataFormatString="{0:dd/MM/yyyy}" NullDisplayText="-" />
                        <asp:BoundField DataField="fecha_desembolso" HeaderText="F. desembolso" DataFormatString="{0:dd/MM/yyyy}" NullDisplayText="Pendiente" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class="insignia insignia-<%# LCase(CStr(Eval("estado"))) %>"><%# Eval("estado") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDetalle" runat="server" CommandName="Detalle"
                                    CommandArgument='<%# Eval("id") %>' CssClass="enlace-tabla">Ver detalle</asp:LinkButton>
                                <asp:LinkButton ID="lnkDesembolsar" runat="server" CommandName="Desembolsar"
                                    CommandArgument='<%# Eval("id") %>' CssClass="enlace-tabla">Desembolsar</asp:LinkButton>
                                <asp:LinkButton ID="lnkCuotas" runat="server" CommandName="Cuotas"
                                    CommandArgument='<%# Eval("id") %>' CssClass="enlace-tabla">Ver cuotas</asp:LinkButton>
                                <asp:LinkButton ID="lnkRefinanciar" runat="server" CommandName="Refinanciar"
                                    CommandArgument='<%# Eval("id") %>' CssClass="enlace-tabla"
                                    OnClientClick="return confirm('Se refinanciara solo el capital pendiente. Los intereses vencidos deben estar pagados y no se capitalizan. Continuar?');">Refinanciar</asp:LinkButton>
                                <asp:LinkButton ID="lnkCancelar" runat="server" CommandName="Cancelar"
                                    CommandArgument='<%# Eval("id") %>' CssClass="enlace-tabla enlace-peligro"
                                    OnClientClick="return confirmarCancelacion(this);">Cancelar</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlDetalle" runat="server" Visible="False">
        <div class="panel">
            <div class="panel-cabecera" id="tituloDetalle" runat="server" clientidmode="Static">Detalle del prestamo</div>
            <div class="panel-cuerpo">
                <div class="tabla-envoltorio">
                    <table class="tabla-datos">
                        <tbody>
                            <tr>
                                <th>Numero</th><td><asp:Label ID="lblDetNumero" runat="server"></asp:Label></td>
                                <th>Estado</th><td><asp:Label ID="lblDetEstado" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Cliente</th><td><asp:Label ID="lblDetCliente" runat="server"></asp:Label></td>
                                <th>Cedula</th><td><asp:Label ID="lblDetCedula" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Producto</th><td><asp:Label ID="lblDetProducto" runat="server"></asp:Label></td>
                                <th>Metodo de calculo</th><td><asp:Label ID="lblDetMetodo" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Monto solicitado</th><td><asp:Label ID="lblDetMontoSolicitado" runat="server"></asp:Label></td>
                                <th>Monto aprobado</th><td><asp:Label ID="lblDetMontoAprobado" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Tasa anual</th><td><asp:Label ID="lblDetTasa" runat="server"></asp:Label></td>
                                <th>Tipo de tasa</th><td><asp:Label ID="lblDetTipoTasa" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Plazo</th><td><asp:Label ID="lblDetPlazo" runat="server"></asp:Label></td>
                                <th>Periodicidad</th><td><asp:Label ID="lblDetPeriodicidad" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Comision</th><td><asp:Label ID="lblDetComision" runat="server"></asp:Label></td>
                                <th>Gastos asociados</th><td><asp:Label ID="lblDetGastos" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Neto desembolsado</th><td><asp:Label ID="lblDetNeto" runat="server"></asp:Label></td>
                                <th>Total a pagar</th><td><asp:Label ID="lblDetTotalPagar" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>TIE efectiva anual</th><td><asp:Label ID="lblDetTIE" runat="server"></asp:Label></td>
                                <th>Costo total del credito</th><td><asp:Label ID="lblDetCosto" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Fecha de solicitud</th><td><asp:Label ID="lblDetFechaSolicitud" runat="server"></asp:Label></td>
                                <th>Fecha de aprobacion</th><td><asp:Label ID="lblDetFechaAprobacion" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Fecha de desembolso</th><td><asp:Label ID="lblDetFechaDesembolso" runat="server"></asp:Label></td>
                                <th>Saldo total pendiente</th><td><asp:Label ID="lblDetSaldo" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Capital pendiente</th><td><asp:Label ID="lblDetSaldoCapital" runat="server"></asp:Label></td>
                                <th></th><td></td>
                            </tr>
                        </tbody>
                    </table>
                </div>
                <div class="acciones">
                    <asp:Button ID="btnCerrarDetalle" runat="server" Text="Cerrar detalle" CssClass="btn btn-oscuro"
                        OnClick="btnCerrarDetalle_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlDesembolso" runat="server" Visible="False">
        <div class="panel">
            <div class="panel-cabecera">Registrar desembolso</div>
            <div class="panel-cuerpo">
                <asp:HiddenField ID="hfPrestamoDesembolsar" runat="server" ClientIDMode="Static" />
                <p class="subtitulo" id="lblDesembolsoResumen" runat="server" clientidmode="Static"></p>

                <div class="row">
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtFechaDesembolso">Fecha de desembolso <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtFechaDesembolso" runat="server" CssClass="form-control" ClientIDMode="Static"
                                TextMode="Date"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta">Monto aprobado</label>
                            <asp:TextBox ID="lblDesembolsoMonto" runat="server" CssClass="form-control" ClientIDMode="Static" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta">Comision y gastos</label>
                            <asp:TextBox ID="lblDesembolsoCargos" runat="server" CssClass="form-control" ClientIDMode="Static" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta">Neto a entregar</label>
                            <asp:TextBox ID="lblDesembolsoNeto" runat="server" CssClass="form-control" ClientIDMode="Static" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <p class="subtitulo" style="margin-top: 6px;">
                    Al confirmar, el prestamo pasa a estado VIGENTE y se genera la tabla de amortizacion con la fecha indicada.
                    La comision y los gastos asociados ya estan descontados del neto y no forman parte de la amortizacion.
                </p>

                <div class="acciones">
                    <asp:Button ID="btnConfirmarDesembolso" runat="server" Text="Confirmar desembolso" CssClass="btn btn-primario"
                        OnClick="btnConfirmarDesembolso_Click" OnClientClick="return validarDesembolsoPrestamo();" />
                    <asp:Button ID="btnCancelarDesembolso" runat="server" Text="Cancelar" CssClass="btn btn-oscuro"
                        OnClick="btnCancelarDesembolso_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <div class="panel" id="panelCuotas" runat="server" visible="false">
        <div class="panel-cabecera" id="tituloCuotas" runat="server" clientidmode="Static">Tabla de amortizacion</div>
        <div class="panel-cuerpo">
            <div class="tabla-envoltorio">
                <asp:GridView ID="gvCuotas" runat="server" AutoGenerateColumns="False" CssClass="tabla-datos"
                    GridLines="None" EmptyDataText="El prestamo seleccionado no tiene cuotas registradas.">
                    <Columns>
                        <asp:BoundField DataField="numero_cuota" HeaderText="Cuota" />
                        <asp:BoundField DataField="fecha_vencimiento" HeaderText="Vencimiento" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="monto_cuota" HeaderText="Cuota" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="interes" HeaderText="Interes" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="capital" HeaderText="Capital" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="saldo_anterior" HeaderText="Saldo antes" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="saldo_programado" HeaderText="Saldo despues" DataFormatString="{0:N2}" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class="insignia insignia-<%# LCase(CStr(Eval("estado"))) %>"><%# Eval("estado") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

</asp:Content>
