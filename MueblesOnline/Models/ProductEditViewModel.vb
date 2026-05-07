Imports System.ComponentModel.DataAnnotations

Public Class ProductEditViewModel
    Public Property ProductId As Integer

    <Required(ErrorMessage:="Selecciona una categoría.")>
    Public Property CategoryId As Integer?

    <Required(ErrorMessage:="La referencia es obligatoria.")>
    <Display(Name:="Referencia")>
    Public Property Reference As String

    <Required(ErrorMessage:="El nombre es obligatorio.")>
    <Display(Name:="Nombre")>
    Public Property Name As String

    <Display(Name:="Descripción")>
    Public Property Description As String

    <Display(Name:="Material")>
    Public Property ProductMaterial As String

    ''' <summary>Precio y stock se capturan en la pantalla de registros de precios (PDF), no en el alta/edición del mueble.</summary>
    <Display(Name:="Precio")>
    Public Property UnitPrice As Decimal?

    <Display(Name:="Stock")>
    Public Property Stock As Integer?

    <Required(ErrorMessage:="Indica el alto en cm.")>
    <Display(Name:="Alto (cm)")>
    Public Property HeightCm As Decimal?

    <Required(ErrorMessage:="Indica el ancho en cm.")>
    <Display(Name:="Ancho (cm)")>
    Public Property WidthCm As Decimal?

    <Required(ErrorMessage:="Indica la profundidad en cm.")>
    <Display(Name:="Profundidad (cm)")>
    Public Property DepthCm As Decimal?

    <Display(Name:="Color")>
    Public Property Color As String

    <Required(ErrorMessage:="Indica el peso en gramos.")>
    <Display(Name:="Peso (g)")>
    Public Property WeightGrams As Decimal?

    <Display(Name:="Tipo (categoría)")>
    Public Property TypeName As String

    Public Property HasPhoto As Boolean
End Class
