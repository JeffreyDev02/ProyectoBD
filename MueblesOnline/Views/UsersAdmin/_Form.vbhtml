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
    Dim lblDpi = UiStrings.Text("DocumentType_Dpi")
    Dim lblNit = UiStrings.Text("DocumentType_Nit")
    Dim documentTypeOptions As New List(Of SelectListItem)()
    documentTypeOptions.Add(New SelectListItem With {.Text = lblDpi, .Value = dpiId.ToString(), .Selected = (Model.DocumentTypeId = dpiId)})
    documentTypeOptions.Add(New SelectListItem With {.Text = lblNit, .Value = nitId.ToString(), .Selected = (Model.DocumentTypeId = nitId)})
    Dim activeOptions As New List(Of SelectListItem)()
    activeOptions.Add(New SelectListItem With {.Text = UiStrings.Text("Common_Yes"), .Value = "1", .Selected = (Model.IsActive = 1)})
    activeOptions.Add(New SelectListItem With {.Text = UiStrings.Text("Common_No"), .Value = "0", .Selected = (Model.IsActive = 0)})
End Code

<div class="row g-3 crud-form">
    <div class="col-md-3">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelActive")</label>
        @Html.DropDownListFor(Function(m) m.IsActive, activeOptions, New With {.class = "form-select"})
    </div>
    <div class="col-md-3">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelRole")</label>
        @Html.DropDownListFor(Function(m) m.RoleId, roleOptions, UiStrings.Text("UsersAdmin_SelectRole"), New With {.class = "form-select"})
        @Html.ValidationMessageFor(Function(m) m.RoleId, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-3">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelDocType")</label>
        @Html.DropDownListFor(Function(m) m.DocumentTypeId, documentTypeOptions, New With {.class = "form-select"})
    </div>
    <div class="col-md-3">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelDocNo")</label>
        @Html.TextBoxFor(Function(m) m.DocumentNumber, New With {.class = "form-control js-only-digits", .type = "text", .inputmode = "numeric", .maxlength = "13", .data_digits = "13"})
        @Html.ValidationMessageFor(Function(m) m.DocumentNumber, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-3">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelNit")</label>
        @Html.TextBoxFor(Function(m) m.NIT, New With {.class = "form-control js-only-digits", .type = "text", .inputmode = "numeric", .maxlength = "8", .data_digits = "8"})
        @Html.ValidationMessageFor(Function(m) m.NIT, "", New With {.class = "text-danger"})
    </div>

    <div class="col-md-4">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelLogin")</label>
        @Html.TextBoxFor(Function(m) m.Login, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.Login, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelPassword") @(If(Model.UserId > 0, UiStrings.Text("UsersAdmin_PasswordOptionalEdit"), "*"))</label>
        @Html.TextBoxFor(Function(m) m.Password, New With {.class = "form-control", .type = "password"})
        @Html.ValidationMessageFor(Function(m) m.Password, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelProfession")</label>
        @Html.DropDownListFor(Function(m) m.ProfessionId, professionOptions, New With {.class = "form-select"})
    </div>

    <div class="col-md-3">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelFirstName")</label>
        @Html.TextBoxFor(Function(m) m.FirstName, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.FirstName, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-3">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelMiddleName")</label>
        @Html.TextBoxFor(Function(m) m.MiddleName, New With {.class = "form-control"})
    </div>
    <div class="col-md-3">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelLastName")</label>
        @Html.TextBoxFor(Function(m) m.LastName, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.LastName, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-3">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelSecondLastName")</label>
        @Html.TextBoxFor(Function(m) m.SecondLastName, New With {.class = "form-control"})
    </div>

    <div class="col-md-4">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelEmailShort")</label>
        @Html.TextBoxFor(Function(m) m.Email, New With {.class = "form-control", .type = "email"})
        @Html.ValidationMessageFor(Function(m) m.Email, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelHomePhone")</label>
        @Html.TextBoxFor(Function(m) m.HomePhone, New With {.class = "form-control js-only-digits", .type = "text", .inputmode = "numeric", .maxlength = "8", .data_digits = "8"})
        @Html.ValidationMessageFor(Function(m) m.HomePhone, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">@UiStrings.Text("UsersAdmin_LabelMobilePhone")</label>
        @Html.TextBoxFor(Function(m) m.MobilePhone, New With {.class = "form-control js-only-digits", .type = "text", .inputmode = "numeric", .maxlength = "8", .data_digits = "8"})
        @Html.ValidationMessageFor(Function(m) m.MobilePhone, "", New With {.class = "text-danger"})
    </div>

    <div class="col-md-4">
        <label class="form-label">@UiStrings.Text("Profile_Municipality") *</label>
        @Html.TextBoxFor(Function(m) m.Municipality, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.Municipality, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">@UiStrings.Text("Profile_City") *</label>
        @Html.TextBoxFor(Function(m) m.City, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.City, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">@UiStrings.Text("Profile_Department") *</label>
        @Html.TextBoxFor(Function(m) m.Department, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.Department, "", New With {.class = "text-danger"})
    </div>

    <div class="col-md-4">
        <label class="form-label">@UiStrings.Text("Profile_Country") *</label>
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
