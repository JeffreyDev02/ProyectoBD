Imports MueblesOnline.Infrastructure
Imports MueblesOnline.Infrastructure.Security
Imports MueblesOnline.Services

<SessionAuthorize(RequireAdmin:=True)>
Public Class PricesController
    Inherits Controller

    Private Function CategorySvc() As CategoryService
        Return New CategoryService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function PriceSvc() As PriceService
        Return New PriceService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function ProductSvc() As ProductService
        Return New ProductService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Function Index(productId As Integer?) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim prices = PriceSvc().ListPrices(productId, code, msg)
        ViewBag.ProductIdFilter = productId
        If code <> 0 Then TempData("ErrorMessage") = msg
        Return View(prices)
    End Function

    <HttpGet>
    Function Create(productId As Integer?) As ActionResult
        Dim model As New PriceRecordViewModel()
        If productId.HasValue Then model.ProductId = productId.Value
        model.StartDate = Date.Today
        LoadProductOptions(model.ProductId)
        Return View(model)
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Create(model As PriceRecordViewModel) As ActionResult
        If model.ProductId <= 0 Then
            ModelState.AddModelError(NameOf(model.ProductId), "Selecciona un producto.")
        End If
        If Not ModelState.IsValid Then
            LoadProductOptions(model.ProductId)
            Return View(model)
        End If
        Dim code As Integer
        Dim msg As String = ""
        PriceSvc().CreatePrice(model, code, msg)
        If code <> 0 Then
            ModelState.AddModelError("", msg)
            LoadProductOptions(model.ProductId)
            Return View(model)
        End If
        Dim syncCode As Integer
        Dim syncMsg As String = ""
        PriceSvc().SyncProductFromPriceRecord(model, syncCode, syncMsg)
        If syncCode <> 0 Then
            TempData("ErrorMessage") = "El precio se registró, pero no fue posible sincronizar existencias del producto. " & syncMsg
        End If
        TempData("SuccessMessage") = If(String.IsNullOrWhiteSpace(msg), "Precio registrado correctamente.", msg)
        Return RedirectToAction("Index", New With {.productId = model.ProductId})
    End Function

    <HttpGet>
    Function Edit(priceId As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim model = PriceSvc().GetPrice(priceId, code, msg)
        If code <> 0 OrElse model Is Nothing Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg), "Registro de precio no encontrado.", msg)
            Return RedirectToAction("Index")
        End If

        Dim pCode As Integer
        Dim pMsg As String = ""
        Dim product = ProductSvc().GetForEdit(model.ProductId, pCode, pMsg)
        If product IsNot Nothing Then
            model.Stock = product.Stock
        End If

        LoadProductOptions(model.ProductId)
        Return View(model)
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Edit(model As PriceRecordViewModel) As ActionResult
        If model.ProductId <= 0 Then
            ModelState.AddModelError(NameOf(model.ProductId), "Selecciona un producto.")
        End If
        If model.PriceId <= 0 Then
            ModelState.AddModelError("", "Registro de precio inválido.")
        End If
        If Not ModelState.IsValid Then
            LoadProductOptions(model.ProductId)
            Return View(model)
        End If

        Dim code As Integer
        Dim msg As String = ""
        PriceSvc().UpdatePrice(model, code, msg)
        If code <> 0 Then
            ModelState.AddModelError("", msg)
            LoadProductOptions(model.ProductId)
            Return View(model)
        End If

        Dim syncCode As Integer
        Dim syncMsg As String = ""
        PriceSvc().SyncProductFromPriceRecord(model, syncCode, syncMsg)
        If syncCode <> 0 Then
            TempData("ErrorMessage") = "El precio se actualizó, pero no fue posible sincronizar existencias del producto. " & syncMsg
        End If

        TempData("SuccessMessage") = If(String.IsNullOrWhiteSpace(msg), "Precio actualizado correctamente.", msg)
        Return RedirectToAction("Index", New With {.productId = model.ProductId})
    End Function

    <HttpGet>
    Function UpdateStock(productId As Integer) As ActionResult
        TempData("InfoMessage") = "La actualización de precio/stock ahora se gestiona desde Registro de precios."
        Return RedirectToAction("Create", New With {.productId = productId})
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function UpdateStock(model As ProductEditViewModel) As ActionResult
        TempData("InfoMessage") = "La ruta anterior de precio/stock fue reemplazada por Registro de precios."
        Return RedirectToAction("Create", New With {.productId = model.ProductId})
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Delete(priceId As Integer, productId As Integer?) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        PriceSvc().DeletePrice(priceId, code, msg)
        If code <> 0 Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg), "No fue posible eliminar el registro de precio.", msg)
        Else
            TempData("SuccessMessage") = If(String.IsNullOrWhiteSpace(msg), "Precio eliminado correctamente.", msg)
        End If

        If productId.HasValue Then
            Return RedirectToAction("Index", New With {.productId = productId.Value})
        End If
        Return RedirectToAction("Index")
    End Function

    Private Sub PopulateCategoryOptions(selectedId As Integer?)
        ViewBag.CategoryOptions = CategorySvc().ListForDropDown(Nothing, selectedId)
    End Sub

    Private Sub LoadProductOptions(selectedProductId As Integer)
        Dim code As Integer
        Dim msg As String = ""
        Dim products = ProductSvc().ListForAdmin(Nothing, Nothing, Nothing, code, msg)
        ViewBag.ProductOptions = products.
            Select(Function(p) New SelectListItem With {
                .Value = p.ProductId.ToString(),
                .Text = String.Format("{0} - {1} - {2}", p.ProductId, p.Reference, p.Name),
                .Selected = (p.ProductId = selectedProductId)
            }).
            ToList()

        If code <> 0 Then
            TempData("ErrorMessage") = msg
        End If
    End Sub
End Class
