<%@ Page Title="Dashboard" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Default.aspx.vb" Inherits="_Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="titulo-seccion">Panel de control</h1>
    <p class="subtitulo">Resumen general de la cartera de prestamos y las operaciones del periodo.</p>

    <div id="alertaDashboard" class="alerta" runat="server" clientidmode="Static"></div>

    <asp:Panel ID="pnlKPIs" runat="server">
        <div class="fila-kpis">
            <div class="tarjeta-kpi">
                <div class="kpi-etiqueta">Prestamos vigentes</div>
                <div class="kpi-valor purpura" id="kpiPrestamos" runat="server" clientidmode="Static">0</div>
                <div class="kpi-pie">Creditos activos en cartera</div>
            </div>
            <div class="tarjeta-kpi">
                <div class="kpi-etiqueta">Cartera pendiente</div>
                <div class="kpi-valor dorado" id="kpiCartera" runat="server" clientidmode="Static">B/. 0.00</div>
                <div class="kpi-pie">Saldo total por cobrar</div>
            </div>
            <div class="tarjeta-kpi">
                <div class="kpi-etiqueta">Cartera en mora</div>
                <div class="kpi-valor dorado" id="kpiMora" runat="server" clientidmode="Static">B/. 0.00</div>
                <div class="kpi-pie">Cuotas vencidas y creditos atrasados</div>
            </div>
            <div class="tarjeta-kpi">
                <div class="kpi-etiqueta">Clientes activos</div>
                <div class="kpi-valor" id="kpiClientes" runat="server" clientidmode="Static">0</div>
                <div class="kpi-pie"><span class="texto-dorado" id="kpiClientesMora" runat="server" clientidmode="Static">0</span> clientes en mora</div>
            </div>
            <div class="tarjeta-kpi">
                <div class="kpi-etiqueta">Cartera originada</div>
                <div class="kpi-valor" id="kpiOrigen" runat="server" clientidmode="Static">B/. 0.00</div>
                <div class="kpi-pie">Monto historico desembolsado</div>
            </div>
            <div class="tarjeta-kpi">
                <div class="kpi-etiqueta">Cobros del mes</div>
                <div class="kpi-valor dorado" id="kpiPagosMes" runat="server" clientidmode="Static">B/. 0.00</div>
                <div class="kpi-pie">Pagos registrados en caja</div>
            </div>
        </div>
    </asp:Panel>

    <div class="panel">
        <div class="panel-cabecera">Accesos rapidos</div>
        <div class="panel-cuerpo">
            <div class="acciones">
                <asp:HyperLink ID="lnkNuevoCliente" runat="server" NavigateUrl="~/Clientes.aspx" CssClass="btn btn-primario">Nuevo cliente</asp:HyperLink>
                <asp:HyperLink ID="lnkSimular" runat="server" NavigateUrl="~/Simulador.aspx" CssClass="btn btn-secundario">Simular prestamo</asp:HyperLink>
                <asp:HyperLink ID="lnkPago" runat="server" NavigateUrl="~/Pagos.aspx" CssClass="btn btn-oscuro">Registrar pago</asp:HyperLink>
                <asp:HyperLink ID="lnkReportes" runat="server" NavigateUrl="~/Reportes.aspx" CssClass="btn btn-secundario">Ver reportes</asp:HyperLink>
            </div>
        </div>
    </div>

</asp:Content>
