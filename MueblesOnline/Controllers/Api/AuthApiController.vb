Imports System.Web.Http
Imports MueblesOnline.Services
Imports MueblesOnline.Infrastructure.Security

Namespace Controllers.Api
    Public Class AuthApiController
        Inherits ApiController

        Public Class LoginRequest
            Public Property Login As String
            Public Property Password As String
        End Class

        Public Class LoginResponse
            Public Property UserId As Integer
            Public Property Login As String
            Public Property RoleId As Integer
            Public Property UserType As String
            Public Property Email As String
            Public Property FullName As String
            Public Property Token As String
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
                Return Content(System.Net.HttpStatusCode.Unauthorized, New With {.error = "Credenciales inválidas."})
            End If

            Dim token = TokenHelper.GenerateToken(user.UserId)

            Return Ok(New LoginResponse With {
                .UserId = user.UserId,
                .Login = user.Login,
                .RoleId = user.RoleId,
                .UserType = user.UserType,
                .Email = user.Email,
                .FullName = user.FullName,
                .Token = token
            })
        End Function
    End Class
End Namespace
