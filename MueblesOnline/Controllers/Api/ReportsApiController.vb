Imports System.Web.Http
Imports System.Data
Imports MueblesOnline.Services
Imports MueblesOnline.Infrastructure.Security

Namespace Controllers.Api
    ''' <summary>
    ''' API de reportes (admin). Delega a ReportService (stored procedures Oracle).
    ''' Convierte DataTable a List(Of Dictionary) para serialización JSON.
    ''' </summary>
    Public Class ReportsApiController
        Inherits ApiController

        Private Function ReportSvc() As ReportService
            Dim connName = "OraclePrimary"
            Return New ReportService(System.Configuration.ConfigurationManager.ConnectionStrings(connName).ConnectionString)
        End Function

        Private Shared Function DataTableToList(dt As DataTable) As List(Of Dictionary(Of String, Object))
            Dim result = New List(Of Dictionary(Of String, Object))()
            If dt Is Nothing Then Return result
            For Each row As DataRow In dt.Rows
                Dim dict = New Dictionary(Of String, Object)()
                For Each col As DataColumn In dt.Columns
                    dict(col.ColumnName) = If(row.IsNull(col), Nothing, row(col))
                Next
                result.Add(dict)
            Next
            Return result
        End Function

        <HttpGet>
        <Route("api/reports/sales-by-type")>
        Public Function SalesByType(Optional startDate As Date? = Nothing, Optional endDate As Date? = Nothing, Optional city As String = Nothing) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim fromDate = If(startDate, Date.Today.AddDays(-30))
            Dim toDate = If(endDate, Date.Today)
            Dim code As Integer
            Dim msg As String = ""
            Dim dt = ReportSvc().SalesByType(fromDate, toDate, city, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(New With {.title = "Ventas diarias por tipo", .rows = DataTableToList(dt)})
        End Function

        <HttpGet>
        <Route("api/reports/top-product")>
        Public Function TopProduct(Optional startDate As Date? = Nothing, Optional endDate As Date? = Nothing, Optional city As String = Nothing, Optional furnitureType As String = Nothing) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim fromDate = If(startDate, Date.Today.AddDays(-30))
            Dim toDate = If(endDate, Date.Today)
            Dim code As Integer
            Dim msg As String = ""
            Dim dt = ReportSvc().TopProduct(fromDate, toDate, city, furnitureType, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(New With {.title = "Producto más vendido", .rows = DataTableToList(dt)})
        End Function

        <HttpGet>
        <Route("api/reports/purchases-by-client")>
        Public Function PurchasesByClient(Optional userId As Integer = 0) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim code As Integer
            Dim msg As String = ""
            Dim dt = ReportSvc().PurchasesByClient(userId, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(New With {.title = "Compras por cliente", .rows = DataTableToList(dt)})
        End Function

        <HttpGet>
        <Route("api/reports/cash-closures")>
        Public Function CashClosures() As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim code As Integer
            Dim msg As String = ""
            Dim dt = ReportSvc().CashClosures(code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(New With {.title = "Cierre de cajas", .rows = DataTableToList(dt)})
        End Function

        <HttpGet>
        <Route("api/reports/marketing-ltv")>
        Public Function MarketingLtv(Optional startDate As Date? = Nothing, Optional endDate As Date? = Nothing) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim fromDate = If(startDate, Date.Today.AddDays(-30))
            Dim toDate = If(endDate, Date.Today)
            Dim code As Integer
            Dim msg As String = ""
            Dim dt = ReportSvc().MarketingLtv(fromDate, toDate, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(New With {.title = "Marketing - LTV", .rows = DataTableToList(dt)})
        End Function

        <HttpGet>
        <Route("api/reports/marketing-base")>
        Public Function MarketingBase(Optional startDate As Date? = Nothing, Optional endDate As Date? = Nothing) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim fromDate = If(startDate, Date.Today.AddDays(-30))
            Dim toDate = If(endDate, Date.Today)
            Dim code As Integer
            Dim msg As String = ""
            Dim dt = ReportSvc().MarketingBase(fromDate, toDate, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(New With {.title = "Marketing - datos base", .rows = DataTableToList(dt)})
        End Function

        <HttpGet>
        <Route("api/reports/marketing-activity")>
        Public Function MarketingActivity(Optional startDate As Date? = Nothing, Optional endDate As Date? = Nothing) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim fromDate = If(startDate, Date.Today.AddDays(-30))
            Dim toDate = If(endDate, Date.Today)
            Dim code As Integer
            Dim msg As String = ""
            Dim dt = ReportSvc().MarketingActivity(fromDate, toDate, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(New With {.title = "Marketing - actividad", .rows = DataTableToList(dt)})
        End Function

        <HttpGet>
        <Route("api/reports/marketing-retention")>
        Public Function MarketingRetention(Optional startDate As Date? = Nothing, Optional endDate As Date? = Nothing) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim fromDate = If(startDate, Date.Today.AddDays(-30))
            Dim toDate = If(endDate, Date.Today)
            Dim code As Integer
            Dim msg As String = ""
            Dim dt = ReportSvc().MarketingRetention(fromDate, toDate, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(New With {.title = "Marketing - retención", .rows = DataTableToList(dt)})
        End Function

        <HttpGet>
        <Route("api/reports/marketing-cohort")>
        Public Function MarketingCohort(Optional startDate As Date? = Nothing, Optional endDate As Date? = Nothing) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim fromDate = If(startDate, Date.Today.AddDays(-30))
            Dim toDate = If(endDate, Date.Today)
            Dim code As Integer
            Dim msg As String = ""
            Dim dt = ReportSvc().MarketingCohort(fromDate, toDate, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(New With {.title = "Marketing - cohorte", .rows = DataTableToList(dt)})
        End Function

        <HttpGet>
        <Route("api/reports/marketing-remarketing")>
        Public Function MarketingRemarketing(Optional startDate As Date? = Nothing, Optional endDate As Date? = Nothing) As IHttpActionResult
            Dim user = ApiAuthHelper.GetAuthenticatedUser()
            If Not ApiAuthHelper.IsAdmin(user) Then Return Unauthorized()
            Dim fromDate = If(startDate, Date.Today.AddDays(-30))
            Dim toDate = If(endDate, Date.Today)
            Dim code As Integer
            Dim msg As String = ""
            Dim dt = ReportSvc().MarketingRemarketing(fromDate, toDate, code, msg)
            If code <> 0 Then Return BadRequest(msg)
            Return Ok(New With {.title = "Marketing - remarketing", .rows = DataTableToList(dt)})
        End Function
    End Class
End Namespace
