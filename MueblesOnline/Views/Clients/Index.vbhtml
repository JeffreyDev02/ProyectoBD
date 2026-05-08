@ModelType IEnumerable(Of MueblesOnline.ClientViewModel)
@Imports Newtonsoft.Json
@Code
    ViewData("Title") = UiStrings.Text("Clients_PageTitle")
    Dim phDoc = UiStrings.Text("Clients_PlaceholderDoc")
    Dim phName = UiStrings.Text("Clients_PlaceholderName")
    Dim phEmail = UiStrings.Text("Clients_PlaceholderEmail")
    Dim deleteConfirmFmt = UiStrings.Text("Clients_DeleteConfirmJs")
End Code

<div class="card-surface">
    <h2 class="page-title">@UiStrings.Text("Clients_Heading")</h2>
    <p class="section-subtitle">@UiStrings.Text("Clients_Subtitle")</p>

    <p>
        <a class="btn btn-primary" href="@Url.Action("Create", "Clients")">@UiStrings.Text("Clients_New")</a>
    </p>

    @Using Html.BeginForm("Index", "Clients", FormMethod.Get, New With {.class = "row g-2 mb-3"})
        @<div class="col-md-3"><input class="form-control" type="text" name="document" value="@ViewBag.DocumentFilter" placeholder="@phDoc" inputmode="numeric" autocomplete="off" /></div>
        @<div class="col-md-3"><input class="form-control" type="text" name="name" value="@ViewBag.NameFilter" placeholder="@phName" /></div>
        @<div class="col-md-3"><input class="form-control" type="text" name="email" value="@ViewBag.EmailFilter" placeholder="@phEmail" /></div>
        @<div class="col-md-3 d-flex gap-2">
            <button type="submit" class="btn btn-outline-primary">@UiStrings.Text("Clients_Search")</button>
            <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Clients")">@UiStrings.Text("Clients_Clear")</a>
        </div>
    End Using

    @If Model Is Nothing OrElse Not Model.Any() Then
        @<div class="alert alert-info">@UiStrings.Text("Clients_NoResults")</div>
    Else
        @* Columnas según PDF: número de documento, nombre, email; acciones para consultar/editar/eliminar. *@
        @<table class="table table-striped">
            <thead>
                <tr>
                    <th>@UiStrings.Text("Clients_ColDocument")</th>
                    <th>@UiStrings.Text("Clients_ColName")</th>
                    <th>@UiStrings.Text("Clients_ColEmail")</th>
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
                            <a class="btn btn-sm btn-outline-primary" href="@Url.Action("Details", "Clients", New With {.id = item.UserId})">@UiStrings.Text("Clients_View")</a>
                            <a class="btn btn-sm btn-outline-secondary" href="@Url.Action("Edit", "Clients", New With {.id = item.UserId})">@UiStrings.Text("Clients_Edit")</a>
                            <button type="button" class="btn btn-sm btn-outline-danger btn-delete-client" data-user-id="@item.UserId" data-client-label="@Html.AttributeEncode(Trim(item.FirstName & " " & item.LastName))">@UiStrings.Text("Clients_Delete")</button>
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
                <h5 class="modal-title" id="deleteClientModalLabel">@UiStrings.Text("Clients_ModalDeleteTitle")</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="@UiStrings.ModalCloseAria"></button>
            </div>
            <div class="modal-body pt-2" id="deleteClientModalBody"></div>
            <div class="modal-footer border-0 pt-0">
                <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">@UiStrings.Text("Btn_Cancel")</button>
                <button type="button" class="btn btn-danger" id="confirmDeleteClient">@UiStrings.Text("Btn_Delete")</button>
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
            var deleteFmt = @Html.Raw(JsonConvert.SerializeObject(deleteConfirmFmt));
            if (!modalEl || !form || !userIdInput || !bodyEl || typeof bootstrap === 'undefined') return;
            var bsModal = bootstrap.Modal.getOrCreateInstance(modalEl);

            Array.prototype.forEach.call(document.querySelectorAll('.btn-delete-client'), function (btn) {
                btn.addEventListener('click', function () {
                    var id = btn.getAttribute('data-user-id');
                    var label = btn.getAttribute('data-client-label') || '';
                    userIdInput.value = id || '';
                    bodyEl.textContent = deleteFmt.replace('{0}', label);
                    bsModal.show();
                });
            });

            document.getElementById('confirmDeleteClient').addEventListener('click', function () {
                form.submit();
            });
        })();
    </script>
End Section
