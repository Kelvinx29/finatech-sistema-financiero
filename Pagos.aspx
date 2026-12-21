<%@ Page Title="Caja / Pagos" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Pagos.aspx.vb" Inherits="PagosPagina" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="titulo-seccion">Caja / Gestion de pagos</h1>
    <p class="subtitulo">Registro rapido de pagos seleccionando un prestamo desembolsado o escribiendo su numero.</p>

    <div id="alertaPago" class="alerta" runat="server" clientidmode="Static"></div>

    <div class="panel">
        <div class="panel-cabecera">Buscar prestamo</div>
        <div class="panel-cuerpo">
            <div class="row">
                <div class="col-md-5">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="ddlPrestamoDesembolsado">Prestamos desembolsados</label>
                        <asp:DropDownList ID="ddlPrestamoDesembolsado" runat="server" CssClass="form-control" ClientIDMode="Static"
                            AutoPostBack="True" OnSelectedIndexChanged="ddlPrestamoDesembolsado_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="txtNumeroPrestamo">O escriba el numero</label>
                        <asp:TextBox ID="txtNumeroPrestamo" runat="server" CssClass="form-control" ClientIDMode="Static"
                            MaxLength="20" placeholder="Ej: PRST-000001"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="grupo">
                        <label class="campo-etiqueta">&nbsp;</label>
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar prestamo" CssClass="btn btn-secundario"
                            OnClick="btnBuscar_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlPrestamo" runat="server" Visible="false">
        <div class="panel">
            <div class="panel-cabecera">Datos del prestamo</div>
            <div class="panel-cuerpo">
                <div class="row">
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Numero</div>
                        <div class="texto-purpura" id="lblNumero" runat="server" clientidmode="Static">-</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Cliente</div>
                        <div id="lblCliente" runat="server" clientidmode="Static">-</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Cedula</div>
                        <div id="lblCedula" runat="server" clientidmode="Static">-</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Estado</div>
                        <span id="lblEstado" runat="server" clientidmode="Static" class="insignia insignia-vigente">-</span>
                    </div>
                </div>
                <div class="row" style="margin-top: 16px;">
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Monto solicitado</div>
                        <div id="lblMontoSolicitado" runat="server" clientidmode="Static">B/. 0.00</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Monto aprobado</div>
                        <div id="lblMontoAprobado" runat="server" clientidmode="Static">B/. 0.00</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Tasa anual</div>
                        <div id="lblTasa" runat="server" clientidmode="Static">0.00 %</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Tipo de tasa</div>
                        <div id="lblTipoTasa" runat="server" clientidmode="Static">-</div>
                    </div>
                </div>
                <div class="row" style="margin-top: 16px;">
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Monto desembolsado</div>
                        <div id="lblMontoDesembolsado" runat="server" clientidmode="Static">B/. 0.00</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Comision</div>
                        <div id="lblComision" runat="server" clientidmode="Static">B/. 0.00</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Gastos asociados</div>
                        <div id="lblGastos" runat="server" clientidmode="Static">B/. 0.00</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Total a pagar</div>
                        <div id="lblTotal" runat="server" clientidmode="Static">B/. 0.00</div>
                    </div>
                </div>
                <div class="row" style="margin-top: 16px;">
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">TIE efectiva anual</div>
                        <div id="lblTIE" runat="server" clientidmode="Static">-</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Costo total del credito</div>
                        <div id="lblCostoTotal" runat="server" clientidmode="Static">B/. 0.00</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Capital pendiente</div>
                        <div id="lblSaldoCapital" runat="server" clientidmode="Static">B/. 0.00</div>
                    </div>
                </div>
                <div class="row" style="margin-top: 16px;">
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Fecha de solicitud</div>
                        <div id="lblFechaSolicitud" runat="server" clientidmode="Static">-</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Fecha de aprobacion</div>
                        <div id="lblFechaAprobacion" runat="server" clientidmode="Static">-</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Fecha de desembolso</div>
                        <div id="lblFechaDesembolso" runat="server" clientidmode="Static">-</div>
                    </div>
                    <div class="col-md-3">
                        <div class="kpi-etiqueta">Saldo pendiente</div>
                        <div id="lblSaldo" runat="server" clientidmode="Static" class="monto-dorado" style="font-size: 22px;">B/. 0.00</div>
                    </div>
                </div>
            </div>
        </div>

        <div id="pnlAvisoPago" runat="server" clientidmode="Static" visible="false"></div>

        <asp:Panel ID="pnlRegistroPago" runat="server">
            <div class="panel">
                <div class="panel-cabecera">Registrar pago de cuota</div>
                <div class="panel-cuerpo">
                    <div class="row">
                        <div class="col-md-4">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="ddlCuota">Cuota a pagar <span class="requerido">*</span></label>
                                <asp:DropDownList ID="ddlCuota" runat="server" CssClass="form-control" ClientIDMode="Static"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddlCuota_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-md-2">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="txtMontoCuota">Monto cuota</label>
                                <asp:TextBox ID="txtMontoCuota" runat="server" CssClass="form-control" ClientIDMode="Static"
                                    ReadOnly="True"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-2">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="txtInteresCuota">Interes</label>
                                <asp:TextBox ID="txtInteresCuota" runat="server" CssClass="form-control" ClientIDMode="Static"
                                    ReadOnly="True"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-2">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="txtCapitalCuota">Capital</label>
                                <asp:TextBox ID="txtCapitalCuota" runat="server" CssClass="form-control" ClientIDMode="Static"
                                    ReadOnly="True"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-2">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="txtFechaVencimiento">Vence</label>
                                <asp:TextBox ID="txtFechaVencimiento" runat="server" CssClass="form-control" ClientIDMode="Static"
                                    ReadOnly="True"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-3">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="txtMora">Mora (B/.)</label>
                                <asp:TextBox ID="txtMora" runat="server" CssClass="form-control" ClientIDMode="Static"
                                    ReadOnly="True"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="txtOtrosCargos">Otros cargos (B/.)</label>
                                <asp:TextBox ID="txtOtrosCargos" runat="server" CssClass="form-control" ClientIDMode="Static"
                                    MaxLength="12" Text="0.00" placeholder="0.00"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="txtTotalPagar">Total a cobrar (B/.)</label>
                                <asp:TextBox ID="txtTotalPagar" runat="server" CssClass="form-control" ClientIDMode="Static"
                                    ReadOnly="True"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="ddlMetodoPago">Metodo de pago</label>
                                <asp:DropDownList ID="ddlMetodoPago" runat="server" CssClass="form-control" ClientIDMode="Static">
                                    <asp:ListItem Text="Efectivo" Value="EFECTIVO" Selected="True" />
                                    <asp:ListItem Text="Transferencia" Value="TRANSFERENCIA" />
                                    <asp:ListItem Text="Tarjeta" Value="TARJETA" />
                                    <asp:ListItem Text="Deposito" Value="DEPOSITO" />
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-9">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="txtObservacion">Observacion</label>
                                <asp:TextBox ID="txtObservacion" runat="server" CssClass="form-control" ClientIDMode="Static"
                                    MaxLength="200" placeholder="Opcional"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <p class="subtitulo" style="margin: 0 0 8px;">
                        La cuota, el interes y el capital se toman de la tabla de amortizacion y no se pueden modificar.
                        La mora se calcula automaticamente al 2% mensual proporcional a los dias de atraso, sin capitalizar intereses.
                        El total a cobrar es: cuota + mora + otros cargos.
                    </p>

                    <div class="acciones">
                        <asp:Button ID="btnRegistrar" runat="server" Text="Registrar pago" CssClass="btn btn-primario"
                            OnClick="btnRegistrar_Click" OnClientClick="return validarPago();" />
                    </div>
                </div>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlAnticipos" runat="server" Visible="false">
            <div class="panel">
                <div class="panel-cabecera">Abono anticipado a capital y cancelacion anticipada</div>
                <div class="panel-cuerpo">
                    <div class="row">
                        <div class="col-md-4">
                            <div class="kpi-etiqueta">Proxima cuota</div>
                            <div id="lblProximaCuota" runat="server" clientidmode="Static">-</div>
                        </div>
                        <div class="col-md-4">
                            <div class="kpi-etiqueta">Intereses pagados</div>
                            <div id="lblInteresesPagados" runat="server" clientidmode="Static">B/. 0.00</div>
                        </div>
                        <div class="col-md-4">
                            <div class="kpi-etiqueta">Total para cancelar</div>
                            <div id="lblTotalCancelacion" runat="server" clientidmode="Static">B/. 0.00</div>
                        </div>
                    </div>
                    <div class="row" style="margin-top: 16px;">
                        <div class="col-md-3">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="txtMontoAnticipo">Monto del anticipo (B/.)</label>
                                <asp:TextBox ID="txtMontoAnticipo" runat="server" CssClass="form-control" ClientIDMode="Static"
                                    TextMode="Number" step="0.01" min="0.01" MaxLength="12" Text="0.00"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="ddlModoAnticipo">Modo de anticipo</label>
                                <asp:DropDownList ID="ddlModoAnticipo" runat="server" CssClass="form-control" ClientIDMode="Static">
                                    <asp:ListItem Text="Reducir plazo (misma cuota)" Value="REDUCIR_PLAZO" Selected="True" />
                                    <asp:ListItem Text="Reducir cuota (mismo plazo)" Value="REDUCIR_CUOTA" />
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="ddlMetodoPagoAnticipo">Metodo de pago</label>
                                <asp:DropDownList ID="ddlMetodoPagoAnticipo" runat="server" CssClass="form-control" ClientIDMode="Static">
                                    <asp:ListItem Text="Efectivo" Value="EFECTIVO" Selected="True" />
                                    <asp:ListItem Text="Transferencia" Value="TRANSFERENCIA" />
                                    <asp:ListItem Text="Tarjeta" Value="TARJETA" />
                                    <asp:ListItem Text="Deposito" Value="DEPOSITO" />
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="grupo">
                                <label class="campo-etiqueta" for="txtObservacionAnticipo">Observacion</label>
                                <asp:TextBox ID="txtObservacionAnticipo" runat="server" CssClass="form-control" ClientIDMode="Static"
                                    MaxLength="200" placeholder="Opcional"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div id="lblResumenAnticipo" runat="server" clientidmode="Static" class="subtitulo"></div>
                    <div class="acciones">
                        <asp:Button ID="btnVistaPreviaAnticipo" runat="server" Text="Ver preview del anticipo" CssClass="btn btn-secundario"
                            OnClick="btnVistaPreviaAnticipo_Click" OnClientClick="return validarAnticipo();" />
                        <asp:Button ID="btnRegistrarAnticipo" runat="server" Text="Registrar anticipo" CssClass="btn btn-primario"
                            OnClick="btnRegistrarAnticipo_Click" OnClientClick="return validarAnticipo();" />
                        <asp:Button ID="btnCancelarAnticipada" runat="server" Text="Cancelar anticipadamente" CssClass="btn btn-oscuro"
                            OnClick="btnCancelarAnticipada_Click" OnClientClick="return confirm('Se cancelara totalmente el prestamo. Continuar?');" />
                    </div>
                </div>
            </div>
        </asp:Panel>

        <div class="panel">
            <div class="panel-cabecera">Historial de pagos del prestamo</div>
            <div class="panel-cuerpo">
                <div class="tabla-envoltorio">
                    <asp:GridView ID="gvPagos" runat="server" AutoGenerateColumns="False" CssClass="tabla-datos"
                        GridLines="None" EmptyDataText="Este prestamo aun no tiene pagos registrados.">
                        <Columns>
                            <asp:BoundField DataField="numero_cuota" HeaderText="Cuota" />
                            <asp:BoundField DataField="tipo_pago" HeaderText="Tipo" />
                            <asp:BoundField DataField="monto" HeaderText="Monto" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="capital" HeaderText="Capital" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="interes" HeaderText="Interes" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="mora" HeaderText="Mora" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="otros_cargos" HeaderText="Otros cargos" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="saldo_posterior" HeaderText="Saldo posterior" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="metodo_pago" HeaderText="Metodo" />
                            <asp:BoundField DataField="fecha_pago" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                            <asp:BoundField DataField="cajero" HeaderText="Cajero" />
                            <asp:BoundField DataField="observacion" HeaderText="Observacion" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </asp:Panel>

</asp:Content>
