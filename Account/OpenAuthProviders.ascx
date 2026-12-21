<%@ Control Language="VB" AutoEventWireup="true" CodeFile="OpenAuthProviders.ascx.vb" Inherits="OpenAuthProviders" %>

<div id="socialLoginList">
    <h4>Utilice otro servicio para iniciar sesion.</h4>
    <hr />
    <asp:ListView runat="server" ID="providerDetails" ItemType="System.String"
        SelectMethod="GetProviderNames" ViewStateMode="Disabled">
        <ItemTemplate>
            <p>
                <button type="submit" class="btn btn-default" name="provider" value="<%#: Item %>"
                    title="Inicie sesion con su <%#: Item %> cuenta.">
                    <%#: Item %>
                </button>
            </p>
        </ItemTemplate>
        <EmptyDataTemplate>
            <div>
                <p>No existen servicios de autenticacion externos configurados. Consulte <a href="https://go.microsoft.com/fwlink/?LinkId=252803">este articulo</a> para obtener informacion sobre como configurar esta aplicacion ASP.NET para admitir el inicio de sesion a traves de servicios externos.</p>
            </div>
        </EmptyDataTemplate>
    </asp:ListView>
</div>