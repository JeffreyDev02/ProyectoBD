Imports System.Web.Http
Imports System.Globalization
Imports MueblesOnline.Services
Imports MueblesOnline.Infrastructure.Security

Namespace Controllers.Api
    ''' <summary>
    ''' API para checkout (compra). Transacción ACID via PKG_MUE_COMPRA.PR_COMPRA_CONFIRMAR.
    ''' El carrito se maneja client-side en Android y se envía completo al confirmar.
    ''' </summary>
    Public Class CartApiController
        Inherits ApiController

        Private Function ConnStr() As String
            Return System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString
        End Function

#Region "DTOs"
        Public Class CartItemRequest
            Public Property ProductId As Integer
            Public Property Quantity As Integer
        End Class

        Public Class CheckoutRequest
            Public Property PaymentMethodId As Integer
            Public Property CardHolderName As String
            Public Property CardNumber As String
            Public Property CardExpiry As String
            Public Property CardCvv As String
            Public Property Items As List(Of CartItemRequest)
        End Class
#End Region

        <HttpGet>
        <Route("api/cart/payment-methods")>
        Public Function PaymentMethods() As IHttpActionResult
            Dim svc = New OrderService(ConnStr())
            Dim code As Integer
            Dim msg As String = ""
            Dim methods = svc.ListPaymentMethods(code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(methods)
        End Function

        <HttpPost>
        <Route("api/cart/checkout")>
        Public Function Checkout(request As CheckoutRequest) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If user Is Nothing Then Return Unauthorized()

            If request Is Nothing OrElse request.Items Is Nothing OrElse request.Items.Count = 0 Then
                Return BadRequest("El carrito está vacío.")
            End If

            If request.PaymentMethodId <= 0 Then
                Return BadRequest("Selecciona una forma de pago.")
            End If

            ' Verificar y construir los CartItemViewModels con precios actuales
            Dim productSvc = New ProductService(ConnStr())
            Dim priceSvc = New PriceService(ConnStr())
            Dim cartItems = New List(Of CartItemViewModel)()

            For Each item In request.Items
                If item.Quantity <= 0 Then
                    Return BadRequest("La cantidad debe ser mayor a 0.")
                End If

                Dim code As Integer
                Dim msg As String = ""
                Dim product = productSvc.GetProduct(item.ProductId, code, msg)
                If code <> 0 OrElse product Is Nothing Then
                    Return BadRequest(String.Format("Producto {0} no encontrado.", item.ProductId))
                End If

                Dim currentPrice As Decimal
                If Not priceSvc.TryResolveCurrentPrice(product.ProductId, currentPrice) Then
                    Return BadRequest(String.Format("Producto {0} no tiene precio vigente.", product.Reference))
                End If

                If product.Stock <= 0 Then
                    Return BadRequest(String.Format("Producto {0} no tiene existencias.", product.Reference))
                End If

                If item.Quantity > product.Stock Then
                    Return BadRequest(String.Format("Producto {0} solo tiene {1} unidad(es) disponibles.", product.Reference, product.Stock))
                End If

                cartItems.Add(New CartItemViewModel With {
                    .ProductId = product.ProductId,
                    .Reference = product.Reference,
                    .Name = product.Name,
                    .UnitPrice = currentPrice,
                    .Quantity = item.Quantity,
                    .LineTotal = currentPrice * item.Quantity
                })
            Next

            ' Validar tarjeta si es pago con tarjeta
            Dim orderSvc = New OrderService(ConnStr())
            Dim pmCode As Integer
            Dim pmMsg As String = ""
            Dim methods = orderSvc.ListPaymentMethods(pmCode, pmMsg)
            If pmCode <> 0 Then Return BadRequest(pmMsg)

            Dim selectedMethod = methods.FirstOrDefault(Function(m) m.PaymentMethodId = request.PaymentMethodId)
            If selectedMethod Is Nothing Then
                Return BadRequest("Forma de pago inválida.")
            End If

            If selectedMethod.PaymentMethodName IsNot Nothing AndAlso
               selectedMethod.PaymentMethodName.IndexOf("tarjeta", StringComparison.OrdinalIgnoreCase) >= 0 Then
                If String.IsNullOrWhiteSpace(request.CardHolderName) Then
                    Return BadRequest("Nombre del titular requerido.")
                End If
                If String.IsNullOrWhiteSpace(request.CardNumber) OrElse
                   (New String(request.CardNumber.Where(Function(c) Char.IsDigit(c)).ToArray())).Length <> 16 Then
                    Return BadRequest("Número de tarjeta inválido (16 dígitos).")
                End If
            End If

            ' Construir descripción
            Dim lines = cartItems.Select(Function(i) String.Format("{0} {1}(s) - {2}", i.Quantity, i.Name, i.Reference))
            Dim description = String.Join(" | ", lines) & " | Método: " & selectedMethod.PaymentMethodName
            Dim total = cartItems.Sum(Function(i) i.LineTotal)

            ' Ejecutar compra (transacción ACID en Oracle)
            Dim oCode As Integer
            Dim oMsg As String = ""
            Dim orderId = orderSvc.CreateOrder(user.UserId, description, request.PaymentMethodId, cartItems, oCode, oMsg)

            If oCode <> 0 Then
                Return BadRequest(If(String.IsNullOrWhiteSpace(oMsg), "Error al procesar la compra.", oMsg))
            End If

            Return Ok(New With {
                .orderId = orderId,
                .total = total,
                .message = "Compra realizada exitosamente. Orden #" & orderId
            })
        End Function
    End Class
End Namespace
