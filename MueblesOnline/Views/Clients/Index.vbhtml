@ModelType IEnumerable(Of MueblesOnline.ClientViewModel)
@Code
    ViewData("Title") = "Administración de clientes"
End Code

<div class="card-surface">
    <h2 class="page-title">Administración de clientes</h2>
    <p class="section-subtitle">Registro, búsqueda, actualización y eliminación de clientes.</p>

    <p>
        <a class="btn btn-primary" href="@Url.Action("Create", "Clients")">Nuevo cliente</a>
    </p>

    @Using Html.BeginForm("Index", "Clients", FormMethod.Get, New With {.class = "row g-2 mb-3"})
        @<div class="col-md-3"><input class="form-control" type="text" name="document" value="@ViewBag.DocumentFilter" placeholder="No. documento (parte)" inputmode="numeric" autocomplete="off" /></div>
        @<div class="col-md-3"><input class="form-control" type="text" name="name" value="@ViewBag.NameFilter" placeholder="Nombre" /></div>
        @<div class="col-md-3"><input class="form-control" type="text" name="email" value="@ViewBag.EmailFilter" placeholder="Correo" /></div>
        @<div class="col-md-3 d-flex gap-2">
            <button type="submit" class="btn btn-outline-primary">Buscar</button>
            <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Clients")">Limpiar</a>
        </div>
    End Using

    @If Model Is Nothing OrElse Not Model.Any() Then
        @<div class="alert alert-info">No se encontraron clientes con los filtros aplicados.</div>
    Else
        @* Columnas según PDF: número de documento, nombre, email; acciones para consultar/editar/eliminar. *@
        @<table class="table table-striped">
            <thead>
                <tr>
                    <th>No. documento</th>
                    <th>Nombre</th>
                    <th>Email</th>
                    <th></th>
                </tr>
            </thead>
            <tbody>
                @For Each item In Model
                    @<tr>
                        <td>@item.DocumentNumber</td>
                        <td>@(item.FirstName & " " & item.LastName)</td>
                        <td>@item.Email</td>
                        <td>
                            <a class="btn btn-sm btn-outline-primary" href="@Url.Action("Details", "Clients", New With {.id = item.UserId})">Ver</a>
                            <a class="btn btn-sm btn-outline-secondary" href="@Url.Action("Edit", "Clients", New With {.id = item.UserId})">Editar</a>
                            <button type="button" class="btn btn-sm btn-outline-danger btn-delete-client" data-user-id="@item.UserId" data-client-label="@Html.AttributeEncode(Trim(item.FirstName & " " & item.LastName))">Eliminar</button>
                        </td>
                    </tr>
                Next
            </tbody>
        </table>
    End If
</div>

@Using Html.BeginForm("Delete", "Clients", FormMethod.Post, New With {.id = "deleteClientForm", .style = "display:none"})
    @Html.AntiForgeryToken()
    @<input type="hidden" name="id" id="deleteClientUserId" value="" />
End Using

<div class="modal fade" id="deleteClientModal" tabindex="-1" aria-labelledby="deleteClientModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
            <div class="modal-header border-0 pb-0">
                <h5 class="modal-title" id="deleteClientModalLabel">Confirmar eliminación</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
            </div>
            <div class="modal-body pt-2" id="deleteClientModalBody"></div>
            <div class="modal-footer border-0 pt-0">
                <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                <button type="button" class="btn btn-danger" id="confirmDeleteClient">Eliminar</button>
            </div>
        </div>
    </div>
</div>

@Section scripts
    <script type="text/javascript">
        (function () {
            var modalEl = document.getElementById('deleteClientModal');
            var form = document.getElementById('deleteClientForm');
            var userIdInput = document.getElementById('deleteClientUserId');
            var bodyEl = document.getElementById('deleteClientModalBody');
            if (!modalEl || !form || !userIdInput || !bodyEl || typeof bootstrap === 'undefined') return;
            var bsModal = bootstrap.Modal.getOrCreateInstance(modalEl);

            Array.prototype.forEach.call(document.querySelectorAll('.btn-delete-client'), function (btn) {
                btn.addEventListener('click', function () {
                    var id = btn.getAttribute('data-user-id');
                    var label = btn.getAttribute('data-client-label') || '';
                    userIdInput.value = id || '';
                    bodyEl.textContent = '¿Eliminar a ' + label + '? Esta acción no se puede deshacer.';
                    bsModal.show();
                });
            });

            document.getElementById('confirmDeleteClient').addEventListener('click', function () {
                form.submit();
            });
        })();
    </script>
End Section
