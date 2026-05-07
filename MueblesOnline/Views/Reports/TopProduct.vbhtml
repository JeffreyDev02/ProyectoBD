@ModelType System.Data.DataTable
@Code
    ViewData("Title") = "Producto más vendido"

    Dim startDate As Date = CType(ViewBag.StartDate, Date)
    Dim endDate As Date = CType(ViewBag.EndDate, Date)
    Dim generatedAt As Date = CType(ViewBag.GeneratedAt, Date)
    Dim city As String = Convert.ToString(ViewBag.City)
    Dim cityLabel = If(String.IsNullOrWhiteSpace(city), "Todas las ciudades", city)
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
        <h2 class="page-title mb-0">Reporte del producto más vendido</h2>
        <div>
            <a class="btn btn-outline-secondary btn-sm" href="@Url.Action("Index", "Reports")">Volver</a>
        </div>
    </div>

    @Html.Raw(messageHtml)

    <div class="sales-report-sheet">
        <h3 class="sales-report-brand">Muebles ALPES</h3>
        <table class="table table-bordered mb-0 sales-meta-table">
            <tr>
                <th colspan="4">Fecha generación: @generatedAt.ToString("dd/MM/yyyy HH:mm")</th>
            </tr>
            <tr>
                <th colspan="2">Fecha inicio: @startDate.ToString("dd/MM/yyyy")</th>
                <th colspan="2">Fecha fin: @endDate.ToString("dd/MM/yyyy")</th>
            </tr>
            <tr>
                <th>Ciudad</th>
                <th>Tipo Mueble</th>
                <th colspan="2">Nombre</th>
            </tr>
            <tr>
                <td>@displayCity</td>
                <td>@topType</td>
                <td colspan="2">@topName</td>
            </tr>
        </table>
    </div>
</div>
