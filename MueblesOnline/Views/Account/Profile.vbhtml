@ModelType MueblesOnline.UserProfileViewModel
@Code
    ViewData("Title") = "Mi perfil"
End Code

<div class="card-surface edit-shell">
<h2 class="page-title">Mi perfil</h2>
<p class="section-subtitle">Puedes actualizar tus datos personales y el correo de contacto.</p>

@Using Html.BeginForm("Profile", "Account", FormMethod.Post)
    @Html.AntiForgeryToken()
    @Html.HiddenFor(Function(m) m.RoleId)
    @Html.Hidden("UserType", Model.UserType)
    @<div class="row g-3 crud-form">
        <div class="col-12"><h5 class="form-section-title">Cuenta</h5></div>
        <div class="col-md-4">
            <label class="form-label">Usuario</label>
            @Html.TextBoxFor(Function(m) m.Login, New With {.class = "form-control", .readonly = "readonly"})
        </div>
        <div class="col-md-4">
            <label class="form-label">Tipo de usuario</label>
            <div class="form-control readonly-chip">@(If(AppCatalogSettings.IsAdministrator(Model.RoleId, Model.UserType), AppCatalogSettings.DisplayLabelUserTypeAdmin, AppCatalogSettings.DisplayLabelUserTypeClient))</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">Correo</label>
            @Html.TextBoxFor(Function(m) m.Email, New With {.class = "form-control", .type = "email", .placeholder = "correo@dominio.com"})
        </div>
        <div class="col-12"><h5 class="form-section-title">Datos personales</h5></div>
        <div class="col-md-3">
            <label class="form-label">Primer nombre</label>
            @Html.TextBoxFor(Function(m) m.FirstName, New With {.class = "form-control"})
            @Html.ValidationMessageFor(Function(m) m.FirstName, "", New With {.class = "text-danger"})
        </div>
        <div class="col-md-3">
            <label class="form-label">Segundo nombre</label>
            @Html.TextBoxFor(Function(m) m.MiddleName, New With {.class = "form-control"})
        </div>
        <div class="col-md-3">
            <label class="form-label">Primer apellido</label>
            @Html.TextBoxFor(Function(m) m.LastName, New With {.class = "form-control"})
            @Html.ValidationMessageFor(Function(m) m.LastName, "", New With {.class = "text-danger"})
        </div>
        <div class="col-md-3">
            <label class="form-label">Segundo apellido</label>
            @Html.TextBoxFor(Function(m) m.SecondLastName, New With {.class = "form-control"})
        </div>
        <div class="col-12"><h5 class="form-section-title">Contacto y dirección</h5></div>
        <div class="col-md-4">
            <label class="form-label">Tel. residencia</label>
            @Html.TextBoxFor(Function(m) m.HomePhone, New With {.class = "form-control", .type = "number"})
        </div>
        <div class="col-md-4">
            <label class="form-label">Tel. celular</label>
            @Html.TextBoxFor(Function(m) m.MobilePhone, New With {.class = "form-control", .type = "number"})
        </div>
        <div class="col-md-4">
            <label class="form-label">Zona</label>
            @Html.TextBoxFor(Function(m) m.Zone, New With {.class = "form-control", .type = "number"})
        </div>
        <div class="col-md-4">
            <label class="form-label">Municipio</label>
            @Html.TextBoxFor(Function(m) m.Municipality, New With {.class = "form-control"})
        </div>
        <div class="col-md-4">
            <label class="form-label">Departamento</label>
            @Html.TextBoxFor(Function(m) m.Department, New With {.class = "form-control"})
        </div>
        <div class="col-md-4">
            <label class="form-label">Ciudad</label>
            @Html.TextBoxFor(Function(m) m.City, New With {.class = "form-control"})
        </div>
        <div class="col-md-4">
            <label class="form-label">País</label>
            @Html.TextBoxFor(Function(m) m.Country, New With {.class = "form-control"})
        </div>
        <div class="col-12 mt-2">
            <button type="submit" class="btn btn-primary">Guardar cambios</button>
        </div>
    </div>
End Using
</div>
