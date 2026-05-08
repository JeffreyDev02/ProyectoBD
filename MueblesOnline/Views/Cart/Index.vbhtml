@ModelType IList(Of MueblesOnline.CartItemViewModel)
@Code
    ViewData("Title") = UiStrings.Text("Cart_PageTitle")
End Code

<h2>@UiStrings.Text("Cart_Heading")</h2>

@If TempData("ErrorMessage") IsNot Nothing Then
    @<div class="alert alert-danger">@TempData("ErrorMessage")</div>
End If

@If Model Is Nothing OrElse Model.Count = 0 Then
    @<p>@UiStrings.Text("Cart_Empty")</p>
Else
    @Code
        Dim cartTotal = Model.Sum(Function(i) i.Quantity * i.UnitPrice)
    End Code
    @<table class="table table-striped">
        <thead>
            <tr>
                <th>@UiStrings.Text("Cart_ColReference")</th>
                <th>@UiStrings.Text("Cart_ColName")</th>
                <th>@UiStrings.Text("Cart_ColQty")</th>
                <th>@UiStrings.Text("Cart_ColPrice")</th>
                <th>@UiStrings.Text("Cart_ColTotal")</th>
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
                            @<button class="btn btn-sm btn-outline-danger" type="submit">@UiStrings.Text("Cart_Remove")</button>
                        End Using
                    </td>
                </tr>
            Next
        </tbody>
        <tfoot>
            <tr>
                <th colspan="4" class="text-end">@UiStrings.Text("Cart_FooterTotal")</th>
                <th>@MoneyFormat.FormatUsd(cartTotal)</th>
                <th></th>
            </tr>
        </tfoot>
    </table>
    @<div class="d-flex gap-2">
        <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Catalog")">@UiStrings.Text("Cart_ContinueShopping")</a>
        <a class="btn btn-success" href="@Url.Action("Checkout", "Cart")">@UiStrings.Text("Cart_Checkout")</a>
    </div>
End If
