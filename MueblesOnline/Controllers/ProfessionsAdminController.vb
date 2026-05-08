Imports MueblesOnline.Infrastructure.Security
Imports MueblesOnline.Services

<SessionAuthorize(RequireAdmin:=True)>
Public Class ProfessionsAdminController
    Inherits Controller

    Private Function Service() As ProfessionService
        Return New ProfessionService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Function Index(name As String) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim professions = Service().ListProfessions(name, code, msg)
        ViewBag.NameFilter = name
        If code <> 0 Then
            TempData("ErrorMessage") = msg
        End If
        Return View(professions)
    End Function

    <HttpGet>
    Function Create() As ActionResult
        Return View(New ProfessionViewModel())
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Create(model As ProfessionViewModel) As ActionResult
        If Not ModelState.IsValid Then Return View(model)

        Dim code As Integer
        Dim msg As String = ""
        Service().CreateProfession(model, code, msg)
        If code <> 0 Then
            ModelState.AddModelError("", If(String.IsNullOrWhiteSpace(msg), "No se pudo crear la profesión.", msg))
            Return View(model)
        End If

        TempData("SuccessMessage") = msg
        Return RedirectToAction("Index")
    End Function

    <HttpGet>
    Function Edit(id As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim model = Service().GetProfession(id, code, msg)
        If code <> 0 OrElse model Is Nothing Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg), "Profesión no encontrada.", msg)
            Return RedirectToAction("Index")
        End If
        Return View(model)
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Edit(model As ProfessionViewModel) As ActionResult
        If Not ModelState.IsValid Then Return View(model)

        Dim code As Integer
        Dim msg As String = ""
        Service().UpdateProfession(model, code, msg)
        If code <> 0 Then
            ModelState.AddModelError("", If(String.IsNullOrWhiteSpace(msg), "No se pudo actualizar la profesión.", msg))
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
        Service().DeleteProfession(id, code, msg)
        If code <> 0 Then
            TempData("ErrorMessage") = msg
        Else
            TempData("SuccessMessage") = msg
        End If
        Return RedirectToAction("Index")
    End Function
End Class
