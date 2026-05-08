Imports System.Globalization
Imports System.Text
Imports System.Threading
Imports System.Web.Http
Imports System.Web.Mvc
Imports System.Web.Optimization
Imports MueblesOnline.Infrastructure.Culture
Imports MueblesOnline.Infrastructure.Mvc

Public Class MvcApplication
    Inherits System.Web.HttpApplication

    Protected Sub Application_BeginRequest(sender As Object, e As EventArgs)
        Response.Charset = "utf-8"
        Response.ContentEncoding = Encoding.UTF8

        Dim langCode = LanguageCookie.SpanishGuatemala
        Dim cookie = Request.Cookies(LanguageCookie.Name)
        If cookie IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(cookie.Value) Then
            langCode = cookie.Value
        Else
            Dim accept = Request.Headers("Accept-Language")
            If Not String.IsNullOrWhiteSpace(accept) AndAlso accept.Trim().ToLowerInvariant().StartsWith("en", StringComparison.Ordinal) Then
                langCode = LanguageCookie.English
            End If
        End If

        Dim culture = LanguageCookie.ToCultureInfo(langCode)
        Thread.CurrentThread.CurrentCulture = culture
        Thread.CurrentThread.CurrentUICulture = culture
    End Sub

    Protected Sub Application_Start()
        ModelBinders.Binders(GetType(Decimal)) = New FlexibleDecimalModelBinder()
        ModelBinders.Binders(GetType(Decimal?)) = New FlexibleDecimalModelBinder()
        ModelBinders.Binders(GetType(Integer)) = New FlexibleIntegerModelBinder()
        ModelBinders.Binders(GetType(Integer?)) = New FlexibleIntegerModelBinder()

        AreaRegistration.RegisterAllAreas()
        GlobalConfiguration.Configure(AddressOf WebApiConfig.Register)
        FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters)
        RouteConfig.RegisterRoutes(RouteTable.Routes)
        BundleConfig.RegisterBundles(BundleTable.Bundles)
    End Sub
End Class
