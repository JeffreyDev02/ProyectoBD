Imports System.Security.Cryptography
Imports System.Text

Namespace Infrastructure.Security
    ''' <summary>
    ''' Generación y validación de tokens simples para autenticación API (Android).
    ''' El token se compone de: Base64(userId|timestamp|HMAC-SHA256).
    ''' </summary>
    Public NotInheritable Class TokenHelper
        Private Sub New()
        End Sub

        Private Shared ReadOnly TokenExpiryHours As Integer = 24

        Private Shared ReadOnly Property SecretKey As String
            Get
                Dim raw = System.Configuration.ConfigurationManager.AppSettings("Muebles:ApiTokenSecret")
                Return If(String.IsNullOrWhiteSpace(raw), "MueblesAlpes2026DefaultKey", raw.Trim())
            End Get
        End Property

        Public Shared Function GenerateToken(userId As Integer) As String
            Dim timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            Dim payload = userId.ToString() & "|" & timestamp.ToString()
            Dim signature = ComputeHmac(payload)
            Return Convert.ToBase64String(Encoding.UTF8.GetBytes(payload & "|" & signature))
        End Function

        Public Shared Function ValidateToken(token As String, ByRef userId As Integer) As Boolean
            userId = 0
            Try
                Dim decoded = Encoding.UTF8.GetString(Convert.FromBase64String(token))
                Dim parts = decoded.Split("|"c)
                If parts.Length <> 3 Then Return False

                Dim payloadToVerify = parts(0) & "|" & parts(1)
                Dim expectedSignature = ComputeHmac(payloadToVerify)
                If parts(2) <> expectedSignature Then Return False

                Dim timestamp = Long.Parse(parts(1))
                Dim tokenTime = DateTimeOffset.FromUnixTimeSeconds(timestamp)
                If DateTimeOffset.UtcNow.Subtract(tokenTime).TotalHours > TokenExpiryHours Then Return False

                userId = Integer.Parse(parts(0))
                Return True
            Catch
                Return False
            End Try
        End Function

        Private Shared Function ComputeHmac(data As String) As String
            Using hmac = New HMACSHA256(Encoding.UTF8.GetBytes(SecretKey))
                Dim hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(data))
                Return Convert.ToBase64String(hashBytes)
            End Using
        End Function
    End Class
End Namespace
