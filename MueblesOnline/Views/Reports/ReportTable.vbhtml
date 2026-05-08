@ModelType System.Data.DataTable
@Code
    ViewData("Title") = ViewBag.Title
End Code

<div class="card-surface">
    <h2 class="page-title">@ViewBag.Title</h2>
    <p><a class="btn btn-outline-secondary btn-sm" href="@Url.Action("Index", "Reports")">@UiStrings.Text("Report_BackToReports")</a></p>
    @If ViewBag.Message IsNot Nothing Then
        @<p class="section-subtitle">@ViewBag.Message</p>
    End If

    @If Model Is Nothing OrElse Model.Rows.Count = 0 Then
        @<div class="alert alert-info">@UiStrings.Text("Report_NoData")</div>
    Else
        @<table class="table table-striped table-bordered">
            <thead>
                <tr>
                    @For Each c As System.Data.DataColumn In Model.Columns
                        @<th>@c.ColumnName</th>
                    Next
                </tr>
            </thead>
            <tbody>
                @For Each r As System.Data.DataRow In Model.Rows
                    @<tr>
                        @For Each c As System.Data.DataColumn In Model.Columns
                            @<td>@Convert.ToString(r(c.ColumnName))</td>
                        Next
                    </tr>
                Next
            </tbody>
        </table>
    End If
</div>
