@ModelType MueblesOnline.PriceRecordViewModel
@Code
    ViewData("Title") = UiStrings.Text("PriceAdmin_New")
    Dim productOptions = TryCast(ViewBag.ProductOptions, IEnumerable(Of SelectListItem))
    If productOptions Is Nothing Then
        productOptions = New List(Of SelectListItem)()
    End If
    Dim activeOptions As New List(Of SelectListItem)()
    activeOptions.Add(New SelectListItem With {.Text = UiStrings.Text("Common_Yes"), .Value = "1", .Selected = (Model.Active = 1)})
    activeOptions.Add(New SelectListItem With {.Text = UiStrings.Text("Common_No"), .Value = "0", .Selected = (Model.Active = 0)})
End Code

<div class="card-surface">
    <h2 class="page-title">@UiStrings.Text("PriceAdmin_New")</h2>
    <p class="section-subtitle">@UiStrings.Text("PriceCreate_Subtitle")</p>
    @Using Html.BeginForm("Create", "Prices", FormMethod.Post)
        @Html.AntiForgeryToken()
        @Html.ValidationSummary(False, UiStrings.Text("Register_ValidationSummaryPrefix"), New With {.class = "alert alert-danger"})
        @<div class="row g-3 crud-form">
            <div class="col-md-6">
                <label class="form-label">@UiStrings.Text("Price_LabelProduct")</label>
                @Html.DropDownListFor(Function(m) m.ProductId, productOptions, UiStrings.Text("Price_SelectProduct"), New With {.class = "form-select"})
            </div>
            <div class="col-md-3">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Value)) *</label>
                <div class="input-group">
                    <span class="input-group-text">$</span>
                    @Html.TextBoxFor(Function(m) m.Value, New With {.class = "form-control js-decimal-price", .id = "priceRecordValue", .type = "text", .inputmode = "decimal", .placeholder = "0.00", .autocomplete = "off"})
                </div>
                @Html.ValidationMessageFor(Function(m) m.Value, "", New With {.class = "text-danger"})
                <div class="form-text text-muted small">@UiStrings.Text("Price_DecimalHelp")</div>
            </div>
            <div class="col-md-3">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Stock)) *</label>
                @Html.TextBoxFor(Function(m) m.Stock, New With {.class = "form-control", .type = "number", .min = "0", .step = "1"})
                @Html.ValidationMessageFor(Function(m) m.Stock, "", New With {.class = "text-danger"})
                <div class="form-text text-muted small">@UiStrings.Text("Price_StockIntegerHelp")</div>
            </div>
            <div class="col-md-3"><label class="form-label">@UiStrings.Text("Price_LabelStartShort")</label>@Html.TextBoxFor(Function(m) m.StartDate, "{0:yyyy-MM-dd}", New With {.class = "form-control", .type = "date"})</div>
            <div class="col-md-3"><label class="form-label">@UiStrings.Text("Price_LabelEndShort")</label>@Html.TextBoxFor(Function(m) m.EndDate, "{0:yyyy-MM-dd}", New With {.class = "form-control", .type = "date"})</div>
            <div class="col-md-3">
                <label class="form-label">@UiStrings.Text("Price_LabelActive")</label>
                @Html.DropDownListFor(Function(m) m.Active, activeOptions, New With {.class = "form-select"})
                <div class="form-text text-muted small">@UiStrings.Text("Price_ActiveHelp")</div>
            </div>
            <div class="col-12 pt-2">
                <button class="btn btn-primary" type="submit">@UiStrings.Text("Btn_Save")</button>
                <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Prices")">@UiStrings.Text("Btn_Cancel")</a>
            </div>
        </div>
    End Using
</div>
<script type="text/javascript">
    (function () {
        function filterDecimalDigitsDot(s) {
            var out = '';
            var dot = false;
            var str = String(s || '');
            for (var i = 0; i < str.length; i++) {
                var c = str.charAt(i);
                if (c >= '0' && c <= '9') out += c;
                else if (c === '.' && !dot) { out += '.'; dot = true; }
            }
            return out;
        }
        function wireDecimalPrice(el) {
            if (!el) return;
            function normalize(s) { return (s || '').replace(/,/g, '').trim(); }
            function pretty(s) {
                var raw = filterDecimalDigitsDot(normalize(s));
                if (raw === '' || raw === '.') return s;
                var num = parseFloat(raw);
                if (isNaN(num)) return s;
                return num.toFixed(2);
            }
            el.addEventListener('input', function () {
                var f = filterDecimalDigitsDot(normalize(el.value));
                if (f !== el.value) el.value = f;
            });
            el.addEventListener('keydown', function (ev) {
                if (ev.ctrlKey || ev.metaKey || ev.altKey) return;
                if (ev.key.length === 1 && !/[0-9.]/.test(ev.key)) ev.preventDefault();
            });
            el.addEventListener('blur', function () { if (normalize(el.value).length) el.value = pretty(el.value); });
            el.addEventListener('focus', function () { el.value = normalize(el.value); });
            if (el.form) el.form.addEventListener('submit', function () { el.value = normalize(el.value); });
            function initDisplay() {
                var t = normalize(el.value);
                if (t.length) el.value = pretty(el.value);
            }
            if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', initDisplay);
            else initDisplay();
        }
        wireDecimalPrice(document.getElementById('priceRecordValue'));
    })();
</script>
