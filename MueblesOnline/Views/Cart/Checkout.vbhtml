@ModelType Global.MueblesOnline.CheckoutConfirmViewModel
@Code
    ViewData("Title") = UiStrings.Text("Checkout_PageTitle")
    Dim phCardHolder = UiStrings.Text("Checkout_CardHolderPlaceholder")
    Dim total = If(Model Is Nothing OrElse Model.Items Is Nothing, 0D, Model.Items.Sum(Function(i) i.UnitPrice * i.Quantity))
    Dim methods = If(Model Is Nothing OrElse Model.PaymentMethods Is Nothing, Enumerable.Empty(Of Global.MueblesOnline.CheckoutPaymentViewModel)(), Model.PaymentMethods)
    Dim items = If(Model Is Nothing OrElse Model.Items Is Nothing, Enumerable.Empty(Of Global.MueblesOnline.CartItemViewModel)(), Model.Items)
End Code

<div class="card-surface">
    <h2 class="page-title">@UiStrings.Text("Checkout_Heading")</h2>
    <p class="section-subtitle">@UiStrings.Text("Checkout_Subtitle")</p>

<table class="table table-bordered">
    <thead>
        <tr>
            <th>@UiStrings.Text("Checkout_ColProduct")</th>
            <th>@UiStrings.Text("Checkout_ColQty")</th>
            <th>@UiStrings.Text("Checkout_ColPrice")</th>
            <th>@UiStrings.Text("Checkout_ColLineTotal")</th>
        </tr>
    </thead>
    <tbody>
        @For Each item In items
            @<tr>
                <td>@item.Name</td>
                <td>@item.Quantity</td>
                <td>@MoneyFormat.FormatUsd(item.UnitPrice)</td>
                <td>@MoneyFormat.FormatUsd(item.UnitPrice * item.Quantity)</td>
            </tr>
        Next
    </tbody>
    <tfoot>
        <tr>
            <th colspan="3">@UiStrings.Text("Checkout_GrandTotal")</th>
            <th>@MoneyFormat.FormatUsd(total)</th>
        </tr>
    </tfoot>
</table>

@If Not items.Any() Then
    @<div class="alert alert-warning">@UiStrings.Text("Checkout_EmptyWarning")</div>
    @<a class="btn btn-outline-secondary" href="@Url.Action("Index", "Catalog")">@UiStrings.Text("Checkout_GoCatalog")</a>
Else
@Using Html.BeginForm("CheckoutConfirm", "Cart", FormMethod.Post, New With {.id = "checkoutForm"})
    @Html.AntiForgeryToken()
    @Html.ValidationSummary(False, "", New With {.class = "alert alert-danger"})
    @<div class="row g-3">
        <div class="col-md-6">
            <label class="form-label" for="PaymentMethodId">@UiStrings.Text("Checkout_PaymentMethod")</label>
            <select class="form-select" id="PaymentMethodId" name="PaymentMethodId" required>
                @For Each method In methods
                    @<option value="@method.PaymentMethodId" data-method-name="@method.PaymentMethodName.ToLowerInvariant()" @(If(method.PaymentMethodId = Model.PaymentMethodId, "selected=""selected""", ""))>@method.PaymentMethodName</option>
                Next
            </select>
        </div>
        <div class="col-md-6">
            <label class="form-label">@UiStrings.Text("Checkout_DescriptionLabel")</label>
            <input class="form-control" value="@UiStrings.Text("Checkout_DescriptionHint")" disabled="disabled" />
        </div>
    </div>
    @<div id="cardFields" class="row g-3 mt-1">
        <div class="col-md-6">
            <label class="form-label" for="CardHolderName">@UiStrings.Text("Checkout_CardHolder")</label>
            <input class="form-control" id="CardHolderName" name="CardHolderName" maxlength="80" value="@Model.CardHolderName" placeholder="@phCardHolder" />
        </div>
        <div class="col-md-6">
            <label class="form-label" for="CardNumber">@UiStrings.Text("Checkout_CardNumber")</label>
            <input class="form-control" id="CardNumber" name="CardNumber" maxlength="19" value="@Model.CardNumber" placeholder="#### #### #### ####" inputmode="numeric" />
        </div>
        <div class="col-md-3">
            <label class="form-label" for="CardExpiry">@UiStrings.Text("Checkout_CardExpiry")</label>
            <input class="form-control" id="CardExpiry" name="CardExpiry" maxlength="5" value="@Model.CardExpiry" placeholder="MM/AA" inputmode="numeric" />
        </div>
        <div class="col-md-3">
            <label class="form-label" for="CardCvv">@UiStrings.Text("Checkout_Cvv")</label>
            <input class="form-control" id="CardCvv" name="CardCvv" maxlength="4" value="@Model.CardCvv" placeholder="***" inputmode="numeric" />
        </div>
        <div class="col-md-6 d-flex align-items-end">
            <small class="text-muted">@UiStrings.Text("Checkout_SimulatedNote")</small>
        </div>
    </div>
    @<div class="d-flex gap-2 mt-4">
        <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Cart")">@UiStrings.Text("Checkout_BackCart")</a>
        <button class="btn btn-primary" type="submit">@UiStrings.Text("Checkout_PaySimulated")</button>
    </div>
End Using
End If

</div>

@Section scripts
    <script type="text/javascript">
        (function () {
            var paymentSelect = document.getElementById("PaymentMethodId");
            var cardFields = document.getElementById("cardFields");
            var cardNumber = document.getElementById("CardNumber");
            var cardExpiry = document.getElementById("CardExpiry");
            var cardCvv = document.getElementById("CardCvv");

            function requiresCardData() {
                if (!paymentSelect) return false;
                var selected = paymentSelect.options[paymentSelect.selectedIndex];
                var methodName = (selected && selected.getAttribute("data-method-name") || "").toLowerCase();
                return methodName.indexOf("tarjeta") >= 0 || methodName.indexOf("card") >= 0;
            }

            function updateCardFields() {
                var active = requiresCardData();
                if (cardFields) {
                    cardFields.style.display = active ? "flex" : "none";
                }
                [cardNumber, cardExpiry, cardCvv, document.getElementById("CardHolderName")].forEach(function (el) {
                    if (!el) return;
                    if (active) {
                        el.setAttribute("required", "required");
                    } else {
                        el.removeAttribute("required");
                    }
                });
            }

            function digitsOnly(value) { return (value || "").replace(/\D/g, ""); }

            if (cardNumber) {
                cardNumber.addEventListener("input", function () {
                    var digits = digitsOnly(cardNumber.value).substring(0, 16);
                    cardNumber.value = digits.replace(/(\d{4})(?=\d)/g, "$1 ");
                });
            }

            if (cardExpiry) {
                cardExpiry.addEventListener("input", function () {
                    var digits = digitsOnly(cardExpiry.value).substring(0, 4);
                    if (digits.length >= 3) {
                        cardExpiry.value = digits.substring(0, 2) + "/" + digits.substring(2);
                    } else {
                        cardExpiry.value = digits;
                    }
                });
            }

            if (cardCvv) {
                cardCvv.addEventListener("input", function () {
                    cardCvv.value = digitsOnly(cardCvv.value).substring(0, 4);
                });
            }

            if (paymentSelect) {
                paymentSelect.addEventListener("change", updateCardFields);
            }
            updateCardFields();
        })();
    </script>
End Section
