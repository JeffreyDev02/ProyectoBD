Imports MueblesOnline.Infrastructure.Security
Imports MueblesOnline.Localization
Imports MueblesOnline.Services

<SessionAuthorize(RequireAdmin:=True)>
Public Class ReportsController
    Inherits Controller

    Private Function Service() As ReportService
        Dim useReplica = String.Equals(System.Configuration.ConfigurationManager.AppSettings("UseReportingDatabaseForReports"), "true", StringComparison.OrdinalIgnoreCase)
        Dim connName = If(useReplica, "OracleReporting", "OraclePrimary")
        Return New ReportService(System.Configuration.ConfigurationManager.ConnectionStrings(connName).ConnectionString)
    End Function

    Function Index() As ActionResult
        Return View()
    End Function

    Function SalesByType(startDate As Date?, endDate As Date?, city As String) As ActionResult
        Dim fromDate = If(startDate, Date.Today.AddDays(-30))
        Dim toDate = If(endDate, Date.Today)
        Dim code As Integer
        Dim msg As String = ""
        Dim dt = Service().SalesByType(fromDate, toDate, city, code, msg)
        ViewBag.Title = UiStrings.Text("Report_Title_SalesByType")
        ViewBag.Message = msg
        ViewBag.StartDate = fromDate
        ViewBag.EndDate = toDate
        ViewBag.City = city
        ViewBag.GeneratedAt = Date.Now
        Return View("SalesByType", dt)
    End Function

    Function TopProduct(startDate As Date?, endDate As Date?, city As String, furnitureType As String) As ActionResult
        Dim fromDate = If(startDate, Date.Today.AddDays(-30))
        Dim toDate = If(endDate, Date.Today)
        Dim code As Integer
        Dim msg As String = ""
        Dim dt = Service().TopProduct(fromDate, toDate, city, furnitureType, code, msg)
        ViewBag.Title = UiStrings.Text("Report_Title_TopProduct")
        ViewBag.Message = msg
        ViewBag.StartDate = fromDate
        ViewBag.EndDate = toDate
        ViewBag.City = city
        ViewBag.GeneratedAt = Date.Now
        Return View("TopProduct", dt)
    End Function

    Function PurchasesByClient(userId As Integer) As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim dt = Service().PurchasesByClient(userId, code, msg)
        ViewBag.Title = UiStrings.Text("Report_Title_PurchasesByClient")
        ViewBag.Message = msg
        ViewBag.GeneratedAt = Date.Now
        ViewBag.UserId = userId
        Return View("PurchasesByClient", dt)
    End Function

    Function CashClosures() As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim dt = Service().CashClosures(code, msg)
        ViewBag.Title = UiStrings.Text("Report_Title_CashClosures")
        ViewBag.Message = msg
        ViewBag.GeneratedAt = Date.Now
        Return View("CashClosures", dt)
    End Function

    Function Marketing(startDate As Date?, endDate As Date?) As ActionResult
        Dim fromDate = If(startDate, Date.Today.AddDays(-30))
        Dim toDate = If(endDate, Date.Today)
        Dim code As Integer
        Dim msg As String = ""
        Dim dt = Service().MarketingBase(fromDate, toDate, code, msg)
        ViewBag.Title = UiStrings.Text("Report_Title_MarketingBundle")
        ViewBag.Message = msg
        Return View("ReportTable", dt)
    End Function

    Function MarketingLtv(startDate As Date?, endDate As Date?) As ActionResult
        Dim fromDate = If(startDate, Date.Today.AddDays(-30))
        Dim toDate = If(endDate, Date.Today)
        Dim code As Integer
        Dim msg As String = ""
        Dim dt = Service().MarketingLtv(fromDate, toDate, code, msg)
        ViewBag.Title = UiStrings.Text("Report_Title_MarketingLtv")
        ViewBag.Message = msg
        ViewBag.StartDate = fromDate
        ViewBag.EndDate = toDate
        ViewBag.GeneratedAt = Date.Now
        Return View("MarketingLtv", dt)
    End Function

    Function MarketingActivity(startDate As Date?, endDate As Date?) As ActionResult
        Dim fromDate = If(startDate, Date.Today.AddDays(-30))
        Dim toDate = If(endDate, Date.Today)
        Dim code As Integer
        Dim msg As String = ""
        Dim dt = Service().MarketingActivity(fromDate, toDate, code, msg)
        ViewBag.Title = UiStrings.Text("Report_Title_MarketingActivity")
        ViewBag.Message = msg
        ViewBag.StartDate = fromDate
        ViewBag.EndDate = toDate
        ViewBag.GeneratedAt = Date.Now
        Return View("MarketingActivity", dt)
    End Function

    Function MarketingRetention(startDate As Date?, endDate As Date?) As ActionResult
        Dim fromDate = If(startDate, Date.Today.AddDays(-30))
        Dim toDate = If(endDate, Date.Today)
        Dim code As Integer
        Dim msg As String = ""
        Dim dt = Service().MarketingRetention(fromDate, toDate, code, msg)
        ViewBag.Title = UiStrings.Text("Report_Title_MarketingRetention")
        ViewBag.Message = msg
        ViewBag.StartDate = fromDate
        ViewBag.EndDate = toDate
        ViewBag.GeneratedAt = Date.Now
        Return View("MarketingRetention", dt)
    End Function

    Function MarketingCohort(startDate As Date?, endDate As Date?) As ActionResult
        Dim fromDate = If(startDate, Date.Today.AddDays(-30))
        Dim toDate = If(endDate, Date.Today)
        Dim code As Integer
        Dim msg As String = ""
        Dim dt = Service().MarketingCohort(fromDate, toDate, code, msg)
        ViewBag.Title = UiStrings.Text("Report_Title_MarketingCohort")
        ViewBag.Message = msg
        ViewBag.StartDate = fromDate
        ViewBag.EndDate = toDate
        ViewBag.GeneratedAt = Date.Now
        Return View("MarketingCohort", dt)
    End Function

    Function MarketingRemarketing(startDate As Date?, endDate As Date?) As ActionResult
        Dim fromDate = If(startDate, Date.Today.AddDays(-30))
        Dim toDate = If(endDate, Date.Today)
        Dim code As Integer
        Dim msg As String = ""
        Dim dt = Service().MarketingRemarketing(fromDate, toDate, code, msg)
        ViewBag.Title = UiStrings.Text("Report_Title_MarketingRemarketing")
        ViewBag.Message = msg
        ViewBag.StartDate = fromDate
        ViewBag.EndDate = toDate
        ViewBag.GeneratedAt = Date.Now
        Return View("MarketingRemarketing", dt)
    End Function
End Class
