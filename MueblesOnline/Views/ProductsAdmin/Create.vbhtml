@ModelType MueblesOnline.ProductEditViewModel
@Code
    ViewData("Title") = "Nuevo producto"
End Code

<div class="card-surface">
    <h2 class="page-title">Nuevo producto</h2>
    <p class="section-subtitle">Según el enunciado, el alta del mueble no incluye precio ni inventario; regístralos después en «Precio/Stock». Los campos con * son obligatorios.</p>
    @Using Html.BeginForm("Create", "ProductsAdmin", FormMethod.Post, New With {.enctype = "multipart/form-data"})
        @Html.AntiForgeryToken()
        @Html.ValidationSummary(False, "Revisa lo siguiente:", New With {.class = "alert alert-danger"})
        @Html.Partial("_Form", Model)
    End Using
</div>
