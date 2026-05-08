Imports System.Web.Http
Imports MueblesOnline.Services
Imports MueblesOnline.Infrastructure.Security

Namespace Controllers.Api
    ''' <summary>
    ''' API CRUD de productos (admin). Delega a ProductService (stored procedures Oracle).
    ''' </summary>
    Public Class ProductsAdminApiController
        Inherits ApiController

        Private Function ConnStr() As String
            Return System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString
        End Function

        <HttpGet>
        <Route("api/products-admin")>
        Public Function List(Optional reference As String = Nothing, Optional name As String = Nothing, Optional typeFilter As String = Nothing) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim svc = New ProductService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            Dim rows = svc.ListForAdmin(reference, name, typeFilter, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(rows)
        End Function

        <HttpGet>
        <Route("api/products-admin/{id:int}")>
        Public Function Detail(id As Integer) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim svc = New ProductService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            Dim product = svc.GetForEdit(id, code, msg)
            If code <> 0 OrElse product Is Nothing Then Return NotFound()
            Return Ok(product)
        End Function

        <HttpPost>
        <Route("api/products-admin")>
        Public Function Create(model As ProductEditViewModel) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            If model Is Nothing Then Return BadRequest("Datos requeridos.")
            Dim svc = New ProductService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            svc.CreateProduct(model, Nothing, code, msg)
            If code <> 0 Then Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "Error al crear producto.", msg))
            Return Ok(New With {.message = If(String.IsNullOrWhiteSpace(msg), "Producto creado.", msg)})
        End Function

        <HttpPut>
        <Route("api/products-admin/{id:int}")>
        Public Function Update(id As Integer, model As ProductEditViewModel) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            If model Is Nothing Then Return BadRequest("Datos requeridos.")
            model.ProductId = id
            Dim svc = New ProductService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            svc.UpdateProduct(model, Nothing, code, msg)
            If code <> 0 Then Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "Error al actualizar.", msg))
            Return Ok(New With {.message = If(String.IsNullOrWhiteSpace(msg), "Producto actualizado.", msg)})
        End Function

        <HttpDelete>
        <Route("api/products-admin/{id:int}")>
        Public Function Delete(id As Integer) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim svc = New ProductService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            svc.DeleteProduct(id, code, msg)
            If code <> 0 Then Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "Error al eliminar.", msg))
            Return Ok(New With {.message = If(String.IsNullOrWhiteSpace(msg), "Producto eliminado.", msg)})
        End Function
    End Class
End Namespace
