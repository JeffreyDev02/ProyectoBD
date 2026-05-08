Imports System.Web.Http
Imports MueblesOnline.Services
Imports MueblesOnline.Infrastructure.Security

Namespace Controllers.Api
    ''' <summary>
    ''' API CRUD de precios (admin). Delega a PriceService (stored procedures Oracle).
    ''' </summary>
    Public Class PricesApiController
        Inherits ApiController

        Private Function ConnStr() As String
            Return System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString
        End Function

        <HttpGet>
        <Route("api/prices")>
        Public Function List(Optional productId As Integer? = Nothing) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim svc = New PriceService(ConnStr())
            Dim productSvc = New ProductService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            Dim prices = svc.ListPrices(productId, code, msg)
            If code <> 0 Then Return BadRequest(msg)

            ' Enriquecer con datos de producto para que el panel de precios sea útil.
            If prices IsNot Nothing Then
                For Each p In prices
                    If p Is Nothing OrElse p.ProductId <= 0 Then Continue For
                    Dim pCode As Integer
                    Dim pMsg As String = ""
                    Dim prod = productSvc.GetProduct(p.ProductId, pCode, pMsg)
                    If pCode = 0 AndAlso prod IsNot Nothing Then
                        p.ProductName = prod.Name
                        p.ProductReference = prod.Reference
                        p.Stock = prod.Stock
                    End If
                Next
            End If

            Return Ok(prices)
        End Function

        <HttpGet>
        <Route("api/prices/{id:int}")>
        Public Function Detail(id As Integer) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim svc = New PriceService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            Dim price = svc.GetPrice(id, code, msg)
            If code <> 0 OrElse price Is Nothing Then Return NotFound()
            Return Ok(price)
        End Function

        <HttpPost>
        <Route("api/prices")>
        Public Function Create(model As PriceRecordViewModel) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            If model Is Nothing Then Return BadRequest("Datos requeridos.")
            Dim svc = New PriceService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            svc.CreatePrice(model, code, msg)
            If code <> 0 Then Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "Error al crear precio.", msg))

            Dim syncCode As Integer
            Dim syncMsg As String = ""
            svc.SyncProductFromPriceRecord(model, syncCode, syncMsg)

            Return Ok(New With {.message = If(String.IsNullOrWhiteSpace(msg), "Precio registrado.", msg)})
        End Function

        <HttpPut>
        <Route("api/prices/{id:int}")>
        Public Function Update(id As Integer, model As PriceRecordViewModel) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            If model Is Nothing Then Return BadRequest("Datos requeridos.")
            model.PriceId = id
            Dim svc = New PriceService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            svc.UpdatePrice(model, code, msg)
            If code <> 0 Then Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "Error al actualizar.", msg))

            Dim syncCode As Integer
            Dim syncMsg As String = ""
            svc.SyncProductFromPriceRecord(model, syncCode, syncMsg)

            Return Ok(New With {.message = If(String.IsNullOrWhiteSpace(msg), "Precio actualizado.", msg)})
        End Function

        <HttpDelete>
        <Route("api/prices/{id:int}")>
        Public Function Delete(id As Integer) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim svc = New PriceService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            svc.DeletePrice(id, code, msg)
            If code <> 0 Then Return BadRequest(If(String.IsNullOrWhiteSpace(msg), "Error al eliminar.", msg))
            Return Ok(New With {.message = If(String.IsNullOrWhiteSpace(msg), "Precio eliminado.", msg)})
        End Function
    End Class
End Namespace
