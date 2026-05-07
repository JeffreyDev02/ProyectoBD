Imports MueblesOnline.Infrastructure.Security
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
        ViewBag.Title = "Ventas diarias por tipo"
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
        ViewBag.Title = "Producto más vendido"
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
        ViewBag.Title = "Compras por cliente"
        ViewBag.Message = msg
        ViewBag.GeneratedAt = Date.Now
        ViewBag.UserId = userId
        Return View("PurchasesByClient", dt)
    End Function

    Function CashClosures() As ActionResult
        Dim code As Integer
        Dim msg As String = ""
        Dim dt = Service().CashClosures(code, msg)
        ViewBag.Title = "Reporte de cierre de cajas"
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
        ViewBag.Title = "Reporte marketing (LTV/Actividad/Retención/Cohorte/Remarketing)"
        ViewBag.Message = msg
        Return View("ReportTable", dt)
    End Function

    Function MarketingLtv(startDate As Date?, endDate As Date?) As ActionResult
        Dim fromDate = If(startDate, Date.Today.AddDays(-30))
        Dim toDate = If(endDate, Date.Today)
        Dim code As Integer
        Dim msg As String = ""
        Dim dt = Service().MarketingLtv(fromDate, toDate, code, msg)
        ViewBag.Title = "Reporte de Marketing - LTV"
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
        ViewBag.Title = "Reporte de Marketing - Actividad"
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
        ViewBag.Title = "Reporte de Marketing - Retención"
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
        ViewBag.Title = "Reporte de Marketing - Cohorte"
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
        ViewBag.Title = "Reporte de Marketing - Remarketing"
        ViewBag.Message = msg
        ViewBag.StartDate = fromDate
        ViewBag.EndDate = toDate
        ViewBag.GeneratedAt = Date.Now
        Return View("MarketingRemarketing", dt)
    End Function
End Class
