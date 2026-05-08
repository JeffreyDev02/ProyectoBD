@ModelType System.Data.DataTable
@Code
    ViewData("Title") = ViewBag.Title

    Dim generatedAt As Date = CType(ViewBag.GeneratedAt, Date)
    Dim hasRows As Boolean = (Model IsNot Nothing AndAlso Model.Rows.Count > 0)
    Dim messageHtml As String = String.Empty

    Dim brandEnc = HttpUtility.HtmlEncode(UiStrings.Text("Report_BrandMueblesAlpes"))
    Dim metaGen = HttpUtility.HtmlEncode(UiStrings.Text("Report_MetaGeneratedAt"))
    Dim metaTotalClosures = HttpUtility.HtmlEncode(UiStrings.Text("Report_Cash_MetaTotalClosures"))
    Dim metaTotalIni = HttpUtility.HtmlEncode(UiStrings.Text("Report_Cash_MetaTotalInitial"))
    Dim metaTotalFin = HttpUtility.HtmlEncode(UiStrings.Text("Report_Cash_MetaTotalFinal"))
    Dim thCloseId = HttpUtility.HtmlEncode(UiStrings.Text("Report_Cash_ColCloseId"))
    Dim thBranch = HttpUtility.HtmlEncode(UiStrings.Text("Report_Cash_ColBranch"))
    Dim thStart = HttpUtility.HtmlEncode(UiStrings.Text("Report_Cash_ColStart"))
    Dim thEnd = HttpUtility.HtmlEncode(UiStrings.Text("Report_Cash_ColEnd"))
    Dim thIni = HttpUtility.HtmlEncode(UiStrings.Text("Report_Cash_ColInitial"))
    Dim thFin = HttpUtility.HtmlEncode(UiStrings.Text("Report_Cash_ColFinal"))
    Dim thDiff = HttpUtility.HtmlEncode(UiStrings.Text("Report_Cash_ColDiff"))
    Dim noDataEnc = HttpUtility.HtmlEncode(UiStrings.Text("Report_Cash_NoData"))

    If ViewBag.Message IsNot Nothing Then
        messageHtml = "<p class=""section-subtitle"">" & HttpUtility.HtmlEncode(Convert.ToString(ViewBag.Message)) & "</p>"
    End If

    Dim totalInicial As Decimal = 0D
    Dim totalFinal As Decimal = 0D
    Dim linesHtml As New System.Text.StringBuilder()

    If hasRows Then
        For i As Integer = 0 To Model.Rows.Count - 1
            Dim row = Model.Rows(i)
            Dim cierreId = Convert.ToString(row("CCA_Cierre_Caja"))
            Dim sede = Convert.ToString(row("SED_Sede"))
            Dim fechaInicio As String = "-"
            Dim fechaFin As String = "-"
            Dim montoInicial As Decimal = Convert.ToDecimal(row("CCA_Monto_Inicial"))
            Dim montoFinal As Decimal = Convert.ToDecimal(row("CCA_Monto_Final"))
            Dim diferencia As Decimal = montoFinal - montoInicial

            If Not Convert.IsDBNull(row("CCA_Fecha_Inicio")) Then
                fechaInicio = Convert.ToDateTime(row("CCA_Fecha_Inicio")).ToString("dd/MM/yyyy HH:mm")
            End If
            If Not Convert.IsDBNull(row("CCA_Fecha_Fin")) Then
                fechaFin = Convert.ToDateTime(row("CCA_Fecha_Fin")).ToString("dd/MM/yyyy HH:mm")
            End If

            totalInicial += montoInicial
            totalFinal += montoFinal

            linesHtml.Append("<tr>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(cierreId)).Append("</td>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(sede)).Append("</td>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(fechaInicio)).Append("</td>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(fechaFin)).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(montoInicial.ToString("C0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(montoFinal.ToString("C0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(diferencia.ToString("C0"))).Append("</td>")
            linesHtml.Append("</tr>")
        Next
    End If

    Dim bodyHtml As New System.Text.StringBuilder()
    If Not hasRows Then
        bodyHtml.Append("<div class=""alert alert-info"">").Append(noDataEnc).Append("</div>")
    Else
        bodyHtml.Append("<div class=""sales-report-sheet"">")
        bodyHtml.Append("<h3 class=""sales-report-brand"">").Append(brandEnc).Append("</h3>")
        bodyHtml.Append("<table class=""table table-bordered mb-3 sales-meta-table"">")
        bodyHtml.Append("<tr><th>").Append(metaGen).Append("</th><td>").Append(HttpUtility.HtmlEncode(generatedAt.ToString("dd/MM/yyyy HH:mm"))).Append("</td><th>").Append(metaTotalClosures).Append("</th><td>").Append(HttpUtility.HtmlEncode(Model.Rows.Count.ToString())).Append("</td></tr>")
        bodyHtml.Append("<tr><th>").Append(metaTotalIni).Append("</th><td>").Append(HttpUtility.HtmlEncode(totalInicial.ToString("C0"))).Append("</td><th>").Append(metaTotalFin).Append("</th><td>").Append(HttpUtility.HtmlEncode(totalFinal.ToString("C0"))).Append("</td></tr>")
        bodyHtml.Append("</table>")
        bodyHtml.Append("<table class=""table table-sm table-bordered sales-lines-table""><thead><tr><th>").Append(thCloseId).Append("</th><th>").Append(thBranch).Append("</th><th>").Append(thStart).Append("</th><th>").Append(thEnd).Append("</th><th>").Append(thIni).Append("</th><th>").Append(thFin).Append("</th><th>").Append(thDiff).Append("</th></tr></thead><tbody>")
        bodyHtml.Append(linesHtml.ToString())
        bodyHtml.Append("</tbody></table>")
        bodyHtml.Append("</div>")
    End If
End Code

<div class="card-surface report-print-root">
    <div class="d-flex justify-content-between align-items-center mb-3 no-print">
        <h2 class="page-title mb-0">@ViewBag.Title</h2>
        <div>
            <a class="btn btn-outline-secondary btn-sm" href="@Url.Action("Index", "Reports")">@UiStrings.Text("Report_BackShort")</a>
        </div>
    </div>

    @Html.Raw(messageHtml)
    @Html.Raw(bodyHtml.ToString())
</div>
