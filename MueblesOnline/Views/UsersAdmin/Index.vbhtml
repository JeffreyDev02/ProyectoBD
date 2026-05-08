@ModelType IEnumerable(Of MueblesOnline.ClientViewModel)

@Imports Newtonsoft.Json

@Code

    ViewData("Title") = UiStrings.Text("UsersAdmin_PageTitle")

    Dim roleOptions = TryCast(ViewBag.RoleOptions, IEnumerable(Of SelectListItem))

    Dim roleNameById = TryCast(ViewBag.RoleNameById, Dictionary(Of Integer, String))

    If roleOptions Is Nothing Then

        roleOptions = New List(Of SelectListItem)()

    End If

    Dim deleteConfirmJson = JsonConvert.SerializeObject(UiStrings.Text("UsersAdmin_DeleteConfirm"))

End Code



<div class="card-surface">

    <h2 class="page-title">@UiStrings.Text("UsersAdmin_PageTitle")</h2>

    <p class="section-subtitle">@UiStrings.Text("UsersAdmin_Subtitle")</p>



    <p>

        <a class="btn btn-primary" href="@Url.Action("Create", "UsersAdmin")">@UiStrings.Text("UsersAdmin_New")</a>

    </p>



    @Using Html.BeginForm("Index", "UsersAdmin", FormMethod.Get, New With {.class = "row g-2 mb-3"})

        @<div class="col-md-2"><input class="form-control" type="text" name="document" value="@ViewBag.DocumentFilter" placeholder="@UiStrings.Text("UsersAdmin_PlaceholderDoc")" /></div>

        @<div class="col-md-3"><input class="form-control" type="text" name="name" value="@ViewBag.NameFilter" placeholder="@UiStrings.Text("Clients_PlaceholderName")" /></div>

        @<div class="col-md-3"><input class="form-control" type="text" name="email" value="@ViewBag.EmailFilter" placeholder="@UiStrings.Text("Clients_PlaceholderEmail")" /></div>

        @<div class="col-md-2">

            @Html.DropDownList("roleId", roleOptions, UiStrings.Text("UsersAdmin_PlaceholderRole"), New With {.class = "form-select"})

        </div>

        @<div class="col-md-2 d-flex gap-2">

            <button type="submit" class="btn btn-outline-primary">@UiStrings.Text("Clients_Search")</button>

            <a class="btn btn-outline-secondary" href="@Url.Action("Index", "UsersAdmin")">@UiStrings.Text("Clients_Clear")</a>

        </div>

    End Using



    @If Model Is Nothing OrElse Not Model.Any() Then

        @<div class="alert alert-info">@UiStrings.Text("UsersAdmin_NoResults")</div>

    Else

        @<table class="table table-striped">

            <thead>

                <tr>

                    <th>@UiStrings.Text("UsersAdmin_ColUser")</th>

                    <th>@UiStrings.Text("UsersAdmin_ColFullName")</th>

                    <th>@UiStrings.Text("Clients_ColDocument")</th>

                    <th>@UiStrings.Text("Clients_ColEmail")</th>

                    <th>@UiStrings.Text("UsersAdmin_ColRole")</th>

                    <th>@UiStrings.Text("UsersAdmin_ColType")</th>

                    <th>@UiStrings.Text("UsersAdmin_ColActive")</th>

                    <th></th>

                </tr>

            </thead>

            <tbody>

                @For Each item In Model

                    @<tr>

                        <td>@item.Login</td>

                        <td>@(item.FirstName & " " & item.LastName)</td>

                        <td>@item.DocumentNumber</td>

                        <td>@item.Email</td>

                        <td>@(If(roleNameById IsNot Nothing AndAlso roleNameById.ContainsKey(item.RoleId), roleNameById(item.RoleId), item.RoleId.ToString()))</td>

                        <td>@item.UserType</td>

                        <td>@(If(item.IsActive = 1, UiStrings.Text("Common_Yes"), UiStrings.Text("Common_No")))</td>

                        <td>

                            <a class="btn btn-sm btn-outline-secondary" href="@Url.Action("Edit", "UsersAdmin", New With {.id = item.UserId})">@UiStrings.Text("Clients_Edit")</a>

                            @Using Html.BeginForm("ToggleStatus", "UsersAdmin", FormMethod.Post, New With {.style = "display:inline-block"})

                                @Html.AntiForgeryToken()

                                @<input type="hidden" name="id" value="@item.UserId" />

                                @<input type="hidden" name="isActive" value="@item.IsActive" />

                                @<button type="submit" class="btn btn-sm @(If(item.IsActive = 1, "btn-outline-warning", "btn-outline-success"))">

                                    @(If(item.IsActive = 1, UiStrings.Text("UsersAdmin_Deactivate"), UiStrings.Text("UsersAdmin_Activate")))

                                </button>

                            End Using

                            @If item.RoleId = AppCatalogSettings.ClientRoleId Then

                                @Using Html.BeginForm("Delete", "UsersAdmin", FormMethod.Post, New With {.style = "display:inline-block"})

                                    @Html.AntiForgeryToken()

                                    @<input type="hidden" name="id" value="@item.UserId" />

                                    @<button type="submit" class="btn btn-sm btn-outline-danger btn-users-delete">@UiStrings.Text("Clients_Delete")</button>

                                End Using

                            End If

                        </td>

                    </tr>

                Next

            </tbody>

        </table>

    End If

</div>



@Section scripts

    <script type="text/javascript">

        (function () {

            var msg = @Html.Raw(deleteConfirmJson);

            Array.prototype.forEach.call(document.querySelectorAll('.btn-users-delete'), function (btn) {

                var form = btn.closest('form');

                if (!form) return;

                form.addEventListener('submit', function (e) {

                    if (!window.confirm(msg)) {

                        e.preventDefault();

                    }

                });

            });

        })();

    </script>

End Section

