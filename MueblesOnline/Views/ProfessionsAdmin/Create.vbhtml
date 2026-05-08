@ModelType MueblesOnline.ProfessionViewModel
@Code
    ViewData("Title") = UiStrings.Text("ProfCreate_PageTitle")
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">@UiStrings.Text("ProfCreate_PageTitle")</h2>
    <p class="section-subtitle">@UiStrings.Text("ProfCreate_Subtitle")</p>
    @Using Html.BeginForm("Create", "ProfessionsAdmin", FormMethod.Post)
        @Html.AntiForgeryToken()
        @Html.ValidationSummary(False, UiStrings.Text("Register_ValidationSummaryPrefix"), New With {.class = "alert alert-danger"})
        @<div class="row g-3 crud-form">
            <div class="col-md-6">
                <label class="form-label">@UiStrings.Text("ProfForm_LabelNameStar")</label>
                @Html.TextBoxFor(Function(m) m.Name, New With {.class = "form-control"})
                @Html.ValidationMessageFor(Function(m) m.Name, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-6">
                <label class="form-label">@UiStrings.Text("ProfAdmin_ColSpecialty")</label>
                @Html.TextBoxFor(Function(m) m.Specialty, New With {.class = "form-control"})
            </div>
            <div class="col-12">
                <label class="form-label">@UiStrings.Text("ProfAdmin_ColDescription")</label>
                @Html.TextAreaFor(Function(m) m.Description, New With {.class = "form-control", .rows = "3"})
            </div>
            <div class="col-12 pt-2">
                <button class="btn btn-primary" type="submit">@UiStrings.Text("Btn_Save")</button>
                <a class="btn btn-outline-secondary" href="@Url.Action("Index", "ProfessionsAdmin")">@UiStrings.Text("Btn_Cancel")</a>
            </div>
        </div>
    End Using
</div>
