@ModelType MueblesOnline.LoginViewModel
@Code
    ViewData("Title") = UiStrings.Text("Login_PageTitle")
End Code

<div class="login-wrapper">
    <div class="card-surface">
        <h2 class="page-title">@UiStrings.Text("Login_Heading")</h2>
        <p class="section-subtitle">@UiStrings.Text("Login_Subtitle")</p>

        @Using Html.BeginForm("Login", "Account", FormMethod.Post)
            @Html.AntiForgeryToken()
            @Html.Hidden("returnUrl", TryCast(ViewBag.ReturnUrl, String))
            If Not ViewData.ModelState.IsValid Then
                @<div class="alert alert-danger" role="alert">
                    @Html.ValidationSummary(False, "", New With {.class = "mb-0"})
                </div>
            End If
            @<div class="mb-3">
                <label class="form-label">@UiStrings.Text("Login_UserLabel")</label>
                @Html.TextBoxFor(Function(m) m.Login, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.Login, "", New With {.class = "text-danger"})
            </div>
            @<div class="mb-3">
                <label class="form-label">@UiStrings.Text("Login_PasswordLabel")</label>
                @Html.PasswordFor(Function(m) m.Password, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.Password, "", New With {.class = "text-danger"})
            </div>
            @<button type="submit" class="btn btn-primary w-100">@UiStrings.Text("Login_Submit")</button>
            @<div class="text-center mt-3">
                <span class="text-muted">@UiStrings.Text("Login_NoAccount")</span>
                <a href="@Url.Action("Register", "Account")">@UiStrings.Text("Login_RegisterLink")</a>
            </div>
        End Using
    </div>
</div>
