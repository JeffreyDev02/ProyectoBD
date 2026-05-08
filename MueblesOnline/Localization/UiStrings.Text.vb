Imports System.Globalization

Namespace Localization

    Partial Public Class UiStrings

        Public Shared Function Text(key As String) As String
            If String.IsNullOrWhiteSpace(key) Then Return ""
            Dim culture = CultureInfo.CurrentUICulture
            Dim s = ResourceMan.GetString(key.Trim(), culture)
            If s Is Nothing Then
                s = ResourceMan.GetString(key.Trim(), CultureInfo.GetCultureInfo("es-GT"))
            End If
            If s Is Nothing Then
                s = ResourceMan.GetString(key.Trim(), CultureInfo.InvariantCulture)
            End If
            Return If(s, "[" & key & "]")
        End Function

        Public Shared Function TextFormat(key As String, ParamArray args As Object()) As String
            Dim template = Text(key)
            If args Is Nothing OrElse args.Length = 0 Then Return template
            Return String.Format(CultureInfo.CurrentUICulture, template, args)
        End Function

    End Class

End Namespace
