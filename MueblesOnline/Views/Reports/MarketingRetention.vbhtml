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
    Dim noDataEnc = HttpUtility.HtmlEncode(UiStrings.Text("Report_MktRetention_NoData"))

    If ViewBag.Message IsNot Nothing Then
        messageHtml = "<p class=""section-subtitle"">" & HttpUtility.HtmlEncode(Convert.ToString(ViewBag.Message)) & "</p>"
    End If

    Dim linesHtml As New System.Text.StringBuilder()
    Dim totalInstalls As Integer = 0

    If hasRows Then
        For i As Integer = 0 To Model.Rows.Count - 1
            Dim row = Model.Rows(i)
            Dim mediaSource = Convert.ToString(row("MEDIA_SOURCE"))
            Dim installs = Convert.ToInt32(row("INSTALL_USUARIOS"))
            Dim day1Users = Convert.ToInt32(row("DAY1_USUARIOS"))
            Dim day1Pct = Convert.ToDecimal(row("DAY1_PCT"))
            Dim day2Users = Convert.ToInt32(row("DAY2_USUARIOS"))
            Dim day2Pct = Convert.ToDecimal(row("DAY2_PCT"))
            Dim day3Users = Convert.ToInt32(row("DAY3_USUARIOS"))
            Dim day3Pct = Convert.ToDecimal(row("DAY3_PCT"))
            Dim day10Users = Convert.ToInt32(row("DAY10_USUARIOS"))
            Dim day10Pct = Convert.ToDecimal(row("DAY10_PCT"))

            totalInstalls += installs

            linesHtml.Append("<tr>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(mediaSource)).Append("</td>")
            linesHtml.Append("<td class=""text-end""><strong>100%</strong><br>").Append(HttpUtility.HtmlEncode(installs.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end""><strong>").Append(HttpUtility.HtmlEncode(day1Pct.ToString("N2"))).Append("%</strong><br>").Append(HttpUtility.HtmlEncode(day1Users.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end""><strong>").Append(HttpUtility.HtmlEncode(day2Pct.ToString("N2"))).Append("%</strong><br>").Append(HttpUtility.HtmlEncode(day2Users.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end""><strong>").Append(HttpUtility.HtmlEncode(day3Pct.ToString("N2"))).Append("%</strong><br>").Append(HttpUtility.HtmlEncode(day3Users.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end""><strong>").Append(HttpUtility.HtmlEncode(day10Pct.ToString("N2"))).Append("%</strong><br>").Append(HttpUtility.HtmlEncode(day10Users.ToString("N0"))).Append("</td>")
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
        bodyHtml.Append("<tr><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktRetention_MetaInstallBase"))).Append("</th><td>").Append(HttpUtility.HtmlEncode(totalInstalls.ToString("N0"))).Append("</td><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktRetention_MetaMetricLabel"))).Append("</th><td>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktRetention_MetricDesc"))).Append("</td></tr>")
        bodyHtml.Append("</table>")
        bodyHtml.Append("<table class=""table table-sm table-bordered sales-lines-table""><thead><tr><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktRetention_ColMediaSource"))).Append("</th><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktRetention_ColInstallDay"))).Append("</th><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktRetention_ColDay1"))).Append("</th><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktRetention_ColDay2"))).Append("</th><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktRetention_ColDay3"))).Append("</th><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktRetention_ColDay10"))).Append("</th></tr></thead><tbody>")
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
