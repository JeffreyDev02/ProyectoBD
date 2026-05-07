@ModelType MueblesOnline.ClientViewModel
@Code
    ViewData("Title") = "Detalle de cliente"
    Dim fullName As String = ""
    For Each fragment In New String() {Model.FirstName, Model.MiddleName, Model.LastName, Model.SecondLastName}
        Dim t = Trim(If(fragment, ""))
        If t <> "" Then
            fullName &= If(fullName = "", "", " ") & t
        End If
    Next
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">Cliente</h2>
    <p class="section-subtitle">Consulta de información (solo lectura).</p>

    <div class="row g-3 crud-form">
        <div class="col-12"><h5 class="form-section-title">Identificación</h5></div>
        <div class="col-md-4">
            <label class="form-label">Tipo de documento</label>
            <div class="form-control readonly-chip">@ViewBag.DocumentTypeLabel</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">No. documento</label>
            <div class="form-control readonly-chip">@Model.DocumentNumber</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">NIT</label>
            <div class="form-control readonly-chip">@(If(String.IsNullOrWhiteSpace(Model.NIT), "—", Model.NIT))</div>
        </div>
        <div class="col-md-6">
            <label class="form-label">Usuario (login)</label>
            <div class="form-control readonly-chip">@Model.Login</div>
        </div>
        <div class="col-md-6">
            <label class="form-label">Estado</label>
            <div class="form-control readonly-chip">@(If(Model.IsActive = 1, "Activo", "Inactivo"))</div>
        </div>

        <div class="col-12"><h5 class="form-section-title">Datos personales</h5></div>
        <div class="col-12">
            <label class="form-label">Nombre completo</label>
            <div class="form-control readonly-chip">@fullName</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">Profesión</label>
            <div class="form-control readonly-chip">@ViewBag.ProfessionName</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">Fecha de nacimiento</label>
            <div class="form-control readonly-chip">@(If(Model.BirthDate.HasValue, Model.BirthDate.Value.ToString("d"), "—"))</div>
        </div>

        <div class="col-12"><h5 class="form-section-title">Contacto y dirección</h5></div>
        <div class="col-md-4">
            <label class="form-label">Correo electrónico</label>
            <div class="form-control readonly-chip">@Model.Email</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">Teléfono de residencia</label>
            <div class="form-control readonly-chip">@(If(Model.HomePhone.HasValue, Model.HomePhone.Value.ToString(), "—"))</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">Teléfono celular</label>
            <div class="form-control readonly-chip">@(If(Model.MobilePhone.HasValue, Model.MobilePhone.Value.ToString(), "—"))</div>
        </div>
        <div class="col-md-3">
            <label class="form-label">Municipio</label>
            <div class="form-control readonly-chip">@Model.Municipality</div>
        </div>
        <div class="col-md-3">
            <label class="form-label">Ciudad</label>
            <div class="form-control readonly-chip">@Model.City</div>
        </div>
        <div class="col-md-3">
            <label class="form-label">Departamento</label>
            <div class="form-control readonly-chip">@Model.Department</div>
        </div>
        <div class="col-md-3">
            <label class="form-label">País</label>
            <div class="form-control readonly-chip">@Model.Country</div>
        </div>
        <div class="col-md-3">
            <label class="form-label">Zona</label>
            <div class="form-control readonly-chip">@(If(Model.Zone.HasValue, Model.Zone.Value.ToString(), "—"))</div>
        </div>

        <div class="col-12 pt-2">
            <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Clients")">Volver al listado</a>
            <a class="btn btn-primary" href="@Url.Action("Edit", "Clients", New With {.id = Model.UserId})">Editar</a>
        </div>
    </div>
</div>
