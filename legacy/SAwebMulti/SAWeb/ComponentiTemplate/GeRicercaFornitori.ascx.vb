Imports SAApplication.Oggetti
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication
Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Utility
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica

Namespace Componenti
    Public Class GeRicercaFornitori
        Inherits System.Web.UI.UserControl
        Implements IGeControllo

        Public Delegate Sub FornitoreSelezionataHandler(ByVal _Corpo As Fornitore)
        Public Event FornitoreSelezionato As FornitoreSelezionataHandler


        Public Property Ricerca() As SAApplication.Oggetti.Ricerca
            Get
                Return LeggiDatiTemporanei(ViewState("Ricerca"))
            End Get
            Set(ByVal value As SAApplication.Oggetti.Ricerca)
                ViewState("Ricerca") = SalvaDatiTemporanei(value)
                BindInclusiEsclusi()
            End Set
        End Property
        Public Property CodiceCorpo As String
            Get
                Return ViewState("CodiceCorpo")
            End Get
            Set(ByVal Value As String)
                ViewState("CodiceCorpo") = Value
                BindInclusiEsclusi()
            End Set
        End Property
        Public Property Inclusi As String
            Get
                Return ViewState("Inclusi")
            End Get
            Set(ByVal Value As String)
                ViewState("Inclusi") = Value
                BindInclusiEsclusi()
            End Set
        End Property
        Public Property Esclusi As String
            Get
                Return ViewState("Esclusi")
            End Get
            Set(ByVal Value As String)
                ViewState("Esclusi") = Value
                BindInclusiEsclusi()
            End Set
        End Property
        Public Property Titolo As String
            Get
                Return ViewState("Titolo")
            End Get
            Set(ByVal Value As String)
                ViewState("Titolo") = Value
                Sez_Se.Descrizione = Value
            End Set
        End Property
        Public Sub Show()
            GeRicercaFornitori_ModalPopupExtender.Show()
            ric_Fornitori.Visible = True
            Sez_Se.Visible = True
        End Sub
        Public Sub Hide()
            GeRicercaFornitori_ModalPopupExtender.Hide()
        End Sub
        Private Sub BindInclusiEsclusi()
            Dim _App As String = ""
            Dim _Hash As New Hashtable
            If Me.Inclusi IsNot Nothing Then
                _App = Me.Inclusi
                _App = _App.Replace(",", "','")

                _Hash.Add("Inclusi", "'" & _App & "'")
            End If
            If Me.Esclusi IsNot Nothing Then
                _App = Me.Esclusi
                _App = _App.Replace(",", "','")
                _Hash.Add("Esclusi", "'" & _App & "'")
            End If
            If Me.CodiceCorpo IsNot Nothing Then
                _Hash.Add("TipoFornitore.Codice", "" & Me.CodiceCorpo & "")
            End If
            ric_Fornitori.WhereAggiuntive = _Hash
        End Sub
        Public ReadOnly Property IdentitaCorrente() As Utente
            Get
                Return DirectCast(Me.Page, PaginaBase).IdentitaCorrente
            End Get

        End Property
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not IsPostBack Then
                Me.Ricerca = RicercaController.getOggetto(Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente, "GeRicercaFornitori")
            End If
            ric_Fornitori.Ricerca = Me.Ricerca
            ric_Fornitori.LinkModificaImageUrl = "~/images/simboli/picker.png"

        End Sub
#Region "Interfaccia"
        Private _CampoDB As String
        Private _SolaLettura As Boolean = False

        Public Property CampoDB() As String Implements SAControl.IGeControllo.CampoDB
            Get
                Return _CampoDB
            End Get
            Set(ByVal value As String)
                _CampoDB = value
            End Set
        End Property
        Public Property Obbligatorio() As Boolean Implements SAControl.IGeControllo.Obbligatorio
            Get
                Return Nothing
            End Get
            Set(ByVal value As Boolean)

            End Set
        End Property

        Public Property SolaLettura() As Boolean Implements SAControl.IGeControllo.SolaLettura
            Get
                Return _SolaLettura
            End Get
            Set(ByVal value As Boolean)
                _SolaLettura = value
            End Set
        End Property
        Public Property ValoreDB() As Object Implements SAControl.IGeControllo.ValoreDB
            Get

                Return Nothing
            End Get
            Set(ByVal value As Object)

            End Set
        End Property


#End Region
        Public Sub PulisciRicerca()
            ric_Fornitori.ListaRicercata = Nothing
        End Sub

        Private Sub ric_Fornitori_OggettoSelezionato(ByVal sender As Object, ByVal ID As Object) Handles ric_Fornitori.OggettoSelezionato
            If Not SAApplication.Utility.GestioneOgetti.NothingOrMinValue(ID) Then
                Dim DM As New DataManager
                Try
                    Dim _Lavoro As Fornitore = FornitoreController.getOggetto(DM, Integer.Parse(ID))
                    RaiseEvent FornitoreSelezionato(_Lavoro)
                Catch ex As Exception
                Finally
                    DM.Dispose()
                End Try

            End If
        End Sub


    End Class
End Namespace