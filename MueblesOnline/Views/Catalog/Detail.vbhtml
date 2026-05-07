@ModelType MueblesOnline.ProductDetailViewModel
@Code
    ViewData("Title") = "Detalle de Mueble"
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
    Dim recommended = TryCast(ViewBag.RecommendedProducts, IEnumerable(Of MueblesOnline.ProductSummaryViewModel))
    Dim hasRecommended As Boolean = (recommended IsNot Nothing AndAlso recommended.GetEnumerator().MoveNext())
    Dim isAuthenticated As Boolean = False
    If ViewBag.IsAuthenticated IsNot Nothing Then
        Boolean.TryParse(ViewBag.IsAuthenticated.ToString(), isAuthenticated)
    End If
    Dim showLoginModal As Boolean = False
    If ViewBag.ShowLoginModal IsNot Nothing Then
        Boolean.TryParse(ViewBag.ShowLoginModal.ToString(), showLoginModal)
    End If
End Code

<div class="card-surface">
    <div class="row g-4">
        <div class="col-md-6">
            <img class="catalog-product-hero" src="@Url.Action("Image", "Catalog", New With {.id = Model.ProductId})" alt="@Model.Name" />
        </div>
        <div class="col-md-6">
            <h2 class="page-title">@Model.Name</h2>
            <p class="product-meta">Referencia: @Model.Reference</p>
            <p><strong>Tipo:</strong> @Model.Type</p>
            <p><strong>Material:</strong> @(If(String.IsNullOrWhiteSpace(Model.Material), "N/A", Model.Material))</p>
            <p><strong>Descripción:</strong> @Model.Description</p>
            <p><strong>Precio:</strong> @(If(hasCurrentPrice, MoneyFormat.FormatUsd(Model.UnitPrice), "Sin precio vigente"))</p>
            <p><strong>Stock:</strong> @Model.Stock</p>
            <p><strong>Dimensiones (cm):</strong> @MoneyFormat.FormatDimension(Model.HeightCm) × @MoneyFormat.FormatDimension(Model.WidthCm) × @MoneyFormat.FormatDimension(Model.DepthCm)</p>
            <p><strong>Peso (g):</strong> @MoneyFormat.FormatDimension(Model.WeightGrams)</p>

            @Using Html.BeginForm("Add", "Cart", FormMethod.Post, New With {.id = "addToCartForm", .data_authenticated = If(isAuthenticated, "1", "0")})
                @Html.AntiForgeryToken()
                @<input type="hidden" name="productId" value="@Model.ProductId" />
                @<div class="row g-2">
                    <div class="col-md-3">
                        <input type="number" class="form-control" name="quantity" min="1" value="1" />
                    </div>
                    <div class="col-md-5">
                        <button type="submit" class="btn btn-success" @(If(isAvailableForPurchase, "", "disabled=""disabled"" title=""Producto no disponible/sin stock."""))>Agregar al carrito</button>
                    </div>
                </div>
            End Using
            @If Not isAvailableForPurchase Then
                If isClientUser Then
                    @<small class="text-muted d-block mt-2">Producto no disponible/sin stock</small>
                ElseIf Not hasCurrentPrice Then
                    @<small class="text-muted d-block mt-2">Para comprar este producto, registra un precio vigente en Registro precios.</small>
                Else
                    @<small class="text-muted d-block mt-2">Producto no disponible/sin stock</small>
                End If
            End If
            <div class="mt-3">
                <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Catalog")">Atrás</a>
            </div>
        </div>
    </div>

    @If hasRecommended Then
        @<div class="mt-4">
            <h4 class="page-title mb-3">También te puede interesar</h4>
            <div class="catalog-grid">
                @For Each item In recommended
                    @<article class="product-card">
                        <img class="product-card-image" src="@Url.Action("Image", "Catalog", New With {.id = item.ProductId})" alt="@item.Name" />
                        <div class="product-card-body">
                            <div class="product-meta">Ref: @item.Reference</div>
                            <h5>@item.Name</h5>
                            <div class="product-meta">Tipo: @item.Type | Material: @(If(String.IsNullOrWhiteSpace(item.Material), "N/A", item.Material))</div>
                            <div class="d-flex justify-content-between align-items-center mt-2">
                                <strong>@MoneyFormat.FormatUsd(item.UnitPrice)</strong>
                                <span class="product-meta">Stock: @item.Stock</span>
                            </div>
                            <a class="btn btn-sm btn-outline-primary mt-2" href="@Url.Action("Detail", "Catalog", New With {.id = item.ProductId})">Ver detalle</a>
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
                <h5 class="modal-title" id="loginRequiredModalLabel">Inicia sesión para continuar</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
            </div>
            <div class="modal-body pt-2">
                Inicia sesión para seguir comprando. ¿No tienes cuenta? ¡Regístrate!
            </div>
            <div class="modal-footer border-0 pt-0">
                <button type="button" class="btn btn-outline-secondary" id="loginRequiredModalCloseBtn" data-bs-dismiss="modal">Cerrar</button>
                <a class="btn btn-outline-primary" href="@Url.Action("Register", "Account", New With {.returnUrl = Request.RawUrl})">Regístrate</a>
                <a class="btn btn-primary" href="@Url.Action("Login", "Account", New With {.returnUrl = Request.RawUrl})">Iniciar sesión</a>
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
