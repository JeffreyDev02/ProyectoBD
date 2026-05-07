@ModelType MueblesOnline.ProfessionViewModel
@Code
    ViewData("Title") = "Editar profesión"
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">Editar profesión</h2>
    <p class="section-subtitle">Actualiza el catálogo que usa el selector de clientes.</p>
    @Using Html.BeginForm("Edit", "ProfessionsAdmin", FormMethod.Post)
        @Html.AntiForgeryToken()
        @Html.HiddenFor(Function(m) m.ProfessionId)
        @Html.ValidationSummary(False, "", New With {.class = "alert alert-danger"})
        @<div class="row g-3 crud-form">
            <div class="col-md-6">
                <label class="form-label">Nombre *</label>
                @Html.TextBoxFor(Function(m) m.Name, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.Name, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-6">
                <label class="form-label">Especialidad</label>
                @Html.TextBoxFor(Function(m) m.Specialty, New With {.class = "form-control"})
            </div>
            <div class="col-12">
                <label class="form-label">Descripción</label>
                @Html.TextAreaFor(Function(m) m.Description, New With {.class = "form-control", .rows = "3"})
            </div>
            <div class="col-12 pt-2">
                <button class="btn btn-primary" type="submit">Guardar cambios</button>
                <a class="btn btn-outline-secondary" href="@Url.Action("Index", "ProfessionsAdmin")">Cancelar</a>
            </div>
        </div>
    End Using
</div>
