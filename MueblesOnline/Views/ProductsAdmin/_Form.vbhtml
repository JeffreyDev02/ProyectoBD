@ModelType MueblesOnline.ProductEditViewModel
@Code
    Dim categoryOpts As IEnumerable(Of SelectListItem) = TryCast(ViewBag.CategoryOptions, IEnumerable(Of SelectListItem))
    If categoryOpts Is Nothing Then
        Dim list As New List(Of SelectListItem)()
        list.Add(New SelectListItem With {.Text = UiStrings.Text("ProdForm_SelectCategory"), .Value = "", .Selected = True})
        categoryOpts = list
    End If
    Dim photoSavedNoteHtml As String = ""
    If Model.ProductId > 0 AndAlso Model.HasPhoto Then
        photoSavedNoteHtml = "<div class=""form-text text-success small mt-1"">" & HttpUtility.HtmlEncode(UiStrings.Text("ProdForm_PhotoReplaceHint")) & "</div>"
    End If
End Code

<div class="row g-3 crud-form">
    <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ProdForm_SectionId")</h5></div>
    <div class="col-md-3">
        <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Reference)) *</label>
        @Html.TextBoxFor(Function(m) m.Reference, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.Reference, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-4">
        <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Name)) *</label>
        @Html.TextBoxFor(Function(m) m.Name, New With {.class = "form-control"})
        @Html.ValidationMessageFor(Function(m) m.Name, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-3">
        <label class="form-label">@UiStrings.Text("ProdForm_LabelCategoryStar")</label>
        @Html.DropDownListFor(Function(m) m.CategoryId, New SelectList(categoryOpts, "Value", "Text", Model.CategoryId), New With {.class = "form-select"})
        @Html.ValidationMessageFor(Function(m) m.CategoryId, "", New With {.class = "text-danger"})
    </div>
    <div class="col-md-2">
        <label class="form-label" for="productMaterial">@(Html.DisplayNameFor(Function(m) m.ProductMaterial))</label>
        @* Sin Html.ValidationMessage: el span data-valmsg-for engancha unobtrusive incluso si el input no lleva reglas claras *@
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

    <div class="col-md-4">
        <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Color))</label>
        @Html.TextBoxFor(Function(m) m.Color, New With {.class = "form-control"})
    </div>

    <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ProdForm_SectionDimensionsWeight")</h5></div>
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
        <label class="form-label">@(Html.DisplayNameFor(Function(m) m.WeightGrams)) *</label>
        @Html.TextBoxFor(Function(m) m.WeightGrams, New With {.class = "form-control", .type = "number", .min = "0", .step = "any"})
        @Html.ValidationMessageFor(Function(m) m.WeightGrams, "", New With {.class = "text-danger"})
    </div>

    <div class="col-12"><h5 class="form-section-title">@UiStrings.Text("ProdForm_SectionDescriptionPhoto")</h5></div>
    <div class="col-md-8">
        <label class="form-label">@(Html.DisplayNameFor(Function(m) m.Description))</label>
        @Html.TextAreaFor(Function(m) m.Description, New With {.class = "form-control", .rows = "3"})
    </div>
    <div class="col-md-4">
        <label class="form-label">@UiStrings.Text("ProdForm_LabelProductPhoto")</label>
        <input type="file" name="photoFile" id="photoFile" class="form-control" accept="image/jpeg,image/png,image/gif,image/webp,.jpg,.jpeg,.png,.gif,.webp" />
        @Html.Raw(photoSavedNoteHtml)
    </div>

    <div class="col-12 pt-2">
        <button class="btn btn-primary" type="submit">@UiStrings.Text("Btn_Save")</button>
        <a class="btn btn-outline-secondary" href="@Url.Action("Index", "ProductsAdmin")">@UiStrings.Text("Btn_Cancel")</a>
    </div>
</div>
<script type="text/javascript">
    (function () {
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
            } catch (e) { /* sin reglas enlazadas aún */ }
        }
        if (typeof window.addEventListener === 'function') {
            window.addEventListener('load', relaxMaterialValidation);
            document.addEventListener('DOMContentLoaded', relaxMaterialValidation);
        }
    })();
</script>
