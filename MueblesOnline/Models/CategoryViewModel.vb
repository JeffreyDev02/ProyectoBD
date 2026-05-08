Imports System.ComponentModel.DataAnnotations

''' <summary>Administración de MUE_CATEGORIA (tipo visible + nombre).</summary>
Public Class CategoryViewModel
    Public Property CategoryId As Integer

    <Required(ErrorMessage:="El tipo es obligatorio.")>
    <Display(Name:="Tipo")>
    Public Property Tipo As String

    <Display(Name:="Nombre")>
    Public Property Nombre As String
End Class
