@ModelType MueblesOnline.ProductEditViewModel
@Code
    ViewData("Title") = "Editar producto"
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">Editar producto</h2>
    <p class="section-subtitle">Modifica la ficha técnica y de identificación del mueble (precio y existencias no se editan aquí; usá «Precio/Stock»). Los campos con * son obligatorios.</p>
    @Using Html.BeginForm("Edit", "ProductsAdmin", FormMethod.Post, New With {.enctype = "multipart/form-data"})
        @Html.AntiForgeryToken()
        @Html.ValidationSummary(False, "Revisa lo siguiente:", New With {.class = "alert alert-danger"})
        @Html.HiddenFor(Function(m) m.ProductId)
        @Html.Partial("_Form", Model)
    End Using
</div>
