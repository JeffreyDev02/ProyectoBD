Imports MailKit.Net.Smtp
Imports MailKit.Security
Imports MimeKit
Imports MueblesOnline.Infrastructure

Namespace Services
    Public Class EmailService
        Public Sub SendWelcomeEmail(toAddress As String, fullName As String)
            Dim safeName = If(String.IsNullOrWhiteSpace(fullName), "cliente", fullName.Trim())
            Dim body = "Hola " & safeName & "," & Environment.NewLine & Environment.NewLine &
                       "Tu cuenta en Muebles Online fue creada correctamente." & Environment.NewLine &
                       "Ya puedes iniciar sesión y realizar compras en el portal." & Environment.NewLine & Environment.NewLine &
                       "¡Bienvenido(a)!"
            SendEmail(toAddress, "Bienvenido(a) a Muebles Online", body)
        End Sub

        Public Sub SendPurchaseConfirmation(toAddress As String, fullName As String, orderId As Integer, total As Decimal)
            Dim body = "Hola " & fullName & "," & Environment.NewLine & Environment.NewLine &
                       "Tu compra fue registrada correctamente." & Environment.NewLine &
                       "Número de orden: " & orderId & Environment.NewLine &
                       "Total: " & MoneyFormat.FormatUsd(total) & Environment.NewLine & Environment.NewLine &
                       "Gracias por comprar en Muebles Online."
            SendEmail(toAddress, "Confirmación de compra - Muebles Online", body)
        End Sub

        Public Sub SendPasswordChangedEmail(toAddress As String, fullName As String)
            SendEmail(
                toAddress,
                "Muebles Online - Cambio de contraseña",
                "Hola " & fullName & "," & Environment.NewLine & Environment.NewLine &
                "Tu contraseña fue actualizada correctamente." & Environment.NewLine &
                "Si no reconoces este cambio, contacta al administrador."
            )
        End Sub

        Private Sub SendEmail(toAddress As String, subject As String, body As String)
            If String.IsNullOrWhiteSpace(toAddress) Then
                Return
            End If

            Dim smtpHost = System.Configuration.ConfigurationManager.AppSettings("SmtpHost")
            Dim smtpPortText = System.Configuration.ConfigurationManager.AppSettings("SmtpPort")
            Dim smtpUser = System.Configuration.ConfigurationManager.AppSettings("SmtpUser")
            Dim smtpPassword = System.Configuration.ConfigurationManager.AppSettings("SmtpPassword")
            Dim smtpFrom = System.Configuration.ConfigurationManager.AppSettings("SmtpFrom")
            Dim smtpSslText = System.Configuration.ConfigurationManager.AppSettings("SmtpUseSsl")

            Dim smtpPort As Integer = 587
            Integer.TryParse(smtpPortText, smtpPort)

            Dim useSsl As Boolean = True
            Boolean.TryParse(smtpSslText, useSsl)

            If String.IsNullOrWhiteSpace(smtpHost) OrElse String.IsNullOrWhiteSpace(smtpFrom) Then
                Return
            End If

            Dim mail As New MimeMessage()
            mail.From.Add(MailboxAddress.Parse(smtpFrom))
            mail.To.Add(MailboxAddress.Parse(toAddress))
            mail.Subject = subject
            mail.Body = New TextPart("plain") With {.Text = body}

            Using client As New SmtpClient()
                Dim socketOption As SecureSocketOptions
                If useSsl Then
                    ' Gmail 465 usa SSL implícito; 587 usa STARTTLS.
                    socketOption = If(smtpPort = 465, SecureSocketOptions.SslOnConnect, SecureSocketOptions.StartTls)
                Else
                    socketOption = SecureSocketOptions.Auto
                End If

                client.Connect(smtpHost, smtpPort, socketOption)
                If Not String.IsNullOrWhiteSpace(smtpUser) Then
                    client.Authenticate(smtpUser, smtpPassword)
                End If
                client.Send(mail)
                client.Disconnect(True)
            End Using
        End Sub
    End Class
End Namespace
