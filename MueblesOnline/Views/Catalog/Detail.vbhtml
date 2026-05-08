@ModelType MueblesOnline.ProductDetailViewModel
@Imports System.Linq
@Code
    ViewData("Title") = UiStrings.Text("Detail_PageTitle")
    Dim hasCurrentPrice As Boolean = False
    If ViewBag.HasCurrentPrice IsNot Nothing Then
        Boolean.TryParse(ViewBag.HasCurrentPrice.ToString(), hasCurrentPrice)
    End If
    Dim isAvailableForPurchase As Boolean = False
    If ViewBag.IsAvailableForPurchase IsNot Nothing Then
        Boolean.TryParse(ViewBag.IsAvailableForPurchase.ToString(), isAvailableForPurchase)
    End If
    Dim isClientUser As Boolean = False
    If ViewBag.IsClientUser IsNot Nothing Then
        Boolean.TryParse(ViewBag.IsClientUser.ToString(), isClientUser)
    End If
    Dim recommendedRaw = TryCast(ViewBag.RecommendedProducts, IEnumerable(Of MueblesOnline.ProductSummaryViewModel))
    Dim recommended = If(recommendedRaw Is Nothing, New List(Of MueblesOnline.ProductSummaryViewModel)(), recommendedRaw.ToList())
    Dim hasRecommended As Boolean = recommended.Any()
    Dim isAuthenticated As Boolean = False
    If ViewBag.IsAuthenticated IsNot Nothing Then
        Boolean.TryParse(ViewBag.IsAuthenticated.ToString(), isAuthenticated)
    End If
    Dim showLoginModal As Boolean = False
    If ViewBag.ShowLoginModal IsNot Nothing Then
        Boolean.TryParse(ViewBag.ShowLoginModal.ToString(), showLoginModal)
    End If
    Dim disabledTitle = UiStrings.Text("Detail_AddToCartDisabledTitle")
End Code

<div class="card-surface">
    <div class="row g-4">
        <div class="col-md-6">
            <img class="catalog-product-hero" src="@Url.Action("Image", "Catalog", New With {.id = Model.ProductId})" alt="@Model.Name" />
        </div>
        <div class="col-md-6">
            <h2 class="page-title">@Model.Name</h2>
            <p class="product-meta">@UiStrings.Text("Detail_Reference") @Model.Reference</p>
            <p><strong>@UiStrings.Text("Detail_LabelType")</strong> @Model.Type</p>
            <p><strong>@UiStrings.Text("Detail_LabelMaterial")</strong> @(If(String.IsNullOrWhiteSpace(Model.Material), UiStrings.Text("Catalog_NotAvailable"), Model.Material))</p>
            <p><strong>@UiStrings.Text("Detail_LabelDescription")</strong> @Model.Description</p>
            <p><strong>@UiStrings.Text("Detail_LabelPrice")</strong> @(If(hasCurrentPrice, MoneyFormat.FormatUsd(Model.UnitPrice), UiStrings.Text("Detail_NoCurrentPrice")))</p>
            <p><strong>@UiStrings.Text("Detail_LabelStock")</strong> @Model.Stock</p>
            <p><strong>@UiStrings.Text("Detail_LabelDimensions")</strong> @MoneyFormat.FormatDimension(Model.HeightCm) × @MoneyFormat.FormatDimension(Model.WidthCm) × @MoneyFormat.FormatDimension(Model.DepthCm)</p>
            <p><strong>@UiStrings.Text("Detail_LabelWeight")</strong> @MoneyFormat.FormatDimension(Model.WeightGrams)</p>

            @Using Html.BeginForm("Add", "Cart", FormMethod.Post, New With {.id = "addToCartForm", .data_authenticated = If(isAuthenticated, "1", "0")})
                @Html.AntiForgeryToken()
                @<input type="hidden" name="productId" value="@Model.ProductId" />
                @<div class="row g-2">
                    <div class="col-md-3">
                        <input type="number" class="form-control" name="quantity" min="1" value="1" />
                    </div>
                    <div class="col-md-5">
                        @If isAvailableForPurchase Then
                            @<button type="submit" class="btn btn-success">@UiStrings.Text("Detail_AddToCart")</button>
                        Else
                            @<button type="submit" class="btn btn-success" disabled="disabled" title="@disabledTitle">@UiStrings.Text("Detail_AddToCart")</button>
                        End If
                    </div>
                </div>
            End Using
            @If Not isAvailableForPurchase Then
                If isClientUser Then
                    @<small class="text-muted d-block mt-2">@UiStrings.Text("Detail_UnavailableClient")</small>
                ElseIf Not hasCurrentPrice Then
                    @<small class="text-muted d-block mt-2">@UiStrings.Text("Detail_RegisterPriceHint")</small>
                Else
                    @<small class="text-muted d-block mt-2">@UiStrings.Text("Detail_UnavailableClient")</small>
                End If
            End If
            <div class="mt-3">
                <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Catalog")">@UiStrings.Text("Detail_Back")</a>
            </div>
        </div>
    </div>

    @If hasRecommended Then
        @<div class="mt-4">
            <h4 class="page-title mb-3">@UiStrings.Text("Detail_RecommendedTitle")</h4>
            <div class="catalog-grid">
                @For Each item In recommended
                    @<article class="product-card">
                        <img class="product-card-image" src="@Url.Action("Image", "Catalog", New With {.id = item.ProductId})" alt="@item.Name" />
                        <div class="product-card-body">
                            <div class="product-meta">@UiStrings.Text("Catalog_ProductRefPrefix"): @item.Reference</div>
                            <h5>@item.Name</h5>
                            <div class="product-meta">@UiStrings.Text("Catalog_TypeLabel"): @item.Type | @UiStrings.Text("Catalog_MaterialLabel"): @(If(String.IsNullOrWhiteSpace(item.Material), UiStrings.Text("Catalog_NotAvailable"), item.Material))</div>
                            <div class="d-flex justify-content-between align-items-center mt-2">
                                <strong>@MoneyFormat.FormatUsd(item.UnitPrice)</strong>
                                <span class="product-meta">@UiStrings.Text("Catalog_StockLabel"): @item.Stock</span>
                            </div>
                            <a class="btn btn-sm btn-outline-primary mt-2" href="@Url.Action("Detail", "Catalog", New With {.id = item.ProductId})">@UiStrings.Text("Catalog_ViewDetail")</a>
                        </div>
                    </article>
                Next
            </div>
        </div>
    End If
</div>

<div class="modal fade" id="loginRequiredModal" tabindex="-1" aria-labelledby="loginRequiredModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
            <div class="modal-header border-0 pb-0">
                <h5 class="modal-title" id="loginRequiredModalLabel">@UiStrings.Text("Detail_LoginModalTitle")</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="@UiStrings.ModalCloseAria"></button>
            </div>
            <div class="modal-body pt-2">
                @UiStrings.Text("Msg_LoginToContinueShopping")
            </div>
            <div class="modal-footer border-0 pt-0">
                <button type="button" class="btn btn-outline-secondary" id="loginRequiredModalCloseBtn" data-bs-dismiss="modal">@UiStrings.Text("Btn_Close")</button>
                <a class="btn btn-outline-primary" href="@Url.Action("Register", "Account", New With {.returnUrl = Request.RawUrl})">@UiStrings.Text("Login_RegisterLink")</a>
                <a class="btn btn-primary" href="@Url.Action("Login", "Account", New With {.returnUrl = Request.RawUrl})">@UiStrings.Text("Login_Heading")</a>
            </div>
        </div>
    </div>
</div>

<script type="text/javascript">
    (function () {
        var modalEl = document.getElementById('loginRequiredModal');
        var form = document.getElementById('addToCartForm');
        var closeBtn = document.getElementById('loginRequiredModalCloseBtn');
        var closeIconBtn = modalEl ? modalEl.querySelector('.btn-close') : null;
        if (!modalEl || !form) return;

        var isAuthenticated = form.getAttribute('data-authenticated') === '1';
        var hasBootstrapModal = (typeof bootstrap !== 'undefined' && bootstrap.Modal);
        var bsModal = hasBootstrapModal ? bootstrap.Modal.getOrCreateInstance(modalEl) : null;

        function showModal() {
            if (bsModal) {
                bsModal.show();
                return;
            }
            modalEl.style.display = 'block';
            modalEl.classList.add('show');
            modalEl.removeAttribute('aria-hidden');
            document.body.classList.add('modal-open');
        }

        function hideModal() {
            if (bsModal) {
                bsModal.hide();
                return;
            }
            modalEl.style.display = 'none';
            modalEl.classList.remove('show');
            modalEl.setAttribute('aria-hidden', 'true');
            document.body.classList.remove('modal-open');
        }

        if (!isAuthenticated) {
            form.addEventListener('submit', function (ev) {
                ev.preventDefault();
                showModal();
            });
        }

        if (closeBtn) closeBtn.addEventListener('click', hideModal);
        if (closeIconBtn) closeIconBtn.addEventListener('click', hideModal);
        modalEl.addEventListener('click', function (ev) {
            if (ev.target === modalEl) hideModal();
        });

        var showFromServer = @(If(showLoginModal, "true", "false"));
        if (showFromServer) {
            showModal();
        }
    })();
</script>
