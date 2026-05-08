Imports System.ComponentModel.DataAnnotations

Public Class UserProfileViewModel
    Public Property UserId As Integer
    ''' <summary>Rol desde BD (junto con UserType permite detectar administrador según configuración).</summary>
    Public Property RoleId As Integer

    <Display(Name:="Usuario (login)")>
    <Required(ErrorMessage:="El usuario es obligatorio.")>
    Public Property Login As String

    <Display(Name:="Primer nombre")>
    <Required(ErrorMessage:="El primer nombre es obligatorio.")>
    Public Property FirstName As String

    <Display(Name:="Segundo nombre")>
    Public Property MiddleName As String

    <Display(Name:="Primer apellido")>
    <Required(ErrorMessage:="El primer apellido es obligatorio.")>
    Public Property LastName As String

    <Display(Name:="Segundo apellido")>
    Public Property SecondLastName As String

    <Display(Name:="Teléfono de residencia")>
    Public Property HomePhone As Integer?
    <Display(Name:="Teléfono celular")>
    Public Property MobilePhone As Integer?
    Public Property Zone As Integer?
    <Display(Name:="Municipio")>
    Public Property Municipality As String
    <Display(Name:="Departamento")>
    Public Property Department As String
    <Display(Name:="Ciudad")>
    Public Property City As String

    <Display(Name:="País")>
    <Required(ErrorMessage:="El país es obligatorio.")>
    Public Property Country As String

    <Display(Name:="Correo electrónico")>
    <Required(ErrorMessage:="El correo electrónico es obligatorio.")>
    <EmailAddress(ErrorMessage:="Ingresa un correo electrónico válido.")>
    Public Property Email As String
    Public Property UserType As String
End Class
