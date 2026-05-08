@ModelType MueblesOnline.ChangePasswordViewModel
@Code
    ViewData("Title") = UiStrings.Text("ChPwd_PageTitle")
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">@UiStrings.Text("ChPwd_Heading")</h2>
    <p class="section-subtitle">@UiStrings.Text("ChPwd_Subtitle")</p>

    @Using Html.BeginForm("ChangePassword", "Account", FormMethod.Post)
        @Html.AntiForgeryToken()
        @<div class="row g-3 crud-form">
            <div class="col-md-6">
                <label class="form-label">@UiStrings.Text("ChPwd_Current")</label>
                @Html.PasswordFor(Function(m) m.CurrentPassword, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.CurrentPassword, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-6">
                <label class="form-label">@UiStrings.Text("ChPwd_New")</label>
                @Html.PasswordFor(Function(m) m.NewPassword, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.NewPassword, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-6">
                <label class="form-label">@UiStrings.Text("ChPwd_Confirm")</label>
                @Html.PasswordFor(Function(m) m.ConfirmPassword, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.ConfirmPassword, "", New With {.class = "text-danger"})
            </div>
            <div class="col-12 pt-2">
                <button type="submit" class="btn btn-primary">@UiStrings.Text("ChPwd_Submit")</button>
                <a class="btn btn-outline-secondary" href="@Url.Action("Profile", "Account")">@UiStrings.Text("ChPwd_Cancel")</a>
            </div>
        </div>
    End Using
</div>
