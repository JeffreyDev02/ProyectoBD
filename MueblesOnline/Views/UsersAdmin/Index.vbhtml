@ModelType IEnumerable(Of MueblesOnline.ClientViewModel)
@Code
    ViewData("Title") = "Administración de usuarios"
    Dim roleOptions = TryCast(ViewBag.RoleOptions, IEnumerable(Of SelectListItem))
    Dim roleNameById = TryCast(ViewBag.RoleNameById, Dictionary(Of Integer, String))
    If roleOptions Is Nothing Then
        roleOptions = New List(Of SelectListItem)()
    End If
End Code

<div class="card-surface">
    <h2 class="page-title">Administración de usuarios</h2>
    <p class="section-subtitle">Gestión de cuentas del sistema y asignación de roles.</p>

    <p>
        <a class="btn btn-primary" href="@Url.Action("Create", "UsersAdmin")">Nuevo usuario</a>
    </p>

    @Using Html.BeginForm("Index", "UsersAdmin", FormMethod.Get, New With {.class = "row g-2 mb-3"})
        @<div class="col-md-2"><input class="form-control" type="text" name="document" value="@ViewBag.DocumentFilter" placeholder="Documento" /></div>
        @<div class="col-md-3"><input class="form-control" type="text" name="name" value="@ViewBag.NameFilter" placeholder="Nombre" /></div>
        @<div class="col-md-3"><input class="form-control" type="text" name="email" value="@ViewBag.EmailFilter" placeholder="Correo" /></div>
        @<div class="col-md-2">
            @Html.DropDownList("roleId", roleOptions, "Rol", New With {.class = "form-select"})
        </div>
        @<div class="col-md-2 d-flex gap-2">
            <button type="submit" class="btn btn-outline-primary">Buscar</button>
            <a class="btn btn-outline-secondary" href="@Url.Action("Index", "UsersAdmin")">Limpiar</a>
        </div>
    End Using

    @If Model Is Nothing OrElse Not Model.Any() Then
        @<div class="alert alert-info">No se encontraron usuarios.</div>
    Else
        @<table class="table table-striped">
            <thead>
                <tr>
                    <th>Usuario</th>
                    <th>Nombre</th>
                    <th>Documento</th>
                    <th>Email</th>
                    <th>Rol</th>
                    <th>Tipo</th>
                    <th>Activo</th>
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
                        <td>@(If(item.IsActive = 1, "Sí", "No"))</td>
                        <td>
                            <a class="btn btn-sm btn-outline-secondary" href="@Url.Action("Edit", "UsersAdmin", New With {.id = item.UserId})">Editar</a>
                            @Using Html.BeginForm("ToggleStatus", "UsersAdmin", FormMethod.Post, New With {.style = "display:inline-block"})
                                @Html.AntiForgeryToken()
                                @<input type="hidden" name="id" value="@item.UserId" />
                                @<input type="hidden" name="isActive" value="@item.IsActive" />
                                @<button type="submit" class="btn btn-sm @(If(item.IsActive = 1, "btn-outline-warning", "btn-outline-success"))">
                                    @(If(item.IsActive = 1, "Inactivar", "Activar"))
                                </button>
                            End Using
                            @If item.RoleId = AppCatalogSettings.ClientRoleId Then
                                @Using Html.BeginForm("Delete", "UsersAdmin", FormMethod.Post, New With {.style = "display:inline-block", .onsubmit = "return confirm('¿Seguro que deseas eliminar este usuario?');"})
                                    @Html.AntiForgeryToken()
                                    @<input type="hidden" name="id" value="@item.UserId" />
                                    @<button type="submit" class="btn btn-sm btn-outline-danger">Eliminar</button>
                                End Using
                            End If
                        </td>
                    </tr>
                Next
            </tbody>
        </table>
    End If
</div>
