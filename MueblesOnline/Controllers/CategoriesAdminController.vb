Imports System.Web.Mvc
Imports MueblesOnline.Infrastructure.Security
Imports MueblesOnline.Services

<SessionAuthorize(RequireAdmin:=True)>
Public Class CategoriesAdminController
    Inherits Controller

    Private Function Service() As CategoryService
        Return New CategoryService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Function Index(typePart As String) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim categories = Service().ListForAdmin(code, msg, typePart)
        ViewBag.TypeFilter = typePart
        If code <> 0 Then TempData("ErrorMessage") = msg
        Return View(categories)
    End Function

    <HttpGet>
    Function Create() As ActionResult
        Return View(New CategoryViewModel())
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Create(model As CategoryViewModel) As ActionResult
        If Not ModelState.IsValid Then Return View(model)
        Dim code As Integer
        Dim msg As String = ""
        Service().CreateCategory(model, code, msg)
        If code <> 0 Then
            ModelState.AddModelError("", If(String.IsNullOrWhiteSpace(msg), "No se pudo crear la categoría.", msg))
            Return View(model)
        End If
        TempData("SuccessMessage") = msg
        Return RedirectToAction("Index")
    End Function

    <HttpGet>
    Function Edit(id As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim model = Service().GetCategory(id, code, msg)
        If code <> 0 OrElse model Is Nothing Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg), "Categoría no encontrada.", msg)
            Return RedirectToAction("Index")
        End If
        Return View(model)
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Edit(model As CategoryViewModel) As ActionResult
        If Not ModelState.IsValid Then Return View(model)
        Dim code As Integer
        Dim msg As String = ""
        Service().UpdateCategory(model, code, msg)
        If code <> 0 Then
            ModelState.AddModelError("", If(String.IsNullOrWhiteSpace(msg), "No se pudo actualizar la categoría.", msg))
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
        Service().DeleteCategory(id, code, msg)
        If code <> 0 Then
            TempData("ErrorMessage") = msg
        Else
            TempData("SuccessMessage") = msg
        End If
        Return RedirectToAction("Index")
    End Function
End Class
