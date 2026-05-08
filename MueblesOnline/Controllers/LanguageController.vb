Imports System.Web.Mvc
Imports MueblesOnline.Infrastructure.Culture

Public Class LanguageController
    Inherits Controller

    ''' <summary>Cambia idioma (cookie) y redirige a la página actual u origen seguro.</summary>
    <HttpGet>
    Public Function [Set](code As String, Optional returnUrl As String = Nothing) As ActionResult
        Dim normalized = LanguageCookie.Normalize(code)
        Dim cookie As New HttpCookie(LanguageCookie.Name, normalized) With {
            .HttpOnly = False,
            .Secure = Request.IsSecureConnection,
            .Expires = Date.UtcNow.AddYears(1),
            .Path = "/"
        }
        cookie.SameSite = SameSiteMode.Lax
        Response.Cookies.Add(cookie)

        If String.IsNullOrWhiteSpace(returnUrl) OrElse Not Url.IsLocalUrl(returnUrl) Then
            returnUrl = Url.Action("Index", "Home")
        End If
        Return Redirect(returnUrl)
    End Function

End Class
