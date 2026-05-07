Imports System.Configuration
Imports System.Globalization

''' <summary>
''' Valores de negocio (roles, tipo de usuario, ids de tipo de documento) leídos de Web.config.
''' Deben coincidir con la semilla en Oracle (ej. MERGE tipos doc y USU_TIPO_USUARIO en login).
''' </summary>
Public NotInheritable Class AppCatalogSettings
    Private Sub New()
    End Sub

    Private Shared Function IntSetting(key As String, defaultValue As Integer) As Integer
        Dim raw = ConfigurationManager.AppSettings(key)
        If String.IsNullOrWhiteSpace(raw) Then Return defaultValue
        Dim v As Integer
        If Integer.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, v) Then Return v
        Return defaultValue
    End Function

    Private Shared Function StrSetting(key As String, defaultValue As String) As String
        Dim raw = ConfigurationManager.AppSettings(key)
        If String.IsNullOrWhiteSpace(raw) Then Return defaultValue
        Return raw.Trim()
    End Function

    Public Shared ReadOnly Property UserTypeClientChar As String
        Get
            Return StrSetting("Muebles:UserTypeClient", "C")
        End Get
    End Property

    Public Shared ReadOnly Property UserTypeAdminChar As String
        Get
            Return StrSetting("Muebles:UserTypeAdmin", "A")
        End Get
    End Property

    Public Shared ReadOnly Property ClientRoleId As Integer
        Get
            Return IntSetting("Muebles:RoleIdClient", 2)
        End Get
    End Property

    Public Shared ReadOnly Property AdminRoleId As Integer
        Get
            Return IntSetting("Muebles:RoleIdAdmin", 1)
        End Get
    End Property

    Public Shared ReadOnly Property DocumentTypeDpiId As Integer
        Get
            Return IntSetting("Muebles:DocumentTypeIdDpi", 1)
        End Get
    End Property

    Public Shared ReadOnly Property DocumentTypeNitId As Integer
        Get
            Return IntSetting("Muebles:DocumentTypeIdNit", 2)
        End Get
    End Property

    Public Shared ReadOnly Property DisplayLabelUserTypeAdmin As String
        Get
            Return StrSetting("Muebles:DisplayLabelUserTypeAdmin", "Administrador")
        End Get
    End Property

    Public Shared ReadOnly Property DisplayLabelUserTypeClient As String
        Get
            Return StrSetting("Muebles:DisplayLabelUserTypeClient", "Cliente")
        End Get
    End Property

    Public Shared Function IsAdministrator(roleId As Integer, userType As String) As Boolean
        If roleId = AdminRoleId Then Return True
        Return String.Equals(If(userType, String.Empty).Trim(), UserTypeAdminChar, StringComparison.OrdinalIgnoreCase)
    End Function
End Class
