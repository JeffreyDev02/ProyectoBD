Public Class HomeController
    Inherits System.Web.Mvc.Controller

    Function Index() As ActionResult
        Return View()
    End Function

    Function About() As ActionResult
        ViewData("Message") = "Portal de Muebles de los Alpes (Web + API para Android)"

        Return View()
    End Function

    Function Contact() As ActionResult
        ViewData("Message") = "Equipo Muebles Online - UMG"

        Return View()
    End Function
End Class
