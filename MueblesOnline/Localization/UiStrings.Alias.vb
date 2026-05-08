''' <summary>
''' Alias en el namespace raíz para que las vistas Razor puedan usar UiStrings sin calificar.
''' </summary>
Public NotInheritable Class UiStrings

    Private Sub New()
    End Sub

    Public Shared Function Text(key As String) As String
        Return Localization.UiStrings.Text(key)
    End Function

    Public Shared Function TextFormat(key As String, ParamArray args As Object()) As String
        Return Localization.UiStrings.TextFormat(key, args)
    End Function

    Public Shared ReadOnly Property PageTitleBrand As String
        Get
            Return Localization.UiStrings.PageTitleBrand
        End Get
    End Property

    Public Shared ReadOnly Property NavBrand As String
        Get
            Return Localization.UiStrings.NavBrand
        End Get
    End Property

    Public Shared ReadOnly Property NavHome As String
        Get
            Return Localization.UiStrings.NavHome
        End Get
    End Property

    Public Shared ReadOnly Property NavCatalog As String
        Get
            Return Localization.UiStrings.NavCatalog
        End Get
    End Property

    Public Shared ReadOnly Property NavCart As String
        Get
            Return Localization.UiStrings.NavCart
        End Get
    End Property

    Public Shared ReadOnly Property NavLogin As String
        Get
            Return Localization.UiStrings.NavLogin
        End Get
    End Property

    Public Shared ReadOnly Property NavClients As String
        Get
            Return Localization.UiStrings.NavClients
        End Get
    End Property

    Public Shared ReadOnly Property NavClientsAdmin As String
        Get
            Return Localization.UiStrings.NavClientsAdmin
        End Get
    End Property

    Public Shared ReadOnly Property NavProfessions As String
        Get
            Return Localization.UiStrings.NavProfessions
        End Get
    End Property

    Public Shared ReadOnly Property NavUsers As String
        Get
            Return Localization.UiStrings.NavUsers
        End Get
    End Property

    Public Shared ReadOnly Property NavProducts As String
        Get
            Return Localization.UiStrings.NavProducts
        End Get
    End Property

    Public Shared ReadOnly Property NavProductsAdmin As String
        Get
            Return Localization.UiStrings.NavProductsAdmin
        End Get
    End Property

    Public Shared ReadOnly Property NavCategories As String
        Get
            Return Localization.UiStrings.NavCategories
        End Get
    End Property

    Public Shared ReadOnly Property NavPrices As String
        Get
            Return Localization.UiStrings.NavPrices
        End Get
    End Property

    Public Shared ReadOnly Property NavReports As String
        Get
            Return Localization.UiStrings.NavReports
        End Get
    End Property

    Public Shared ReadOnly Property NavProfile As String
        Get
            Return Localization.UiStrings.NavProfile
        End Get
    End Property

    Public Shared ReadOnly Property NavChangePassword As String
        Get
            Return Localization.UiStrings.NavChangePassword
        End Get
    End Property

    Public Shared ReadOnly Property NavLogout As String
        Get
            Return Localization.UiStrings.NavLogout
        End Get
    End Property

    Public Shared ReadOnly Property FooterCopyright As String
        Get
            Return Localization.UiStrings.FooterCopyright
        End Get
    End Property

    Public Shared ReadOnly Property ModalPurchaseSuccessTitle As String
        Get
            Return Localization.UiStrings.ModalPurchaseSuccessTitle
        End Get
    End Property

    Public Shared ReadOnly Property ModalCloseAria As String
        Get
            Return Localization.UiStrings.ModalCloseAria
        End Get
    End Property

    Public Shared ReadOnly Property ModalReference As String
        Get
            Return Localization.UiStrings.ModalReference
        End Get
    End Property

    Public Shared ReadOnly Property ModalValue As String
        Get
            Return Localization.UiStrings.ModalValue
        End Get
    End Property

    Public Shared ReadOnly Property ModalDescription As String
        Get
            Return Localization.UiStrings.ModalDescription
        End Get
    End Property

    Public Shared ReadOnly Property ModalPurchaseDefaultDescription As String
        Get
            Return Localization.UiStrings.ModalPurchaseDefaultDescription
        End Get
    End Property

    Public Shared ReadOnly Property ModalAccept As String
        Get
            Return Localization.UiStrings.ModalAccept
        End Get
    End Property

    Public Shared ReadOnly Property LangSpanish As String
        Get
            Return Localization.UiStrings.LangSpanish
        End Get
    End Property

    Public Shared ReadOnly Property LangEnglish As String
        Get
            Return Localization.UiStrings.LangEnglish
        End Get
    End Property

    Public Shared ReadOnly Property LangSelectorAriaLabel As String
        Get
            Return Localization.UiStrings.LangSelectorAriaLabel
        End Get
    End Property

End Class
