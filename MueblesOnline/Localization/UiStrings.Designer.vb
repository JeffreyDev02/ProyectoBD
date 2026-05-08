Imports System.Resources

Namespace Localization

    ''' <summary>Cadenas de interfaz (neutral = español GT; satélite .en = inglés).</summary>
    Public Class UiStrings

        Friend Shared ReadOnly ResourceMan As New ResourceManager("MueblesOnline.UiStrings", GetType(UiStrings).Assembly)

        Private Sub New()
        End Sub

        Private Shared Function Lookup(name As String) As String
            Return ResourceMan.GetString(name, Nothing)
        End Function

        Public Shared ReadOnly Property PageTitleBrand As String
            Get
                Return Lookup(NameOf(PageTitleBrand))
            End Get
        End Property

        Public Shared ReadOnly Property NavBrand As String
            Get
                Return Lookup(NameOf(NavBrand))
            End Get
        End Property

        Public Shared ReadOnly Property NavHome As String
            Get
                Return Lookup(NameOf(NavHome))
            End Get
        End Property

        Public Shared ReadOnly Property NavCatalog As String
            Get
                Return Lookup(NameOf(NavCatalog))
            End Get
        End Property

        Public Shared ReadOnly Property NavCart As String
            Get
                Return Lookup(NameOf(NavCart))
            End Get
        End Property

        Public Shared ReadOnly Property NavLogin As String
            Get
                Return Lookup(NameOf(NavLogin))
            End Get
        End Property

        Public Shared ReadOnly Property NavClients As String
            Get
                Return Lookup(NameOf(NavClients))
            End Get
        End Property

        Public Shared ReadOnly Property NavClientsAdmin As String
            Get
                Return Lookup(NameOf(NavClientsAdmin))
            End Get
        End Property

        Public Shared ReadOnly Property NavProfessions As String
            Get
                Return Lookup(NameOf(NavProfessions))
            End Get
        End Property

        Public Shared ReadOnly Property NavUsers As String
            Get
                Return Lookup(NameOf(NavUsers))
            End Get
        End Property

        Public Shared ReadOnly Property NavProducts As String
            Get
                Return Lookup(NameOf(NavProducts))
            End Get
        End Property

        Public Shared ReadOnly Property NavProductsAdmin As String
            Get
                Return Lookup(NameOf(NavProductsAdmin))
            End Get
        End Property

        Public Shared ReadOnly Property NavCategories As String
            Get
                Return Lookup(NameOf(NavCategories))
            End Get
        End Property

        Public Shared ReadOnly Property NavPrices As String
            Get
                Return Lookup(NameOf(NavPrices))
            End Get
        End Property

        Public Shared ReadOnly Property NavReports As String
            Get
                Return Lookup(NameOf(NavReports))
            End Get
        End Property

        Public Shared ReadOnly Property NavProfile As String
            Get
                Return Lookup(NameOf(NavProfile))
            End Get
        End Property

        Public Shared ReadOnly Property NavChangePassword As String
            Get
                Return Lookup(NameOf(NavChangePassword))
            End Get
        End Property

        Public Shared ReadOnly Property NavLogout As String
            Get
                Return Lookup(NameOf(NavLogout))
            End Get
        End Property

        Public Shared ReadOnly Property FooterCopyright As String
            Get
                Return Lookup(NameOf(FooterCopyright))
            End Get
        End Property

        Public Shared ReadOnly Property ModalPurchaseSuccessTitle As String
            Get
                Return Lookup(NameOf(ModalPurchaseSuccessTitle))
            End Get
        End Property

        Public Shared ReadOnly Property ModalCloseAria As String
            Get
                Return Lookup(NameOf(ModalCloseAria))
            End Get
        End Property

        Public Shared ReadOnly Property ModalReference As String
            Get
                Return Lookup(NameOf(ModalReference))
            End Get
        End Property

        Public Shared ReadOnly Property ModalValue As String
            Get
                Return Lookup(NameOf(ModalValue))
            End Get
        End Property

        Public Shared ReadOnly Property ModalDescription As String
            Get
                Return Lookup(NameOf(ModalDescription))
            End Get
        End Property

        Public Shared ReadOnly Property ModalPurchaseDefaultDescription As String
            Get
                Return Lookup(NameOf(ModalPurchaseDefaultDescription))
            End Get
        End Property

        Public Shared ReadOnly Property ModalAccept As String
            Get
                Return Lookup(NameOf(ModalAccept))
            End Get
        End Property

        Public Shared ReadOnly Property LangSpanish As String
            Get
                Return Lookup(NameOf(LangSpanish))
            End Get
        End Property

        Public Shared ReadOnly Property LangEnglish As String
            Get
                Return Lookup(NameOf(LangEnglish))
            End Get
        End Property

        Public Shared ReadOnly Property LangSelectorAriaLabel As String
            Get
                Return Lookup(NameOf(LangSelectorAriaLabel))
            End Get
        End Property

    End Class

End Namespace
