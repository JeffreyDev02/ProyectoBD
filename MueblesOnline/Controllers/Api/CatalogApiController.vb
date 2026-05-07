Imports System.Web.Http
Imports MueblesOnline.Services

Namespace Controllers.Api
    Public Class CatalogApiController
        Inherits ApiController

        <HttpGet>
        <Route("api/catalog")>
        Public Function List(Optional reference As String = Nothing, Optional name As String = Nothing, Optional typeFilter As String = Nothing) As IHttpActionResult
            Dim svc = New ProductService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
            Dim code As Integer
            Dim msg As String = ""
            Dim products = svc.ListProducts(reference, name, typeFilter, code, msg)

            If code <> 0 Then
                Return BadRequest(msg)
            End If

            Return Ok(products)
        End Function
    End Class
End Namespace
