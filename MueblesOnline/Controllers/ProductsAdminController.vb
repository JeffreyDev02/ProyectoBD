Imports System.Web.Mvc
Imports MueblesOnline.Infrastructure
Imports MueblesOnline.Infrastructure.Security
Imports MueblesOnline.Localization
Imports MueblesOnline.Services

<SessionAuthorize(RequireAdmin:=True)>
Public Class ProductsAdminController
    Inherits Controller

    Private Function Service() As ProductService
        Return New ProductService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function CategorySvc() As CategoryService
        Return New CategoryService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function PriceSvc() As PriceService
        Return New PriceService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Function Index(reference As String, name As String, type As String) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim products = Service().ListForAdmin(reference, name, type, code, msg)
        ViewBag.ReferenceFilter = reference
        ViewBag.NameFilter = name
        ViewBag.TypeFilter = type
        If code <> 0 Then
            TempData("ErrorMessage") = msg
        End If
        Return View(products)
    End Function

    <HttpGet>
    Function Details(id As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim model = Service().GetForEdit(id, code, msg)
        If code <> 0 OrElse model Is Nothing Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg), UiStrings.Text("Msg_ProductNotFoundDefault"), msg)
            Return RedirectToAction("Index")
        End If
        ViewBag.CurrentRegisteredPrice = ResolveRegisteredPriceLabel(id)
        Return View(model)
    End Function

    <HttpGet>
    Function Create() As ActionResult
        PopulateCategoryOptions(Nothing)
        Return View(New ProductEditViewModel())
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Create(model As ProductEditViewModel, photoFile As HttpPostedFileBase) As ActionResult
        DebugAgentLog.AppendProductCreateDiagnostic(ModelState, "pre-clear", "H1")
        ProductEditValidation.ClearMaterialValidation(ModelState)
        PopulateCategoryOptions(model.CategoryId)
        ValidatePhotoFile(photoFile)
        ProductEditValidation.ApplyBusinessRules(model, ModelState)
        ProductEditValidation.ClearMaterialValidation(ModelState)
        DebugAgentLog.AppendProductCreateDiagnostic(ModelState, "post-rules-clear", "H2")
        If Not ModelState.IsValid Then
            DebugAgentLog.AppendProductCreateDiagnostic(ModelState, "invalid-before-view", "H3")
            Return View(model)
        End If
        Dim code As Integer
        Dim msg As String = ""
        Dim photoBytes = ReadPhoto(photoFile)
        Service().CreateProduct(model, photoBytes, code, msg)
        If code <> 0 Then
            DebugAgentLog.AppendProductCreateOracle(code, msg, "H4")
            ModelState.AddModelError("", msg)
            Return View(model)
        End If
        TempData("SuccessMessage") = msg & UiStrings.Text("Msg_ProductCreatedFollowUp")
        Return RedirectToAction("Index")
    End Function

    <HttpGet>
    Function Edit(id As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim model = Service().GetForEdit(id, code, msg)
        If code <> 0 OrElse model Is Nothing Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg), UiStrings.Text("Msg_ProductNotFoundDefault"), msg)
            Return RedirectToAction("Index")
        End If
        PopulateCategoryOptions(model.CategoryId)
        Return View(model)
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Edit(model As ProductEditViewModel, photoFile As HttpPostedFileBase) As ActionResult
        ProductEditValidation.ClearMaterialValidation(ModelState)
        PopulateCategoryOptions(model.CategoryId)
        ValidatePhotoFile(photoFile)
        ProductEditValidation.ApplyBusinessRules(model, ModelState)
        ProductEditValidation.ClearMaterialValidation(ModelState)
        If Not ModelState.IsValid Then Return View(model)
        PreservePriceStockForCatalogEdit(model)
        Dim code As Integer
        Dim msg As String = ""
        Dim photoBytes = ReadPhoto(photoFile)
        Service().UpdateProduct(model, photoBytes, code, msg)
        If code <> 0 Then
            ModelState.AddModelError("", msg)
            If model.ProductId > 0 AndAlso (photoBytes Is Nothing OrElse photoBytes.Length = 0) Then
                Dim readCode As Integer
                Dim readMsg As String = ""
                Dim current = Service().GetForEdit(model.ProductId, readCode, readMsg)
                model.HasPhoto = (current IsNot Nothing AndAlso current.HasPhoto)
            End If
            Return View(model)
        End If
        TempData("SuccessMessage") = msg
        Return RedirectToAction("Index")
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Delete(id As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Service().DeleteProduct(id, code, msg)
        If code <> 0 Then
            TempData("ErrorMessage") = msg
        Else
            TempData("SuccessMessage") = msg
        End If
        Return RedirectToAction("Index")
    End Function

    Private Shared Function ReadPhoto(photoFile As HttpPostedFileBase) As Byte()
        If photoFile Is Nothing OrElse photoFile.ContentLength <= 0 Then
            Return Nothing
        End If

        Using ms As New IO.MemoryStream()
            photoFile.InputStream.CopyTo(ms)
            Return ms.ToArray()
        End Using
    End Function

    Private Sub ValidatePhotoFile(photoFile As HttpPostedFileBase)
        If photoFile Is Nothing OrElse photoFile.ContentLength <= 0 Then
            Return
        End If

        If photoFile.ContentLength > 5 * 1024 * 1024 Then
            ModelState.AddModelError("", "La foto supera el tamaño máximo permitido (5 MB).")
            Return
        End If

        Dim allowed = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            ".jpg", ".jpeg", ".png", ".gif", ".webp"
        }
        Dim ext = IO.Path.GetExtension(photoFile.FileName)
        If String.IsNullOrWhiteSpace(ext) OrElse Not allowed.Contains(ext) Then
            ModelState.AddModelError("", "Formato de imagen no soportado. Usa JPG, PNG, GIF o WEBP.")
        End If
    End Sub

    Private Sub PopulateCategoryOptions(selectedId As Integer?)
        ViewBag.CategoryOptions = CategorySvc().ListForDropDown(Nothing, selectedId)
    End Sub

    ''' <summary>El formulario de catálogo no envía precio/stock; no deben pisarse en Oracle al editar.</summary>
    Private Sub PreservePriceStockForCatalogEdit(model As ProductEditViewModel)
        If model Is Nothing OrElse model.ProductId <= 0 Then Return
        Dim code As Integer
        Dim msg As String = ""
        Dim current = Service().GetForEdit(model.ProductId, code, msg)
        If current Is Nothing Then Return
        model.UnitPrice = current.UnitPrice
        model.Stock = current.Stock
    End Sub

    Private Function ResolveRegisteredPriceLabel(productId As Integer) As String
        Dim current As Decimal
        If Not PriceSvc().TryResolveCurrentPrice(productId, current) Then Return Nothing
        Return MoneyFormat.FormatUsd(current)
    End Function
End Class
