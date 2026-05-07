Imports System.ComponentModel.DataAnnotations

Public Class ClientViewModel
    Public Property UserId As Integer

    <Display(Name:="Rol")>
    Public Property RoleId As Integer

    <Display(Name:="Tipo de documento")>
    Public Property DocumentTypeId As Integer

    <Display(Name:="Profesión")>
    Public Property ProfessionId As Integer?

    <Display(Name:="Usuario (login)")>
    <Required(ErrorMessage:="El usuario es obligatorio.")>
    Public Property Login As String

    <Display(Name:="Contraseña")>
    <Required(ErrorMessage:="La contraseña es obligatoria.")>
    <DataType(DataType.Password)>
    Public Property Password As String

    <Display(Name:="Activo")>
    Public Property IsActive As Integer = 1

    <Display(Name:="No. documento")>
    <Required(ErrorMessage:="El número de documento es obligatorio.")>
    Public Property DocumentNumber As Long?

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

    Public Property BirthDate As Date?

    <Display(Name:="Teléfono de residencia")>
    <Required(ErrorMessage:="El teléfono de residencia es obligatorio.")>
    Public Property HomePhone As Long?

    <Display(Name:="Teléfono celular")>
    Public Property MobilePhone As Long?

    Public Property Zone As Integer?

    <Display(Name:="Municipio")>
    <Required(ErrorMessage:="El municipio es obligatorio.")>
    Public Property Municipality As String

    <Display(Name:="Departamento")>
    <Required(ErrorMessage:="El departamento es obligatorio.")>
    Public Property Department As String

    <Display(Name:="Ciudad")>
    <Required(ErrorMessage:="La ciudad es obligatoria.")>
    Public Property City As String

    <Display(Name:="País")>
    <Required(ErrorMessage:="El país es obligatorio.")>
    Public Property Country As String = "Guatemala"

    <Display(Name:="Correo electrónico")>
    <Required(ErrorMessage:="El correo electrónico es obligatorio.")>
    <EmailAddress(ErrorMessage:="Ingresa un correo electrónico válido.")>
    Public Property Email As String

    <Display(Name:="NIT")>
    Public Property NIT As String

    Public Property UserType As String
End Class
