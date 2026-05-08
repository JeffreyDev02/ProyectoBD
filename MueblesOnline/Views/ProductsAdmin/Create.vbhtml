@ModelType MueblesOnline.ProductEditViewModel
@Code
    ViewData("Title") = UiStrings.Text("ProdAdmin_New")
End Code

<div class="card-surface">
    <h2 class="page-title">@UiStrings.Text("ProdAdmin_New")</h2>
    <p class="section-subtitle">@UiStrings.Text("ProdCreate_Subtitle")</p>
    @Using Html.BeginForm("Create", "ProductsAdmin", FormMethod.Post, New With {.enctype = "multipart/form-data"})
        @Html.AntiForgeryToken()
        @Html.ValidationSummary(False, UiStrings.Text("Register_ValidationSummaryPrefix"), New With {.class = "alert alert-danger"})
        @Html.Partial("_Form", Model)
    End Using
</div>
