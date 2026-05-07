Imports System.Web.Http
Imports MueblesOnline.Services

Namespace Controllers.Api
    Public Class ProductsAdminApiController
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
        <Route("api/products-admin")>
        Public Function List(Optional reference As String = Nothing, Optional name As String = Nothing, Optional typeFilter As String = Nothing) As IHttpActionResult
            Dim authError = EnsureAdmin()
            If authError IsNot Nothing Then Return authError
            Dim svc = New ProductService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
            Dim code As Integer
            Dim msg As String = ""
            Dim rows = svc.ListForAdmin(reference, name, typeFilter, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(rows)
        End Function
    End Class
End Namespace
