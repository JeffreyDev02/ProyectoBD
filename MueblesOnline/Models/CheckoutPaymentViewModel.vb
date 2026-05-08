Imports System.ComponentModel.DataAnnotations

Public Class CheckoutPaymentViewModel
    <Required>
    Public Property PaymentMethodId As Integer

    Public Property PaymentMethodName As String
    Public Property Notes As String
End Class
