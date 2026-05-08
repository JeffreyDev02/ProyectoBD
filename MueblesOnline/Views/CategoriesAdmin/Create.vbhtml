@ModelType MueblesOnline.CategoryViewModel
@Code
    ViewData("Title") = UiStrings.Text("CatAdmin_New")
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">@UiStrings.Text("CatAdmin_New")</h2>
    <p class="section-subtitle">@UiStrings.Text("CatCreate_Subtitle")</p>
    @Using Html.BeginForm("Create", "CategoriesAdmin", FormMethod.Post)
        @Html.AntiForgeryToken()
        @Html.ValidationSummary(False, UiStrings.Text("Register_ValidationSummaryPrefix"), New With {.class = "alert alert-danger"})
        @<div class="row g-3 crud-form">
            <div class="col-md-6">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Tipo)) *</label>
                @Html.TextBoxFor(Function(m) m.Tipo, New With {.class = "form-control", .placeholder = UiStrings.Text("CatCreate_PlaceholderTipoEj")})
                @Html.ValidationMessageFor(Function(m) m.Tipo, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-6">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Nombre))</label>
                @Html.TextBoxFor(Function(m) m.Nombre, New With {.class = "form-control", .placeholder = UiStrings.Text("Cat_PlaceholderOptional")})
            </div>
            <div class="col-12 pt-2">
                <button class="btn btn-primary" type="submit">@UiStrings.Text("Btn_Save")</button>
                <a class="btn btn-outline-secondary" href="@Url.Action("Index", "CategoriesAdmin")">@UiStrings.Text("Btn_Cancel")</a>
            </div>
        </div>
    End Using
</div>
