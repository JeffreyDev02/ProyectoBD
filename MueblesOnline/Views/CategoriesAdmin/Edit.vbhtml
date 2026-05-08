@ModelType MueblesOnline.CategoryViewModel
@Code
    ViewData("Title") = UiStrings.Text("CatEdit_PageTitle")
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">@UiStrings.Text("CatEdit_PageTitle")</h2>
    <p class="section-subtitle">@UiStrings.Text("CatEdit_Subtitle")</p>
    @Using Html.BeginForm("Edit", "CategoriesAdmin", FormMethod.Post)
        @Html.AntiForgeryToken()
        @Html.HiddenFor(Function(m) m.CategoryId)
        @Html.ValidationSummary(False, UiStrings.Text("Register_ValidationSummaryPrefix"), New With {.class = "alert alert-danger"})
        @<div class="row g-3 crud-form">
            <div class="col-md-6">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Tipo)) *</label>
                @Html.TextBoxFor(Function(m) m.Tipo, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.Tipo, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-6">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Nombre))</label>
                @Html.TextBoxFor(Function(m) m.Nombre, New With {.class = "form-control"})
            </div>
            <div class="col-12 pt-2">
                <button class="btn btn-primary" type="submit">@UiStrings.Text("Profile_Save")</button>
                <a class="btn btn-outline-secondary" href="@Url.Action("Index", "CategoriesAdmin")">@UiStrings.Text("Btn_Cancel")</a>
            </div>
        </div>
    End Using
</div>
