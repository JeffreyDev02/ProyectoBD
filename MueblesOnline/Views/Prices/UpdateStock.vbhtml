@ModelType MueblesOnline.ProductEditViewModel
@Code
    ViewData("Title") = UiStrings.Text("PriceUpdate_PageTitle")
    Dim categoryOpts As IEnumerable(Of SelectListItem) = TryCast(ViewBag.CategoryOptions, IEnumerable(Of SelectListItem))
    If categoryOpts Is Nothing Then
        Dim list As New List(Of SelectListItem)()
        list.Add(New SelectListItem With {.Text = UiStrings.Text("ProdForm_SelectCategory"), .Value = "", .Selected = True})
        categoryOpts = list
    End If
End Code

<div class="card-surface edit-shell">
    <h2 class="page-title">@UiStrings.Text("PriceUpdate_Heading")</h2>
    <p class="section-subtitle">@UiStrings.Text("PriceUpdate_Subtitle")</p>
    @Using Html.BeginForm("UpdateStock", "Prices", FormMethod.Post)
        @Html.AntiForgeryToken()
        @Html.ValidationSummary(False, UiStrings.Text("Register_ValidationSummaryPrefix"), New With {.class = "alert alert-danger"})
        @Html.HiddenFor(Function(m) m.ProductId)
        @<div class="row g-3 crud-form">
            <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("PriceUpdate_SectionMain")</h5></div>
            <div class="col-md-6">
                @Html.HiddenFor(Function(m) m.Name)
                <label class="form-label">@UiStrings.Text("ProdDetail_LabelName")</label>
                <div class="form-control readonly-chip">@Model.Name</div>
            </div>
            <div class="col-md-3">
                @Html.HiddenFor(Function(m) m.Reference)
                <label class="form-label">@UiStrings.Text("ProdDetail_LabelReference")</label>
                <div class="form-control readonly-chip">@Model.Reference</div>
            </div>
            <div class="col-md-3">
                <label class="form-label">@UiStrings.Text("ProdForm_LabelCategoryStar")</label>
                @Html.DropDownListFor(Function(m) m.CategoryId, New SelectList(categoryOpts, "Value", "Text", Model.CategoryId), New With {.class = "form-select"})
                @Html.ValidationMessageFor(Function(m) m.CategoryId, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-3">
                <label class="form-label">@UiStrings.Text("Price_LabelPriceStar")</label>
                <div class="input-group">
                    <span class="input-group-text">$</span>
                    @Html.TextBoxFor(Function(m) m.UnitPrice, New With {.class = "form-control js-decimal-price", .id = "priceUpdateStockUnit", .type = "text", .inputmode = "decimal", .autocomplete = "off"})
                </div>
                @Html.ValidationMessageFor(Function(m) m.UnitPrice, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-2">
                <label class="form-label">@UiStrings.Text("Price_LabelStockStar")</label>
                @Html.TextBoxFor(Function(m) m.Stock, New With {.class = "form-control", .type = "number", .min = "0", .step = "1"})
                @Html.ValidationMessageFor(Function(m) m.Stock, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-3">
                <label class="form-label" for="productMaterial">@(Html.DisplayNameFor(Function(m) m.ProductMaterial))</label>
                <input type="text" class="form-control" id="productMaterial" name="ProductMaterial" value="@Server.HtmlEncode(If(Model.ProductMaterial Is Nothing, "", Model.ProductMaterial))" autocomplete="off" />
                @If ViewData.ModelState.ContainsKey("ProductMaterial") Then
                    @For Each e In ViewData.ModelState("ProductMaterial").Errors
                        @If Not String.IsNullOrWhiteSpace(e.ErrorMessage) Then
                            @<span class="text-danger d-block small">@e.ErrorMessage</span>
                        End If
                    Next
                End If
                @If ViewData.ModelState.ContainsKey("Material") Then
                    @For Each e In ViewData.ModelState("Material").Errors
                        @If Not String.IsNullOrWhiteSpace(e.ErrorMessage) Then
                            @<span class="text-danger d-block small">@e.ErrorMessage</span>
                        End If
                    Next
                End If
            </div>

            <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("PriceUpdate_SectionDescDims")</h5></div>
            <div class="col-md-12">
                <label class="form-label">@UiStrings.Text("Price_LabelDescription")</label>
                @Html.TextAreaFor(Function(m) m.Description, New With {.class = "form-control", .rows = "2"})
            </div>
            <div class="col-md-2">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.HeightCm)) *</label>
                @Html.TextBoxFor(Function(m) m.HeightCm, New With {.class = "form-control", .type = "number", .min = "0", .step = "any"})
                @Html.ValidationMessageFor(Function(m) m.HeightCm, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-2">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.WidthCm)) *</label>
                @Html.TextBoxFor(Function(m) m.WidthCm, New With {.class = "form-control", .type = "number", .min = "0", .step = "any"})
                @Html.ValidationMessageFor(Function(m) m.WidthCm, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-2">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.DepthCm)) *</label>
                @Html.TextBoxFor(Function(m) m.DepthCm, New With {.class = "form-control", .type = "number", .min = "0", .step = "any"})
                @Html.ValidationMessageFor(Function(m) m.DepthCm, "", New With {.class = "text-danger"})
            </div>
            <div class="col-md-2">
                <label class="form-label">@UiStrings.Text("Price_LabelColor")</label>
                @Html.TextBoxFor(Function(m) m.Color, New With {.class = "form-control"})
            </div>
            <div class="col-md-2">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.WeightGrams)) *</label>
                @Html.TextBoxFor(Function(m) m.WeightGrams, New With {.class = "form-control", .type = "number", .min = "0", .step = "any"})
                @Html.ValidationMessageFor(Function(m) m.WeightGrams, "", New With {.class = "text-danger"})
            </div>

            <div class="col-12 pt-2">
                <button class="btn btn-primary" type="submit">@UiStrings.Text("Btn_Update")</button>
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
        wireDecimalPrice(document.getElementById('priceUpdateStockUnit'));

        function relaxMaterialValidation() {
            var el = document.getElementById('productMaterial');
            if (!el || typeof window.jQuery === 'undefined') return;
            var jq = window.jQuery;
            el.removeAttribute('data-val');
            el.removeAttribute('data-val-required');
            el.classList.remove('input-validation-error');
            var frm = jq(el).closest('form');
            if (!frm.length) return;
            var vld = frm.data('validator');
            if (vld && vld.settings) {
                function dropMaterialRules(obj) {
                    if (!obj) return;
                    Object.keys(obj).forEach(function (rk) {
                        if (!obj.hasOwnProperty(rk)) return;
                        if (rk === 'Material' || rk === 'ProductMaterial' || /\.Material$/i.test(rk) || /\.ProductMaterial$/i.test(rk)) delete obj[rk];
                    });
                }
                dropMaterialRules(vld.settings.rules);
                dropMaterialRules(vld.settings.messages);
            }
            try {
                var $el = jq(el);
                if ($el.rules) $el.rules('remove', 'required');
            } catch (e) { }
        }
        if (typeof window.addEventListener === 'function') {
            window.addEventListener('load', relaxMaterialValidation);
            document.addEventListener('DOMContentLoaded', relaxMaterialValidation);
        }
    })();
</script>
