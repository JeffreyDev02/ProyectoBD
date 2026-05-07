Imports System.Text
Imports System.Web.Http
Imports System.Web.Mvc
Imports System.Web.Optimization
Imports MueblesOnline.Infrastructure.Mvc

Public Class MvcApplication
    Inherits System.Web.HttpApplication

    Protected Sub Application_BeginRequest()
        Response.Charset = "utf-8"
        Response.ContentEncoding = Encoding.UTF8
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
