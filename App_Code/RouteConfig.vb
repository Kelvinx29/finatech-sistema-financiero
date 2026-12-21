' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: RouteConfig.vb
' Configuracion de rutas amigables de ASP.NET Web Forms.
' ========================================================================

Imports System.Collections.Generic
Imports System.Web
Imports System.Web.Routing
Imports Microsoft.AspNet.FriendlyUrls

Public Module RouteConfig
    Public Sub RegisterRoutes(routes As RouteCollection)
        Dim settings = New FriendlyUrlSettings()
        settings.AutoRedirectMode = RedirectMode.Permanent
        routes.EnableFriendlyUrls(settings)
    End Sub
End Module
