@ModelType MueblesOnline.ClientViewModel
@Code
    ViewData("Title") = UiStrings.Text("ClientCreate_PageTitle")
    Dim dpiId = AppCatalogSettings.DocumentTypeDpiId
    Dim nitId = AppCatalogSettings.DocumentTypeNitId
    Dim lblDpi = UiStrings.Text("DocumentType_Dpi")
    Dim lblNit = UiStrings.Text("DocumentType_Nit")
    Dim documentTypeOptions As New List(Of SelectListItem)()
    documentTypeOptions.Add(New SelectListItem With {.Text = lblDpi, .Value = dpiId.ToString(), .Selected = (Model.DocumentTypeId = dpiId)})
    documentTypeOptions.Add(New SelectListItem With {.Text = lblNit, .Value = nitId.ToString(), .Selected = (Model.DocumentTypeId = nitId)})
End Code



<div class="card-surface">

    <h2 class="page-title">@UiStrings.Text("ClientCreate_PageTitle")</h2>

    <p class="section-subtitle">@UiStrings.Text("ClientCreate_Subtitle")</p>

    @Using Html.BeginForm("Create", "Clients", FormMethod.Post)

        @Html.AntiForgeryToken()

        @Html.ValidationSummary(False, UiStrings.Text("Register_ValidationSummaryPrefix"), New With {.class = "alert alert-danger"})

        @<div class="row g-3 crud-form">

            <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ClientDetail_SectionId")</h5></div>

            <div class="col-md-3">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.DocumentTypeId)) *</label>

                @Html.DropDownListFor(Function(m) m.DocumentTypeId, documentTypeOptions, New With {.class = "form-select"})

            </div>

            <div class="col-md-3">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.DocumentNumber)) *</label>

                @Html.TextBoxFor(Function(m) m.DocumentNumber, New With {.class = "form-control js-only-digits", .type = "text", .inputmode = "numeric", .maxlength = "13", .data_digits = "13"})

                @Html.ValidationMessageFor(Function(m) m.DocumentNumber, "", New With {.class = "text-danger"})

            </div>

            <div class="col-md-3">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.NIT))</label>

                @Html.TextBoxFor(Function(m) m.NIT, New With {.class = "form-control js-only-digits", .type = "text", .inputmode = "numeric", .maxlength = "8", .data_digits = "8", .placeholder = "", .aria_describedby = "nitHelp"})

                @Html.ValidationMessageFor(Function(m) m.NIT, "", New With {.class = "text-danger"})

                <div id="nitHelp" class="form-text text-muted small">@UiStrings.Text("ClientForm_NitHelpCreate")</div>

            </div>

            <div class="col-md-3">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Login)) *</label>

                @Html.TextBoxFor(Function(m) m.Login, New With {.class = "form-control"})

                @Html.ValidationMessageFor(Function(m) m.Login, "", New With {.class = "text-danger"})

            </div>

            <div class="col-md-6">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Password)) *</label>

                @* PasswordFor omite siempre el valor; TextBoxFor con type password mantiene ModelState tras errores de validación. *@

                @Html.TextBoxFor(Function(m) m.Password, New With {.class = "form-control", .type = "password", .autocomplete = "new-password"})

                @Html.ValidationMessageFor(Function(m) m.Password, "", New With {.class = "text-danger"})

            </div>

            <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ClientDetail_SectionPersonal")</h5></div>

            <div class="col-md-3">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.FirstName)) *</label>

                @Html.TextBoxFor(Function(m) m.FirstName, New With {.class = "form-control"})

                @Html.ValidationMessageFor(Function(m) m.FirstName, "", New With {.class = "text-danger"})

            </div>

            <div class="col-md-3">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.MiddleName))</label>

                @Html.TextBoxFor(Function(m) m.MiddleName, New With {.class = "form-control"})

            </div>

            <div class="col-md-3">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.LastName)) *</label>

                @Html.TextBoxFor(Function(m) m.LastName, New With {.class = "form-control"})

                @Html.ValidationMessageFor(Function(m) m.LastName, "", New With {.class = "text-danger"})

            </div>

            <div class="col-md-3">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.SecondLastName))</label>

                @Html.TextBoxFor(Function(m) m.SecondLastName, New With {.class = "form-control"})

            </div>

            <div class="col-md-3">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.ProfessionId))</label>

                @Html.DropDownListFor(Function(m) m.ProfessionId, CType(ViewBag.ProfessionOptions, IEnumerable(Of SelectListItem)), New With {.class = "form-select"})

            </div>

            @Html.HiddenFor(Function(m) m.UserType)

            <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ClientDetail_SectionContact")</h5></div>

            <div class="col-md-4">

                <label class="form-label">@UiStrings.Text("ClientDetail_LabelEmail") *</label>

                @Html.TextBoxFor(Function(m) m.Email, New With {.class = "form-control", .type = "email"})

                @Html.ValidationMessageFor(Function(m) m.Email, "", New With {.class = "text-danger"})

            </div>

            <div class="col-md-4">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.HomePhone)) *</label>

                @Html.TextBoxFor(Function(m) m.HomePhone, New With {.class = "form-control js-only-digits", .type = "text", .inputmode = "numeric", .maxlength = "8", .data_digits = "8"})

                @Html.ValidationMessageFor(Function(m) m.HomePhone, "", New With {.class = "text-danger"})

            </div>

            <div class="col-md-4">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.MobilePhone))</label>

                @Html.TextBoxFor(Function(m) m.MobilePhone, New With {.class = "form-control js-only-digits", .type = "text", .inputmode = "numeric", .maxlength = "8", .data_digits = "8"})

            </div>

            <div class="col-md-4">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Municipality)) *</label>

                @Html.TextBoxFor(Function(m) m.Municipality, New With {.class = "form-control"})

                @Html.ValidationMessageFor(Function(m) m.Municipality, "", New With {.class = "text-danger"})

            </div>

            <div class="col-md-4">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.City)) *</label>

                @Html.TextBoxFor(Function(m) m.City, New With {.class = "form-control"})

                @Html.ValidationMessageFor(Function(m) m.City, "", New With {.class = "text-danger"})

            </div>

            <div class="col-md-4">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Department)) *</label>

                @Html.TextBoxFor(Function(m) m.Department, New With {.class = "form-control"})

                @Html.ValidationMessageFor(Function(m) m.Department, "", New With {.class = "text-danger"})

            </div>

            <div class="col-md-4">

                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Country)) *</label>

                @Html.TextBoxFor(Function(m) m.Country, New With {.class = "form-control"})

                @Html.ValidationMessageFor(Function(m) m.Country, "", New With {.class = "text-danger"})

            </div>

            <div class="col-12 pt-2">

                <button class="btn btn-primary" type="submit">@UiStrings.Text("Btn_Save")</button>

                <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Clients")">@UiStrings.Text("Btn_Cancel")</a>

            </div>

        </div>

    End Using

</div>



<script>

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



        var firstInvalid = document.querySelector(".input-validation-error, .field-validation-error");

        if (!firstInvalid) return;



        if (firstInvalid.classList.contains("field-validation-error")) {

            var fieldName = firstInvalid.getAttribute("data-valmsg-for");

            if (fieldName) {

                var input = document.querySelector("[name='" + fieldName + "']");

                if (input) firstInvalid = input;

            }

        }



        if (firstInvalid && typeof firstInvalid.focus === "function") {

            firstInvalid.focus();

            if (typeof firstInvalid.scrollIntoView === "function") {

                firstInvalid.scrollIntoView({ behavior: "smooth", block: "center" });

            }

        }

    })();

</script>

