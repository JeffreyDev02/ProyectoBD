Imports MueblesOnline.Infrastructure.Security
Imports MueblesOnline.Services
Imports System.Linq
Imports System.Web.Mvc

<SessionAuthorize(RequireAdmin:=True)>
Public Class UsersAdminController
    Inherits Controller

    Private Function ClientSvc() As ClientService
        Return New ClientService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function RoleSvc() As RoleService
        Return New RoleService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function EmailSvc() As EmailService
        Return New EmailService()
    End Function

    Function Index(document As String, name As String, email As String, roleId As Integer?) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim users = ClientSvc().ListUsers(document, name, email, roleId, code, msg)
        If code <> 0 Then
            TempData("ErrorMessage") = msg
        End If
        ViewBag.DocumentFilter = document
        ViewBag.NameFilter = name
        ViewBag.EmailFilter = email
        ViewBag.RoleIdFilter = roleId
        Dim roleMap = PopulateRoleOptions(roleId)
        ViewBag.RoleNameById = roleMap
        Return View(users)
    End Function

    <HttpGet>
    Function Create() As ActionResult
        Dim model = New ClientViewModel With {
            .RoleId = AppCatalogSettings.ClientRoleId,
            .DocumentTypeId = AppCatalogSettings.DocumentTypeDpiId,
            .UserType = AppCatalogSettings.UserTypeClientChar
        }
        PopulateRoleOptions(model.RoleId)
        PopulateProfessionOptions(model.ProfessionId)
        Return View(model)
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Create(model As ClientViewModel) As ActionResult
        model.UserType = If(model.RoleId = AppCatalogSettings.AdminRoleId, AppCatalogSettings.UserTypeAdminChar, AppCatalogSettings.UserTypeClientChar)
        ValidateUserRules(model, isEdit:=False, currentUserId:=Nothing)
        If Not ModelState.IsValid Then
            PopulateRoleOptions(model.RoleId)
            PopulateProfessionOptions(model.ProfessionId)
            Return View(model)
        End If

        Dim code As Integer
        Dim msg As String = ""
        ClientSvc().CreateClient(model, code, msg)
        If code <> 0 Then
            AddFriendlyUserError(msg)
            PopulateRoleOptions(model.RoleId)
            PopulateProfessionOptions(model.ProfessionId)
            Return View(model)
        End If

        Dim createdUserId = ClientSvc().FindUserIdByLogin(model.Login)
        If createdUserId.HasValue Then
            Dim syncCode As Integer
            Dim syncMsg As String = ""
            ClientSvc().SyncUserTypeByRole(createdUserId.Value, model.RoleId, syncCode, syncMsg)
            If syncCode <> 0 Then
                TempData("InfoMessage") = syncMsg
            End If
        End If

        Try
            Dim fullName = (If(model.FirstName, "") & " " & If(model.LastName, "")).Trim()
            EmailSvc().SendWelcomeEmail(model.Email, fullName)
        Catch ex As Exception
            TempData("InfoMessage") = "Usuario creado, pero no se pudo enviar el correo de bienvenida: " & ex.Message
        End Try

        TempData("SuccessMessage") = If(String.IsNullOrWhiteSpace(msg), "Usuario creado correctamente.", msg)
        Return RedirectToAction("Index")
    End Function

    <HttpGet>
    Function Edit(id As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim user = ClientSvc().GetUserById(id, code, msg)
        If code <> 0 OrElse user Is Nothing Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg) OrElse String.Equals(msg.Trim(), "OK", StringComparison.OrdinalIgnoreCase), "Usuario no encontrado.", msg)
            Return RedirectToAction("Index")
        End If

        PopulateRoleOptions(user.RoleId)
        PopulateProfessionOptions(user.ProfessionId)
        Return View(user)
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function ToggleStatus(id As Integer, isActive As Integer) As ActionResult
        Dim currentCode As Integer
        Dim currentMsg As String = ""
        Dim currentUser = ClientSvc().GetUserById(id, currentCode, currentMsg)
        Dim effectiveCurrent = If(currentUser IsNot Nothing, currentUser.IsActive, isActive)
        Dim targetStatus = If(effectiveCurrent = 1, 0, 1)

        Dim code As Integer
        Dim msg As String = ""
        ClientSvc().ChangeUserStatus(id, targetStatus, code, msg)
        If code <> 0 Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg), "No se pudo cambiar el estado del usuario.", msg)
        Else
            TempData("SuccessMessage") = If(targetStatus = 0, "Usuario inactivado correctamente.", "Usuario activado correctamente.")
        End If
        Return RedirectToAction("Index")
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Edit(model As ClientViewModel) As ActionResult
        ModelState.Remove("Password")
        model.UserType = If(model.RoleId = AppCatalogSettings.AdminRoleId, AppCatalogSettings.UserTypeAdminChar, AppCatalogSettings.UserTypeClientChar)
        ValidateUserRules(model, isEdit:=True, currentUserId:=model.UserId)
        If Not ModelState.IsValid Then
            PopulateRoleOptions(model.RoleId)
            PopulateProfessionOptions(model.ProfessionId)
            Return View(model)
        End If

        Dim code As Integer
        Dim msg As String = ""
        ClientSvc().UpdateClient(model, code, msg)
        If code <> 0 Then
            AddFriendlyUserError(msg)
            PopulateRoleOptions(model.RoleId)
            PopulateProfessionOptions(model.ProfessionId)
            Return View(model)
        End If

        Dim syncTypeCode As Integer
        Dim syncTypeMsg As String = ""
        ClientSvc().SyncUserTypeByRole(model.UserId, model.RoleId, syncTypeCode, syncTypeMsg)
        If syncTypeCode <> 0 Then
            TempData("InfoMessage") = syncTypeMsg
        End If

        Dim syncStatusCode As Integer
        Dim syncStatusMsg As String = ""
        ClientSvc().ChangeUserStatus(model.UserId, If(model.IsActive = 1, 1, 0), syncStatusCode, syncStatusMsg)
        If syncStatusCode <> 0 Then
            TempData("InfoMessage") = syncStatusMsg
        End If

        TempData("SuccessMessage") = If(String.IsNullOrWhiteSpace(msg), "Usuario actualizado correctamente.", msg)
        Return RedirectToAction("Index")
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Delete(id As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        ClientSvc().DeleteClient(id, code, msg)
        If code <> 0 Then
            TempData("ErrorMessage") = If(String.IsNullOrWhiteSpace(msg), "No se pudo eliminar el usuario.", msg)
        Else
            TempData("SuccessMessage") = If(String.IsNullOrWhiteSpace(msg), "Usuario eliminado correctamente.", msg)
        End If
        Return RedirectToAction("Index")
    End Function

    Private Sub ValidateUserRules(model As ClientViewModel, isEdit As Boolean, currentUserId As Integer?)
        If model.RoleId <= 0 Then
            ModelState.AddModelError("RoleId", "Selecciona un rol.")
        End If

        Dim isJuridico = (model.DocumentTypeId = AppCatalogSettings.DocumentTypeNitId)
        If isJuridico AndAlso String.IsNullOrWhiteSpace(model.NIT) Then
            ModelState.AddModelError("NIT", "Para persona jurídica debes registrar el NIT.")
        End If

        If model.DocumentNumber.HasValue Then
            If model.DocumentNumber.Value.ToString().Length <> 13 Then
                ModelState.AddModelError("DocumentNumber", "El número de documento debe tener exactamente 13 dígitos.")
            End If
        End If

        If model.HomePhone.HasValue AndAlso model.HomePhone.Value.ToString().Length <> 8 Then
            ModelState.AddModelError("HomePhone", "El teléfono de residencia debe tener exactamente 8 dígitos.")
        End If

        If model.MobilePhone.HasValue AndAlso model.MobilePhone.Value.ToString().Length <> 8 Then
            ModelState.AddModelError("MobilePhone", "El teléfono celular debe tener exactamente 8 dígitos.")
        End If

        If Not String.IsNullOrWhiteSpace(model.NIT) Then
            Dim nitDigits = New String(model.NIT.Where(Function(ch) Char.IsDigit(ch)).ToArray())
            If nitDigits.Length <> 8 Then
                ModelState.AddModelError("NIT", "El NIT debe tener exactamente 8 dígitos.")
            Else
                model.NIT = nitDigits
            End If
        End If

        If Not ModelState.IsValid Then Return

        Dim duplicate As String = ""
        Try
            duplicate = ClientSvc().FindDuplicateField(model, If(isEdit, currentUserId, Nothing))
        Catch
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

    Private Sub AddFriendlyUserError(rawMessage As String)
        Dim message = If(String.IsNullOrWhiteSpace(rawMessage), "No se pudo guardar el usuario.", rawMessage.Trim())
        Dim normalized = message.ToLowerInvariant()

        If normalized.Contains("documento") Then
            ModelState.AddModelError("DocumentNumber", "El número de documento ya está registrado para ese tipo de documento.")
            Return
        End If
        If normalized.Contains("correo") OrElse normalized.Contains("email") Then
            ModelState.AddModelError("Email", "El correo electrónico ya está registrado.")
            Return
        End If
        If normalized.Contains("login") OrElse normalized.Contains("usuario") Then
            ModelState.AddModelError("Login", "El usuario ya existe. Ingresa uno diferente.")
            Return
        End If
        If normalized.Contains("nit") Then
            ModelState.AddModelError("NIT", "El NIT ya está registrado o es obligatorio para persona jurídica.")
            Return
        End If

        ModelState.AddModelError("", message)
    End Sub

    Private Function PopulateRoleOptions(selectedRoleId As Integer?) As Dictionary(Of Integer, String)
        Dim code As Integer
        Dim msg As String = ""
        Dim roles = RoleSvc().ListRoles(code, msg)
        ViewBag.RoleOptions = roles.Select(Function(r) New SelectListItem With {
            .Value = r.Key.ToString(),
            .Text = r.Value,
            .Selected = (selectedRoleId.HasValue AndAlso selectedRoleId.Value = r.Key)
        }).ToList()
        Return roles.ToDictionary(Function(r) r.Key, Function(r) r.Value)
    End Function

    Private Sub PopulateProfessionOptions(selectedId As Integer?)
        Dim code As Integer
        Dim msg As String = ""
        Dim professions = ClientSvc().ListProfessions(code, msg)
        Dim options As New List(Of SelectListItem) From {
            New SelectListItem With {.Text = "Sin especificar", .Value = "", .Selected = Not selectedId.HasValue}
        }
        For Each p In professions
            options.Add(New SelectListItem With {
                .Value = p.Key.ToString(),
                .Text = p.Value,
                .Selected = (selectedId.HasValue AndAlso selectedId.Value = p.Key)
            })
        Next
        ViewBag.ProfessionOptions = options
    End Sub
End Class
