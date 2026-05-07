@ModelType MueblesOnline.ClientViewModel
@Code
    Dim roleOptions = TryCast(ViewBag.RoleOptions, IEnumerable(Of SelectListItem))
    If roleOptions Is Nothing Then
        roleOptions = New List(Of SelectListItem)()
    End If
    Dim professionOptions = TryCast(ViewBag.ProfessionOptions, IEnumerable(Of SelectListItem))
    If professionOptions Is Nothing Then
        professionOptions = New List(Of SelectListItem)()
    End If
    Dim dpiId = AppCatalogSettings.DocumentTypeDpiId
    Dim nitId = AppCatalogSettings.DocumentTypeNitId
    Dim documentTypeOptions As New List(Of SelectListItem) From {
        New SelectListItem With {.Text = "DPI", .Value = dpiId.ToString(), .Selected = (Model.DocumentTypeId = dpiId)},
        New SelectListItem With {.Text = "NIT", .Value = nitId.ToString(), .Selected = (Model.DocumentTypeId = nitId)}
    }
End Code

<div class="row g-3 crud-form">
    <div class="col-md-3">
        <label class="form-label">Activo *</label>
        @Html.DropDownListFor(Function(m) m.IsActive, New List(Of SelectListItem) From {
            New SelectListItem With {.Text = "Sí", .Value = "1", .Selected = (Model.IsActive = 1)},
            New SelectListItem With {.Text = "No", .Value = "0", .Selected = (Model.IsActive = 0)}
        }, New With {.class = "form-select"})
    </div>
    <div class="col-md-3">
        <label class="form-label">Rol *</label>
        @Html.DropDownListFor(Function(m) m.RoleId, roleOptions, "Selecciona un rol", New With {.class = "form-select"})
        @Html.ValidationMessageFor(Function(m) m.RoleId, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-3">
        <label class="form-label">Tipo de documento *</label>
        @Html.DropDownListFor(Function(m) m.DocumentTypeId, documentTypeOptions, New With {.class = "form-select"})
    </div>
    <div class="col-md-3">
        <label class="form-label">No. documento *</label>
        @Html.TextBoxFor(Function(m) m.DocumentNumber, New With {.class = "form-control js-only-digits", .type = "text", .inputmode = "numeric", .maxlength = "13", .data_digits = "13"})
        @Html.ValidationMessageFor(Function(m) m.DocumentNumber, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-3">
        <label class="form-label">NIT</label>
        @Html.TextBoxFor(Function(m) m.NIT, New With {.class = "form-control js-only-digits", .type = "text", .inputmode = "numeric", .maxlength = "8", .data_digits = "8"})
        @Html.ValidationMessageFor(Function(m) m.NIT, "", New With {.class = "text-danger"})
    </div>

    <div class="col-md-4">
        <label class="form-label">Usuario (login) *</label>
        @Html.TextBoxFor(Function(m) m.Login, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.Login, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">Contraseña @(If(Model.UserId > 0, "(opcional en edición)", "*"))</label>
        @Html.TextBoxFor(Function(m) m.Password, New With {.class = "form-control", .type = "password"})
        @Html.ValidationMessageFor(Function(m) m.Password, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">Profesión</label>
        @Html.DropDownListFor(Function(m) m.ProfessionId, professionOptions, New With {.class = "form-select"})
    </div>

    <div class="col-md-3">
        <label class="form-label">Primer nombre *</label>
        @Html.TextBoxFor(Function(m) m.FirstName, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.FirstName, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-3">
        <label class="form-label">Segundo nombre</label>
        @Html.TextBoxFor(Function(m) m.MiddleName, New With {.class = "form-control"})
    </div>
    <div class="col-md-3">
        <label class="form-label">Primer apellido *</label>
        @Html.TextBoxFor(Function(m) m.LastName, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.LastName, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-3">
        <label class="form-label">Segundo apellido</label>
        @Html.TextBoxFor(Function(m) m.SecondLastName, New With {.class = "form-control"})
    </div>

    <div class="col-md-4">
        <label class="form-label">Correo *</label>
        @Html.TextBoxFor(Function(m) m.Email, New With {.class = "form-control", .type = "email"})
        @Html.ValidationMessageFor(Function(m) m.Email, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">Teléfono residencia *</label>
        @Html.TextBoxFor(Function(m) m.HomePhone, New With {.class = "form-control js-only-digits", .type = "text", .inputmode = "numeric", .maxlength = "8", .data_digits = "8"})
        @Html.ValidationMessageFor(Function(m) m.HomePhone, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">Teléfono celular</label>
        @Html.TextBoxFor(Function(m) m.MobilePhone, New With {.class = "form-control js-only-digits", .type = "text", .inputmode = "numeric", .maxlength = "8", .data_digits = "8"})
        @Html.ValidationMessageFor(Function(m) m.MobilePhone, "", New With {.class = "text-danger"})
    </div>

    <div class="col-md-4">
        <label class="form-label">Municipio *</label>
        @Html.TextBoxFor(Function(m) m.Municipality, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.Municipality, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">Ciudad *</label>
        @Html.TextBoxFor(Function(m) m.City, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.City, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">Departamento *</label>
        @Html.TextBoxFor(Function(m) m.Department, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.Department, "", New With {.class = "text-danger"})
    </div>

    <div class="col-md-4">
        <label class="form-label">País *</label>
        @Html.TextBoxFor(Function(m) m.Country, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.Country, "", New With {.class = "text-danger"})
    </div>
</div>

<script type="text/javascript">
    (function () {
        var digitInputs = document.querySelectorAll(".js-only-digits");
        for (var i = 0; i < digitInputs.length; i++) {
            digitInputs[i].addEventListener("input", function () {
                var maxDigits = parseInt(this.getAttribute("data-digits") || "0", 10);
                var clean = (this.value || "").replace(/\D/g, "");
                if (maxDigits > 0) clean = clean.slice(0, maxDigits);
                this.value = clean;
            });
        }
    })();
</script>
