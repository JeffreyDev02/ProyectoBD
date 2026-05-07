@ModelType System.Data.DataTable
@Code
    ViewData("Title") = "Compras por cliente"

    Dim generatedAt As Date = CType(ViewBag.GeneratedAt, Date)
    Dim userId As Integer = Convert.ToInt32(ViewBag.UserId)
    Dim hasRows As Boolean = (Model IsNot Nothing AndAlso Model.Rows.Count > 0)
    Dim messageHtml As String = String.Empty
    Dim clientName As String = "-"
    Dim clientDocument As String = "-"
    Dim hasClientNameCol As Boolean = (Model IsNot Nothing AndAlso Model.Columns.Contains("NOMBRE_CLIENTE"))
    Dim hasClientDocCol As Boolean = (Model IsNot Nothing AndAlso Model.Columns.Contains("DOCUMENTO_CLIENTE"))

    If ViewBag.Message IsNot Nothing Then
        messageHtml = "<p class=""section-subtitle"">" & HttpUtility.HtmlEncode(Convert.ToString(ViewBag.Message)) & "</p>"
    End If

    If hasRows Then
        If hasClientNameCol Then
            clientName = Convert.ToString(Model.Rows(0)("NOMBRE_CLIENTE"))
        End If
        If hasClientDocCol Then
            clientDocument = Convert.ToString(Model.Rows(0)("DOCUMENTO_CLIENTE"))
        End If
    End If

    Dim bodyHtml As New System.Text.StringBuilder()
    If Not hasRows Then
        bodyHtml.Append("<div class=""alert alert-info"">No hay compras para el cliente seleccionado.</div>")
    Else
        bodyHtml.Append("<div class=""sales-report-sheet"">")
        bodyHtml.Append("<h3 class=""sales-report-brand"">Muebles ALPES</h3>")
        bodyHtml.Append("<table class=""table table-bordered mb-3 sales-meta-table"">")
        bodyHtml.Append("<tr><th>Cliente (ID):</th><td>").Append(HttpUtility.HtmlEncode(userId.ToString())).Append("</td><th>Fecha generación:</th><td>").Append(HttpUtility.HtmlEncode(generatedAt.ToString("dd/MM/yyyy HH:mm"))).Append("</td></tr>")
        bodyHtml.Append("<tr><th>Nombre cliente:</th><td>").Append(HttpUtility.HtmlEncode(clientName)).Append("</td><th>Documento:</th><td>").Append(HttpUtility.HtmlEncode(clientDocument)).Append("</td></tr>")
        bodyHtml.Append("</table>")
        bodyHtml.Append("<table class=""table table-sm table-bordered sales-lines-table""><thead><tr><th>Fecha de compra</th><th>Valor de la compra</th><th>Forma de pago</th><th>Muebles incluidos</th></tr></thead><tbody>")

        For i As Integer = 0 To Model.Rows.Count - 1
            Dim row = Model.Rows(i)
            Dim purchaseDate = Convert.ToDateTime(row("FECHA_COMPRA")).ToString("dd/MM/yyyy")
            Dim purchaseValue = Convert.ToDecimal(row("VALOR_COMPRA")).ToString("C0")
            Dim paymentMethod = Convert.ToString(row("FORMA_PAGO"))
            Dim items = Convert.ToString(row("MUEBLES"))

            bodyHtml.Append("<tr>")
            bodyHtml.Append("<td>").Append(HttpUtility.HtmlEncode(purchaseDate)).Append("</td>")
            bodyHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(purchaseValue)).Append("</td>")
            bodyHtml.Append("<td>").Append(HttpUtility.HtmlEncode(paymentMethod)).Append("</td>")
            bodyHtml.Append("<td>").Append(HttpUtility.HtmlEncode(items)).Append("</td>")
            bodyHtml.Append("</tr>")
        Next

        bodyHtml.Append("</tbody></table>")
        bodyHtml.Append("</div>")
    End If
End Code

<div class="card-surface report-print-root">
    <div class="d-flex justify-content-between align-items-center mb-3 no-print">
        <h2 class="page-title mb-0">Reporte de compras por cliente</h2>
        <div>
            <a class="btn btn-outline-secondary btn-sm" href="@Url.Action("Index", "Reports")">Volver</a>
        </div>
    </div>

    @Html.Raw(messageHtml)
    @Html.Raw(bodyHtml.ToString())
</div>
