Imports System.Web.Http
Imports MueblesOnline.Services
Imports MueblesOnline.Infrastructure
Imports MueblesOnline.Infrastructure.Security

Namespace Controllers.Api
    ''' <summary>
    ''' API para registro, perfil y cambio de contraseña.
    ''' Delega a AuthService y ClientService existentes (mismos stored procedures Oracle).
    ''' </summary>
    Public Class AccountApiController
        Inherits ApiController

        Private Function ConnStr() As String
            Return System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString
        End Function

#Region "DTOs"
        Public Class RegisterRequest
            Public Property Login As String
            Public Property Password As String
            Public Property DocumentTypeId As Integer
            Public Property DocumentNumber As Long?
            Public Property FirstName As String
            Public Property MiddleName As String
            Public Property LastName As String
            Public Property SecondLastName As String
            Public Property HomePhone As Long?
            Public Property MobilePhone As Long?
            Public Property Municipality As String
            Public Property Department As String
            Public Property City As String
            Public Property Country As String
            Public Property Email As String
            Public Property NIT As String
            Public Property ProfessionId As Integer?
        End Class

        Public Class ProfileUpdateRequest
            Public Property FirstName As String
            Public Property MiddleName As String
            Public Property LastName As String
            Public Property SecondLastName As String
            Public Property HomePhone As Integer?
            Public Property MobilePhone As Integer?
            Public Property Zone As Integer?
            Public Property Municipality As String
            Public Property Department As String
            Public Property City As String
            Public Property Country As String
            Public Property Email As String
        End Class

        Public Class ChangePasswordRequest
            Public Property CurrentPassword As String
            Public Property NewPassword As String
        End Class

        Public Class ProfessionDto
            Public Property ProfessionId As Integer
            Public Property Name As String
        End Class
#End Region

        <HttpPost>
        <Route("api/account/register")>
        Public Function Register(request As RegisterRequest) As IHttpActionResult
            If request Is Nothing OrElse String.IsNullOrWhiteSpace(request.Login) OrElse String.IsNullOrWhiteSpace(request.Password) Then
                Return BadRequest("Login y contraseña son obligatorios.")
            End If

            Dim model = New ClientViewModel With {
                .RoleId = AppCatalogSettings.ClientRoleId,
                .UserType = AppCatalogSettings.UserTypeClientChar,
                .DocumentTypeId = If(request.DocumentTypeId > 0, request.DocumentTypeId, AppCatalogSettings.DocumentTypeDpiId),
                .ProfessionId = request.ProfessionId,
                .Login = request.Login,
                .Password = request.Password,
                .IsActive = 1,
                .DocumentNumber = request.DocumentNumber,
                .FirstName = request.FirstName,
                .MiddleName = request.MiddleName,
                .LastName = request.LastName,
                .SecondLastName = request.SecondLastName,
                .HomePhone = request.HomePhone,
                .MobilePhone = request.MobilePhone,
                .Municipality = request.Municipality,
                .Department = request.Department,
                .City = request.City,
                .Country = If(String.IsNullOrWhiteSpace(request.Country), "Guatemala", request.Country),
                .Email = request.Email,
                .NIT = request.NIT
            }

            Dim svc = New ClientService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            svc.CreateClient(model, code, msg)

            If code <> 0 Then
                Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "No se pudo registrar la cuenta.", msg))
            End If

            Return Ok(New With {.message = If(String.IsNullOrWhiteSpace(msg), "Cuenta creada correctamente.", msg)})
        End Function

        <HttpGet>
        <Route("api/account/profile")>
        Public Function Profile() As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If user Is Nothing Then Return Unauthorized()

            Dim svc = New AuthService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            Dim profileData = svc.GetProfile(user.UserId, code, msg)
            If code <> 0 OrElse profileData Is Nothing Then
                Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "No se pudo cargar el perfil.", msg))
            End If

            Return Ok(profileData)
        End Function

        <HttpPut>
        <Route("api/account/profile")>
        Public Function UpdateProfile(request As ProfileUpdateRequest) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If user Is Nothing Then Return Unauthorized()

            If request Is Nothing Then Return BadRequest("Datos de perfil requeridos.")

            Dim model = New UserProfileViewModel With {
                .UserId = user.UserId,
                .FirstName = request.FirstName,
                .MiddleName = request.MiddleName,
                .LastName = request.LastName,
                .SecondLastName = request.SecondLastName,
                .HomePhone = request.HomePhone,
                .MobilePhone = request.MobilePhone,
                .Zone = request.Zone,
                .Municipality = request.Municipality,
                .Department = request.Department,
                .City = request.City,
                .Country = request.Country,
                .Email = request.Email
            }

            Dim svc = New AuthService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            svc.UpdateProfile(model, code, msg)
            If code <> 0 Then
                Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "No se pudo actualizar el perfil.", msg))
            End If

            Return Ok(New With {.message = If(String.IsNullOrWhiteSpace(msg), "Perfil actualizado.", msg)})
        End Function

        <HttpPost>
        <Route("api/account/change-password")>
        Public Function ChangePassword(request As ChangePasswordRequest) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If user Is Nothing Then Return Unauthorized()

            If request Is Nothing OrElse String.IsNullOrWhiteSpace(request.CurrentPassword) OrElse String.IsNullOrWhiteSpace(request.NewPassword) Then
                Return BadRequest("Contraseña actual y nueva son obligatorias.")
            End If

            Dim svc = New AuthService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            svc.ChangePassword(user.UserId, request.CurrentPassword, request.NewPassword, code, msg)
            If code <> 0 Then
                Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "No se pudo cambiar la contraseña.", msg))
            End If

            Return Ok(New With {.message = If(String.IsNullOrWhiteSpace(msg), "Contraseña actualizada.", msg)})
        End Function

        <HttpGet>
        <Route("api/account/professions")>
        Public Function Professions() As IHttpActionResult
            Dim svc = New ClientService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            Dim list = svc.ListProfessions(code, msg)
            If code <> 0 Then Return BadRequest(msg)

            Dim result = list.Select(Function(kv) New ProfessionDto With {
                .ProfessionId = kv.Key,
                .Name = kv.Value
            }).ToList()

            Return Ok(result)
        End Function
    End Class
End Namespace
