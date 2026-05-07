@ModelType MueblesOnline.ChangePasswordViewModel
@Code
    ViewData("Title") = "Cambiar contraseña"
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">Cambiar contraseña</h2>
    <p class="section-subtitle">Por seguridad, valida tu contraseña actual antes de guardar la nueva.</p>

    @Using Html.BeginForm("ChangePassword", "Account", FormMethod.Post)
        @Html.AntiForgeryToken()
        @<div class="row g-3 crud-form">
            <div class="col-md-6">
                <label class="form-label">Contraseña actual</label>
                @Html.PasswordFor(Function(m) m.CurrentPassword, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.CurrentPassword, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-6">
                <label class="form-label">Nueva contraseña</label>
                @Html.PasswordFor(Function(m) m.NewPassword, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.NewPassword, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-6">
                <label class="form-label">Confirmar nueva contraseña</label>
                @Html.PasswordFor(Function(m) m.ConfirmPassword, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.ConfirmPassword, "", New With {.class = "text-danger"})
            </div>
            <div class="col-12 pt-2">
                <button type="submit" class="btn btn-primary">Actualizar contraseña</button>
                <a class="btn btn-outline-secondary" href="@Url.Action("Profile", "Account")">Cancelar</a>
            </div>
        </div>
    End Using
</div>
