@ModelType MueblesOnline.ProductEditViewModel
@Code
    ViewData("Title") = "Detalle de producto"
    Dim typeLabel = If(String.IsNullOrWhiteSpace(Model.TypeName), "No definido", Model.TypeName)
    Dim registeredPrice = TryCast(ViewBag.CurrentRegisteredPrice, String)
    Dim hasPrice = Not String.IsNullOrWhiteSpace(registeredPrice)
    Dim hasStock = Model.Stock.HasValue
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">Detalle de producto</h2>
    <p class="section-subtitle">Consulta de la información completa del mueble.</p>

    <div class="row g-4">
        <div class="col-lg-4">
            @If Model.HasPhoto Then
                @<div class="product-detail-photo-card">
                    <label class="form-label d-block">Foto</label>
                    <img class="product-detail-photo"
                         src="@Url.Action("Image", "Catalog", New With {.id = Model.ProductId})"
                         alt="Fotografía del producto @Model.Name" />
                </div>
            Else
                @<div class="product-detail-photo-card product-detail-photo-empty">
                    <p class="text-muted mb-0">Este producto no tiene foto registrada.</p>
                </div>
            End If
        </div>
        <div class="col-lg-8">
            <div class="row g-3 crud-form">
                <div class="col-12"><h5 class="form-section-title">Identificación</h5></div>
                <div class="col-md-4"><label class="form-label">Referencia</label><div class="form-control readonly-chip">@Model.Reference</div></div>
                <div class="col-md-8"><label class="form-label">Nombre</label><div class="form-control readonly-chip">@Model.Name</div></div>
                <div class="col-md-6"><label class="form-label">Tipo (categoría)</label><div class="form-control readonly-chip">@typeLabel</div></div>
                <div class="col-md-6"><label class="form-label">Material</label><div class="form-control readonly-chip">@Model.ProductMaterial</div></div>
                <div class="col-md-4"><label class="form-label">Color</label><div class="form-control readonly-chip">@(If(String.IsNullOrWhiteSpace(Model.Color), "-", Model.Color))</div></div>

                <div class="col-12"><h5 class="form-section-title">Precio e inventario</h5></div>
                <div class="col-md-6">
                    <label class="form-label">Precio vigente</label>
                    <div class="form-control readonly-chip">@(If(hasPrice, registeredPrice, "-"))</div>
                    @If Not hasPrice AndAlso hasStock Then
                        @<small class="text-muted d-block mt-1">Falta registrar un precio vigente en Registro precios.</small>
                    End If
                </div>
                <div class="col-md-6">
                    <label class="form-label">Existencias actuales</label>
                    <div class="form-control readonly-chip">@(If(hasStock, Model.Stock.Value.ToString(), "-"))</div>
                    @If hasPrice AndAlso Not hasStock Then
                        @<small class="text-muted d-block mt-1">Falta registrar existencias para este producto.</small>
                    End If
                </div>
                @If Not hasPrice AndAlso Not hasStock Then
                    @<div class="col-12">
                        <small class="text-muted d-block">Aún no hay precio ni existencias. Regístralos en <strong>Registro precios</strong>.</small>
                    </div>
                End If

                <div class="col-12"><h5 class="form-section-title">Dimensiones y peso</h5></div>
                <div class="col-md-4"><label class="form-label">Alto (cm)</label><div class="form-control readonly-chip">@MoneyFormat.FormatDimension(Model.HeightCm)</div></div>
                <div class="col-md-4"><label class="form-label">Ancho (cm)</label><div class="form-control readonly-chip">@MoneyFormat.FormatDimension(Model.WidthCm)</div></div>
                <div class="col-md-4"><label class="form-label">Profundidad (cm)</label><div class="form-control readonly-chip">@MoneyFormat.FormatDimension(Model.DepthCm)</div></div>
                <div class="col-md-4"><label class="form-label">Peso (g)</label><div class="form-control readonly-chip">@MoneyFormat.FormatDimension(Model.WeightGrams)</div></div>

                <div class="col-12"><h5 class="form-section-title">Descripción</h5></div>
                <div class="col-12"><div class="form-control readonly-chip align-items-start">@(If(String.IsNullOrWhiteSpace(Model.Description), "-", Model.Description))</div></div>

                <div class="col-12 pt-2">
                    <a class="btn btn-outline-secondary" href="@Url.Action("Index", "ProductsAdmin")">Volver</a>
                    <a class="btn btn-primary" href="@Url.Action("Edit", "ProductsAdmin", New With {.id = Model.ProductId})">Modificar mueble</a>
                    <a class="btn btn-outline-primary" href="@Url.Action("Create", "Prices", New With {.productId = Model.ProductId})">Registro precios</a>
                </div>
            </div>
        </div>
    </div>
</div>
