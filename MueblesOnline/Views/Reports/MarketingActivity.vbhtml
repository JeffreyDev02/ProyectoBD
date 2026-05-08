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
    Dim noDataEnc = HttpUtility.HtmlEncode(UiStrings.Text("Report_MktActivity_NoData"))

    If ViewBag.Message IsNot Nothing Then
        messageHtml = "<p class=""section-subtitle"">" & HttpUtility.HtmlEncode(Convert.ToString(ViewBag.Message)) & "</p>"
    End If

    Dim linesHtml As New System.Text.StringBuilder()
    Dim totalEvents As Integer = 0
    Dim totalUsers As Integer = 0

    If hasRows Then
        For i As Integer = 0 To Model.Rows.Count - 1
            Dim row = Model.Rows(i)
            Dim source = Convert.ToString(row("FUENTE_ACTIVIDAD"))
            Dim eventsCount = Convert.ToInt32(row("EVENTOS"))
            Dim activeUsers = Convert.ToInt32(row("USUARIOS_ACTIVOS"))
            Dim sessions = Convert.ToInt32(row("SESIONES_ACTIVAS"))
            Dim participation = Convert.ToDecimal(row("TASA_PARTICIPACION"))
            Dim avgEventsPerUser = Convert.ToDecimal(row("PROM_EVENTOS_POR_USUARIO"))
            Dim lastEvent As String = UiStrings.Text("Common_EmDash")

            If Not Convert.IsDBNull(row("ULTIMO_EVENTO")) Then
                lastEvent = Convert.ToDateTime(row("ULTIMO_EVENTO")).ToString("dd/MM/yyyy HH:mm")
            End If

            totalEvents += eventsCount
            totalUsers += activeUsers

            linesHtml.Append("<tr>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(source)).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(eventsCount.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(activeUsers.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(sessions.ToString("N0"))).Append("</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(participation.ToString("N2"))).Append("%</td>")
            linesHtml.Append("<td class=""text-end"">").Append(HttpUtility.HtmlEncode(avgEventsPerUser.ToString("N2"))).Append("</td>")
            linesHtml.Append("<td>").Append(HttpUtility.HtmlEncode(lastEvent)).Append("</td>")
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
        bodyHtml.Append("<tr><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktActivity_MetaTotalEvents"))).Append("</th><td>").Append(HttpUtility.HtmlEncode(totalEvents.ToString("N0"))).Append("</td><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktActivity_MetaActiveUsersSum"))).Append("</th><td>").Append(HttpUtility.HtmlEncode(totalUsers.ToString("N0"))).Append("</td></tr>")
        bodyHtml.Append("</table>")
        bodyHtml.Append("<table class=""table table-sm table-bordered sales-lines-table""><thead><tr><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktActivity_ColSource"))).Append("</th><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktActivity_ColEvents"))).Append("</th><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktActivity_ColActiveUsers"))).Append("</th><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktActivity_ColSessions"))).Append("</th><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktActivity_ColParticipation"))).Append("</th><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktActivity_ColAvgEventsUser"))).Append("</th><th>").Append(HttpUtility.HtmlEncode(UiStrings.Text("Report_MktActivity_ColLastEvent"))).Append("</th></tr></thead><tbody>")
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
