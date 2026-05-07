Imports System.Web.Http
Imports MueblesOnline.Services

Namespace Controllers.Api
    Public Class ClientsApiController
        Inherits ApiController

        Private Function EnsureAdmin() As IHttpActionResult
            Dim user = TryCast(System.Web.HttpContext.Current?.Session("AuthUser"), AuthenticatedUserViewModel)
            Dim isAdmin = user IsNot Nothing AndAlso AppCatalogSettings.IsAdministrator(user.RoleId, user.UserType)
            If Not isAdmin Then
                Return Unauthorized()
            End If
            Return Nothing
        End Function

        <HttpGet>
        <Route("api/clients")>
        Public Function List(Optional document As String = Nothing, Optional name As String = Nothing, Optional email As String = Nothing) As IHttpActionResult
            Dim authError = EnsureAdmin()
            If authError IsNot Nothing Then Return authError
            Dim svc = New ClientService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
            Dim code As Integer
            Dim msg As String = ""
            Dim clients = svc.ListClients(document, name, email, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(clients)
        End Function
    End Class
End Namespace
