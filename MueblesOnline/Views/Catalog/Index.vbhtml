@ModelType IEnumerable(Of MueblesOnline.ProductSummaryViewModel)
@Code
    ViewData("Title") = "Catálogo de Muebles"
    Dim noPrice = TryCast(ViewBag.ProductsWithoutCurrentPrice, HashSet(Of Integer))
End Code

<div class="card-surface">
    <h2 class="page-title">Catálogo de muebles</h2>
    <p class="section-subtitle">Explora productos por referencia, nombre, tipo o material.</p>

    @Using Html.BeginForm("Index", "Catalog", FormMethod.Get, New With {.class = "row g-2 mb-3"})
        @<div class="col-md-3">
            <input type="text" name="reference" class="form-control" placeholder="Referencia" value="@ViewBag.ReferenceFilter" />
        </div>
        @<div class="col-md-3">
            <input type="text" name="name" class="form-control" placeholder="Nombre" value="@ViewBag.NameFilter" />
        </div>
        @<div class="col-md-3">
            <input type="text" name="type" class="form-control" placeholder="Tipo (Interior/Exterior)" value="@ViewBag.TypeFilter" />
        </div>
        @<div class="col-md-3">
            <input type="text" name="material" class="form-control" placeholder="Material" value="@ViewBag.MaterialFilter" />
        </div>
        @<div class="col-md-3 d-flex gap-2">
            <button class="btn btn-primary" type="submit">Buscar</button>
            <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Catalog")">Limpiar</a>
        </div>
    End Using

    @If Model Is Nothing OrElse Not Model.Any() Then
        @<div class="alert alert-info">No hay productos para los filtros ingresados.</div>
    Else
        @<div class="catalog-grid">
            @For Each item In Model
                @<article class="product-card">
                    <img class="product-card-image" src="@Url.Action("Image", "Catalog", New With {.id = item.ProductId})" alt="@item.Name" />
                    <div class="product-card-body">
                        <div class="product-meta">Ref: @item.Reference</div>
                        <h5>@item.Name</h5>
                        <div class="product-meta">Tipo: @item.Type | Material: @(If(String.IsNullOrWhiteSpace(item.Material), "N/A", item.Material))</div>
                        <div class="product-meta">Color: @(If(String.IsNullOrWhiteSpace(item.Color), "N/A", item.Color))</div>
                        <div class="d-flex justify-content-between align-items-center mt-2">
                            @If noPrice IsNot Nothing AndAlso noPrice.Contains(item.ProductId) Then
                                @<strong class="text-muted">N/A</strong>
                            Else
                                @<strong>@MoneyFormat.FormatUsd(item.UnitPrice)</strong>
                            End If
                            <span class="product-meta">Stock: @item.Stock</span>
                        </div>
                        <a class="btn btn-sm btn-outline-primary mt-2" href="@Url.Action("Detail", "Catalog", New With {.id = item.ProductId})">Ver detalle</a>
                    </div>
                </article>
            Next
        </div>
    End If
</div>
