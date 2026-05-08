@ModelType IEnumerable(Of MueblesOnline.CategoryViewModel)
@Imports Newtonsoft.Json
@Code
    ViewData("Title") = UiStrings.Text("CatAdmin_PageTitle")
    Dim deleteFmt = UiStrings.Text("Admin_DeleteCategoryJs")
End Code

<div class="card-surface">
    <h2 class="page-title">@UiStrings.Text("CatAdmin_PageTitle")</h2>
    <p class="section-subtitle">@UiStrings.Text("CatAdmin_Subtitle")</p>
    <div class="d-flex justify-content-between align-items-center mb-3">
        <a class="btn btn-primary" href="@Url.Action("Create", "CategoriesAdmin")">@UiStrings.Text("CatAdmin_New")</a>
        @Using Html.BeginForm("Index", "CategoriesAdmin", FormMethod.Get, New With {.class = "d-flex gap-2"})
            @<input class="form-control" type="text" name="typePart" value="@ViewBag.TypeFilter" placeholder="@UiStrings.Text("CatAdmin_PlaceholderFilter")" />
            @<button class="btn btn-outline-primary" type="submit">@UiStrings.Text("CatAdmin_Filter")</button>
            @<a class="btn btn-outline-secondary" href="@Url.Action("Index", "CategoriesAdmin")">@UiStrings.Text("Clients_Clear")</a>
        End Using
    </div>

    @If Model Is Nothing OrElse Not Model.Any() Then
        @<div class="alert alert-info">@UiStrings.Text("CatAdmin_NoResults")</div>
    Else
        @<table class="table table-striped">
            <thead>
                <tr>
                    <th>@UiStrings.Text("CatAdmin_ColId")</th>
                    <th>@UiStrings.Text("ProdAdmin_ColType")</th>
                    <th>@UiStrings.Text("CatAdmin_ColName")</th>
                    <th style="width:200px;">@UiStrings.Text("CatAdmin_ColActions")</th>
                </tr>
            </thead>
            <tbody>
                @For Each c In Model
                    @<tr>
                        <td>@c.CategoryId</td>
                        <td>@c.Tipo</td>
                        <td>@(If(String.IsNullOrWhiteSpace(c.Nombre), "-", c.Nombre))</td>
                        <td>
                            <a class="btn btn-sm btn-outline-primary" href="@Url.Action("Edit", "CategoriesAdmin", New With {.id = c.CategoryId})">@UiStrings.Text("Clients_Edit")</a>
                            <button type="button" class="btn btn-sm btn-outline-danger btn-delete-category" data-category-id="@c.CategoryId" data-category-label="@Html.AttributeEncode(Trim((If(c.Tipo, ""))) & If(String.IsNullOrWhiteSpace(c.Nombre), "", " — " & c.Nombre))">@UiStrings.Text("Clients_Delete")</button>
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
                <h5 class="modal-title" id="deleteCategoryModalLabel">@UiStrings.Text("Clients_ModalDeleteTitle")</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="@UiStrings.ModalCloseAria"></button>
            </div>
            <div class="modal-body pt-2" id="deleteCategoryModalBody"></div>
            <div class="modal-footer border-0 pt-0">
                <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">@UiStrings.Text("Btn_Cancel")</button>
                <button type="button" class="btn btn-danger" id="confirmDeleteCategory">@UiStrings.Text("Btn_Delete")</button>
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
            var deleteFmt = @Html.Raw(JsonConvert.SerializeObject(deleteFmt));
            if (!modalEl || !form || !idInput || !bodyEl || typeof bootstrap === 'undefined') return;
            var bsModal = bootstrap.Modal.getOrCreateInstance(modalEl);

            Array.prototype.forEach.call(document.querySelectorAll('.btn-delete-category'), function (btn) {
                btn.addEventListener('click', function () {
                    idInput.value = btn.getAttribute('data-category-id') || '';
                    var label = btn.getAttribute('data-category-label') || '';
                    bodyEl.textContent = deleteFmt.replace('{0}', label);
                    bsModal.show();
                });
            });

            document.getElementById('confirmDeleteCategory').addEventListener('click', function () {
                form.submit();
            });
        })();
    </script>
End Section
