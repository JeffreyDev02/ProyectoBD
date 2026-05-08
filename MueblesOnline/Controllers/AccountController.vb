Imports MueblesOnline.Localization
Imports MueblesOnline.Services
Imports System.Linq

Public Class AccountController
    Inherits Controller

    Private Function Service() As AuthService
        Return New AuthService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function EventSvc() As EventService
        Return New EventService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function ClientSvc() As ClientService
        Return New ClientService(System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString)
    End Function

    Private Function CurrentUser() As AuthenticatedUserViewModel
        Return TryCast(Session("AuthUser"), AuthenticatedUserViewModel)
    End Function

    <HttpGet>
    Function Login(returnUrl As String) As ActionResult
        ViewBag.ReturnUrl = returnUrl
        Return View(New LoginViewModel())
    End Function

    <HttpGet>
    Function Register(returnUrl As String) As ActionResult
        Dim model = New ClientViewModel With {
            .RoleId = AppCatalogSettings.ClientRoleId,
            .DocumentTypeId = AppCatalogSettings.DocumentTypeDpiId,
            .UserType = AppCatalogSettings.UserTypeClientChar
        }
        ViewBag.ReturnUrl = returnUrl
        PopulateProfessionOptions(model.ProfessionId)
        Return View(model)
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Login(model As LoginViewModel, returnUrl As String) As ActionResult
        If Not ModelState.IsValid Then
            ViewBag.ReturnUrl = returnUrl
            Return View(model)
        End If

        Dim code As Integer
        Dim msg As String = ""
        Dim user = Service().Login(model.Login, model.Password, code, msg)

        If code <> 0 OrElse user Is Nothing Then
            ModelState.AddModelError("", UiStrings.Text("Msg_InvalidCredentials"))
            ViewBag.ReturnUrl = returnUrl
            Return View(model)
        End If

        Session("AuthUser") = user
        Try
            EventSvc().RegisterEvent(user.UserId, 1, "Login correcto desde portal web")
        Catch
        End Try
        If Not String.IsNullOrWhiteSpace(returnUrl) AndAlso Url.IsLocalUrl(returnUrl) Then
            Return Redirect(returnUrl)
        End If
        Return RedirectToAction("Index", "Catalog")
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function Register(model As ClientViewModel, returnUrl As String) As ActionResult
        model.RoleId = AppCatalogSettings.ClientRoleId
        model.UserType = AppCatalogSettings.UserTypeClientChar
        ValidateClientRegistrationRules(model)

        If Not ModelState.IsValid Then
            ViewBag.ReturnUrl = returnUrl
            PopulateProfessionOptions(model.ProfessionId)
            Return View(model)
        End If

        Dim code As Integer
        Dim msg As String = ""
        ClientSvc().CreateClient(model, code, msg)
        If code <> 0 Then
            AddFriendlyRegistrationError(msg)
            ViewBag.ReturnUrl = returnUrl
            PopulateProfessionOptions(model.ProfessionId)
            Return View(model)
        End If

        Try
            Dim fullName = (If(model.FirstName, "") & " " & If(model.LastName, "")).Trim()
            Dim mailSvc As New EmailService()
            mailSvc.SendWelcomeEmail(model.Email, fullName)
        Catch
            ' El registro no debe fallar si el envío de correo no está disponible.
        End Try

        TempData("SuccessMessage") = UiStrings.Text("Msg_AccountCreated")
        Return RedirectToAction("Login", New With {.returnUrl = returnUrl})
    End Function

    <HttpGet>
    <ActionName("Profile")>
    Function ProfileGet() As ActionResult
        Dim user = CurrentUser()
        If user Is Nothing Then
            TempData("ErrorMessage") = UiStrings.Text("Msg_LoginRequiredProfile")
            Return RedirectToAction("Login", New With {.returnUrl = Url.Action("Profile", "Account")})
        End If

        Dim code As Integer
        Dim msg As String = ""
        Dim profileData = Service().GetProfile(user.UserId, code, msg)
        If code <> 0 OrElse profileData Is Nothing Then
            Dim err = msg
            If String.IsNullOrWhiteSpace(err) OrElse String.Equals(err, "OK", StringComparison.OrdinalIgnoreCase) Then
                err = UiStrings.Text("Msg_ProfileLoadFailedDefault")
            End If
            TempData("ErrorMessage") = err
            Return RedirectToAction("Index", "Home")
        End If

        Return View(profileData)
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    <ActionName("Profile")>
    Function ProfilePost(model As UserProfileViewModel) As ActionResult
        Dim user = CurrentUser()
        If user Is Nothing Then
            TempData("ErrorMessage") = UiStrings.Text("Msg_LoginRequiredProfileEdit")
            Return RedirectToAction("Login", New With {.returnUrl = Url.Action("Profile", "Account")})
        End If

        model.UserId = user.UserId

        If Not ModelState.IsValid Then
            Return View(model)
        End If

        Dim code As Integer
        Dim msg As String = ""
        Service().UpdateProfile(model, code, msg)
        If code <> 0 Then
            ModelState.AddModelError("", If(String.IsNullOrWhiteSpace(msg), UiStrings.Text("Msg_ProfileSaveFailedDefault"), msg))
            Return View(model)
        End If

        user.FullName = (model.FirstName & " " & model.LastName).Trim()
        user.Email = model.Email
        Session("AuthUser") = user
        Try
            EventSvc().RegisterEvent(user.UserId, 2, "Actualización de perfil")
        Catch
        End Try
        TempData("SuccessMessage") = If(String.IsNullOrWhiteSpace(msg), UiStrings.Text("Msg_ProfileUpdatedDefault"), msg)
        Return RedirectToAction("Profile")
    End Function

    <HttpGet>
    Function ChangePassword() As ActionResult
        If CurrentUser() Is Nothing Then
            TempData("ErrorMessage") = UiStrings.Text("Msg_LoginRequiredPassword")
            Return RedirectToAction("Login", New With {.returnUrl = Url.Action("ChangePassword", "Account")})
        End If
        Return View(New ChangePasswordViewModel())
    End Function

    <HttpPost>
    <ValidateAntiForgeryToken>
    Function ChangePassword(model As ChangePasswordViewModel) As ActionResult
        Dim user = CurrentUser()
        If user Is Nothing Then
            TempData("ErrorMessage") = UiStrings.Text("Msg_LoginRequiredPassword")
            Return RedirectToAction("Login", New With {.returnUrl = Url.Action("ChangePassword", "Account")})
        End If

        If Not ModelState.IsValid Then
            Return View(model)
        End If

        Dim code As Integer
        Dim msg As String = ""
        Service().ChangePassword(user.UserId, model.CurrentPassword, model.NewPassword, code, msg)
        If code <> 0 Then
            ModelState.AddModelError("", If(String.IsNullOrWhiteSpace(msg), UiStrings.Text("Msg_PasswordChangeFailedDefault"), msg))
            Return View(model)
        End If

        Try
            Dim mailSvc As New EmailService()
            mailSvc.SendPasswordChangedEmail(user.Email, user.FullName)
        Catch
            ' La actualización de contraseña ya fue confirmada; el correo es notificación best-effort.
        End Try

        Try
            EventSvc().RegisterEvent(user.UserId, 3, "Cambio de contraseña")
        Catch
        End Try

        TempData("SuccessMessage") = If(String.IsNullOrWhiteSpace(msg), UiStrings.Text("Msg_PasswordUpdatedDefault"), msg)
        Return RedirectToAction("Profile")
    End Function

    Function Logout() As ActionResult
        Session.Remove("AuthUser")
        Session.Remove("Cart")
        Return RedirectToAction("Login")
    End Function

    Private Sub ValidateClientRegistrationRules(model As ClientViewModel)
        Dim isJuridico = (model.DocumentTypeId = AppCatalogSettings.DocumentTypeNitId)
        If isJuridico AndAlso String.IsNullOrWhiteSpace(model.NIT) Then
            ModelState.AddModelError("NIT", UiStrings.Text("Msg_NitRequiredCompany"))
        End If

        If model.DocumentNumber.HasValue Then
            Dim documentDigits = model.DocumentNumber.Value.ToString()
            If documentDigits.Length <> 13 Then
                ModelState.AddModelError("DocumentNumber", UiStrings.Text("Msg_DocumentDigits"))
            End If
        End If

        If model.HomePhone.HasValue Then
            Dim homePhoneDigits = model.HomePhone.Value.ToString()
            If homePhoneDigits.Length <> 8 Then
                ModelState.AddModelError("HomePhone", UiStrings.Text("Msg_HomePhoneDigits"))
            End If
        End If

        If model.MobilePhone.HasValue Then
            Dim mobilePhoneDigits = model.MobilePhone.Value.ToString()
            If mobilePhoneDigits.Length <> 8 Then
                ModelState.AddModelError("MobilePhone", UiStrings.Text("Msg_MobilePhoneDigits"))
            End If
        End If

        If Not String.IsNullOrWhiteSpace(model.NIT) Then
            Dim nitDigits = New String(model.NIT.Where(Function(ch) Char.IsDigit(ch)).ToArray())
            If nitDigits.Length <> 8 Then
                ModelState.AddModelError("NIT", UiStrings.Text("Msg_NitDigits"))
            Else
                model.NIT = nitDigits
            End If
        End If

        If Not ModelState.IsValid Then
            Return
        End If

        Dim duplicate As String = ""
        Try
            duplicate = ClientSvc().FindDuplicateField(model)
        Catch
            duplicate = ""
        End Try

        If duplicate = "Login" Then
            ModelState.AddModelError("Login", UiStrings.Text("Msg_LoginDuplicate"))
        ElseIf duplicate = "DocumentNumber" Then
            ModelState.AddModelError("DocumentNumber", UiStrings.Text("Msg_DocumentDuplicate"))
        ElseIf duplicate = "Email" Then
            ModelState.AddModelError("Email", UiStrings.Text("Msg_EmailDuplicate"))
        ElseIf duplicate = "NIT" Then
            ModelState.AddModelError("NIT", UiStrings.Text("Msg_NitDuplicate"))
        End If
    End Sub

    Private Sub AddFriendlyRegistrationError(rawMessage As String)
        Dim message = If(String.IsNullOrWhiteSpace(rawMessage), UiStrings.Text("Msg_RegisterFailedDefault"), rawMessage.Trim())
        Dim normalized = message.ToLowerInvariant()

        If normalized.Contains("documento") Then
            ModelState.AddModelError("DocumentNumber", UiStrings.Text("Msg_DocumentDuplicate"))
            Return
        End If

        If normalized.Contains("correo") OrElse normalized.Contains("email") Then
            ModelState.AddModelError("Email", UiStrings.Text("Msg_EmailDuplicate"))
            Return
        End If

        If normalized.Contains("login") OrElse normalized.Contains("usuario (login)") Then
            ModelState.AddModelError("Login", UiStrings.Text("Msg_LoginDuplicate"))
            Return
        End If

        If normalized.Contains("nit") AndAlso normalized.Contains("registrado") Then
            ModelState.AddModelError("NIT", UiStrings.Text("Msg_NitDuplicate"))
            Return
        End If

        ModelState.AddModelError("", message)
    End Sub

    Private Sub PopulateProfessionOptions(selectedId As Integer?)
        Dim code As Integer
        Dim msg As String = ""
        Dim professions = ClientSvc().ListProfessions(code, msg)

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
            New SelectListItem With {.Text = UiStrings.Text("Register_ProfessionUnspecified"), .Value = "", .Selected = Not anyProfessionSelected}
        }
        options.AddRange(professionItems)
        ViewBag.ProfessionOptions = options
    End Sub
End Class
