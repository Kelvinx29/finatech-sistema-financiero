<%@ Page Title="Solicitudes de Prestamo" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Solicitudes.aspx.vb" Inherits="SolicitudesPagina" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="titulo-seccion">Solicitudes de prestamo</h1>
    <p class="subtitulo">Registro, evaluacion, aprobacion o rechazo y formalizacion de solicitudes.</p>

    <div id="alertaSolicitud" class="alerta" runat="server" clientidmode="Static"></div>

    <asp:Panel ID="pnlRegistro" runat="server">
        <div class="panel">
            <div class="panel-cabecera">Nueva solicitud</div>
            <div class="panel-cuerpo">
                <div class="row">
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlCliente">Cliente <span class="requerido">*</span></label>
                            <asp:DropDownList ID="ddlCliente" runat="server" CssClass="form-control" ClientIDMode="Static">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlProducto">Producto financiero <span class="requerido">*</span></label>
                            <asp:DropDownList ID="ddlProducto" runat="server" CssClass="form-control" ClientIDMode="Static"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlProducto_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlTipoTasa">Tipo de tasa <span class="requerido">*</span></label>
                            <asp:DropDownList ID="ddlTipoTasa" runat="server" CssClass="form-control" ClientIDMode="Static">
                                <asp:ListItem Text="Fija" Value="FIJA" Selected="True" />
                                <asp:ListItem Text="Variable" Value="VARIABLE" />
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtMonto">Monto solicitado (B/.) <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtMonto" runat="server" CssClass="form-control" ClientIDMode="Static"
                                inputmode="decimal" MaxLength="12" placeholder="Ej: 10000.00"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtPlazo">Plazo (meses) <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtPlazo" runat="server" CssClass="form-control" ClientIDMode="Static"
                                inputmode="numeric" MaxLength="3" placeholder="Ej: 12"></asp:TextBox>
                            <asp:HiddenField ID="hfPlazoMinimo" runat="server" ClientIDMode="Static" />
                            <asp:HiddenField ID="hfPlazoMaximo" runat="server" ClientIDMode="Static" />
                            <p id="ayudaPlazo" class="subtitulo" style="margin-top: 6px;">Seleccione un producto financiero para ver el plazo permitido.</p>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtTasa">Tasa anual (%) <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtTasa" runat="server" CssClass="form-control" ClientIDMode="Static"
                                inputmode="decimal" MaxLength="6" placeholder="Ej: 12.00"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlPeriodicidad">Periodicidad de pago</label>
                            <asp:DropDownList ID="ddlPeriodicidad" runat="server" CssClass="form-control" ClientIDMode="Static">
                                <asp:ListItem Text="Mensual" Value="MENSUAL" Selected="True" />
                                <asp:ListItem Text="Bimestral" Value="BIMESTRAL" />
                                <asp:ListItem Text="Trimestral" Value="TRIMESTRAL" />
                                <asp:ListItem Text="Semestral" Value="SEMESTRAL" />
                                <asp:ListItem Text="Anual" Value="ANUAL" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="ddlMetodo">Metodo de calculo</label>
                            <asp:DropDownList ID="ddlMetodo" runat="server" CssClass="form-control" ClientIDMode="Static">
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtObservacion">Observacion</label>
                            <asp:TextBox ID="txtObservacion" runat="server" CssClass="form-control" ClientIDMode="Static"
                                MaxLength="250" placeholder="Motivo, garantias o notas de la solicitud y de la decision"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="acciones">
                    <asp:Button ID="btnCrear" runat="server" Text="Registrar solicitud" CssClass="btn btn-primario"
                        OnClick="btnCrear_Click" OnClientClick="return validarSolicitud();" />
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar formulario" CssClass="btn btn-oscuro"
                        OnClick="btnLimpiar_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlAprobacion" runat="server" Visible="False">
        <div class="panel">
            <div class="panel-cabecera">Aprobacion de la solicitud</div>
            <div class="panel-cuerpo">
                <asp:HiddenField ID="hfSolicitudAprobar" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfMontoSolicitadoAprobacion" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfComisionPorcentaje" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfGastosSugeridos" runat="server" ClientIDMode="Static" />

                <p class="subtitulo" id="lblResumenAprobacion" runat="server" clientidmode="Static"></p>

                <div class="row">
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtMontoAprobado">Monto aprobado (B/.) <span class="requerido">*</span></label>
                            <asp:TextBox ID="txtMontoAprobado" runat="server" CssClass="form-control" ClientIDMode="Static"
                                inputmode="decimal" MaxLength="12" placeholder="No mayor al solicitado"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtComisionAprobacion">Comision automatica (B/.)</label>
                            <asp:TextBox ID="txtComisionAprobacion" runat="server" CssClass="form-control" ClientIDMode="Static"
                                inputmode="decimal" MaxLength="12" Text="0.00" ReadOnly="True"></asp:TextBox>
                            <asp:Label ID="lblComisionPorcentajeTexto" runat="server" ClientIDMode="Static" CssClass="subtitulo"></asp:Label>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtGastosAprobacion">Gastos asociados (B/.)</label>
                            <asp:TextBox ID="txtGastosAprobacion" runat="server" CssClass="form-control" ClientIDMode="Static"
                                inputmode="decimal" MaxLength="12" Text="0.00"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="lblNetoAprobacion">Neto a desembolsar (B/.)</label>
                            <asp:TextBox ID="lblNetoAprobacion" runat="server" CssClass="form-control" ClientIDMode="Static"
                                ReadOnly="True" Text="0.00"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <div class="grupo">
                            <label class="campo-etiqueta" for="txtObservacionAprobacion">Observacion o justificacion de la aprobacion</label>
                            <asp:TextBox ID="txtObservacionAprobacion" runat="server" CssClass="form-control" ClientIDMode="Static"
                                MaxLength="250" placeholder="Condiciones, garantias o justificacion de gastos modificados"></asp:TextBox>
                            <p class="subtitulo" style="margin-top: 6px;">
                                La comision se calcula automaticamente segun el porcentaje del producto y no se edita. Los gastos son editables;
                                si se modifican, debe indicar la justificacion. Neto entregado = monto aprobado - comision - gastos. La TIE se calcula con ese neto.
                            </p>
                        </div>
                    </div>
                </div>

                <div class="acciones">
                    <asp:Button ID="btnConfirmarAprobacion" runat="server" Text="Confirmar aprobacion" CssClass="btn btn-primario"
                        OnClick="btnConfirmarAprobacion_Click" OnClientClick="return validarAprobacionSolicitud();" />
                    <asp:Button ID="btnCancelarAprobacion" runat="server" Text="Cancelar" CssClass="btn btn-oscuro"
                        OnClick="btnCancelarAprobacion_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <div class="panel">
        <div class="panel-cabecera">Solicitudes registradas</div>
        <div class="panel-cuerpo">
            <div class="row">
                <div class="col-md-4">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="ddlEstadoFiltro">Filtrar por estado</label>
                        <asp:DropDownList ID="ddlEstadoFiltro" runat="server" CssClass="form-control" ClientIDMode="Static"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlEstadoFiltro_SelectedIndexChanged">
                            <asp:ListItem Text="Todas" Value="" Selected="True" />
                            <asp:ListItem Text="Solicitud" Value="SOLICITUD" />
                            <asp:ListItem Text="En evaluacion" Value="EN_EVALUACION" />
                            <asp:ListItem Text="Aprobadas" Value="APROBADO" />
                            <asp:ListItem Text="Rechazadas" Value="RECHAZADO" />
                            <asp:ListItem Text="Formalizadas" Value="FORMALIZADO" />
                        </asp:DropDownList>
                    </div>
                </div>
            </div>

            <div class="tabla-envoltorio">
                <asp:GridView ID="gvSolicitudes" runat="server" AutoGenerateColumns="False" CssClass="tabla-datos"
                    GridLines="None" DataKeyNames="id" AllowPaging="True" PageSize="15"
                    EmptyDataText="Aun no hay solicitudes registradas."
                    OnRowCommand="gvSolicitudes_RowCommand" OnRowDataBound="gvSolicitudes_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="id" HeaderText="#" />
                        <asp:BoundField DataField="cedula" HeaderText="Cedula" />
                        <asp:BoundField DataField="cliente" HeaderText="Cliente" />
                        <asp:BoundField DataField="producto" HeaderText="Producto" />
                        <asp:BoundField DataField="monto_solicitado" HeaderText="Solicitado" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="monto_aprobado" HeaderText="Aprobado" DataFormatString="{0:N2}" NullDisplayText="-" />
                        <asp:BoundField DataField="plazo" HeaderText="Plazo (meses)" />
                        <asp:BoundField DataField="tasa_interes" HeaderText="Tasa %" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="tasa_efectiva" HeaderText="TIE %" DataFormatString="{0:N2}" NullDisplayText="-" />
                        <asp:BoundField DataField="costo_total" HeaderText="Costo total" DataFormatString="{0:N2}" NullDisplayText="-" />
                        <asp:BoundField DataField="tipo_tasa" HeaderText="Tipo tasa" />
                        <asp:BoundField DataField="fecha_solicitud" HeaderText="Fecha solicitud" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="fecha_decision" HeaderText="Fecha decision" DataFormatString="{0:dd/MM/yyyy}" NullDisplayText="-" />
                        <asp:BoundField DataField="comision" HeaderText="Comision" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="gastos_asociados" HeaderText="Gastos" DataFormatString="{0:N2}" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class="insignia insignia-<%# LCase(CStr(Eval("estado"))) %>"><%# Eval("estado") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEvaluar" runat="server" CommandName="Evaluar"
                                    CommandArgument='<%# Eval("id") %>' CssClass="enlace-tabla">Evaluar</asp:LinkButton>
                                <asp:LinkButton ID="lnkAprobar" runat="server" CommandName="Aprobar"
                                    CommandArgument='<%# Eval("id") %>' CssClass="enlace-tabla">Aprobar</asp:LinkButton>
                                <asp:LinkButton ID="lnkRechazar" runat="server" CommandName="Rechazar"
                                    CommandArgument='<%# Eval("id") %>' CssClass="enlace-tabla"
                                    OnClientClick="return confirmarRechazo(this);">Rechazar</asp:LinkButton>
                                <asp:LinkButton ID="lnkFormalizar" runat="server" CommandName="Formalizar"
                                    CommandArgument='<%# Eval("id") %>' CssClass="enlace-tabla"
                                    OnClientClick="return confirmarFormalizacion(this);">Formalizar</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

</asp:Content>
