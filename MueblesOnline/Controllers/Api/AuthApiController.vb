Imports System.Web.Http
Imports MueblesOnline.Services

Namespace Controllers.Api
    Public Class AuthApiController
        Inherits ApiController

        Public Class LoginRequest
            Public Property Login As String
            Public Property Password As String
        End Class

        <HttpPost>
        Public Function Login(request As LoginRequest) As IHttpActionResult
            If request Is Nothing OrElse String.IsNullOrWhiteSpace(request.Login) OrElse String.IsNullOrWhiteSpace(request.Password) Then
                Return BadRequest("Login y contraseña son obligatorios.")
            End If

            Dim svc = New AuthService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
            Dim code As Integer
            Dim msg As String = ""
            Dim user = svc.Login(request.Login, request.Password, code, msg)

            If code <> 0 OrElse user Is Nothing Then
                Return Unauthorized()
            End If

            Return Ok(user)
        End Function
    End Class
End Namespace
