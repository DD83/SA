Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports System.Reflection
Imports SAApplication.Controller
Imports SAControl
Imports System.ComponentModel
Imports SAApplication.DataUtility.Serializzazione
Partial Public Class RicercaDocumenti
    Inherits PaginaBase
    Dim _LinkModifica As String = "~/OggettiAnagrafica/InserimentoDinamico.aspx"
    Public Property Ricerca() As SAApplication.Oggetti.Ricerca
        Get
            Return LeggiDatiTemporanei(ViewState("Ricerca"))
        End Get
        Set(ByVal value As SAApplication.Oggetti.Ricerca)
            ViewState("Ricerca") = SalvaDatiTemporanei(value)
        End Set
    End Property

    Public esegui As Boolean = False
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        '

        Me.MostraAzioniDisponibili = False
        Dim DM As New SAApplication.DataManager
        'If Me.MasterPageFile = "MasterPage.master" Then
        _LinkModifica = "~/Workflow/turing.aspx?CodFun=turing"
        'End If
        Try

            'Dim _Ricerca As SAApplication.Oggetti.Ricerca = RicercaController.getOggetto(DM, Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente, Me.Funzione.Codice)
            'RicercaOggetto.Ricerca = _Ricerca
            If Not IsPostBack Then
                StrumentiControllo.RiempiListe(LisB_CategorieDocumento.Items, TipoGenericoController.GetCategorieModelliDocumenti(Me.IdentitaCorrente.IdCommittente, Me.IdentitaCorrente.ID).ToArray, "ID", "DescrizioneTipo", True, True)
                If Request.Cookies("Ricerca") IsNot Nothing AndAlso Request.Cookies("Ricerca")("RicCatDoc") IsNot Nothing Then
                    Dim strcatdoc As String = Request.Cookies("Ricerca")("RicCatDoc")
                    Dim arr() As String = strcatdoc.Split(",")
                    LisB_CategorieDocumento.ValoreDB = arr(0)
                    StrumentiControllo.RiempiListe(LisB_Documenti.Items, ModelloDocumentoController.GetListaModelliDocumenti(Me.IdentitaCorrente.ID, CInt(LisB_CategorieDocumento.SelectedValue)).ToArray, "ID", "Nome", True, True)
                    LisB_Documenti.ValoreDB = arr(1)
                    Dim CodRic As String = "RicDoc"
                    Dim _ModelloDocumento As ModelloDocumento = ModelloDocumentoController.getOggetto(DM, CInt(LisB_Documenti.SelectedValue))
                    If Not String.IsNullOrEmpty(_ModelloDocumento.CodiceRicerca) Then
                        CodRic = _ModelloDocumento.CodiceRicerca
                    End If
                    RicercaOggetto.Visible = True
                    Me.Ricerca = RicercaController.getOggetto(DM, Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente, CodRic)
                    RicercaOggetto.Parametro1 = _ModelloDocumento.ID
                    esegui = True
                End If
            End If
            RicercaOggetto.Ricerca = Me.Ricerca
            RicercaOggetto.LinkModifica = _LinkModifica
            RicercaOggetto.LinkModificaParametro = "IDDatiDoc"
           
        Catch ex As Exception
        Finally
            DM.Dispose()
        End Try
    End Sub

    Protected Overrides Sub OnLoadComplete(ByVal e As System.EventArgs)
        MyBase.OnLoadComplete(e)
        If esegui Then RicercaOggetto.EseguiRicerca()
    End Sub
    Private Sub LisB_CategorieDocumento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LisB_CategorieDocumento.SelectedIndexChanged
        LisB_Documenti.ClearSelection()
        If Request.Cookies("Ricerca") IsNot Nothing Then
            Dim _coockie As HttpCookie
            _coockie = Request.Cookies("Ricerca")
            _coockie.Expires = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).AddHours(-1)
            Response.Cookies.Add(_coockie)
        End If
        RicercaOggetto.Ricerca = Nothing
        RicercaOggetto.Parametro1 = Nothing
        RicercaOggetto.Visible = False
        If LisB_CategorieDocumento.SelectedIndex <> -1 AndAlso IsNumeric(LisB_CategorieDocumento.SelectedValue) Then
            StrumentiControllo.RiempiListe(LisB_Documenti.Items, ModelloDocumentoController.GetListaModelliDocumenti(Me.IdentitaCorrente.ID, CInt(LisB_CategorieDocumento.SelectedValue)).ToArray, "ID", "Nome", True, True)
        End If
    End Sub
    Private Sub LisB_Documenti_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LisB_Documenti.SelectedIndexChanged
        If LisB_Documenti.SelectedIndex <> -1 AndAlso IsNumeric(LisB_Documenti.SelectedValue) Then
            Dim DM As New SAApplication.DataManager
            Dim CodRic As String = "RicDoc"
            Try
                Dim _ModelloDocumento As ModelloDocumento = ModelloDocumentoController.getOggetto(DM, CInt(LisB_Documenti.SelectedValue))
                If Not String.IsNullOrEmpty(_ModelloDocumento.CodiceRicerca) Then
                    CodRic = _ModelloDocumento.CodiceRicerca
                End If

                RicercaOggetto.Visible = True
                Me.Ricerca = RicercaController.getOggetto(DM, Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente, CodRic)
                RicercaOggetto.Ricerca = Me.Ricerca
                Dim coockie As New HttpCookie("Ricerca")
                coockie("IDRicerca") = Me.Ricerca.ID
                coockie("RicCatDoc") = LisB_CategorieDocumento.ValoreDB & "," & LisB_Documenti.ValoreDB
                coockie.Expires = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).AddHours(1)
                Response.Cookies.Add(coockie)
                RicercaOggetto.Parametro1 = _ModelloDocumento.ID
                RicercaOggetto.ListaRicercata = Nothing
                RicercaOggetto.CaricaRicerca()

                '  RicercaOggetto.EseguiRicerca()
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
        Else
            RicercaOggetto.Ricerca = Nothing
            RicercaOggetto.Parametro1 = Nothing
            RicercaOggetto.Visible = False
        End If
    End Sub
End Class