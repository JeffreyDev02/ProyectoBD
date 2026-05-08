@ModelType MueblesOnline.ClientViewModel
@Code
    ViewData("Title") = UiStrings.Text("UsersAdmin_EditTitle")
End Code

<div class="card-surface">
    <h2 class="page-title">@UiStrings.Text("UsersAdmin_EditTitle")</h2>
    <p class="section-subtitle">@UiStrings.Text("UsersAdmin_EditSubtitle")</p>
    @Using Html.BeginForm("Edit", "UsersAdmin", FormMethod.Post)
        @Html.AntiForgeryToken()
        @Html.HiddenFor(Function(m) m.UserId)
        @Html.ValidationSummary(False, UiStrings.Text("Register_ValidationSummaryPrefix"), New With {.class = "alert alert-danger"})
        @Html.Partial("~/Views/UsersAdmin/_Form.vbhtml", Model)
        @<div class="pt-2">
            <button class="btn btn-primary" type="submit">@UiStrings.Text("Profile_Save")</button>
            <a class="btn btn-outline-secondary" href="@Url.Action("Index", "UsersAdmin")">@UiStrings.Text("Btn_Cancel")</a>
        </div>
    End Using
</div>
