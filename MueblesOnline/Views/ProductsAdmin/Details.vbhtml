@ModelType MueblesOnline.ProductEditViewModel
@Code
    ViewData("Title") = UiStrings.Text("ProdDetail_PageTitle")
    Dim typeLabel = If(String.IsNullOrWhiteSpace(Model.TypeName), UiStrings.Text("ProdDetail_NotDefined"), Model.TypeName)
    Dim registeredPrice = TryCast(ViewBag.CurrentRegisteredPrice, String)
    Dim hasPrice = Not String.IsNullOrWhiteSpace(registeredPrice)
    Dim hasStock = Model.Stock.HasValue
    Dim photoAlt = UiStrings.TextFormat("ProdDetail_PhotoAlt", If(Model.Name, ""))
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">@UiStrings.Text("ProdDetail_PageTitle")</h2>
    <p class="section-subtitle">@UiStrings.Text("ProdDetail_Subtitle")</p>

    <div class="row g-4">
        <div class="col-lg-4">
            @If Model.HasPhoto Then
                @<div class="product-detail-photo-card">
                    <label class="form-label d-block">@UiStrings.Text("ProdDetail_LabelPhoto")</label>
                    <img class="product-detail-photo"
                         src="@Url.Action("Image", "Catalog", New With {.id = Model.ProductId})"
                         alt="@photoAlt" />
                </div>
            Else
                @<div class="product-detail-photo-card product-detail-photo-empty">
                    <p class="text-muted mb-0">@UiStrings.Text("ProdDetail_NoPhotoRegistered")</p>
                </div>
            End If
        </div>
        <div class="col-lg-8">
            <div class="row g-3 crud-form">
                <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ProdForm_SectionId")</h5></div>
                <div class="col-md-4"><label class="form-label">@UiStrings.Text("ProdDetail_LabelReference")</label><div class="form-control readonly-chip">@Model.Reference</div></div>
                <div class="col-md-8"><label class="form-label">@UiStrings.Text("ProdDetail_LabelName")</label><div class="form-control readonly-chip">@Model.Name</div></div>
                <div class="col-md-6"><label class="form-label">@UiStrings.Text("ProdDetail_LabelTypeCategory")</label><div class="form-control readonly-chip">@typeLabel</div></div>
                <div class="col-md-6"><label class="form-label">@UiStrings.Text("ProdDetail_LabelMaterial")</label><div class="form-control readonly-chip">@Model.ProductMaterial</div></div>
                <div class="col-md-4"><label class="form-label">@UiStrings.Text("ProdDetail_LabelColor")</label><div class="form-control readonly-chip">@(If(String.IsNullOrWhiteSpace(Model.Color), UiStrings.Text("ClientDetail_EmptyDash"), Model.Color))</div></div>

                <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ProdDetail_SectionPriceStock")</h5></div>
                <div class="col-md-6">
                    <label class="form-label">@UiStrings.Text("ProdDetail_LabelCurrentPrice")</label>
                    <div class="form-control readonly-chip">@(If(hasPrice, registeredPrice, UiStrings.Text("ClientDetail_EmptyDash")))</div>
                    @If Not hasPrice AndAlso hasStock Then
                        @<small class="text-muted d-block mt-1">@UiStrings.Text("ProdDetail_HintMissingPrice")</small>
                    End If
                </div>
                <div class="col-md-6">
                    <label class="form-label">@UiStrings.Text("ProdDetail_LabelCurrentStock")</label>
                    <div class="form-control readonly-chip">@(If(hasStock, Model.Stock.Value.ToString(), UiStrings.Text("ClientDetail_EmptyDash")))</div>
                    @If hasPrice AndAlso Not hasStock Then
                        @<small class="text-muted d-block mt-1">@UiStrings.Text("ProdDetail_HintMissingStock")</small>
                    End If
                </div>
                @If Not hasPrice AndAlso Not hasStock Then
                    @<div class="col-12">
                        <small class="text-muted d-block">@UiStrings.Text("ProdDetail_HintMissingBoth")</small>
                    </div>
                End If

                <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ProdDetail_SectionDimensions")</h5></div>
                <div class="col-md-4"><label class="form-label">@UiStrings.Text("ProdDetail_LabelHeightCm")</label><div class="form-control readonly-chip">@MoneyFormat.FormatDimension(Model.HeightCm)</div></div>
                <div class="col-md-4"><label class="form-label">@UiStrings.Text("ProdDetail_LabelWidthCm")</label><div class="form-control readonly-chip">@MoneyFormat.FormatDimension(Model.WidthCm)</div></div>
                <div class="col-md-4"><label class="form-label">@UiStrings.Text("ProdDetail_LabelDepthCm")</label><div class="form-control readonly-chip">@MoneyFormat.FormatDimension(Model.DepthCm)</div></div>
                <div class="col-md-4"><label class="form-label">@UiStrings.Text("ProdDetail_LabelWeightG")</label><div class="form-control readonly-chip">@MoneyFormat.FormatDimension(Model.WeightGrams)</div></div>

                <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ProdDetail_SectionDescription")</h5></div>
                <div class="col-12"><div class="form-control readonly-chip align-items-start">@(If(String.IsNullOrWhiteSpace(Model.Description), UiStrings.Text("ClientDetail_EmptyDash"), Model.Description))</div></div>

                <div class="col-12 pt-2">
                    <a class="btn btn-outline-secondary" href="@Url.Action("Index", "ProductsAdmin")">@UiStrings.Text("ProdDetail_BtnBack")</a>
                    <a class="btn btn-primary" href="@Url.Action("Edit", "ProductsAdmin", New With {.id = Model.ProductId})">@UiStrings.Text("ProdDetail_BtnEditProduct")</a>
                    <a class="btn btn-outline-primary" href="@Url.Action("Create", "Prices", New With {.productId = Model.ProductId})">@UiStrings.Text("ProdAdmin_RegistroPrecios")</a>
                </div>
            </div>
        </div>
    </div>
</div>
