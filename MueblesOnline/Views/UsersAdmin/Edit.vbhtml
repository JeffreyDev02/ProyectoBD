@ModelType MueblesOnline.ClientViewModel
@Code
    ViewData("Title") = "Editar usuario"
End Code

<div class="card-surface">
    <h2 class="page-title">Editar usuario</h2>
    <p class="section-subtitle">Actualiza los datos de la cuenta y reasigna rol si es necesario.</p>
    @Using Html.BeginForm("Edit", "UsersAdmin", FormMethod.Post)
        @Html.AntiForgeryToken()
        @Html.HiddenFor(Function(m) m.UserId)
        @Html.ValidationSummary(False, "Revisa lo siguiente:", New With {.class = "alert alert-danger"})
        @Html.Partial("~/Views/UsersAdmin/_Form.vbhtml", Model)
        @<div class="pt-2">
            <button class="btn btn-primary" type="submit">Guardar cambios</button>
            <a class="btn btn-outline-secondary" href="@Url.Action("Index", "UsersAdmin")">Cancelar</a>
        </div>
    End Using
</div>
