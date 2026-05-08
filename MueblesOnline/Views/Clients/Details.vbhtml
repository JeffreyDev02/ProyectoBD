@ModelType MueblesOnline.ClientViewModel
@Code
    ViewData("Title") = UiStrings.Text("ClientDetail_PageTitle")
    Dim dash = UiStrings.Text("ClientDetail_EmptyDash")
    Dim fullName As String = ""
    For Each fragment In New String() {Model.FirstName, Model.MiddleName, Model.LastName, Model.SecondLastName}
        Dim t = Trim(If(fragment, ""))
        If t <> "" Then
            fullName &= If(fullName = "", "", " ") & t
        End If
    Next
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">@UiStrings.Text("ClientDetail_Heading")</h2>
    <p class="section-subtitle">@UiStrings.Text("ClientDetail_Subtitle")</p>

    <div class="row g-3 crud-form">
        <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ClientDetail_SectionId")</h5></div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("ClientDetail_LabelDocType")</label>
            <div class="form-control readonly-chip">@ViewBag.DocumentTypeLabel</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("ClientDetail_LabelDocNo")</label>
            <div class="form-control readonly-chip">@Model.DocumentNumber</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("ClientDetail_LabelNit")</label>
            <div class="form-control readonly-chip">@(If(String.IsNullOrWhiteSpace(Model.NIT), dash, Model.NIT))</div>
        </div>
        <div class="col-md-6">
            <label class="form-label">@UiStrings.Text("ClientDetail_LabelLogin")</label>
            <div class="form-control readonly-chip">@Model.Login</div>
        </div>
        <div class="col-md-6">
            <label class="form-label">@UiStrings.Text("ClientDetail_LabelStatus")</label>
            <div class="form-control readonly-chip">@(If(Model.IsActive = 1, UiStrings.Text("ClientDetail_StatusActive"), UiStrings.Text("ClientDetail_StatusInactive")))</div>
        </div>

        <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ClientDetail_SectionPersonal")</h5></div>
        <div class="col-12">
            <label class="form-label">@UiStrings.Text("ClientDetail_FullNameLabel")</label>
            <div class="form-control readonly-chip">@fullName</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("ClientDetail_LabelProfession")</label>
            <div class="form-control readonly-chip">@ViewBag.ProfessionName</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("ClientDetail_LabelBirthDate")</label>
            <div class="form-control readonly-chip">@(If(Model.BirthDate.HasValue, Model.BirthDate.Value.ToString("d"), dash))</div>
        </div>

        <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ClientDetail_SectionContact")</h5></div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("ClientDetail_LabelEmail")</label>
            <div class="form-control readonly-chip">@Model.Email</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("ClientDetail_LabelHomePhone")</label>
            <div class="form-control readonly-chip">@(If(Model.HomePhone.HasValue, Model.HomePhone.Value.ToString(), dash))</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("ClientDetail_LabelMobilePhone")</label>
            <div class="form-control readonly-chip">@(If(Model.MobilePhone.HasValue, Model.MobilePhone.Value.ToString(), dash))</div>
        </div>
        <div class="col-md-3">
            <label class="form-label">@UiStrings.Text("Profile_Municipality")</label>
            <div class="form-control readonly-chip">@Model.Municipality</div>
        </div>
        <div class="col-md-3">
            <label class="form-label">@UiStrings.Text("Profile_City")</label>
            <div class="form-control readonly-chip">@Model.City</div>
        </div>
        <div class="col-md-3">
            <label class="form-label">@UiStrings.Text("Profile_Department")</label>
            <div class="form-control readonly-chip">@Model.Department</div>
        </div>
        <div class="col-md-3">
            <label class="form-label">@UiStrings.Text("Profile_Country")</label>
            <div class="form-control readonly-chip">@Model.Country</div>
        </div>
        <div class="col-md-3">
            <label class="form-label">@UiStrings.Text("Profile_Zone")</label>
            <div class="form-control readonly-chip">@(If(Model.Zone.HasValue, Model.Zone.Value.ToString(), dash))</div>
        </div>

        <div class="col-12 pt-2">
            <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Clients")">@UiStrings.Text("ClientDetail_BackList")</a>
            <a class="btn btn-primary" href="@Url.Action("Edit", "Clients", New With {.id = Model.UserId})">@UiStrings.Text("ClientDetail_EditBtn")</a>
        </div>
    </div>
</div>
