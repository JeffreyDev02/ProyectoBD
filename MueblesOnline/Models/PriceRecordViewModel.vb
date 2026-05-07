Imports System.ComponentModel.DataAnnotations

Public Class PriceRecordViewModel
    Public Property PriceId As Integer
    Public Property ProductId As Integer
    Public Property ProductName As String
    Public Property ProductReference As String

    <Required(ErrorMessage:="Indica el valor del precio.")>
    <Display(Name:="Valor")>
    Public Property Value As Decimal?

    <Required(ErrorMessage:="Indica la cantidad en existencia.")>
    <Range(0, Integer.MaxValue, ErrorMessage:="La existencia debe ser un entero mayor o igual a cero.")>
    <Display(Name:="Stock")>
    Public Property Stock As Integer?

    <Required>
    <Display(Name:="Fecha de inicio")>
    Public Property StartDate As Date

    <Display(Name:="Fecha fin")>
    Public Property EndDate As Date?

    Public Property Active As Integer = 1
End Class
