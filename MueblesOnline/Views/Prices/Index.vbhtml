@ModelType IEnumerable(Of MueblesOnline.PriceRecordViewModel)
@Code
    ViewData("Title") = "Registro de precios"
End Code

<div class="card-surface">
    <h2 class="page-title">Registro de precios</h2>
    <p class="section-subtitle">Pantalla adicional para administrar vigencias de precio y existencias por mueble.</p>
    <div class="alert alert-secondary">
        Usa <strong>Nuevo precio</strong> para manejar histórico de vigencias, o <strong>Precio/Stock</strong> desde productos para actualización rápida.
    </div>
    <div class="d-flex justify-content-between align-items-center mb-3">
        <a class="btn btn-primary" href="@Url.Action("Create", "Prices")">Nuevo precio</a>
        @Using Html.BeginForm("Index", "Prices", FormMethod.Get, New With {.class = "d-flex gap-2"})
            @<input class="form-control" type="number" name="productId" value="@ViewBag.ProductIdFilter" placeholder="Producto ID" />
            @<button class="btn btn-outline-primary" type="submit">Filtrar</button>
            @<a class="btn btn-outline-secondary" href="@Url.Action("Index", "Prices")">Limpiar</a>
        End Using
    </div>
    @If Model Is Nothing OrElse Not Model.Any() Then
        @<div class="alert alert-info">No hay registros de precios para el filtro actual.</div>
    Else
        @<table class="table table-striped">
            <thead>
                <tr>
                    <th>Precio ID</th>
                    <th>Producto ID</th>
                    <th>Valor</th>
                    <th>Fecha inicio</th>
                    <th>Fecha fin</th>
                    <th>Activo</th>
                    <th></th>
                </tr>
            </thead>
            <tbody>
                @For Each p In Model
                    @<tr>
                        <td>@p.PriceId</td>
                        <td>@p.ProductId</td>
                        <td>@MoneyFormat.FormatUsd(If(p.Value.HasValue, p.Value.Value, 0D))</td>
                        <td>@p.StartDate.ToString("yyyy-MM-dd")</td>
                        <td>@(If(p.EndDate.HasValue, p.EndDate.Value.ToString("yyyy-MM-dd"), "-"))</td>
                        <td>@(If(p.Active = 1, "Sí", "No"))</td>
                        <td class="text-end">
                            <a class="btn btn-sm btn-outline-secondary" href="@Url.Action("Edit", "Prices", New With {.priceId = p.PriceId})">Editar</a>
                            <button type="button"
                                    class="btn btn-sm btn-outline-danger btn-delete-price"
                                    data-price-id="@p.PriceId"
                                    data-product-id="@p.ProductId"
                                    data-price-label="@String.Format("#{0} / producto {1}", p.PriceId, p.ProductId)">Eliminar</button>
                        </td>
                    </tr>
                Next
            </tbody>
        </table>
    End If
</div>

@Using Html.BeginForm("Delete", "Prices", FormMethod.Post, New With {.id = "deletePriceForm", .style = "display:none"})
    @Html.AntiForgeryToken()
    @<input type="hidden" name="priceId" id="deletePriceId" value="" />
    @<input type="hidden" name="productId" id="deletePriceProductId" value="" />
End Using

<div class="modal fade" id="deletePriceModal" tabindex="-1" aria-labelledby="deletePriceModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
            <div class="modal-header border-0 pb-0">
                <h5 class="modal-title" id="deletePriceModalLabel">Confirmar eliminación</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
            </div>
            <div class="modal-body pt-2" id="deletePriceModalBody"></div>
            <div class="modal-footer border-0 pt-0">
                <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                <button type="button" class="btn btn-danger" id="confirmDeletePrice">Eliminar</button>
            </div>
        </div>
    </div>
</div>

@Section scripts
    <script type="text/javascript">
        (function () {
            var modalEl = document.getElementById('deletePriceModal');
            var form = document.getElementById('deletePriceForm');
            var idInput = document.getElementById('deletePriceId');
            var productIdInput = document.getElementById('deletePriceProductId');
            var bodyEl = document.getElementById('deletePriceModalBody');
            var confirmBtn = document.getElementById('confirmDeletePrice');
            if (!modalEl || !form || !idInput || !productIdInput || !bodyEl || !confirmBtn || typeof bootstrap === 'undefined') return;
            var bsModal = bootstrap.Modal.getOrCreateInstance(modalEl);

            Array.prototype.forEach.call(document.querySelectorAll('.btn-delete-price'), function (btn) {
                btn.addEventListener('click', function () {
                    idInput.value = btn.getAttribute('data-price-id') || '';
                    productIdInput.value = btn.getAttribute('data-product-id') || '';
                    var label = btn.getAttribute('data-price-label') || '';
                    bodyEl.textContent = '¿Eliminar el registro de precio ' + label + '? Esta acción no se puede deshacer.';
                    bsModal.show();
                });
            });

            confirmBtn.addEventListener('click', function () {
                form.submit();
            });
        })();
    </script>
End Section
