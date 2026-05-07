@ModelType IEnumerable(Of MueblesOnline.CategoryViewModel)
@Code
    ViewData("Title") = "Categorías de producto"
End Code

<div class="card-surface">
    <h2 class="page-title">Categorías de producto</h2>
    <p class="section-subtitle">Catálogo que alimenta el selector en Productos. Tipos de ejemplo: SALA, Exterior, etc.</p>
    <div class="d-flex justify-content-between align-items-center mb-3">
        <a class="btn btn-primary" href="@Url.Action("Create", "CategoriesAdmin")">Nueva categoría</a>
        @Using Html.BeginForm("Index", "CategoriesAdmin", FormMethod.Get, New With {.class = "d-flex gap-2"})
            @<input class="form-control" type="text" name="typePart" value="@ViewBag.TypeFilter" placeholder="Filtrar por tipo (parte del texto)" />
            @<button class="btn btn-outline-primary" type="submit">Filtrar</button>
            @<a class="btn btn-outline-secondary" href="@Url.Action("Index", "CategoriesAdmin")">Limpiar</a>
        End Using
    </div>

    @If Model Is Nothing OrElse Not Model.Any() Then
        @<div class="alert alert-info">No hay categorías registradas para el filtro actual.</div>
    Else
        @<table class="table table-striped">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Tipo</th>
                    <th>Nombre</th>
                    <th style="width:200px;">Acciones</th>
                </tr>
            </thead>
            <tbody>
                @For Each c In Model
                    @<tr>
                        <td>@c.CategoryId</td>
                        <td>@c.Tipo</td>
                        <td>@(If(String.IsNullOrWhiteSpace(c.Nombre), "-", c.Nombre))</td>
                        <td>
                            <a class="btn btn-sm btn-outline-primary" href="@Url.Action("Edit", "CategoriesAdmin", New With {.id = c.CategoryId})">Editar</a>
                            <button type="button" class="btn btn-sm btn-outline-danger btn-delete-category" data-category-id="@c.CategoryId" data-category-label="@Html.AttributeEncode(Trim((If(c.Tipo, ""))) & If(String.IsNullOrWhiteSpace(c.Nombre), "", " — " & c.Nombre))">Eliminar</button>
                        </td>
                    </tr>
                Next
            </tbody>
        </table>
    End If
</div>

@Using Html.BeginForm("Delete", "CategoriesAdmin", FormMethod.Post, New With {.id = "deleteCategoryForm", .style = "display:none"})
    @Html.AntiForgeryToken()
    @<input type="hidden" name="id" id="deleteCategoryId" value="" />
End Using

<div class="modal fade" id="deleteCategoryModal" tabindex="-1" aria-labelledby="deleteCategoryModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
            <div class="modal-header border-0 pb-0">
                <h5 class="modal-title" id="deleteCategoryModalLabel">Confirmar eliminación</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
            </div>
            <div class="modal-body pt-2" id="deleteCategoryModalBody"></div>
            <div class="modal-footer border-0 pt-0">
                <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                <button type="button" class="btn btn-danger" id="confirmDeleteCategory">Eliminar</button>
            </div>
        </div>
    </div>
</div>

@Section scripts
    <script type="text/javascript">
        (function () {
            var modalEl = document.getElementById('deleteCategoryModal');
            var form = document.getElementById('deleteCategoryForm');
            var idInput = document.getElementById('deleteCategoryId');
            var bodyEl = document.getElementById('deleteCategoryModalBody');
            if (!modalEl || !form || !idInput || !bodyEl || typeof bootstrap === 'undefined') return;
            var bsModal = bootstrap.Modal.getOrCreateInstance(modalEl);

            Array.prototype.forEach.call(document.querySelectorAll('.btn-delete-category'), function (btn) {
                btn.addEventListener('click', function () {
                    idInput.value = btn.getAttribute('data-category-id') || '';
                    var label = btn.getAttribute('data-category-label') || '';
                    bodyEl.textContent = '¿Eliminar la categoría ' + label + '? Si hay productos usando esta categoría, Oracle puede rechazar la eliminación. Esta acción no se puede deshacer.';
                    bsModal.show();
                });
            });

            document.getElementById('confirmDeleteCategory').addEventListener('click', function () {
                form.submit();
            });
        })();
    </script>
End Section
