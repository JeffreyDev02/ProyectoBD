Imports System.Web
Imports MueblesOnline.Services

Namespace Infrastructure.Security
    ''' <summary>
    ''' Helper para extraer usuario autenticado desde request API.
    ''' Soporta token (Android) y sesión (web) simultáneamente.
    ''' </summary>
    Public NotInheritable Class ApiAuthHelper
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Intenta obtener el usuario autenticado del request actual.
        ''' Primero revisa Authorization header (token), luego sesión.
        ''' </summary>
        Public Shared Function GetAuthenticatedUser() As AuthenticatedUserViewModel
            Dim context = HttpContext.Current
            If context Is Nothing Then Return Nothing

            ' 1) Intentar por token (para Android)
            Dim authHeader = context.Request.Headers("Authorization")
            If Not String.IsNullOrWhiteSpace(authHeader) Then
                Dim token = authHeader.Trim()
                If token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) Then
                    token = token.Substring(7).Trim()
                End If

                Dim userId As Integer
                If TokenHelper.ValidateToken(token, userId) Then
                    ' Obtener datos del usuario desde la BD
                    Dim connStr = System.Configuration.ConfigurationManager.ConnectionStrings("OraclePrimary").ConnectionString
                    Dim svc = New AuthService(connStr)
                    Dim code As Integer
                    Dim msg As String = ""
                    Dim profile = svc.GetProfile(userId, code, msg)
                    If code = 0 AndAlso profile IsNot Nothing Then
                        Return New AuthenticatedUserViewModel With {
                            .UserId = profile.UserId,
                            .Login = profile.Login,
                            .RoleId = profile.RoleId,
                            .UserType = profile.UserType,
                            .Email = profile.Email,
                            .FullName = (If(profile.FirstName, "") & " " & If(profile.LastName, "")).Trim()
                        }
                    End If
                End If
            End If

            ' 2) Fallback: sesión web
            Return TryCast(context.Session?("AuthUser"), AuthenticatedUserViewModel)
        End Function

        ''' <summary>
        ''' Verifica si el usuario autenticado es administrador.
        ''' </summary>
        Public Shared Function IsAdmin(user As AuthenticatedUserViewModel) As Boolean
            If user Is Nothing Then Return False
            Return AppCatalogSettings.IsAdministrator(user.RoleId, user.UserType)
        End Function
    End Class
End Namespace
