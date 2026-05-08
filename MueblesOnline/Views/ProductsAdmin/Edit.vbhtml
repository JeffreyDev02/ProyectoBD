@ModelType MueblesOnline.ProductEditViewModel
@Code
    ViewData("Title") = UiStrings.Text("ProdEdit_PageTitle")
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">@UiStrings.Text("ProdEdit_PageTitle")</h2>
    <p class="section-subtitle">@UiStrings.Text("ProdEdit_Subtitle")</p>
    @Using Html.BeginForm("Edit", "ProductsAdmin", FormMethod.Post, New With {.enctype = "multipart/form-data"})
        @Html.AntiForgeryToken()
        @Html.ValidationSummary(False, UiStrings.Text("Register_ValidationSummaryPrefix"), New With {.class = "alert alert-danger"})
        @Html.HiddenFor(Function(m) m.ProductId)
        @Html.Partial("_Form", Model)
    End Using
</div>
