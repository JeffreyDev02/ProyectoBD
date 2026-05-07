Imports System.Globalization

Namespace Infrastructure
    ''' <summary>Formatos de moneda y decimales con punto (.) como separador decimal para consistencia visual.</summary>
    Public Module MoneyFormat
        Public Function FormatUsd(amount As Decimal) As String
            Return "$" & amount.ToString("#,##0.00", CultureInfo.InvariantCulture)
        End Function

        Public Function FormatUsd(amount As Decimal?) As String
            If Not amount.HasValue Then Return "$0.00"
            Return FormatUsd(amount.Value)
        End Function

        Public Function FormatDimension(amount As Decimal) As String
            Return amount.ToString("#,##0.##", CultureInfo.InvariantCulture)
        End Function

        Public Function FormatDimension(amount As Decimal?) As String
            If Not amount.HasValue Then Return "—"
            Return FormatDimension(amount.Value)
        End Function
    End Module
End Namespace
