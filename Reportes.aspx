<%@ Page Title="Reportes" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Reportes.aspx.vb" Inherits="ReportesPagina" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="titulo-seccion">Reportes</h1>
    <p class="subtitulo">Consultas administrativas y financieras requeridas para la cartera.</p>

    <div id="alertaReporte" class="alerta" runat="server" clientidmode="Static"></div>

    <div class="panel">
        <div class="panel-cabecera">Filtro principal</div>
        <div class="panel-cuerpo">
            <div class="row">
                <div class="col-md-3">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="ddlReporte">Reporte</label>
                        <asp:DropDownList ID="ddlReporte" runat="server" CssClass="form-control" ClientIDMode="Static">
                            <asp:ListItem Text="Prestamos vigentes" Value="VIGENTE" Selected="True" />
                            <asp:ListItem Text="Prestamos cancelados" Value="PAGADO" />
                            <asp:ListItem Text="Prestamos en mora" Value="EN_MORA" />
                            <asp:ListItem Text="Saldos pendientes" Value="SALDOS" />
                            <asp:ListItem Text="Pagos por periodo" Value="PAGOS" />
                            <asp:ListItem Text="Estado de cuenta por cliente" Value="ESTADO_CUENTA" />
                            <asp:ListItem Text="Comparativo por metodo" Value="METODOS" />
                            <asp:ListItem Text="Resumen de cartera" Value="RESUMEN" />
                            <asp:ListItem Text="Cuotas vencidas" Value="VENCIDAS" />
                            <asp:ListItem Text="Listado de clientes" Value="CLIENTES" />
                            <asp:ListItem Text="Tabla de amortizacion individual" Value="AMORTIZACION" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="txtFechaInicio">Fecha inicio</label>
                        <asp:TextBox ID="txtFechaInicio" runat="server" CssClass="form-control" ClientIDMode="Static" TextMode="Date"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="txtFechaFin">Fecha fin</label>
                        <asp:TextBox ID="txtFechaFin" runat="server" CssClass="form-control" ClientIDMode="Static" TextMode="Date"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="txtCedula">Cedula</label>
                        <asp:TextBox ID="txtCedula" runat="server" CssClass="form-control" ClientIDMode="Static"
                            MaxLength="15" placeholder="Para estado de cuenta"></asp:TextBox>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-3">
                    <div class="grupo">
                        <label class="campo-etiqueta" for="txtNumeroPrestamo">Numero de prestamo</label>
                        <asp:TextBox ID="txtNumeroPrestamo" runat="server" CssClass="form-control" ClientIDMode="Static"
                            MaxLength="20" placeholder="Para tabla de amortizacion"></asp:TextBox>
                    </div>
                </div>
            </div>
            <p class="subtitulo" style="margin-top: 4px;">
                Fechas: pagos por periodo. Cedula: estado de cuenta. Numero de prestamo: tabla de amortizacion individual.
            </p>
            <div class="acciones">
                <asp:Button ID="btnGenerar" runat="server" Text="Generar reporte" CssClass="btn btn-primario" OnClick="btnGenerar_Click" />
            </div>
        </div>
    </div>

    <div class="panel">
        <div class="panel-cabecera" id="tituloResultado" runat="server" clientidmode="Static">Resultado</div>
        <div class="panel-cuerpo">
            <div class="tabla-envoltorio">
                <asp:GridView ID="gvReporte" runat="server" CssClass="tabla-datos" GridLines="None"
                    EmptyDataText="No hay datos para el filtro seleccionado."></asp:GridView>
            </div>
        </div>
    </div>

</asp:Content>
