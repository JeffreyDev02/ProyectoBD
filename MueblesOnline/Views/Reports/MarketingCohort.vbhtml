@ModelType System.Data.DataTable
@Code
    ViewData("Title") = "Reporte de Marketing - Cohorte"

    Dim generatedAt As Date = CType(ViewBag.GeneratedAt, Date)
    Dim startDate As Date = CType(ViewBag.StartDate, Date)
    Dim endDate As Date = CType(ViewBag.EndDate, Date)
    Dim hasRows As Boolean = (Model IsNot Nothing AndAlso Model.Rows.Count > 0)
    Dim messageHtml As String = String.Empty

    If ViewBag.Message IsNot Nothing Then
        messageHtml = "<p class=""section-subtitle"">" & HttpUtility.HtmlEncode(Convert.ToString(ViewBag.Message)) & "</p>"
    End If

    Dim linesHtml As New System.Text.StringBuilder()
    Dim labels As New List(Of String)()
    Dim day1Data As New List(Of Decimal)()
    Dim day3Data As New List(Of Decimal)()
    Dim day7Data As New List(Of Decimal)()
    Dim day15Data As New List(Of Decimal)()
    Dim day30Data As New List(Of Decimal)()
    Dim serializer As New System.Web.Script.Serialization.JavaScriptSerializer()

    If hasRows Then
        For i As Integer = 0 To Model.Rows.Count - 1
            Dim row = Model.Rows(i)
            Dim source = Convert.ToString(row("MEDIA_SOURCE"))
            Dim users = Convert.ToInt32(row("COHORTE_USUARIOS"))
            Dim revD0 = Convert.ToDecimal(row("REV_D0"))
            Dim revD1 = Convert.ToDecimal(row("REV_D1"))
            Dim revD3 = Convert.ToDecimal(row("REV_D3"))
            Dim revD7 = Convert.ToDecimal(row("REV_D7"))
            Dim revD15 = Convert.ToDecimal(row("REV_D15"))
            Dim revD30 = Convert.ToDecimal(row("REV_D30"))

            labels.Add(source)
            day1Data.Add(revD1)
            day3Data.Add(revD3)
            day7Data.Add(revD7)
            day15Data.Add(revD15)
            day30Data.Add(revD30)

            linesHtml.Append("<tr>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(source)).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(users.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(revD0.ToString("C0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(revD1.ToString("C0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(revD3.ToString("C0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(revD7.ToString("C0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(revD15.ToString("C0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end""><strong>").Append(HttpUtility.HtmlEncode(revD30.ToString("C0"))).Append("</strong></td>")
            linesHtml.Append("</tr>")
        Next
    End If

    Dim labelsJson As String = serializer.Serialize(labels)
    Dim day1Json As String = serializer.Serialize(day1Data)
    Dim day3Json As String = serializer.Serialize(day3Data)
    Dim day7Json As String = serializer.Serialize(day7Data)
    Dim day15Json As String = serializer.Serialize(day15Data)
    Dim day30Json As String = serializer.Serialize(day30Data)
    Dim hasRowsJs As String = If(hasRows, "true", "false")

    Dim bodyHtml As New System.Text.StringBuilder()
    If Not hasRows Then
        bodyHtml.Append("<div class=""alert alert-info"">No hay datos para análisis de cohorte en el rango seleccionado.</div>")
    Else
        bodyHtml.Append("<div class=""sales-report-sheet"">")
        bodyHtml.Append("<h3 class=""sales-report-brand"">Muebles ALPES</h3>")
        bodyHtml.Append("<table class=""table table-bordered mb-3 sales-meta-table"">")
        bodyHtml.Append("<tr><th>Fecha generación:</th><td>").Append(HttpUtility.HtmlEncode(generatedAt.ToString("dd/MM/yyyy HH:mm"))).Append("</td><th>Rango:</th><td>").Append(HttpUtility.HtmlEncode(startDate.ToString("dd/MM/yyyy"))).Append(" - ").Append(HttpUtility.HtmlEncode(endDate.ToString("dd/MM/yyyy"))).Append("</td></tr>")
        bodyHtml.Append("<tr><th>Métrica:</th><td colspan=""3"">Revenue acumulado por cohorte en D0/D1/D3/D7/D15/D30</td></tr>")
        bodyHtml.Append("</table>")
        bodyHtml.Append("<div class=""mb-3 no-print""><canvas id=""cohort-revenue-chart"" height=""120""></canvas></div>")
        bodyHtml.Append("<table class=""table table-sm table-bordered sales-lines-table""><thead><tr><th>Media Source</th><th>Usuarios cohorte</th><th>Revenue D0</th><th>Revenue D1</th><th>Revenue D3</th><th>Revenue D7</th><th>Revenue D15</th><th>Revenue D30</th></tr></thead><tbody>")
        bodyHtml.Append(linesHtml.ToString())
        bodyHtml.Append("</tbody></table>")
        bodyHtml.Append("</div>")
    End If
End Code

<div class="card-surface report-print-root">
    <div class="d-flex justify-content-between align-items-center mb-3 no-print">
        <h2 class="page-title mb-0">Reporte de Marketing - Cohorte</h2>
        <div>
            <a class="btn btn-outline-secondary btn-sm" href="@Url.Action("Index", "Reports")">Volver</a>
        </div>
    </div>

    @Html.Raw(messageHtml)
    @Html.Raw(bodyHtml.ToString())
</div>

@Section scripts
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.3/dist/chart.umd.min.js"></script>
    <script>
        (function () {
            var hasRows = @Html.Raw(hasRowsJs);
            if (!hasRows) return;

            var labels = @Html.Raw(labelsJson);
            var d1 = @Html.Raw(day1Json);
            var d3 = @Html.Raw(day3Json);
            var d7 = @Html.Raw(day7Json);
            var d15 = @Html.Raw(day15Json);
            var d30 = @Html.Raw(day30Json);

            var canvas = document.getElementById('cohort-revenue-chart');
            if (!canvas) return;

            new Chart(canvas, {
                type: 'line',
                data: {
                    labels: labels,
                    datasets: [
                        { label: 'D1', data: d1, borderColor: '#60a5fa', tension: 0.25 },
                        { label: 'D3', data: d3, borderColor: '#818cf8', tension: 0.25 },
                        { label: 'D7', data: d7, borderColor: '#a78bfa', tension: 0.25 },
                        { label: 'D15', data: d15, borderColor: '#f472b6', tension: 0.25 },
                        { label: 'D30', data: d30, borderColor: '#22c55e', tension: 0.25 }
                    ]
                },
                options: {
                    responsive: true,
                    plugins: { legend: { position: 'bottom' } }
                }
            });
        })();
    </script>
End Section
