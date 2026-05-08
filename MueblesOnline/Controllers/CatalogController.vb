Imports MueblesOnline.Localization
Imports MueblesOnline.Services

Public Class CatalogController
    Inherits Controller

    Private Function Service() As ProductService
        Return New ProductService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function PriceSvc() As PriceService
        Return New PriceService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function CurrentUser() As AuthenticatedUserViewModel
        Return TryCast(Session("AuthUser"), AuthenticatedUserViewModel)
    End Function

    Function Index(reference As String, name As String, type As String, material As String) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim products = Service().ListProducts(reference, name, type, code, msg, material)
        Dim withoutCurrentPrice As New HashSet(Of Integer)()
        If products IsNot Nothing Then
            Dim ps = PriceSvc()
            For Each item In products
                Dim currentPrice As Decimal
                If ps.TryResolveCurrentPrice(item.ProductId, currentPrice) Then
                    item.UnitPrice = currentPrice
                Else
                    item.UnitPrice = 0D
                    withoutCurrentPrice.Add(item.ProductId)
                End If
            Next
        End If

        ViewBag.ReferenceFilter = reference
        ViewBag.NameFilter = name
        ViewBag.TypeFilter = type
        ViewBag.MaterialFilter = material
        ViewBag.OperationMessage = msg
        ViewBag.OperationCode = code
        ViewBag.ProductsWithoutCurrentPrice = withoutCurrentPrice
        Return View(products)
    End Function

    Function Detail(id As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim product = Service().GetProduct(id, code, msg)

        If code <> 0 OrElse product Is Nothing Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg), UiStrings.Text("Msg_ProductNotFoundDefault"), msg)
            Return RedirectToAction("Index")
        End If

        Dim currentPrice As Decimal
        If PriceSvc().TryResolveCurrentPrice(product.ProductId, currentPrice) Then
            product.UnitPrice = currentPrice
            ViewBag.HasCurrentPrice = True
        Else
            product.UnitPrice = 0D
            ViewBag.HasCurrentPrice = False
        End If

        Dim isAvailable = (CType(ViewBag.HasCurrentPrice, Boolean) AndAlso product.Stock > 0)
        ViewBag.IsAvailableForPurchase = isAvailable

        Dim user = CurrentUser()
        Dim isClient = (user IsNot Nothing AndAlso Not AppCatalogSettings.IsAdministrator(user.RoleId, user.UserType))
        ViewBag.IsClientUser = isClient
        ViewBag.IsAuthenticated = (user IsNot Nothing)
        Dim showLoginModalFlag As Boolean = False
        Dim showLoginModalObj = TempData("ShowLoginModal")
        If showLoginModalObj IsNot Nothing Then
            Boolean.TryParse(showLoginModalObj.ToString(), showLoginModalFlag)
        End If
        ViewBag.ShowLoginModal = showLoginModalFlag

        Dim recCode As Integer
        Dim recMsg As String = ""
        Dim recommended = Service().ListProducts(Nothing, Nothing, Nothing, recCode, recMsg)
        Dim availableRecommended As New List(Of ProductSummaryViewModel)()
        If recommended IsNot Nothing Then
            Dim ps = PriceSvc()
            For Each item In recommended
                If item.ProductId = product.ProductId Then Continue For
                If item.Stock <= 0 Then Continue For

                Dim recPrice As Decimal
                If ps.TryResolveCurrentPrice(item.ProductId, recPrice) Then
                    item.UnitPrice = recPrice
                    availableRecommended.Add(item)
                End If

                If availableRecommended.Count >= 4 Then Exit For
            Next
        End If
        ViewBag.RecommendedProducts = availableRecommended

        Return View(product)
    End Function

    Function Image(id As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim photo = Service().GetPhoto(id, code, msg)
        If code <> 0 OrElse photo Is Nothing OrElse photo.Length = 0 Then
            Return File("~/Content/no-image.svg", "image/svg+xml")
        End If

        Return File(photo, DetectImageContentType(photo))
    End Function

    Private Shared Function DetectImageContentType(photo As Byte()) As String
        If photo Is Nothing OrElse photo.Length < 4 Then
            Return "application/octet-stream"
        End If

        ' JPEG magic bytes FF D8 FF
        If photo(0) = &HFF AndAlso photo(1) = &HD8 AndAlso photo(2) = &HFF Then
            Return "image/jpeg"
        End If

        ' PNG magic bytes 89 50 4E 47
        If photo(0) = &H89 AndAlso photo(1) = &H50 AndAlso photo(2) = &H4E AndAlso photo(3) = &H47 Then
            Return "image/png"
        End If

        ' GIF header "GIF8"
        If photo(0) = AscW("G"c) AndAlso photo(1) = AscW("I"c) AndAlso photo(2) = AscW("F"c) AndAlso photo(3) = AscW("8"c) Then
            Return "image/gif"
        End If

        ' WEBP RIFF....WEBP
        If photo.Length >= 12 AndAlso
            photo(0) = AscW("R"c) AndAlso photo(1) = AscW("I"c) AndAlso photo(2) = AscW("F"c) AndAlso photo(3) = AscW("F"c) AndAlso
            photo(8) = AscW("W"c) AndAlso photo(9) = AscW("E"c) AndAlso photo(10) = AscW("B"c) AndAlso photo(11) = AscW("P"c) Then
            Return "image/webp"
        End If

        Return "image/jpeg"
    End Function
End Class
