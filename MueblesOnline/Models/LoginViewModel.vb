Imports System.ComponentModel.DataAnnotations

Public Class LoginViewModel
    <Display(Name:="Usuario")>
    <Required(ErrorMessage:="El usuario es obligatorio.")>
    Public Property Login As String

    <Display(Name:="Contraseña")>
    <Required(ErrorMessage:="La contraseña es obligatoria.")>
    <DataType(DataType.Password)>
    Public Property Password As String
End Class
