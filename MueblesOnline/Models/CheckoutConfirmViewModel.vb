Imports System.ComponentModel.DataAnnotations

Public Class CheckoutConfirmViewModel
    <Required(ErrorMessage:="Selecciona una forma de pago.")>
    Public Property PaymentMethodId As Integer

    <StringLength(160)>
    Public Property PurchaseDescription As String

    <StringLength(80)>
    Public Property CardHolderName As String

    <StringLength(19)>
    Public Property CardNumber As String

    <StringLength(5)>
    Public Property CardExpiry As String

    <StringLength(4)>
    Public Property CardCvv As String

    Public Property Items As IList(Of CartItemViewModel)
    Public Property PaymentMethods As IList(Of CheckoutPaymentViewModel)
End Class
