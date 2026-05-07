Imports MueblesOnline.Infrastructure.Security
Imports MueblesOnline.Services
Imports System.Linq
Imports System.Web.Mvc

<SessionAuthorize(RequireAdmin:=True)>
Public Class ClientsController
    Inherits Controller

    Private Function Service() As ClientService
        Return New ClientService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Function Index(document As String, name As String, email As String) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim docFilter = If(document, "").Trim()
        Dim clients = Service().ListClients(docFilter, If(name, ""), If(email, ""), code, msg)
        ViewBag.DocumentFilter = docFilter
        ViewBag.NameFilter = name
        ViewBag.EmailFilter = email
        If code <> 0 Then
            TempData("ErrorMessage") = msg
        End If
        Return View(clients)
    End Function

    <HttpGet>
    Function Create() As ActionResult
        Dim model = New ClientViewModel With {
            .RoleId = AppCatalogSettings.ClientRoleId,
            .DocumentTypeId = AppCatalogSettings.DocumentTypeDpiId,
            .UserType = AppCatalogSettings.UserTypeClientChar
        }
        PopulateProfessionOptions(model.ProfessionId)
        Return View(model)
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Create(model As ClientViewModel) As ActionResult
        model.RoleId = AppCatalogSettings.ClientRoleId
        model.UserType = AppCatalogSettings.UserTypeClientChar
        ValidateClientBusinessRules(model, isEdit:=False, currentUserId:=Nothing)
        If Not ModelState.IsValid Then
            PopulateProfessionOptions(model.ProfessionId)
            Return View(model)
        End If
        Dim code As Integer
        Dim msg As String = ""
        Service().CreateClient(model, code, msg)
        If code <> 0 Then
            AddFriendlyClientError(msg, isEdit:=False)
            PopulateProfessionOptions(model.ProfessionId)
            Return View(model)
        End If

        TempData("SuccessMessage") = msg
        Return RedirectToAction("Index")
    End Function

    <HttpGet>
    Function Details(id As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim client = Service().GetClient(id, code, msg)
        If code <> 0 OrElse client Is Nothing Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg), "Cliente no encontrado.", msg)
            Return RedirectToAction("Index")
        End If

        Dim pCode As Integer
        Dim pMsg As String = ""
        Dim professionName = "Sin especificar"
        If client.ProfessionId.HasValue Then
            Dim profs = Service().ListProfessions(pCode, pMsg)
            If pCode = 0 Then
                For Each kv In profs
                    If kv.Key = client.ProfessionId.Value Then
                        professionName = kv.Value
                        Exit For
                    End If
                Next
            End If
        End If

        ViewBag.ProfessionName = professionName
        If client.DocumentTypeId = AppCatalogSettings.DocumentTypeDpiId Then
            ViewBag.DocumentTypeLabel = "DPI"
        ElseIf client.DocumentTypeId = AppCatalogSettings.DocumentTypeNitId Then
            ViewBag.DocumentTypeLabel = "NIT"
        Else
            ViewBag.DocumentTypeLabel = "Documento (código " & client.DocumentTypeId.ToString() & ")"
        End If

        Return View(client)
    End Function

    <HttpGet>
    Function Edit(id As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim client = Service().GetClient(id, code, msg)
        If code <> 0 OrElse client Is Nothing Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg), "Cliente no encontrado.", msg)
            Return RedirectToAction("Index")
        End If
        PopulateProfessionOptions(client.ProfessionId)
        Return View(client)
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Edit(model As ClientViewModel) As ActionResult
        model.RoleId = AppCatalogSettings.ClientRoleId
        model.UserType = AppCatalogSettings.UserTypeClientChar
        ModelState.Remove("Password")
        ValidateClientBusinessRules(model, isEdit:=True, currentUserId:=model.UserId)
        If Not ModelState.IsValid Then
            PopulateProfessionOptions(model.ProfessionId)
            Return View(model)
        End If
        Dim code As Integer
        Dim msg As String = ""
        Service().UpdateClient(model, code, msg)
        If code <> 0 Then
            AddFriendlyClientError(msg, isEdit:=True)
            PopulateProfessionOptions(model.ProfessionId)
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
        Service().DeleteClient(id, code, msg)
        If code <> 0 Then
            TempData("ErrorMessage") = msg
        Else
            TempData("SuccessMessage") = msg
        End If
        Return RedirectToAction("Index")
    End Function

    Private Sub ValidateClientBusinessRules(model As ClientViewModel, isEdit As Boolean, currentUserId As Integer?)
        Dim isJuridico = (model.DocumentTypeId = AppCatalogSettings.DocumentTypeNitId)
        If isJuridico AndAlso String.IsNullOrWhiteSpace(model.NIT) Then
            ModelState.AddModelError("NIT", "Para persona jurídica debes registrar el NIT.")
        End If

        If model.DocumentNumber.HasValue Then
            Dim documentDigits = model.DocumentNumber.Value.ToString()
            If documentDigits.Length <> 13 Then
                ModelState.AddModelError("DocumentNumber", "El número de documento debe tener exactamente 13 dígitos.")
            End If
        End If

        If model.HomePhone.HasValue Then
            Dim homePhoneDigits = model.HomePhone.Value.ToString()
            If homePhoneDigits.Length <> 8 Then
                ModelState.AddModelError("HomePhone", "El teléfono de residencia debe tener exactamente 8 dígitos.")
            End If
        End If

        If model.MobilePhone.HasValue Then
            Dim mobilePhoneDigits = model.MobilePhone.Value.ToString()
            If mobilePhoneDigits.Length <> 8 Then
                ModelState.AddModelError("MobilePhone", "El teléfono celular debe tener exactamente 8 dígitos.")
            End If
        End If

        If Not String.IsNullOrWhiteSpace(model.NIT) Then
            Dim nitDigits = New String(model.NIT.Where(Function(ch) Char.IsDigit(ch)).ToArray())
            If nitDigits.Length <> 8 Then
                ModelState.AddModelError("NIT", "El NIT debe tener exactamente 8 dígitos.")
            Else
                model.NIT = nitDigits
            End If
        End If

        If Not ModelState.IsValid Then
            Return
        End If

        Dim duplicate As String = ""
        Try
            duplicate = Service().FindDuplicateField(model, If(isEdit, currentUserId, Nothing))
        Catch
            duplicate = ""
        End Try

        If duplicate = "Login" Then
            ModelState.AddModelError("Login", "El usuario ya existe. Ingresa uno diferente.")
        ElseIf duplicate = "DocumentNumber" Then
            ModelState.AddModelError("DocumentNumber", "El número de documento ya está registrado para ese tipo de documento.")
        ElseIf duplicate = "Email" Then
            ModelState.AddModelError("Email", "El correo electrónico ya está registrado.")
        ElseIf duplicate = "NIT" Then
            ModelState.AddModelError("NIT", "El NIT ya está registrado.")
        End If
    End Sub

    Private Sub AddFriendlyClientError(rawMessage As String, isEdit As Boolean)
        Dim fallback = If(isEdit, "No se pudo actualizar el cliente.", "No se pudo registrar el cliente.")
        Dim message = If(String.IsNullOrWhiteSpace(rawMessage), fallback, rawMessage.Trim())
        Dim normalized = message.ToLowerInvariant()

        If normalized.Contains("nit") AndAlso normalized.Contains("registrado") Then
            ModelState.AddModelError("NIT", "El NIT ya está registrado.")
            Return
        End If

        If normalized.Contains("documento") Then
            ModelState.AddModelError("DocumentNumber", "El número de documento ya está registrado para ese tipo de documento.")
            Return
        End If

        If normalized.Contains("correo") OrElse normalized.Contains("email") Then
            ModelState.AddModelError("Email", "El correo electrónico ya está registrado.")
            Return
        End If

        If normalized.Contains("login") OrElse normalized.Contains("usuario (login)") Then
            ModelState.AddModelError("Login", "El usuario ya existe. Ingresa uno diferente.")
            Return
        End If

        If normalized.Contains("nit") Then
            ModelState.AddModelError("NIT", "El NIT es obligatorio para persona jurídica.")
            Return
        End If

        If normalized.Contains("duplicado") OrElse normalized.Contains("unique") Then
            ModelState.AddModelError("", "Ya existe un dato duplicado. Verifica usuario, documento y correo.")
            Return
        End If

        If normalized.Contains("ora-01438") OrElse normalized.Contains("value larger than specified precision") Then
            ModelState.AddModelError("", "Un dato numérico excede el tamaño permitido. Verifica teléfono (8), DPI (13) y NIT (8).")
            Return
        End If

        ModelState.AddModelError("", message)
    End Sub

    Private Sub PopulateProfessionOptions(selectedId As Integer?)
        Dim code As Integer
        Dim msg As String = ""
        Dim professions = Service().ListProfessions(code, msg)

        Dim professionItems As New List(Of SelectListItem)
        If code = 0 Then
            For Each p In professions
                professionItems.Add(New SelectListItem With {
                    .Text = p.Value,
                    .Value = p.Key.ToString(),
                    .Selected = (selectedId.HasValue AndAlso selectedId.Value = p.Key)
                })
            Next
        End If

        Dim anyProfessionSelected = professionItems.Any(Function(i) i.Selected)
        Dim options As New List(Of SelectListItem) From {
            New SelectListItem With {.Text = "Sin especificar", .Value = "", .Selected = Not anyProfessionSelected}
        }
        options.AddRange(professionItems)

        ViewBag.ProfessionOptions = options
    End Sub
End Class
