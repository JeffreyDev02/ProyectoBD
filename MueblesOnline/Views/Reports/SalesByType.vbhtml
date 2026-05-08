@ModelType System.Data.DataTable
@Code
    ViewData("Title") = ViewBag.Title

    Dim grandTotal As Decimal = 0D
    Dim startDate As Date = CType(ViewBag.StartDate, Date)
    Dim endDate As Date = CType(ViewBag.EndDate, Date)
    Dim generatedAt As Date = CType(ViewBag.GeneratedAt, Date)
    Dim city As String = Convert.ToString(ViewBag.City)
    Dim cityLabel = If(String.IsNullOrWhiteSpace(city), UiStrings.Text("Report_AllCities"), city)
    Dim hasRows As Boolean = (Model IsNot Nothing AndAlso Model.Rows.Count > 0)

    Dim thName = HttpUtility.HtmlEncode(UiStrings.Text("Report_ColName"))
    Dim thQty = HttpUtility.HtmlEncode(UiStrings.Text("Report_ColQty"))
    Dim thUnit = HttpUtility.HtmlEncode(UiStrings.Text("Report_ColUnitCost"))
    Dim thTot = HttpUtility.HtmlEncode(UiStrings.Text("Report_ColTotalCost"))
    Dim secPrefix = HttpUtility.HtmlEncode(UiStrings.Text("Report_SalesSectionPrefix"))

    If hasRows Then
        For i As Integer = 0 To Model.Rows.Count - 1
            grandTotal += Convert.ToDecimal(Model.Rows(i)("COSTO_TOTAL"))
        Next
    End If

    Dim sectionHtml As New System.Text.StringBuilder()
    If hasRows Then
    For sectionIdx As Integer = 0 To 2
        Dim sectionTitle As String
        Dim typeMatcher As Func(Of String, Boolean)
        Select Case sectionIdx
            Case 0
                sectionTitle = "INTERIOR"
                typeMatcher = Function(t) String.Equals(t, "INTERIOR", StringComparison.OrdinalIgnoreCase)
            Case 1
                sectionTitle = "EXTERIOR"
                typeMatcher = Function(t) String.Equals(t, "EXTERIOR", StringComparison.OrdinalIgnoreCase)
            Case Else
                sectionTitle = "OTROS"
                typeMatcher = Function(t) Not String.Equals(t, "INTERIOR", StringComparison.OrdinalIgnoreCase) AndAlso Not String.Equals(t, "EXTERIOR", StringComparison.OrdinalIgnoreCase)
        End Select

        Dim sectionBuilder As New System.Text.StringBuilder()
        Dim foundRows As Boolean = False
        sectionBuilder.Append("<div class=""mb-3"">")
        sectionBuilder.Append("<div class=""sales-section-title"">").Append(secPrefix).Append(HttpUtility.HtmlEncode(sectionTitle)).Append("</div>")
        sectionBuilder.Append("<table class=""table table-sm table-bordered sales-lines-table""><thead><tr><th>").Append(thName).Append("</th><th>").Append(thQty).Append("</th><th>").Append(thUnit).Append("</th><th>").Append(thTot).Append("</th></tr></thead><tbody>")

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
    Next
    End If

    Dim metaCity = HttpUtility.HtmlEncode(UiStrings.Text("Report_MetaCity"))
    Dim metaGen = HttpUtility.HtmlEncode(UiStrings.Text("Report_MetaGeneratedAt"))
    Dim metaStart = HttpUtility.HtmlEncode(UiStrings.Text("Report_MetaStartDate"))
    Dim metaEnd = HttpUtility.HtmlEncode(UiStrings.Text("Report_MetaEndDate"))
    Dim lblTotal = HttpUtility.HtmlEncode(UiStrings.Text("Report_GrandTotalPesos"))
    Dim brand = HttpUtility.HtmlEncode(UiStrings.Text("Report_BrandMueblesAlpes"))
    Dim noData = HttpUtility.HtmlEncode(UiStrings.Text("Report_NoData"))

    Dim bodyHtml As String
    If Not hasRows Then
        bodyHtml = "<div class=""alert alert-info"">" & noData & "</div>"
    Else
        bodyHtml = "<div class=""sales-report-sheet"" id=""sales-report-sheet"">" &
                   "<h3 class=""sales-report-brand"">" & brand & "</h3>" &
                   "<table class=""table table-bordered mb-3 sales-meta-table"">" &
                   "<tr><th>" & metaCity & "</th><td>" & HttpUtility.HtmlEncode(cityLabel) & "</td><th>" & metaGen & "</th><td>" & HttpUtility.HtmlEncode(generatedAt.ToString("dd/MM/yyyy HH:mm")) & "</td></tr>" &
                   "<tr><th>" & metaStart & "</th><td>" & HttpUtility.HtmlEncode(startDate.ToString("dd/MM/yyyy")) & "</td><th>" & metaEnd & "</th><td>" & HttpUtility.HtmlEncode(endDate.ToString("dd/MM/yyyy")) & "</td></tr>" &
                   "</table>" &
                   sectionHtml.ToString() &
                   "<div class=""sales-total-row"">" & lblTotal & " <strong>" & HttpUtility.HtmlEncode(grandTotal.ToString("C0")) & "</strong></div>" &
                   "</div>"
    End If
End Code

<div class="card-surface report-print-root" id="sales-report-root">
    <div class="d-flex justify-content-between align-items-center mb-3 no-print">
        <h2 class="page-title mb-0">@UiStrings.Text("Report_SalesMainHeading")</h2>
        <div>
            <a class="btn btn-outline-secondary btn-sm" href="@Url.Action("Index", "Reports")">@UiStrings.Text("Report_BackShort")</a>
        </div>
    </div>
    @Html.Raw(bodyHtml)
</div>
