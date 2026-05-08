Imports MueblesOnline.Localization
Imports MueblesOnline.Services
Imports MueblesOnline.Infrastructure
Imports MueblesOnline.Infrastructure.Security

Public Class CartController
    Inherits Controller

    Private Shared Function DefaultPurchaseDescription() As String
        Return UiStrings.ModalPurchaseDefaultDescription
    End Function

    Private Function ProductService() As ProductService
        Return New ProductService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function PriceService() As PriceService
        Return New PriceService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function OrderService() As OrderService
        Return New OrderService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function EventSvc() As EventService
        Return New EventService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function CurrentUser() As AuthenticatedUserViewModel
        Return TryCast(Session("AuthUser"), AuthenticatedUserViewModel)
    End Function

    Private Function IsClientUser() As Boolean
        Dim user = CurrentUser()
        If user Is Nothing Then
            Return False
        End If
        Return Not AppCatalogSettings.IsAdministrator(user.RoleId, user.UserType)
    End Function

    Private Function GetCart() As List(Of CartItemViewModel)
        Dim cart = TryCast(Session("Cart"), List(Of CartItemViewModel))
        If cart Is Nothing Then
            cart = New List(Of CartItemViewModel)()
            Session("Cart") = cart
        End If
        Return cart
    End Function

    Function Index() As ActionResult
        Return View(GetCart())
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Add(productId As Integer, quantity As Integer) As ActionResult
        If CurrentUser() Is Nothing Then
            TempData("ShowLoginModal") = True
            TempData("InfoMessage") = UiStrings.Text("Msg_LoginToContinueShopping")
            Return RedirectToAction("Detail", "Catalog", New With {.id = productId})
        End If

        If quantity <= 0 Then quantity = 1

        Dim code As Integer
        Dim msg As String = ""
        Dim product = ProductService().GetProduct(productId, code, msg)
        If code <> 0 OrElse product Is Nothing Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg), UiStrings.Text("Msg_ProductNotFoundDefault"), msg)
            Return RedirectToAction("Index", "Catalog")
        End If
        Dim currentPrice As Decimal
        If Not PriceService().TryResolveCurrentPrice(product.ProductId, currentPrice) Then
            TempData("ErrorMessage") = If(IsClientUser(), UiStrings.Text("Msg_ProductUnavailableClient"), UiStrings.Text("Msg_ProductNoPriceAdmin"))
            Return RedirectToAction("Detail", "Catalog", New With {.id = productId})
        End If
        product.UnitPrice = currentPrice

        Dim cart = GetCart()
        Dim existing = cart.FirstOrDefault(Function(i) i.ProductId = productId)
        If existing Is Nothing Then
            existing = New CartItemViewModel With {
                .ProductId = product.ProductId,
                .Reference = product.Reference,
                .Name = product.Name,
                .UnitPrice = product.UnitPrice,
                .Quantity = 0
            }
            cart.Add(existing)
        End If

        Dim desiredQuantity = existing.Quantity + quantity
        If product.Stock <= 0 Then
            TempData("ErrorMessage") = If(IsClientUser(), UiStrings.Text("Msg_ProductUnavailableClient"), UiStrings.Text("Msg_ProductNoStockAdmin"))
            Return RedirectToAction("Detail", "Catalog", New With {.id = productId})
        End If
        If desiredQuantity > product.Stock Then
            TempData("ErrorMessage") = UiStrings.TextFormat("Msg_OnlyNUnitsAvailable", product.Stock)
            Return RedirectToAction("Detail", "Catalog", New With {.id = productId})
        End If

        existing.Quantity = desiredQuantity
        existing.UnitPrice = product.UnitPrice
        existing.LineTotal = existing.Quantity * existing.UnitPrice
        Dim user = CurrentUser()
        If user IsNot Nothing Then
            Try
                EventSvc().RegisterEvent(user.UserId, 4, "Agregar a carrito: " & product.Reference)
            Catch
            End Try
        End If
        TempData("SuccessMessage") = UiStrings.Text("Msg_ProductAddedToCart")
        Return RedirectToAction("Index")
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Remove(productId As Integer) As ActionResult
        Dim cart = GetCart()
        cart.RemoveAll(Function(i) i.ProductId = productId)
        Return RedirectToAction("Index")
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Decrement(productId As Integer) As ActionResult
        Dim cart = GetCart()
        Dim existing = cart.FirstOrDefault(Function(i) i.ProductId = productId)
        If existing IsNot Nothing Then
            existing.Quantity -= 1
            If existing.Quantity <= 0 Then
                cart.Remove(existing)
            Else
                existing.LineTotal = existing.Quantity * existing.UnitPrice
            End If
        End If
        Return RedirectToAction("Index")
    End Function

    <HttpGet>
    <SessionAuthorize()>
    Function Checkout() As ActionResult
        If CurrentUser() Is Nothing Then
            TempData("ErrorMessage") = UiStrings.Text("Msg_LoginRequiredPurchase")
            Return RedirectToAction("Login", "Account")
        End If

        Dim cart = GetCart()
        If cart.Count = 0 Then
            TempData("ErrorMessage") = UiStrings.Text("Msg_CartEmptyCheckout")
            Return RedirectToAction("Index")
        End If

        Dim syncError As String = Nothing
        If Not RefreshCartAgainstCatalog(cart, syncError) Then
            TempData("ErrorMessage") = syncError
            Return RedirectToAction("Index")
        End If

        Dim code As Integer
        Dim msg As String = ""
        Dim methods = OrderService().ListPaymentMethods(code, msg)
        If code <> 0 Then
            TempData("ErrorMessage") = msg
        End If

        Dim vm As New CheckoutConfirmViewModel With {
            .PaymentMethodId = If(methods IsNot Nothing AndAlso methods.Count > 0, methods(0).PaymentMethodId, 0),
            .Items = cart,
            .PaymentMethods = methods
        }

        Return View(vm)
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    <SessionAuthorize()>
    Function CheckoutConfirm(model As CheckoutConfirmViewModel) As ActionResult
        Dim user = CurrentUser()
        If user Is Nothing Then
            Return RedirectToAction("Login", "Account")
        End If

        Dim cart = GetCart()
        If cart.Count = 0 Then
            TempData("ErrorMessage") = UiStrings.Text("Msg_CartEmptyCheckout")
            Return RedirectToAction("Index")
        End If

        Dim syncError As String = Nothing
        If Not RefreshCartAgainstCatalog(cart, syncError) Then
            TempData("ErrorMessage") = syncError
            Return RedirectToAction("Index")
        End If

        Dim code As Integer
        Dim msg As String = ""
        Dim methods = OrderService().ListPaymentMethods(code, msg)
        If code <> 0 Then
            TempData("ErrorMessage") = msg
            Return RedirectToAction("Checkout")
        End If

        model.Items = cart
        model.PaymentMethods = methods

        ValidateCheckoutModel(model, methods)
        If Not ModelState.IsValid Then
            Return View("Checkout", model)
        End If

        Dim selectedMethod = methods.FirstOrDefault(Function(m) m.PaymentMethodId = model.PaymentMethodId)
        If selectedMethod Is Nothing Then
            ModelState.AddModelError("PaymentMethodId", UiStrings.Text("Msg_SelectPaymentValid"))
            Return View("Checkout", model)
        End If

        Dim purchaseDescription = BuildPurchaseDescription(cart, selectedMethod.PaymentMethodName)
        Dim total = cart.Sum(Function(i) i.Quantity * i.UnitPrice)
        Dim orderId = OrderService().CreateOrder(user.UserId, purchaseDescription, model.PaymentMethodId, cart, code, msg)
        If code <> 0 Then
            TempData("ErrorMessage") = msg
            Return View("Checkout", model)
        End If

        Try
            Dim mailSvc As New EmailService()
            mailSvc.SendPurchaseConfirmation(user.Email, user.FullName, orderId, total)
        Catch ex As Exception
            ' La compra no debe fallar por correo.
            TempData("InfoMessage") = UiStrings.TextFormat("Msg_PurchaseEmailFailed", ex.Message)
        End Try

        TempData("PurchaseSuccessOrderId") = orderId
        TempData("PurchaseSuccessTotal") = MoneyFormat.FormatUsd(total)
        TempData("PurchaseSuccessLines") = BuildPurchaseSuccessLines(cart)
        Session("Cart") = New List(Of CartItemViewModel)()
        Try
            EventSvc().RegisterEvent(user.UserId, 5, "Compra confirmada. Orden #" & orderId)
        Catch
        End Try
        TempData("SuccessMessage") = UiStrings.TextFormat("Msg_PurchaseSuccessWithOrder", orderId)
        Return RedirectToAction("Index", "Catalog")
    End Function

    Private Sub ValidateCheckoutModel(model As CheckoutConfirmViewModel, methods As IList(Of CheckoutPaymentViewModel))
        If model Is Nothing Then
            ModelState.AddModelError("", UiStrings.Text("Msg_NoPaymentInfo"))
            Return
        End If

        If model.PaymentMethodId <= 0 Then
            ModelState.AddModelError("PaymentMethodId", UiStrings.Text("Msg_SelectPayment"))
            Return
        End If

        Dim selectedMethod = methods.FirstOrDefault(Function(m) m.PaymentMethodId = model.PaymentMethodId)
        If selectedMethod Is Nothing Then
            ModelState.AddModelError("PaymentMethodId", UiStrings.Text("Msg_SelectPaymentValid"))
            Return
        End If

        Dim pm = If(selectedMethod.PaymentMethodName, "")
        If pm.IndexOf("tarjeta", StringComparison.OrdinalIgnoreCase) < 0 AndAlso pm.IndexOf("card", StringComparison.OrdinalIgnoreCase) < 0 Then
            Return
        End If

        If String.IsNullOrWhiteSpace(model.CardHolderName) Then
            ModelState.AddModelError("CardHolderName", UiStrings.Text("Msg_CardHolderRequired"))
        End If

        Dim sanitizedNumber = SanitizeDigits(model.CardNumber)
        If sanitizedNumber.Length <> 16 Then
            ModelState.AddModelError("CardNumber", UiStrings.Text("Msg_CardNumber16"))
        End If

        Dim sanitizedCvv = SanitizeDigits(model.CardCvv)
        If sanitizedCvv.Length < 3 OrElse sanitizedCvv.Length > 4 Then
            ModelState.AddModelError("CardCvv", UiStrings.Text("Msg_CvvDigits"))
        End If

        If Not IsValidExpiry(model.CardExpiry) Then
            ModelState.AddModelError("CardExpiry", UiStrings.Text("Msg_CardExpiryInvalid"))
        End If
    End Sub

    Private Shared Function BuildPurchaseDescription(items As IEnumerable(Of CartItemViewModel), paymentMethodName As String) As String
        Dim lines As New List(Of String)()
        If items IsNot Nothing Then
            For Each item In items
                lines.Add(String.Format("{0} {1}(s) - {2}", item.Quantity, item.Name, item.Reference))
            Next
        End If
        Dim autoDescription = If(lines.Count > 0, String.Join(" | ", lines), DefaultPurchaseDescription())
        Return String.Format("{0} | Método: {1}", autoDescription, paymentMethodName)
    End Function

    Private Shared Function BuildPurchaseSuccessLines(items As IEnumerable(Of CartItemViewModel)) As String()
        Dim lines As New List(Of String)()
        If items IsNot Nothing Then
            For Each item In items
                lines.Add(String.Format("{0} {1}(s) - {2}", item.Quantity, item.Name, item.Reference))
            Next
        End If
        Return lines.ToArray()
    End Function

    Private Shared Function MaskCardNumber(cardNumber As String) As String
        Dim digits = SanitizeDigits(cardNumber)
        If digits.Length < 4 Then
            Return "****"
        End If
        Return "****-****-****-" & digits.Substring(digits.Length - 4)
    End Function

    Private Shared Function SanitizeDigits(value As String) As String
        If String.IsNullOrWhiteSpace(value) Then
            Return String.Empty
        End If

        Return New String(value.Where(Function(ch) Char.IsDigit(ch)).ToArray())
    End Function

    Private Shared Function IsValidExpiry(value As String) As Boolean
        If String.IsNullOrWhiteSpace(value) Then
            Return False
        End If

        Dim raw = value.Trim()
        Dim parts = raw.Split("/"c)
        If parts.Length <> 2 Then
            Return False
        End If

        Dim month As Integer
        Dim year2Digits As Integer
        If Not Integer.TryParse(parts(0), month) OrElse Not Integer.TryParse(parts(1), year2Digits) Then
            Return False
        End If
        If month < 1 OrElse month > 12 Then
            Return False
        End If

        Dim fullYear = 2000 + year2Digits
        Dim today = DateTime.Today
        Dim expiryBoundary As New DateTime(fullYear, month, DateTime.DaysInMonth(fullYear, month))
        Return expiryBoundary >= today
    End Function

    Private Function RefreshCartAgainstCatalog(cart As IList(Of CartItemViewModel), ByRef errorMessage As String) As Boolean
        errorMessage = Nothing
        For Each item In cart
            Dim code As Integer
            Dim msg As String = ""
            Dim product = ProductService().GetProduct(item.ProductId, code, msg)
            If code <> 0 OrElse product Is Nothing Then
                errorMessage = If(String.IsNullOrWhiteSpace(msg), UiStrings.Text("Msg_SyncCartProductMissing"), msg)
                Return False
            End If
            Dim currentPrice As Decimal
            If Not PriceService().TryResolveCurrentPrice(product.ProductId, currentPrice) Then
                errorMessage = UiStrings.TextFormat("Msg_SyncCartNoPrice", product.Reference)
                Return False
            End If
            product.UnitPrice = currentPrice

            If product.Stock <= 0 Then
                errorMessage = String.Format("El producto {0} se quedó sin existencias.", product.Reference)
                Return False
            End If

            If item.Quantity > product.Stock Then
                errorMessage = UiStrings.TextFormat("Msg_SyncCartInsufficientStock", product.Reference, product.Stock)
                Return False
            End If

            item.UnitPrice = product.UnitPrice
            item.LineTotal = item.Quantity * item.UnitPrice
        Next
        Return True
    End Function
End Class
