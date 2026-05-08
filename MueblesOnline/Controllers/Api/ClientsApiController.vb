Imports System.Web.Http
Imports MueblesOnline.Services
Imports MueblesOnline.Infrastructure
Imports MueblesOnline.Infrastructure.Security

Namespace Controllers.Api
    ''' <summary>
    ''' API CRUD de clientes (admin). Delega a ClientService (stored procedures Oracle).
    ''' </summary>
    Public Class ClientsApiController
        Inherits ApiController

        Private Function ConnStr() As String
            Return System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString
        End Function

        <HttpGet>
        <Route("api/clients")>
        Public Function List(Optional document As String = Nothing, Optional name As String = Nothing, Optional email As String = Nothing) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim svc = New ClientService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            Dim clients = svc.ListClients(document, name, email, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(clients)
        End Function

        <HttpGet>
        <Route("api/clients/{id:int}")>
        Public Function Detail(id As Integer) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim svc = New ClientService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            Dim client = svc.GetClient(id, code, msg)
            If code <> 0 OrElse client Is Nothing Then Return NotFound()
            Return Ok(client)
        End Function

        <HttpPost>
        <Route("api/clients")>
        Public Function Create(model As ClientViewModel) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            If model Is Nothing Then Return BadRequest("Datos requeridos.")
            model.RoleId = AppCatalogSettings.ClientRoleId
            model.UserType = AppCatalogSettings.UserTypeClientChar
            Dim svc = New ClientService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            svc.CreateClient(model, code, msg)
            If code <> 0 Then Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "Error al crear cliente.", msg))
            Return Ok(New With {.message = If(String.IsNullOrWhiteSpace(msg), "Cliente creado.", msg)})
        End Function

        <HttpPut>
        <Route("api/clients/{id:int}")>
        Public Function Update(id As Integer, model As ClientViewModel) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            If model Is Nothing Then Return BadRequest("Datos requeridos.")
            model.UserId = id
            model.RoleId = AppCatalogSettings.ClientRoleId
            model.UserType = AppCatalogSettings.UserTypeClientChar
            Dim svc = New ClientService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            svc.UpdateClient(model, code, msg)
            If code <> 0 Then Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "Error al actualizar.", msg))

            ' Persistir también activación/inactivación solicitada desde la app.
            Dim statusCode As Integer
            Dim statusMsg As String = ""
            svc.ChangeUserStatus(id, If(model.IsActive = 1, 1, 0), statusCode, statusMsg)
            If statusCode <> 0 Then
                Return BadRequest(If(String.IsNullOrWhiteSpace(statusMsg), "Error al actualizar estado del cliente.", statusMsg))
            End If

            Return Ok(New With {.message = If(String.IsNullOrWhiteSpace(msg), "Cliente actualizado.", msg)})
        End Function

        <HttpDelete>
        <Route("api/clients/{id:int}")>
        Public Function Delete(id As Integer) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim svc = New ClientService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            svc.DeleteClient(id, code, msg)
            If code <> 0 Then Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "Error al eliminar.", msg))
            Return Ok(New With {.message = If(String.IsNullOrWhiteSpace(msg), "Cliente eliminado.", msg)})
        End Function
    End Class
End Namespace
