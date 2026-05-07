@ModelType IList(Of MueblesOnline.CartItemViewModel)
@Code
    ViewData("Title") = "Carrito"
End Code

<h2>Carrito de compras</h2>

@If TempData("ErrorMessage") IsNot Nothing Then
    @<div class="alert alert-danger">@TempData("ErrorMessage")</div>
End If

@If Model Is Nothing OrElse Model.Count = 0 Then
    @<p>No hay productos en el carrito.</p>
Else
    @Code
        Dim cartTotal = Model.Sum(Function(i) i.Quantity * i.UnitPrice)
    End Code
    @<table class="table table-striped">
        <thead>
            <tr>
                <th>Referencia</th>
                <th>Nombre</th>
                <th>Cantidad</th>
                <th>Precio</th>
                <th>Total</th>
                <th></th>
            </tr>
        </thead>
        <tbody>
            @For Each item In Model
                @<tr>
                    <td>@item.Reference</td>
                    <td>@item.Name</td>
                    <td>@item.Quantity</td>
                    <td>@MoneyFormat.FormatUsd(item.UnitPrice)</td>
                    <td>@MoneyFormat.FormatUsd(item.Quantity * item.UnitPrice)</td>
                    <td>
                        @Using Html.BeginForm("Decrement", "Cart", FormMethod.Post, New With {.class = "d-inline-block me-1"})
                            @Html.AntiForgeryToken()
                            @<input type="hidden" name="productId" value="@item.ProductId" />
                            @<button class="btn btn-sm btn-outline-secondary" type="submit">-1</button>
                        End Using
                        @Using Html.BeginForm("Remove", "Cart", FormMethod.Post)
                            @Html.AntiForgeryToken()
                            @<input type="hidden" name="productId" value="@item.ProductId" />
                            @<button class="btn btn-sm btn-outline-danger" type="submit">Quitar</button>
                        End Using
                    </td>
                </tr>
            Next
        </tbody>
        <tfoot>
            <tr>
                <th colspan="4" class="text-end">Total compra</th>
                <th>@MoneyFormat.FormatUsd(cartTotal)</th>
                <th></th>
            </tr>
        </tfoot>
    </table>
    @<div class="d-flex gap-2">
        <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Catalog")">Continuar compra</a>
        <a class="btn btn-success" href="@Url.Action("Checkout", "Cart")">Efectuar compra</a>
    </div>
End If
