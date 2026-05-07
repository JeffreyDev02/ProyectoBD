@ModelType IEnumerable(Of MueblesOnline.ProductEditViewModel)
@Code
    ViewData("Title") = "Administración de productos"
End Code

<div class="card-surface">
    <h2 class="page-title">Administración de productos</h2>
    <p>
        <a class="btn btn-primary" href="@Url.Action("Create", "ProductsAdmin")">Nuevo producto</a>
    </p>
    @Using Html.BeginForm("Index", "ProductsAdmin", FormMethod.Get, New With {.class = "row g-2 mb-3"})
        @<div class="col-md-3"><input class="form-control" type="text" name="reference" value="@ViewBag.ReferenceFilter" placeholder="Referencia" /></div>
        @<div class="col-md-3"><input class="form-control" type="text" name="name" value="@ViewBag.NameFilter" placeholder="Nombre" /></div>
        @<div class="col-md-3"><input class="form-control" type="text" name="type" value="@ViewBag.TypeFilter" placeholder="Tipo" /></div>
        @<div class="col-md-3 d-flex gap-2">
            <button class="btn btn-outline-primary" type="submit">Buscar</button>
            <a class="btn btn-outline-secondary" href="@Url.Action("Index", "ProductsAdmin")">Limpiar</a>
        </div>
    End Using

    @If Model Is Nothing OrElse Not Model.Any() Then
        @<div class="alert alert-info">No se encontraron productos con los filtros aplicados.</div>
    Else
        @<table class="table table-striped">
            <thead>
                <tr>
                    <th>Referencia</th>
                    <th>Nombre</th>
                    <th>Tipo</th>
                    <th></th>
                </tr>
            </thead>
            <tbody>
                @For Each item In Model
                    @<tr>
                        <td><a href="@Url.Action("Details", "ProductsAdmin", New With {.id = item.ProductId})">@item.Reference</a></td>
                        <td>@item.Name</td>
                        <td>@item.TypeName</td>
                        <td>
                            <a class="btn btn-sm btn-outline-info" href="@Url.Action("Details", "ProductsAdmin", New With {.id = item.ProductId})">Ver</a>
                            <a class="btn btn-sm btn-outline-secondary" href="@Url.Action("Edit", "ProductsAdmin", New With {.id = item.ProductId})">Editar</a>
                            <a class="btn btn-sm btn-outline-primary" href="@Url.Action("Create", "Prices", New With {.productId = item.ProductId})">Registro precios</a>
                            <button type="button" class="btn btn-sm btn-outline-danger btn-delete-product" data-product-id="@item.ProductId" data-product-label="@Html.AttributeEncode(Trim(If(String.IsNullOrWhiteSpace(item.Reference), "", item.Reference & " — ") & If(item.Name, "")))">Eliminar</button>
                        </td>
                    </tr>
                Next
            </tbody>
        </table>
    End If
</div>

@Using Html.BeginForm("Delete", "ProductsAdmin", FormMethod.Post, New With {.id = "deleteProductForm", .style = "display:none"})
    @Html.AntiForgeryToken()
    @<input type="hidden" name="id" id="deleteProductId" value="" />
End Using

<div class="modal fade" id="deleteProductModal" tabindex="-1" aria-labelledby="deleteProductModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
            <div class="modal-header border-0 pb-0">
                <h5 class="modal-title" id="deleteProductModalLabel">Confirmar eliminación</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
            </div>
            <div class="modal-body pt-2" id="deleteProductModalBody"></div>
            <div class="modal-footer border-0 pt-0">
                <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                <button type="button" class="btn btn-danger" id="confirmDeleteProduct">Eliminar</button>
            </div>
        </div>
    </div>
</div>

@Section scripts
    <script type="text/javascript">
        (function () {
            var modalEl = document.getElementById('deleteProductModal');
            var form = document.getElementById('deleteProductForm');
            var idInput = document.getElementById('deleteProductId');
            var bodyEl = document.getElementById('deleteProductModalBody');
            if (!modalEl || !form || !idInput || !bodyEl || typeof bootstrap === 'undefined') return;
            var bsModal = bootstrap.Modal.getOrCreateInstance(modalEl);

            Array.prototype.forEach.call(document.querySelectorAll('.btn-delete-product'), function (btn) {
                btn.addEventListener('click', function () {
                    var id = btn.getAttribute('data-product-id');
                    var label = btn.getAttribute('data-product-label') || '';
                    idInput.value = id || '';
                    bodyEl.textContent = '¿Eliminar el producto ' + label + '? Esta acción no se puede deshacer.';
                    bsModal.show();
                });
            });

            document.getElementById('confirmDeleteProduct').addEventListener('click', function () {
                form.submit();
            });
        })();
    </script>
End Section
