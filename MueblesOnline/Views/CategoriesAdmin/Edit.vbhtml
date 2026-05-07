@ModelType MueblesOnline.CategoryViewModel
@Code
    ViewData("Title") = "Editar categoría"
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">Editar categoría</h2>
    <p class="section-subtitle">Los productos existentes seguirán referenciando este ID de categoría.</p>
    @Using Html.BeginForm("Edit", "CategoriesAdmin", FormMethod.Post)
        @Html.AntiForgeryToken()
        @Html.HiddenFor(Function(m) m.CategoryId)
        @Html.ValidationSummary(False, "Revisa lo siguiente:", New With {.class = "alert alert-danger"})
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
                <button class="btn btn-primary" type="submit">Guardar cambios</button>
                <a class="btn btn-outline-secondary" href="@Url.Action("Index", "CategoriesAdmin")">Cancelar</a>
            </div>
        </div>
    End Using
</div>
