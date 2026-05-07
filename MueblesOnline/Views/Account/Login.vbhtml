@ModelType MueblesOnline.LoginViewModel
@Code
    ViewData("Title") = "Iniciar sesión"
End Code

<div class="login-wrapper">
    <div class="card-surface">
        <h2 class="page-title">Iniciar sesión</h2>
        <p class="section-subtitle">Ingresa con tu usuario para comprar o administrar el portal.</p>

        @Using Html.BeginForm("Login", "Account", FormMethod.Post)
            @Html.AntiForgeryToken()
            @Html.Hidden("returnUrl", TryCast(ViewBag.ReturnUrl, String))
            If Not ViewData.ModelState.IsValid Then
                @<div class="alert alert-danger" role="alert">
                    @Html.ValidationSummary(False, "", New With {.class = "mb-0"})
                </div>
            End If
            @<div class="mb-3">
                <label class="form-label">Usuario</label>
                @Html.TextBoxFor(Function(m) m.Login, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.Login, "", New With {.class = "text-danger"})
            </div>
            @<div class="mb-3">
                <label class="form-label">Contraseña</label>
                @Html.PasswordFor(Function(m) m.Password, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.Password, "", New With {.class = "text-danger"})
            </div>
            @<button type="submit" class="btn btn-primary w-100">Entrar</button>
            @<div class="text-center mt-3">
                <span class="text-muted">¿No tienes cuenta?</span>
                <a href="@Url.Action("Register", "Account")">Regístrate</a>
            </div>
        End Using
    </div>
</div>
