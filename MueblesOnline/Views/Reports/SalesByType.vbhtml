@ModelType System.Data.DataTable
@Code
    ViewData("Title") = "Ventas diarias por tipo"

    Dim grandTotal As Decimal = 0D
    Dim startDate As Date = CType(ViewBag.StartDate, Date)
    Dim endDate As Date = CType(ViewBag.EndDate, Date)
    Dim generatedAt As Date = CType(ViewBag.GeneratedAt, Date)
    Dim city As String = Convert.ToString(ViewBag.City)
    Dim cityLabel = If(String.IsNullOrWhiteSpace(city), "Todas las ciudades", city)
    Dim hasRows As Boolean = (Model IsNot Nothing AndAlso Model.Rows.Count > 0)

    If hasRows Then
        For i As Integer = 0 To Model.Rows.Count - 1
            grandTotal += Convert.ToDecimal(Model.Rows(i)("COSTO_TOTAL"))
        Next
    End If

    Dim sectionHtml As New System.Text.StringBuilder()
    Dim renderSection As Action(Of String, Func(Of String, Boolean)) =
        Sub(title As String, typeMatcher As Func(Of String, Boolean))
            If Not hasRows Then Return
            Dim sectionBuilder As New System.Text.StringBuilder()
            Dim foundRows As Boolean = False
            sectionBuilder.Append("<div class=""mb-3"">")
            sectionBuilder.Append("<div class=""sales-section-title"">Tipo mueble ").Append(HttpUtility.HtmlEncode(title)).Append("</div>")
            sectionBuilder.Append("<table class=""table table-sm table-bordered sales-lines-table""><thead><tr><th>Nombre</th><th>Cantidad</th><th>Costo Unitario</th><th>Costo Total</th></tr></thead><tbody>")

            For i As Integer = 0 To Model.Rows.Count - 1
                Dim sr = Model.Rows(i)
                Dim currentType = Convert.ToString(sr("TIPO_MUEBLE"))
                If typeMatcher(currentType) Then
                    foundRows = True
                    sectionBuilder.Append("<tr>")
                    sectionBuilder.Append("<td>").Append(HttpUtility.HtmlEncode(Convert.ToString(sr("NOMBRE_PRODUCTO")))).Append("</td>")
                    sectionBuilder.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(Convert.ToDecimal(sr("CANTIDAD_VENDIDA")).ToString("N0"))).Append("</td>")
                    sectionBuilder.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(Convert.ToDecimal(sr("COSTO_UNITARIO")).ToString("C0"))).Append("</td>")
                    sectionBuilder.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(Convert.ToDecimal(sr("COSTO_TOTAL")).ToString("C0"))).Append("</td>")
                    sectionBuilder.Append("</tr>")
                End If
            Next

            sectionBuilder.Append("</tbody></table></div>")
            If foundRows Then
                sectionHtml.Append(sectionBuilder.ToString())
            End If
        End Sub

    renderSection("INTERIOR", Function(t) String.Equals(t, "INTERIOR", StringComparison.OrdinalIgnoreCase))
    renderSection("EXTERIOR", Function(t) String.Equals(t, "EXTERIOR", StringComparison.OrdinalIgnoreCase))
    renderSection("OTROS", Function(t) Not String.Equals(t, "INTERIOR", StringComparison.OrdinalIgnoreCase) AndAlso Not String.Equals(t, "EXTERIOR", StringComparison.OrdinalIgnoreCase))

    Dim bodyHtml As String
    If Not hasRows Then
        bodyHtml = "<div class=""alert alert-info"">No hay datos para el criterio seleccionado.</div>"
    Else
        bodyHtml = "<div class=""sales-report-sheet"" id=""sales-report-sheet"">" &
                   "<h3 class=""sales-report-brand"">Muebles ALPES</h3>" &
                   "<table class=""table table-bordered mb-3 sales-meta-table"">" &
                   "<tr><th>Ciudad:</th><td>" & HttpUtility.HtmlEncode(cityLabel) & "</td><th>Fecha generación:</th><td>" & HttpUtility.HtmlEncode(generatedAt.ToString("dd/MM/yyyy HH:mm")) & "</td></tr>" &
                   "<tr><th>Fecha inicio:</th><td>" & HttpUtility.HtmlEncode(startDate.ToString("dd/MM/yyyy")) & "</td><th>Fecha fin:</th><td>" & HttpUtility.HtmlEncode(endDate.ToString("dd/MM/yyyy")) & "</td></tr>" &
                   "</table>" &
                   sectionHtml.ToString() &
                   "<div class=""sales-total-row"">TOTAL (en pesos): <strong>" & HttpUtility.HtmlEncode(grandTotal.ToString("C0")) & "</strong></div>" &
                   "</div>"
    End If
End Code

<div class="card-surface report-print-root" id="sales-report-root">
    <div class="d-flex justify-content-between align-items-center mb-3 no-print">
        <h2 class="page-title mb-0">Reporte de ventas diarias por tipo de mueble</h2>
        <div>
            <a class="btn btn-outline-secondary btn-sm" href="@Url.Action("Index", "Reports")">Volver</a>
        </div>
    </div>
    @Html.Raw(bodyHtml)
</div>
