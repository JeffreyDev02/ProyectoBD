Imports System.Web.Mvc

Namespace Infrastructure.Security
    Public Class SessionAuthorizeAttribute
        Inherits ActionFilterAttribute

        Public Property RequireAdmin As Boolean = False

        Public Overrides Sub OnActionExecuting(filterContext As ActionExecutingContext)
            Dim user = TryCast(filterContext.HttpContext.Session("AuthUser"), AuthenticatedUserViewModel)
            If user Is Nothing Then
                filterContext.Controller.TempData("ErrorMessage") = "Debes iniciar sesión para acceder a esta sección."
                filterContext.Result = New RedirectToRouteResult(New System.Web.Routing.RouteValueDictionary(
                    New With {
                        .controller = "Account",
                        .action = "Login",
                        .returnUrl = filterContext.HttpContext.Request.RawUrl
                    }
                ))
                Return
            End If

            If RequireAdmin Then
                Dim isAdmin = AppCatalogSettings.IsAdministrator(user.RoleId, user.UserType)
                If Not isAdmin Then
                    filterContext.Controller.TempData("ErrorMessage") = "No tienes permiso para acceder a este módulo."
                    filterContext.Result = New RedirectToRouteResult(New System.Web.Routing.RouteValueDictionary(
                        New With {
                            .controller = "Home",
                            .action = "Index"
                        }
                    ))
                    Return
                End If
            End If

            MyBase.OnActionExecuting(filterContext)
        End Sub
    End Class
End Namespace
