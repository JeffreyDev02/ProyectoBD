@ModelType System.Data.DataTable
@Code
    ViewData("Title") = "Reporte de Marketing - LTV"

    Dim generatedAt As Date = CType(ViewBag.GeneratedAt, Date)
    Dim startDate As Date = CType(ViewBag.StartDate, Date)
    Dim endDate As Date = CType(ViewBag.EndDate, Date)
    Dim hasRows As Boolean = (Model IsNot Nothing AndAlso Model.Rows.Count > 0)
    Dim messageHtml As String = String.Empty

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
        bodyHtml.Append("<div class=""alert alert-info"">No hay compras en el rango de fechas para calcular LTV.</div>")
    Else
        bodyHtml.Append("<div class=""sales-report-sheet"">")
        bodyHtml.Append("<h3 class=""sales-report-brand"">Muebles ALPES</h3>")
        bodyHtml.Append("<table class=""table table-bordered mb-3 sales-meta-table"">")
        bodyHtml.Append("<tr><th>Fecha generación:</th><td>").Append(HttpUtility.HtmlEncode(generatedAt.ToString("dd/MM/yyyy HH:mm"))).Append("</td><th>Rango:</th><td>").Append(HttpUtility.HtmlEncode(startDate.ToString("dd/MM/yyyy"))).Append(" - ").Append(HttpUtility.HtmlEncode(endDate.ToString("dd/MM/yyyy"))).Append("</td></tr>")
        bodyHtml.Append("<tr><th>Clientes analizados:</th><td>").Append(HttpUtility.HtmlEncode(Model.Rows.Count.ToString("N0"))).Append("</td><th>Ingresos acumulados:</th><td>").Append(HttpUtility.HtmlEncode(totalRevenue.ToString("C0"))).Append("</td></tr>")
        bodyHtml.Append("</table>")
        bodyHtml.Append("<table class=""table table-sm table-bordered sales-lines-table""><thead><tr><th>ID</th><th>Cliente</th><th>Compras</th><th>Ingreso total</th><th>Ticket promedio</th><th>Primera compra</th><th>Última compra</th><th>LTV estimado</th></tr></thead><tbody>")
        bodyHtml.Append(linesHtml.ToString())
        bodyHtml.Append("</tbody></table>")
        bodyHtml.Append("</div>")
    End If
End Code

<div class="card-surface report-print-root">
    <div class="d-flex justify-content-between align-items-center mb-3 no-print">
        <h2 class="page-title mb-0">Reporte de Marketing - LTV</h2>
        <div>
            <a class="btn btn-outline-secondary btn-sm" href="@Url.Action("Index", "Reports")">Volver</a>
        </div>
    </div>

    @Html.Raw(messageHtml)
    @Html.Raw(bodyHtml.ToString())
</div>
