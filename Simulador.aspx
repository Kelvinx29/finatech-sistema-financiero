<%@ Page Title="Simulador de Prestamos" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Simulador.aspx.vb" Inherits="SimuladorPagina" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="titulo-seccion">Simulador de prestamos</h1>
    <p class="subtitulo">Configure los datos del credito y genere el cuadro de amortizacion completo.</p>

    <div id="alertaSimulador" class="alerta" runat="server" clientidmode="Static"></div>

    <div class="panel">
        <div class="panel-cabecera">Datos del prestamo</div>
        <div class="panel-cuerpo">
            <div class="row">
                <div class="col-md-4">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="txtMonto">Monto (B/.) <span class="requerido">*</span></label>
                        <asp:TextBox ID="txtMonto" runat="server" CssClass="form-control" ClientIDMode="Static"
                            TextMode="Number" step="0.01" min="0.01" max="999999999.99" placeholder="Ej: 10000.00"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="txtTasa">Tasa de interes anual (%) <span class="requerido">*</span></label>
                        <asp:TextBox ID="txtTasa" runat="server" CssClass="form-control" ClientIDMode="Static"
                            TextMode="Number" step="0.01" min="0.01" max="100" placeholder="Ej: 12.50"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="txtPlazo">Plazo (meses) <span class="requerido">*</span></label>
                        <asp:TextBox ID="txtPlazo" runat="server" CssClass="form-control" ClientIDMode="Static"
                            TextMode="Number" step="1" min="1" max="600" placeholder="Ej: 12"></asp:TextBox>
                        <p id="ayudaPlazo" class="subtitulo" style="margin-top: 6px;">El plazo se expresa en meses.</p>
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
                        <asp:DropDownList ID="ddlMetodo" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="txtFechaInicio">Fecha de inicio</label>
                        <asp:TextBox ID="txtFechaInicio" runat="server" CssClass="form-control" ClientIDMode="Static"
                            TextMode="Date"></asp:TextBox>
                    </div>
                </div>
            </div>

            <div class="acciones">
                <asp:Button ID="btnSimular" runat="server" Text="Simular credito" CssClass="btn btn-primario"
                    OnClick="btnSimular_Click" OnClientClick="return validarSimulador();" />
                <asp:Button ID="btnComparar" runat="server" Text="Comparar metodos" CssClass="btn btn-secundario"
                    OnClick="btnComparar_Click" OnClientClick="return validarSimulador();" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-oscuro"
                    OnClick="btnLimpiar_Click" CausesValidation="false" />
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlResultado" runat="server" Visible="false">
        <div class="panel">
            <div class="panel-cabecera">Resumen de la simulacion</div>
            <div class="panel-cuerpo">
                <div class="resumen">
                    <div class="resumen-item">
                        <div class="etiqueta">Primera cuota</div>
                        <div class="valor" id="resCuota" runat="server" clientidmode="Static">B/. 0.00</div>
                    </div>
                    <div class="resumen-item">
                        <div class="etiqueta">Total de intereses</div>
                        <div class="valor texto-purpura" id="resInteres" runat="server" clientidmode="Static">B/. 0.00</div>
                    </div>
                    <div class="resumen-item">
                        <div class="etiqueta">Monto financiado</div>
                        <div class="valor" id="resMonto" runat="server" clientidmode="Static">B/. 0.00</div>
                    </div>
                    <div class="resumen-item">
                        <div class="etiqueta">Cuotas generadas</div>
                        <div class="valor" id="resCuotas" runat="server" clientidmode="Static">0</div>
                    </div>
                    <div class="resumen-item destacado">
                        <div class="etiqueta">Total a pagar</div>
                        <div class="valor" id="resTotal" runat="server" clientidmode="Static">B/. 0.00</div>
                    </div>
                </div>
            </div>
        </div>

        <div class="panel">
            <div class="panel-cabecera">Cuadro de amortizacion</div>
            <div class="panel-cuerpo">
                <div class="tabla-envoltorio">
                    <table class="tabla-datos">
                        <thead>
                            <tr>
                                <th>Cuota</th>
                                <th>Fecha</th>
                                <th class="num">Valor cuota</th>
                                <th class="num">Interes</th>
                                <th class="num">Capital</th>
                                <th class="num">Saldo</th>
                            </tr>
                        </thead>
                        <tbody id="cuerpoAmortizacion" runat="server" clientidmode="Static">
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlComparativo" runat="server" Visible="false">
        <div class="panel">
            <div class="panel-cabecera">Comparativo de metodos de calculo registrados</div>
            <div class="panel-cuerpo">
                <p class="subtitulo">Mismo monto, tasa, plazo en meses y periodicidad aplicados a cada metodo disponible.</p>
                <div class="tabla-envoltorio">
                    <asp:GridView ID="gvComparativo" runat="server" AutoGenerateColumns="False" CssClass="tabla-datos"
                        GridLines="None" EmptyDataText="No fue posible calcular el comparativo.">
                        <Columns>
                            <asp:BoundField DataField="metodo" HeaderText="Metodo" />
                            <asp:BoundField DataField="cuota" HeaderText="Cuota / abono" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="total_interes" HeaderText="Total intereses" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="total_pagar" HeaderText="Total a pagar" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="primera_cuota" HeaderText="Primera cuota" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ultima_cuota" HeaderText="Ultima cuota" DataFormatString="{0:N2}" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </asp:Panel>

</asp:Content>
