Imports System.ComponentModel.DataAnnotations

Public Class ProfessionViewModel
    Public Property ProfessionId As Integer

    <Required>
    Public Property Name As String

    Public Property Specialty As String
    Public Property Description As String
End Class
