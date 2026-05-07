@ModelType System.Data.DataTable
@Code
    ViewData("Title") = "Reporte de Marketing - Remarketing"

    Dim generatedAt As Date = CType(ViewBag.GeneratedAt, Date)
    Dim startDate As Date = CType(ViewBag.StartDate, Date)
    Dim endDate As Date = CType(ViewBag.EndDate, Date)
    Dim hasRows As Boolean = (Model IsNot Nothing AndAlso Model.Rows.Count > 0)
    Dim messageHtml As String = String.Empty

    If ViewBag.Message IsNot Nothing Then
        messageHtml = "<p class=""section-subtitle"">" & HttpUtility.HtmlEncode(Convert.ToString(ViewBag.Message)) & "</p>"
    End If

    Dim sumTasa As Decimal = 0D
    Dim cntTasa As Integer = 0
    Dim sumArpu As Decimal = 0D
    Dim cntArpu As Integer = 0

    If hasRows Then
        For i As Integer = 0 To Model.Rows.Count - 1
            Dim r = Model.Rows(i)
            If Not Convert.IsDBNull(r("TASA_CONVERSION_PCT")) Then
                sumTasa += Convert.ToDecimal(r("TASA_CONVERSION_PCT"))
                cntTasa += 1
            End If
            If Not Convert.IsDBNull(r("ARPU")) Then
                sumArpu += Convert.ToDecimal(r("ARPU"))
                cntArpu += 1
            End If
        Next
    End If

    Dim avgTasa As Decimal? = Nothing
    Dim avgArpu As Decimal? = Nothing
    If cntTasa > 0 Then avgTasa = Math.Round(sumTasa / cntTasa, 2)
    If cntArpu > 0 Then avgArpu = Math.Round(sumArpu / cntArpu, 2)

    Dim linesHtml As New System.Text.StringBuilder()
    Dim totalIngreso As Decimal = 0D
    Dim totalConv As Integer = 0

    If hasRows Then
        For i As Integer = 0 To Model.Rows.Count - 1
            Dim row = Model.Rows(i)
            Dim media = Convert.ToString(row("MEDIA_SOURCE"))
            Dim imp = Convert.ToInt64(row("IMPRESIONES"))
            Dim clk = Convert.ToInt64(row("CLICKS"))
            Dim convT = Convert.ToInt64(row("CONVERSIONES_TOTAL"))
            Dim convClick = Convert.ToInt64(row("CONVERSIONES_CLICK"))
            Dim convView = Convert.ToInt64(row("CONVERSIONES_VIEW"))
            Dim tasaStr As String = "—"
            If Not Convert.IsDBNull(row("TASA_CONVERSION_PCT")) Then
                tasaStr = Convert.ToDecimal(row("TASA_CONVERSION_PCT")).ToString("N2") & "%"
            End If
            Dim costoStr As String = "N/D"
            If Not Convert.IsDBNull(row("COSTO")) Then
                costoStr = Convert.ToDecimal(row("COSTO")).ToString("C0")
            End If
            Dim ingreso = Convert.ToDecimal(row("INGRESO"))
            Dim roiStr As String = "N/D"
            If Not Convert.IsDBNull(row("ROI")) Then
                roiStr = Convert.ToDecimal(row("ROI")).ToString("N2")
            End If
            Dim arpuStr As String = "—"
            Dim arpuClass As String = ""
            If Not Convert.IsDBNull(row("ARPU")) Then
                Dim arpuVal = Convert.ToDecimal(row("ARPU"))
                arpuStr = arpuVal.ToString("C2")
                If avgArpu.HasValue Then
                    If arpuVal >= avgArpu.Value Then
                        arpuClass = " report-metric-dot-good"
                    Else
                        arpuClass = " report-metric-dot-low"
                    End If
                End If
            End If
            Dim ecpiStr As String = "N/D"
            If Not Convert.IsDBNull(row("ECPI")) Then
                ecpiStr = Convert.ToDecimal(row("ECPI")).ToString("C2")
            End If

            Dim tasaClass As String = ""
            If avgTasa.HasValue AndAlso Not Convert.IsDBNull(row("TASA_CONVERSION_PCT")) Then
                Dim tv = Convert.ToDecimal(row("TASA_CONVERSION_PCT"))
                If tv >= avgTasa.Value Then
                    tasaClass = " report-metric-dot-good"
                Else
                    tasaClass = " report-metric-dot-low"
                End If
            End If

            totalIngreso += ingreso
            totalConv += CInt(convT)

            linesHtml.Append("<tr>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(media)).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(imp.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(clk.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(convT.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(convClick.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(convView.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end").Append(tasaClass).Append(""">").Append(HttpUtility.HtmlEncode(tasaStr)).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(costoStr)).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(ingreso.ToString("C0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(roiStr)).Append("</td>")
            linesHtml.Append("<td class=""text-end").Append(arpuClass).Append(""">").Append(HttpUtility.HtmlEncode(arpuStr)).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(ecpiStr)).Append("</td>")
            linesHtml.Append("</tr>")
        Next
    End If

    Dim bodyHtml As New System.Text.StringBuilder()
    If Not hasRows Then
        bodyHtml.Append("<div class=""alert alert-info"">No hay eventos de aplicación en el rango de fechas para armar el tablero de remarketing.</div>")
    Else
        bodyHtml.Append("<div class=""sales-report-sheet"">")
        bodyHtml.Append("<h3 class=""sales-report-brand"">Muebles ALPES</h3>")
        bodyHtml.Append("<p class=""small text-muted mb-3"">Remarketing (retargeting): herramienta para volver a activar usuarios que ya interactuaron con la marca; suele tener menor costo que la captación de usuarios nuevos. Las <span class=""remarketing-legend-dot remarketing-legend-dot--good""></span> indican métricas por encima del promedio del propio reporte; <span class=""remarketing-legend-dot remarketing-legend-dot--low""></span> por debajo.</p>")
        bodyHtml.Append("<table class=""table table-bordered mb-3 sales-meta-table"">")
        bodyHtml.Append("<tr><th>Fecha generación:</th><td>").Append(HttpUtility.HtmlEncode(generatedAt.ToString("dd/MM/yyyy HH:mm"))).Append("</td><th>Rango:</th><td>").Append(HttpUtility.HtmlEncode(startDate.ToString("dd/MM/yyyy"))).Append(" - ").Append(HttpUtility.HtmlEncode(endDate.ToString("dd/MM/yyyy"))).Append("</td></tr>")
        Dim avgTasaTxt As String = If(avgTasa.HasValue, avgTasa.Value.ToString("N2") & "%", "—")
        Dim avgArpuTxt As String = If(avgArpu.HasValue, avgArpu.Value.ToString("C2"), "—")
        bodyHtml.Append("<tr><th>Conversiones (total):</th><td>").Append(HttpUtility.HtmlEncode(totalConv.ToString("N0"))).Append("</td><th>Ingreso total:</th><td>").Append(HttpUtility.HtmlEncode(totalIngreso.ToString("C0"))).Append("</td></tr>")
        bodyHtml.Append("<tr><th>Promedio tasa conversión (por fuente):</th><td>").Append(HttpUtility.HtmlEncode(avgTasaTxt)).Append("</td><th>Promedio ARPU (por fuente):</th><td>").Append(HttpUtility.HtmlEncode(avgArpuTxt)).Append("</td></tr>")
        bodyHtml.Append("</table>")
        bodyHtml.Append("<div class=""table-responsive"">")
        bodyHtml.Append("<table class=""table table-sm table-bordered sales-lines-table remarketing-report-table""><thead>")
        bodyHtml.Append("<tr><th rowspan=""2"">Fuente (tipo de evento)</th><th rowspan=""2"" class=""text-end"">Impresiones</th><th rowspan=""2"" class=""text-end"">Clics</th><th colspan=""3"" class=""text-center"">Conversiones</th><th rowspan=""2"" class=""text-end"">Tasa conv.</th><th rowspan=""2"" class=""text-end"">Costo</th><th rowspan=""2"" class=""text-end"">Ingreso</th><th rowspan=""2"" class=""text-end"">ROI</th><th rowspan=""2"" class=""text-end"">ARPU</th><th rowspan=""2"" class=""text-end"">eCPI</th></tr>")
        bodyHtml.Append("<tr><th class=""text-end"">Total</th><th class=""text-end"">Click-through</th><th class=""text-end"">View-through</th></tr>")
        bodyHtml.Append("</thead><tbody>")
        bodyHtml.Append(linesHtml.ToString())
        bodyHtml.Append("</tbody></table></div>")
        bodyHtml.Append("<p class=""small text-muted mb-0"">Costo, ROI y eCPI aparecen como N/D si no hay datos de inversión publicitaria en el sistema. La atribución de conversiones usa usuarios con eventos por tipo de fuente en el período.</p>")
        bodyHtml.Append("</div>")
    End If
End Code

<div class="card-surface report-print-root">
    <div class="d-flex justify-content-between align-items-center mb-3 no-print">
        <h2 class="page-title mb-0">Reporte de Marketing - Remarketing</h2>
        <div>
            <a class="btn btn-outline-secondary btn-sm" href="@Url.Action("Index", "Reports")">Volver</a>
        </div>
    </div>

    @Html.Raw(messageHtml)
    @Html.Raw(bodyHtml.ToString())
</div>
