@ModelType MueblesOnline.CategoryViewModel
@Code
    ViewData("Title") = "Nueva categoría"
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">Nueva categoría</h2>
    <p class="section-subtitle">Define el tipo (obligatorio) y un nombre descriptivo opcional para el combo de productos.</p>
    @Using Html.BeginForm("Create", "CategoriesAdmin", FormMethod.Post)
        @Html.AntiForgeryToken()
        @Html.ValidationSummary(False, "Revisa lo siguiente:", New With {.class = "alert alert-danger"})
        @<div class="row g-3 crud-form">
            <div class="col-md-6">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Tipo)) *</label>
                @Html.TextBoxFor(Function(m) m.Tipo, New With {.class = "form-control", .placeholder = "Ej.: SALA, Exterior"})
                @Html.ValidationMessageFor(Function(m) m.Tipo, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-6">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Nombre))</label>
                @Html.TextBoxFor(Function(m) m.Nombre, New With {.class = "form-control", .placeholder = "Opcional"})
            </div>
            <div class="col-12 pt-2">
                <button class="btn btn-primary" type="submit">Guardar</button>
                <a class="btn btn-outline-secondary" href="@Url.Action("Index", "CategoriesAdmin")">Cancelar</a>
            </div>
        </div>
    End Using
</div>
