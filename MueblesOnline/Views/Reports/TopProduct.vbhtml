@ModelType System.Data.DataTable
@Code
    ViewData("Title") = ViewBag.Title

    Dim startDate As Date = CType(ViewBag.StartDate, Date)
    Dim endDate As Date = CType(ViewBag.EndDate, Date)
    Dim generatedAt As Date = CType(ViewBag.GeneratedAt, Date)
    Dim city As String = Convert.ToString(ViewBag.City)
    Dim cityLabel = If(String.IsNullOrWhiteSpace(city), UiStrings.Text("Report_AllCities"), city)
    Dim hasRows As Boolean = (Model IsNot Nothing AndAlso Model.Rows.Count > 0)

    Dim topCity As String = "-"
    Dim topType As String = "-"
    Dim topName As String = "-"
    Dim displayCity As String = cityLabel
    Dim messageHtml As String = String.Empty

    If hasRows Then
        topCity = Convert.ToString(Model.Rows(0)("CIUDAD"))
        topType = Convert.ToString(Model.Rows(0)("TIPO_MUEBLE"))
        topName = Convert.ToString(Model.Rows(0)("NOMBRE_PRODUCTO"))
        displayCity = topCity
    End If

    If ViewBag.Message IsNot Nothing Then
        messageHtml = "<p class=""section-subtitle"">" & HttpUtility.HtmlEncode(Convert.ToString(ViewBag.Message)) & "</p>"
    End If
End Code

<div class="card-surface report-print-root">
    <div class="d-flex justify-content-between align-items-center mb-3 no-print">
        <h2 class="page-title mb-0">@UiStrings.Text("Report_TopProductMainHeading")</h2>
        <div>
            <a class="btn btn-outline-secondary btn-sm" href="@Url.Action("Index", "Reports")">@UiStrings.Text("Report_BackShort")</a>
        </div>
    </div>

    @Html.Raw(messageHtml)

    <div class="sales-report-sheet">
        <h3 class="sales-report-brand">@UiStrings.Text("Report_BrandMueblesAlpes")</h3>
        <table class="table table-bordered mb-0 sales-meta-table">
            <tr>
                <th colspan="4">@UiStrings.Text("Report_MetaGeneratedAt") @generatedAt.ToString("dd/MM/yyyy HH:mm")</th>
            </tr>
            <tr>
                <th colspan="2">@UiStrings.Text("Report_MetaStartDate") @startDate.ToString("dd/MM/yyyy")</th>
                <th colspan="2">@UiStrings.Text("Report_MetaEndDate") @endDate.ToString("dd/MM/yyyy")</th>
            </tr>
            <tr>
                <th>@UiStrings.Text("Report_TopProduct_ColCity")</th>
                <th>@UiStrings.Text("Report_TopProduct_ColFurnitureType")</th>
                <th colspan="2">@UiStrings.Text("Report_TopProduct_ColProductName")</th>
            </tr>
            <tr>
                <td>@displayCity</td>
                <td>@topType</td>
                <td colspan="2">@topName</td>
            </tr>
        </table>
    </div>
</div>
