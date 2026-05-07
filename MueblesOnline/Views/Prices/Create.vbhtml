@ModelType MueblesOnline.PriceRecordViewModel
@Code
    ViewData("Title") = "Nuevo precio"
    Dim productOptions = TryCast(ViewBag.ProductOptions, IEnumerable(Of SelectListItem))
    If productOptions Is Nothing Then
        productOptions = New List(Of SelectListItem)()
    End If
    Dim activeOptions As New List(Of SelectListItem) From {
        New SelectListItem With {.Text = "Sí", .Value = "1", .Selected = (Model.Active = 1)},
        New SelectListItem With {.Text = "No", .Value = "0", .Selected = (Model.Active = 0)}
    }
End Code

<div class="card-surface">
    <h2 class="page-title">Nuevo precio</h2>
    <p class="section-subtitle">Registra vigencia y estado del precio sin ingresar códigos ambiguos.</p>
    @Using Html.BeginForm("Create", "Prices", FormMethod.Post)
        @Html.AntiForgeryToken()
        @Html.ValidationSummary(False, "Revisa lo siguiente:", New With {.class = "alert alert-danger"})
        @<div class="row g-3 crud-form">
            <div class="col-md-6">
                <label class="form-label">Producto</label>
                @Html.DropDownListFor(Function(m) m.ProductId, productOptions, "Selecciona un producto", New With {.class = "form-select"})
            </div>
            <div class="col-md-3">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Value)) *</label>
                <div class="input-group">
                    <span class="input-group-text">$</span>
                    @Html.TextBoxFor(Function(m) m.Value, New With {.class = "form-control js-decimal-price", .id = "priceRecordValue", .type = "text", .inputmode = "decimal", .placeholder = "0.00", .autocomplete = "off"})
                </div>
                @Html.ValidationMessageFor(Function(m) m.Value, "", New With {.class = "text-danger"})
                <div class="form-text text-muted small">Solo dígitos y un punto decimal (por ejemplo 399.50).</div>
            </div>
            <div class="col-md-3">
                <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Stock)) *</label>
                @Html.TextBoxFor(Function(m) m.Stock, New With {.class = "form-control", .type = "number", .min = "0", .step = "1"})
                @Html.ValidationMessageFor(Function(m) m.Stock, "", New With {.class = "text-danger"})
                <div class="form-text text-muted small">Cantidad en existencia (entero).</div>
            </div>
            <div class="col-md-3"><label class="form-label">Fecha inicio</label>@Html.TextBoxFor(Function(m) m.StartDate, "{0:yyyy-MM-dd}", New With {.class = "form-control", .type = "date"})</div>
            <div class="col-md-3"><label class="form-label">Fecha fin</label>@Html.TextBoxFor(Function(m) m.EndDate, "{0:yyyy-MM-dd}", New With {.class = "form-control", .type = "date"})</div>
            <div class="col-md-3">
                <label class="form-label">Activo</label>
                @Html.DropDownListFor(Function(m) m.Active, activeOptions, New With {.class = "form-select"})
                <div class="form-text text-muted small">Solo los precios activos bloquean traslapes y se usan para venta.</div>
            </div>
            <div class="col-12 pt-2">
                <button class="btn btn-primary" type="submit">Guardar</button>
                <a class="btn btn-outline-secondary" href="@Url.Action("Index", "Prices")">Cancelar</a>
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
