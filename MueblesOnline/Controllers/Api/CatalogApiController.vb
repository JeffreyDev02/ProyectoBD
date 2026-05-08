Imports System.Web.Http
Imports MueblesOnline.Services
Imports MueblesOnline.Infrastructure.Security

Namespace Controllers.Api
    ''' <summary>
    ''' API de catálogo. Listado, detalle, imagen y búsqueda de productos.
    ''' Delega a ProductService y PriceService (mismos stored procedures Oracle).
    ''' </summary>
    Public Class CatalogApiController
        Inherits ApiController

        Private Function ConnStr() As String
            Return System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString
        End Function

        <HttpGet>
        <Route("api/catalog")>
        Public Function List(Optional reference As String = Nothing, Optional name As String = Nothing, Optional typeFilter As String = Nothing, Optional material As String = Nothing) As IHttpActionResult
            Dim svc = New ProductService(ConnStr())
            Dim priceSvc = New PriceService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            Dim products = svc.ListProducts(reference, name, typeFilter, code, msg, material)

            If code <> 0 Then Return BadRequest(msg)

            ' Adjuntar precios vigentes
            If products IsNot Nothing Then
                For Each item In products
                    Dim currentPrice As Decimal
                    If priceSvc.TryResolveCurrentPrice(item.ProductId, currentPrice) Then
                        item.UnitPrice = currentPrice
                    End If
                Next
            End If

            Return Ok(products)
        End Function

        <HttpGet>
        <Route("api/catalog/{id:int}")>
        Public Function Detail(id As Integer) As IHttpActionResult
            Dim svc = New ProductService(ConnStr())
            Dim priceSvc = New PriceService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            Dim product = svc.GetProduct(id, code, msg)

            If code <> 0 OrElse product Is Nothing Then
                Return NotFound()
            End If

            Dim currentPrice As Decimal
            Dim hasPrice = priceSvc.TryResolveCurrentPrice(product.ProductId, currentPrice)
            If hasPrice Then product.UnitPrice = currentPrice

            Return Ok(New With {
                .productId = product.ProductId,
                .reference = product.Reference,
                .name = product.Name,
                .type = product.Type,
                .material = product.Material,
                .description = product.Description,
                .unitPrice = product.UnitPrice,
                .stock = product.Stock,
                .color = product.Color,
                .heightCm = product.HeightCm,
                .widthCm = product.WidthCm,
                .depthCm = product.DepthCm,
                .weightGrams = product.WeightGrams,
                .hasPhoto = product.HasPhoto,
                .hasCurrentPrice = hasPrice,
                .isAvailable = (hasPrice AndAlso product.Stock > 0)
            })
        End Function

        <HttpGet>
        <Route("api/catalog/{id:int}/image")>
        Public Function Image(id As Integer) As IHttpActionResult
            Dim svc = New ProductService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            Dim photo = svc.GetPhoto(id, code, msg)

            If code <> 0 OrElse photo Is Nothing OrElse photo.Length = 0 Then
                Return NotFound()
            End If

            Dim contentType = DetectContentType(photo)
            Return New System.Web.Http.Results.ResponseMessageResult(
                New System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK) With {
                    .Content = New System.Net.Http.ByteArrayContent(photo)
                }
            )
        End Function

        Private Shared Function DetectContentType(photo As Byte()) As String
            If photo Is Nothing OrElse photo.Length < 4 Then Return "application/octet-stream"
            If photo(0) = &HFF AndAlso photo(1) = &HD8 AndAlso photo(2) = &HFF Then Return "image/jpeg"
            If photo(0) = &H89 AndAlso photo(1) = &H50 AndAlso photo(2) = &H4E AndAlso photo(3) = &H47 Then Return "image/png"
            Return "image/jpeg"
        End Function
    End Class
End Namespace
