@ModelType System.Data.DataTable
@Code
    ViewData("Title") = ViewBag.Title

    Dim generatedAt As Date = CType(ViewBag.GeneratedAt, Date)
    Dim startDate As Date = CType(ViewBag.StartDate, Date)
    Dim endDate As Date = CType(ViewBag.EndDate, Date)
    Dim hasRows As Boolean = (Model IsNot Nothing AndAlso Model.Rows.Count > 0)
    Dim messageHtml As String = String.Empty

    Dim brandEnc = HttpUtility.HtmlEncode(UiStrings.Text("Report_BrandMueblesAlpes"))
    Dim metaGen = HttpUtility.HtmlEncode(UiStrings.Text("Report_MetaGeneratedAt"))
    Dim metaRange = HttpUtility.HtmlEncode(UiStrings.Text("Report_MetaRange"))
    Dim metaClients = HttpUtility.HtmlEncode(UiStrings.Text("Report_MetaClientsAnalyzed"))
    Dim metaRevenue = HttpUtility.HtmlEncode(UiStrings.Text("Report_MetaAccumulatedRevenue"))
    Dim noDataEnc = HttpUtility.HtmlEncode(UiStrings.Text("Report_MktLtv_NoData"))
    Dim thId = HttpUtility.HtmlEncode(UiStrings.Text("Report_Mkt_ColId"))
    Dim thCustomer = HttpUtility.HtmlEncode(UiStrings.Text("Report_Mkt_ColCustomer"))
    Dim thPurchases = HttpUtility.HtmlEncode(UiStrings.Text("Report_Mkt_ColPurchases"))
    Dim thRev = HttpUtility.HtmlEncode(UiStrings.Text("Report_Mkt_ColTotalRevenue"))
    Dim thTicket = HttpUtility.HtmlEncode(UiStrings.Text("Report_Mkt_ColAvgTicket"))
    Dim thFirst = HttpUtility.HtmlEncode(UiStrings.Text("Report_Mkt_ColFirstPurchase"))
    Dim thLast = HttpUtility.HtmlEncode(UiStrings.Text("Report_Mkt_ColLastPurchase"))
    Dim thLtv = HttpUtility.HtmlEncode(UiStrings.Text("Report_Mkt_ColLtvEstimated"))

    If ViewBag.Message IsNot Nothing Then
        messageHtml = "<p class=""section-subtitle"">" & HttpUtility.HtmlEncode(Convert.ToString(ViewBag.Message)) & "</p>"
    End If

    Dim linesHtml As New System.Text.StringBuilder()
    Dim totalRevenue As Decimal = 0D
    Dim totalPurchases As Integer = 0

    If hasRows Then
        For i As Integer = 0 To Model.Rows.Count - 1
            Dim row = Model.Rows(i)
            Dim userId = Convert.ToString(row("USU_USUARIO"))
            Dim name = Convert.ToString(row("NOMBRE_CLIENTE"))
            Dim purchases = Convert.ToInt32(row("CANTIDAD_COMPRAS"))
            Dim revenue = Convert.ToDecimal(row("INGRESO_TOTAL"))
            Dim avgTicket = Convert.ToDecimal(row("TICKET_PROMEDIO"))
            Dim ltv = Convert.ToDecimal(row("LTV_ESTIMADO"))
            Dim firstPurchase As String = "-"
            Dim lastPurchase As String = "-"

            If Not Convert.IsDBNull(row("PRIMERA_COMPRA")) Then
                firstPurchase = Convert.ToDateTime(row("PRIMERA_COMPRA")).ToString("dd/MM/yyyy")
            End If
            If Not Convert.IsDBNull(row("ULTIMA_COMPRA")) Then
                lastPurchase = Convert.ToDateTime(row("ULTIMA_COMPRA")).ToString("dd/MM/yyyy")
            End If

            totalRevenue += revenue
            totalPurchases += purchases

            linesHtml.Append("<tr>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(userId)).Append("</td>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(name)).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(purchases.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(revenue.ToString("C0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(avgTicket.ToString("C0"))).Append("</td>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(firstPurchase)).Append("</td>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(lastPurchase)).Append("</td>")
            linesHtml.Append("<td class=""text-end""><strong>").Append(HttpUtility.HtmlEncode(ltv.ToString("C0"))).Append("</strong></td>")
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
        bodyHtml.Append("<tr><th>").Append(metaGen).Append("</th><td>").Append(HttpUtility.HtmlEncode(generatedAt.ToString("dd/MM/yyyy HH:mm"))).Append("</td><th>").Append(metaRange).Append("</th><td>").Append(HttpUtility.HtmlEncode(startDate.ToString("dd/MM/yyyy"))).Append(" - ").Append(HttpUtility.HtmlEncode(endDate.ToString("dd/MM/yyyy"))).Append("</td></tr>")
        bodyHtml.Append("<tr><th>").Append(metaClients).Append("</th><td>").Append(HttpUtility.HtmlEncode(Model.Rows.Count.ToString("N0"))).Append("</td><th>").Append(metaRevenue).Append("</th><td>").Append(HttpUtility.HtmlEncode(totalRevenue.ToString("C0"))).Append("</td></tr>")
        bodyHtml.Append("</table>")
        bodyHtml.Append("<table class=""table table-sm table-bordered sales-lines-table""><thead><tr><th>").Append(thId).Append("</th><th>").Append(thCustomer).Append("</th><th>").Append(thPurchases).Append("</th><th>").Append(thRev).Append("</th><th>").Append(thTicket).Append("</th><th>").Append(thFirst).Append("</th><th>").Append(thLast).Append("</th><th>").Append(thLtv).Append("</th></tr></thead><tbody>")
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
