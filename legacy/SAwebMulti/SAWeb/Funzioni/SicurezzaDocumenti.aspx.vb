Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Utility
Imports SAControl.Controlli
Imports SAApplication
Partial Public Class SicurezzaDocumenti
    Inherits PaginaBase
    Public Property ModDocumento() As SAApplication.Oggetti.Supporto.ModelloDocumento
        Get
            Return LeggiDatiTemporanei(ViewState("ModDocumento"))
        End Get
        Set(ByVal value As SAApplication.Oggetti.Supporto.ModelloDocumento)
            ViewState("ModDocumento") = SalvaDatiTemporanei(value)
        End Set
    End Property
    Public Property SezioniDocumento() As List(Of SAApplication.Oggetti.Supporto.Sezione)
        Get
            Return LeggiDatiTemporanei(ViewState("SezioniDocumento"))
        End Get
        Set(ByVal value As List(Of SAApplication.Oggetti.Supporto.Sezione))
            ViewState("SezioniDocumento") = SalvaDatiTemporanei(value)
        End Set
    End Property
    Public Property SicurezzaFascicolo() As Sicurezza
        Get
            Return LeggiDatiTemporanei(ViewState("SicurezzaFascicolo"))
        End Get
        Set(ByVal value As Sicurezza)
            ViewState("SicurezzaFascicolo") = SalvaDatiTemporanei(value)
        End Set
    End Property
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim DM As New DataManager
            Try
                Dim _IDRuoloOrg As Integer = Integer.Parse(Request.Params("id"))
                Dim _IDModDocu As Integer = Integer.Parse(Request.Params("IDDocumento"))
                Me.ModDocumento = ModelloDocumentoController.getOggettoConSicurezza(DM, _IDModDocu, _IDRuoloOrg)
                chk_Elimina.ValoreDB = Me.ModDocumento.Sicurezza.Elimina
                chk_Modifica.ValoreDB = Me.ModDocumento.Sicurezza.Modifica
                chk_Visualizza.ValoreDB = Me.ModDocumento.Sicurezza.Visualizza
                Me.SezioniDocumento = SezioneController.GetSezioniRuoloOrganizzativoAutorizzazioniDocumento(_IDModDocu, _IDRuoloOrg)
                Me.SicurezzaFascicolo = FascicoloController.GetSicurezzaFascicolo(_IDModDocu, _IDRuoloOrg)
                chk_VisualizzaFasc.ValoreDB = Me.SicurezzaFascicolo.Visualizza
                chk_ModificaFasc.ValoreDB = Me.SicurezzaFascicolo.Modifica
                chk_ProteggiVecchiFasc.ValoreDB = Me.SicurezzaFascicolo.ProteggiVecchi
                chk_ObbligatorioFasc.ValoreDB = Me.SicurezzaFascicolo.Obbligatorio
                chk_InserisciFasc.ValoreDB = Me.SicurezzaFascicolo.Inserisci
                chk_Generati.ValoreDB = Me.SicurezzaFascicolo.Generati
                BindaSezioni()
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            
        End If
    End Sub
    Protected Sub OnCheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim _row As GridViewRow = StrumentiControllo.GetParent(sender, GetType(GridViewRow))
        Dim _Gv As GridView = StrumentiControllo.GetParent(_row, GetType(GridView))
        Select Case _Gv.ID.ToLower
            Case "gv_Sezioni".ToLower
                Dim _Lista As List(Of Sezione) = Me.SezioniDocumento
                Dim _IDSez As Integer = Integer.Parse(DirectCast(_row.FindControl("HF_IdSezione"), GeHidden).ValoreDB)
                Dim _index As Integer = _Lista.FindIndex(Function(_Sezione) _Sezione.ID = _IDSez)
                GestioneOgetti.ScriviProprieta(_Lista(_index), DirectCast(sender, GeCheckBox).CampoDB, DirectCast(sender, GeCheckBox).ValoreDB)
                Me.SezioniDocumento = _Lista

        End Select

    End Sub
    Private Sub BindaSezioni()
        gv_Sezioni.DataSource = Me.SezioniDocumento
        gv_Sezioni.DataBind()
    End Sub
    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        MyBase.Salva(_SalvaInBozza)
        Dim _ModelloDocumento As ModelloDocumento = Me.ModDocumento
        GestioneOgetti.ScriviProprieta(_ModelloDocumento, "Sicurezza.Elimina", chk_Elimina.ValoreDB)
        GestioneOgetti.ScriviProprieta(_ModelloDocumento, "Sicurezza.Modifica", chk_Modifica.ValoreDB)
        GestioneOgetti.ScriviProprieta(_ModelloDocumento, "Sicurezza.Visualizza", chk_Visualizza.ValoreDB)
        _ModelloDocumento.Sezioni = Me.SezioniDocumento
        Dim _SicFasc As Sicurezza = Me.SicurezzaFascicolo
        GestioneOgetti.ScriviProprieta(_SicFasc, "ProteggiVecchi", chk_ProteggiVecchiFasc.ValoreDB)
        GestioneOgetti.ScriviProprieta(_SicFasc, "Modifica", chk_ModificaFasc.ValoreDB)
        GestioneOgetti.ScriviProprieta(_SicFasc, "Visualizza", chk_VisualizzaFasc.ValoreDB)
        GestioneOgetti.ScriviProprieta(_SicFasc, "Obbligatorio", chk_ObbligatorioFasc.ValoreDB)
        GestioneOgetti.ScriviProprieta(_SicFasc, "Generati", chk_Generati.ValoreDB)
        GestioneOgetti.ScriviProprieta(_SicFasc, "Inserisci", chk_InserisciFasc.ValoreDB)
        Dim DM As New DataManager
        Try
            DM.BeginTrans()

            Me.ModDocumento = ModelloDocumentoController.AggiornaAutorizzazioneRuoloOrganizzativo(DM, _ModelloDocumento)
            Me.SicurezzaFascicolo = FascicoloController.AggiornaSicurezzaFascicolo(Me.ModDocumento.IDSicurezzaDocumento, Me.ModDocumento.IDRuoloOrganizzativo, _SicFasc)
            DM.CommitTrans()
        Catch ex As Exception
            DM.RollbackTrans()
            Throw ex
        Finally
            DM.Dispose()

        End Try

    End Sub

    Private Sub btnSalva_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSalva.Click
        Salva(False)
    End Sub

    Private Sub gv_Sezioni_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_Sezioni.PageIndexChanging
        gv_Sezioni.PageIndex = e.NewPageIndex
        BindaSezioni()
    End Sub
End Class