@ModelType MueblesOnline.UserProfileViewModel
@Code
    ViewData("Title") = UiStrings.Text("Profile_PageTitle")
    Dim emailPh = UiStrings.Text("Profile_EmailPlaceholder")
End Code

<div class="card-surface edit-shell">
<h2 class="page-title">@UiStrings.Text("Profile_Heading")</h2>
<p class="section-subtitle">@UiStrings.Text("Profile_Subtitle")</p>

@Using Html.BeginForm("Profile", "Account", FormMethod.Post)
    @Html.AntiForgeryToken()
    @Html.HiddenFor(Function(m) m.RoleId)
    @Html.Hidden("UserType", Model.UserType)
    @<div class="row g-3 crud-form">
        <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("Profile_SectionAccount")</h5></div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("Profile_UserLabel")</label>
            @Html.TextBoxFor(Function(m) m.Login, New With {.class = "form-control", .readonly = "readonly"})
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("Profile_UserTypeLabel")</label>
            <div class="form-control readonly-chip">@(If(AppCatalogSettings.IsAdministrator(Model.RoleId, Model.UserType), AppCatalogSettings.DisplayLabelUserTypeAdmin, AppCatalogSettings.DisplayLabelUserTypeClient))</div>
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("Profile_EmailShortLabel")</label>
            @Html.TextBoxFor(Function(m) m.Email, New With {.class = "form-control", .type = "email", .placeholder = emailPh})
        </div>
        <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("Profile_SectionPersonal")</h5></div>
        <div class="col-md-3">
            <label class="form-label">@UiStrings.Text("Profile_FirstName")</label>
            @Html.TextBoxFor(Function(m) m.FirstName, New With {.class = "form-control"})
            @Html.ValidationMessageFor(Function(m) m.FirstName, "", New With {.class = "text-danger"})
        </div>
        <div class="col-md-3">
            <label class="form-label">@UiStrings.Text("Profile_MiddleName")</label>
            @Html.TextBoxFor(Function(m) m.MiddleName, New With {.class = "form-control"})
        </div>
        <div class="col-md-3">
            <label class="form-label">@UiStrings.Text("Profile_LastName")</label>
            @Html.TextBoxFor(Function(m) m.LastName, New With {.class = "form-control"})
            @Html.ValidationMessageFor(Function(m) m.LastName, "", New With {.class = "text-danger"})
        </div>
        <div class="col-md-3">
            <label class="form-label">@UiStrings.Text("Profile_SecondLastName")</label>
            @Html.TextBoxFor(Function(m) m.SecondLastName, New With {.class = "form-control"})
        </div>
        <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("Profile_SectionContact")</h5></div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("Profile_HomePhone")</label>
            @Html.TextBoxFor(Function(m) m.HomePhone, New With {.class = "form-control", .type = "number"})
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("Profile_MobilePhone")</label>
            @Html.TextBoxFor(Function(m) m.MobilePhone, New With {.class = "form-control", .type = "number"})
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("Profile_Zone")</label>
            @Html.TextBoxFor(Function(m) m.Zone, New With {.class = "form-control", .type = "number"})
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("Profile_Municipality")</label>
            @Html.TextBoxFor(Function(m) m.Municipality, New With {.class = "form-control"})
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("Profile_Department")</label>
            @Html.TextBoxFor(Function(m) m.Department, New With {.class = "form-control"})
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("Profile_City")</label>
            @Html.TextBoxFor(Function(m) m.City, New With {.class = "form-control"})
        </div>
        <div class="col-md-4">
            <label class="form-label">@UiStrings.Text("Profile_Country")</label>
            @Html.TextBoxFor(Function(m) m.Country, New With {.class = "form-control"})
        </div>
        <div class="col-12 mt-2">
            <button type="submit" class="btn btn-primary">@UiStrings.Text("Profile_Save")</button>
        </div>
    </div>
End Using
</div>
