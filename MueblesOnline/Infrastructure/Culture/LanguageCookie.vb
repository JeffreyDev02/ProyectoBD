Imports System.Globalization

Namespace Infrastructure.Culture

    ''' <summary>
    ''' Cookie y códigos de idioma admitidos por el portal (selector + Thread culture).
    ''' </summary>
    Public NotInheritable Class LanguageCookie

        Public Const Name As String = "muebles_lang"

        ''' <summary>Código guardado en cookie y reconocido por el sitio (español Guatemala).</summary>
        Public Const SpanishGuatemala As String = "es-GT"

        ''' <summary>Inglés (satélite en recursos).</summary>
        Public Const English As String = "en"

        Private Sub New()
        End Sub

        Public Shared Function Normalize(code As String) As String
            If String.IsNullOrWhiteSpace(code) Then Return SpanishGuatemala
            Dim c = code.Trim().ToLowerInvariant()
            If c = "en" OrElse c.StartsWith("en-", StringComparison.Ordinal) Then Return English
            Return SpanishGuatemala
        End Function

        Public Shared Function ToCultureInfo(code As String) As CultureInfo
            Dim n = Normalize(code)
            If n = English Then Return CultureInfo.GetCultureInfo("en")
            Return CultureInfo.GetCultureInfo(SpanishGuatemala)
        End Function

    End Class

End Namespace
