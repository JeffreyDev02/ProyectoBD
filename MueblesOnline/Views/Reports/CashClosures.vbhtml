@ModelType System.Data.DataTable
@Code
    ViewData("Title") = "Reporte de cierre de cajas"

    Dim generatedAt As Date = CType(ViewBag.GeneratedAt, Date)
    Dim hasRows As Boolean = (Model IsNot Nothing AndAlso Model.Rows.Count > 0)
    Dim messageHtml As String = String.Empty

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
        bodyHtml.Append("<div class=""alert alert-info"">No hay cierres de caja registrados.</div>")
    Else
        bodyHtml.Append("<div class=""sales-report-sheet"">")
        bodyHtml.Append("<h3 class=""sales-report-brand"">Muebles ALPES</h3>")
        bodyHtml.Append("<table class=""table table-bordered mb-3 sales-meta-table"">")
        bodyHtml.Append("<tr><th>Fecha generación:</th><td>").Append(HttpUtility.HtmlEncode(generatedAt.ToString("dd/MM/yyyy HH:mm"))).Append("</td><th>Total cierres:</th><td>").Append(HttpUtility.HtmlEncode(Model.Rows.Count.ToString())).Append("</td></tr>")
        bodyHtml.Append("<tr><th>Total monto inicial:</th><td>").Append(HttpUtility.HtmlEncode(totalInicial.ToString("C0"))).Append("</td><th>Total monto final:</th><td>").Append(HttpUtility.HtmlEncode(totalFinal.ToString("C0"))).Append("</td></tr>")
        bodyHtml.Append("</table>")
        bodyHtml.Append("<table class=""table table-sm table-bordered sales-lines-table""><thead><tr><th># Cierre</th><th>Sede</th><th>Fecha inicio</th><th>Fecha fin</th><th>Monto inicial</th><th>Monto final</th><th>Diferencia</th></tr></thead><tbody>")
        bodyHtml.Append(linesHtml.ToString())
        bodyHtml.Append("</tbody></table>")
        bodyHtml.Append("</div>")
    End If
End Code

<div class="card-surface report-print-root">
    <div class="d-flex justify-content-between align-items-center mb-3 no-print">
        <h2 class="page-title mb-0">Reporte de cierre de cajas</h2>
        <div>
            <a class="btn btn-outline-secondary btn-sm" href="@Url.Action("Index", "Reports")">Volver</a>
        </div>
    </div>

    @Html.Raw(messageHtml)
    @Html.Raw(bodyHtml.ToString())
</div>
