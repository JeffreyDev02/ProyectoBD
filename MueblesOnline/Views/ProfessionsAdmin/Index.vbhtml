@ModelType IEnumerable(Of MueblesOnline.ProfessionViewModel)
@Imports Newtonsoft.Json
@Code
    ViewData("Title") = UiStrings.Text("ProfAdmin_PageTitle")
    Dim deleteFmt = UiStrings.Text("Admin_DeleteProfessionJs")
End Code

<div class="card-surface">
    <h2 class="page-title">@UiStrings.Text("ProfAdmin_Heading")</h2>
    <p class="section-subtitle">@UiStrings.Text("ProfAdmin_Subtitle")</p>
    <div class="d-flex justify-content-between align-items-center mb-3">
        <a class="btn btn-primary" href="@Url.Action("Create", "ProfessionsAdmin")">@UiStrings.Text("ProfAdmin_New")</a>
        @Using Html.BeginForm("Index", "ProfessionsAdmin", FormMethod.Get, New With {.class = "d-flex gap-2"})
            @<input class="form-control" type="text" name="name" value="@ViewBag.NameFilter" placeholder="@UiStrings.Text("ProfAdmin_PlaceholderName")" />
            @<button class="btn btn-outline-primary" type="submit">@UiStrings.Text("CatAdmin_Filter")</button>
            @<a class="btn btn-outline-secondary" href="@Url.Action("Index", "ProfessionsAdmin")">@UiStrings.Text("Clients_Clear")</a>
        End Using
    </div>

    @If Model Is Nothing OrElse Not Model.Any() Then
        @<div class="alert alert-info">@UiStrings.Text("ProfAdmin_NoResults")</div>
    Else
        @<table class="table table-striped">
            <thead>
                <tr>
                    <th>@UiStrings.Text("ProfAdmin_ColId")</th>
                    <th>@UiStrings.Text("ProfAdmin_ColName")</th>
                    <th>@UiStrings.Text("ProfAdmin_ColSpecialty")</th>
                    <th>@UiStrings.Text("ProfAdmin_ColDescription")</th>
                    <th style="width:180px;">@UiStrings.Text("CatAdmin_ColActions")</th>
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
                            <a class="btn btn-sm btn-outline-primary" href="@Url.Action("Edit", "ProfessionsAdmin", New With {.id = p.ProfessionId})">@UiStrings.Text("Clients_Edit")</a>
                            <button type="button" class="btn btn-sm btn-outline-danger btn-delete-profession" data-profession-id="@p.ProfessionId" data-profession-label="@Html.AttributeEncode(p.Name)">@UiStrings.Text("Clients_Delete")</button>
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
                <h5 class="modal-title" id="deleteProfessionModalLabel">@UiStrings.Text("Clients_ModalDeleteTitle")</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="@UiStrings.ModalCloseAria"></button>
            </div>
            <div class="modal-body pt-2" id="deleteProfessionModalBody"></div>
            <div class="modal-footer border-0 pt-0">
                <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">@UiStrings.Text("Btn_Cancel")</button>
                <button type="button" class="btn btn-danger" id="confirmDeleteProfession">@UiStrings.Text("Btn_Delete")</button>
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
            var deleteFmt = @Html.Raw(JsonConvert.SerializeObject(deleteFmt));
            if (!modalEl || !form || !idInput || !bodyEl || typeof bootstrap === 'undefined') return;
            var bsModal = bootstrap.Modal.getOrCreateInstance(modalEl);

            Array.prototype.forEach.call(document.querySelectorAll('.btn-delete-profession'), function (btn) {
                btn.addEventListener('click', function () {
                    var id = btn.getAttribute('data-profession-id');
                    var label = btn.getAttribute('data-profession-label') || '';
                    idInput.value = id || '';
                    bodyEl.textContent = deleteFmt.replace('{0}', label);
                    bsModal.show();
                });
            });

            document.getElementById('confirmDeleteProfession').addEventListener('click', function () {
                form.submit();
            });
        })();
    </script>
End Section
