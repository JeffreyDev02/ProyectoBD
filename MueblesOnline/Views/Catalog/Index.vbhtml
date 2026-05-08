@ModelType IEnumerable(Of MueblesOnline.ProductSummaryViewModel)
@Code
    ViewData("Title") = UiStrings.Text("Catalog_PageTitle")
    Dim noPrice = TryCast(ViewBag.ProductsWithoutCurrentPrice, HashSet(Of Integer))
    Dim phRef = UiStrings.Text("Catalog_PlaceholderReference")
    Dim phName = UiStrings.Text("Catalog_PlaceholderName")
    Dim phType = UiStrings.Text("Catalog_PlaceholderType")
    Dim phMat = UiStrings.Text("Catalog_PlaceholderMaterial")
End Code

<div class="card-surface">
    <h2 class="page-title">@UiStrings.Text("Catalog_Heading")</h2>
    <p class="section-subtitle">@UiStrings.Text("Catalog_Subtitle")</p>

    @Using Html.BeginForm("Index", "Catalog", FormMethod.Get, New With {.class = "row g-2 mb-3"})
        @<div class="col-md-3">
            <input type="text" name="reference" class="form-control" placeholder="@phRef" value="@ViewBag.ReferenceFilter" />
        </div>
        @<div class="col-md-3">
            <input type="text" name="name" class="form-control" placeholder="@phName" value="@ViewBag.NameFilter" />
        </div>
        @<div class="col-md-3">
            <input type="text" name="type" class="form-control" placeholder="@phType" value="@ViewBag.TypeFilter" />
        </div>
        @<div class="col-md-3">
            <input type="text" name="material" class="form-control" placeholder="@phMat" value="@ViewBag.MaterialFilter" />
        </div>
        @<div class="col-md-3 d-flex gap-2">
            <button class="btn btn-primary" type="submit">@UiStrings.Text("Catalog_Search")</button>
            <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Catalog")">@UiStrings.Text("Catalog_Clear")</a>
        </div>
    End Using

    @If Model Is Nothing OrElse Not Model.Any() Then
        @<div class="alert alert-info">@UiStrings.Text("Catalog_NoResults")</div>
    Else
        @<div class="catalog-grid">
            @For Each item In Model
                @<article class="product-card">
                    <img class="product-card-image" src="@Url.Action("Image", "Catalog", New With {.id = item.ProductId})" alt="@item.Name" />
                    <div class="product-card-body">
                        <div class="product-meta">@UiStrings.Text("Catalog_ProductRefPrefix"): @item.Reference</div>
                        <h5>@item.Name</h5>
                        <div class="product-meta">@UiStrings.Text("Catalog_TypeLabel"): @item.Type | @UiStrings.Text("Catalog_MaterialLabel"): @(If(String.IsNullOrWhiteSpace(item.Material), UiStrings.Text("Catalog_NotAvailable"), item.Material))</div>
                        <div class="product-meta">@UiStrings.Text("Catalog_ColorLabel"): @(If(String.IsNullOrWhiteSpace(item.Color), UiStrings.Text("Catalog_NotAvailable"), item.Color))</div>
                        <div class="d-flex justify-content-between align-items-center mt-2">
                            @If noPrice IsNot Nothing AndAlso noPrice.Contains(item.ProductId) Then
                                @<strong class="text-muted">@UiStrings.Text("Catalog_NotAvailable")</strong>
                            Else
                                @<strong>@MoneyFormat.FormatUsd(item.UnitPrice)</strong>
                            End If
                            <span class="product-meta">@UiStrings.Text("Catalog_StockLabel"): @item.Stock</span>
                        </div>
                        <a class="btn btn-sm btn-outline-primary mt-2" href="@Url.Action("Detail", "Catalog", New With {.id = item.ProductId})">@UiStrings.Text("Catalog_ViewDetail")</a>
                    </div>
                </article>
            Next
        </div>
    End If
</div>
