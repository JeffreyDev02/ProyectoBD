Imports System.ComponentModel.DataAnnotations

Public Class ChangePasswordViewModel
    <Required>
    <DataType(DataType.Password)>
    Public Property CurrentPassword As String

    <Required>
    <DataType(DataType.Password)>
    <MinLength(4)>
    Public Property NewPassword As String

    <Required>
    <DataType(DataType.Password)>
    <Compare("NewPassword", ErrorMessage:="La confirmación no coincide con la nueva contraseña.")>
    Public Property ConfirmPassword As String
End Class
