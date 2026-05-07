@ModelType IEnumerable(Of MueblesOnline.ProfessionViewModel)
@Code
    ViewData("Title") = "Profesiones"
End Code

<div class="card-surface">
    <h2 class="page-title">Catálogo de profesiones</h2>
    <p class="section-subtitle">Administra las profesiones para que aparezcan como opción en el alta/edición de clientes.</p>
    <div class="d-flex justify-content-between align-items-center mb-3">
        <a class="btn btn-primary" href="@Url.Action("Create", "ProfessionsAdmin")">Nueva profesión</a>
        @Using Html.BeginForm("Index", "ProfessionsAdmin", FormMethod.Get, New With {.class = "d-flex gap-2"})
            @<input class="form-control" type="text" name="name" value="@ViewBag.NameFilter" placeholder="Filtrar por nombre" />
            @<button class="btn btn-outline-primary" type="submit">Filtrar</button>
            @<a class="btn btn-outline-secondary" href="@Url.Action("Index", "ProfessionsAdmin")">Limpiar</a>
        End Using
    </div>

    @If Model Is Nothing OrElse Not Model.Any() Then
        @<div class="alert alert-info">No hay profesiones registradas para el filtro actual.</div>
    Else
        @<table class="table table-striped">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Nombre</th>
                    <th>Especialidad</th>
                    <th>Descripción</th>
                    <th style="width:180px;">Acciones</th>
                </tr>
            </thead>
            <tbody>
                @For Each p In Model
                    @<tr>
                        <td>@p.ProfessionId</td>
                        <td>@p.Name</td>
                        <td>@(If(String.IsNullOrWhiteSpace(p.Specialty), "-", p.Specialty))</td>
                        <td>@(If(String.IsNullOrWhiteSpace(p.Description), "-", p.Description))</td>
                        <td>
                            <a class="btn btn-sm btn-outline-primary" href="@Url.Action("Edit", "ProfessionsAdmin", New With {.id = p.ProfessionId})">Editar</a>
                            <button type="button" class="btn btn-sm btn-outline-danger btn-delete-profession" data-profession-id="@p.ProfessionId" data-profession-label="@Html.AttributeEncode(p.Name)">Eliminar</button>
                        </td>
                    </tr>
                Next
            </tbody>
        </table>
    End If
</div>

@Using Html.BeginForm("Delete", "ProfessionsAdmin", FormMethod.Post, New With {.id = "deleteProfessionForm", .style = "display:none"})
    @Html.AntiForgeryToken()
    @<input type="hidden" name="id" id="deleteProfessionId" value="" />
End Using

<div class="modal fade" id="deleteProfessionModal" tabindex="-1" aria-labelledby="deleteProfessionModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
            <div class="modal-header border-0 pb-0">
                <h5 class="modal-title" id="deleteProfessionModalLabel">Confirmar eliminación</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
            </div>
            <div class="modal-body pt-2" id="deleteProfessionModalBody"></div>
            <div class="modal-footer border-0 pt-0">
                <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                <button type="button" class="btn btn-danger" id="confirmDeleteProfession">Eliminar</button>
            </div>
        </div>
    </div>
</div>

@Section scripts
    <script type="text/javascript">
        (function () {
            var modalEl = document.getElementById('deleteProfessionModal');
            var form = document.getElementById('deleteProfessionForm');
            var idInput = document.getElementById('deleteProfessionId');
            var bodyEl = document.getElementById('deleteProfessionModalBody');
            if (!modalEl || !form || !idInput || !bodyEl || typeof bootstrap === 'undefined') return;
            var bsModal = bootstrap.Modal.getOrCreateInstance(modalEl);

            Array.prototype.forEach.call(document.querySelectorAll('.btn-delete-profession'), function (btn) {
                btn.addEventListener('click', function () {
                    var id = btn.getAttribute('data-profession-id');
                    var label = btn.getAttribute('data-profession-label') || '';
                    idInput.value = id || '';
                    bodyEl.textContent = '¿Eliminar la profesión ' + label + '? Esta acción no se puede deshacer.';
                    bsModal.show();
                });
            });

            document.getElementById('confirmDeleteProfession').addEventListener('click', function () {
                form.submit();
            });
        })();
    </script>
End Section
