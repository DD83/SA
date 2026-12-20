Imports SAApplication
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
'Imports SAApplication.Controller.Supporto.Property
Imports SAApplication.Oggetti.Supporto.Property
Imports SAApplication.DataUtility
Imports SAApplication.Eccezioni
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Utility
Imports SAControl.Controlli
Imports SAControl.Componenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto

Partial Public Class GestioneModelliDocumenti
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            StrumentiControllo.RiempiListe(ddl_Tipo.Items, TipoGenericoController.GetTipiDocumenti(Me.IdentitaCorrente.IdCommittente).ToArray(), "ID", "DescrizioneTipo", True)
            If Not String.IsNullOrEmpty(Request.Params("ID")) Then
                Dim dm As New DataManager
                Me.ModelloDocumenti = ModelloDocumentoController.getOggetto(dm, Request.Params("ID"))
                Dim md As ModelloDocumento = Me.ModelloDocumenti

                Me.ListaReport = md.Stampe
                Me.ListaStati = md.StatiDocumento
                Me.ListaSezioni = md.Sezioni

                txt_Codice.SolaLettura = True
                txt_Codice.Text = md.Codice
                ddl_Tipo.SelectedValue = md.IDTipoDocumento
                txt_Nome.Text = md.Nome
                txt_Descrizione.Text = md.Descrizione
                chk_DataBloc.Checked = md.DataAutomatica
                chk_NumDoc.Checked = md.NumeroAutomatico
                chk_Reset.Checked = md.CodiceAutoIncrementanteNellAnno
                chk_Oggetto.Checked = md.OggettoAutomatico
                txt_Prefisso.Text = md.PrefissoCodiceAutoIncrementante
                txt_Suffisso.Text = md.SuffissoCodiceAutoIncrementante
                txt_ControlloUtil.Text = md.PathAscx
                CaricaSezioni()
                txt_ControlloRicerche.Text = md.CodiceRicerca
                txt_Controller.Text = md.Controller
                txt_Entita.Text = md.Entita
            Else
                Me.ModelloDocumenti = New ModelloDocumento
                Me.ListaStati = New List(Of TipoGenerico)
                Me.ListaReport = New List(Of Stampa)
                txt_Codice.SolaLettura = False
            End If
            BindaReport()
            BindaStati()
            BindaSezioni()
        End If
    End Sub

    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        'MyBase.Salva(_SalvaInBozza)

        Dim dm As New DataManager
        Dim MD As ModelloDocumento = Me.ModelloDocumenti

        'MD.Stampe = Me.ListaReport
        GestioneOgetti.ScriviProprieta(MD, "Stampe", Me.ListaReport)
        'MD.StatiDocumento = Me.ListaStati
        GestioneOgetti.ScriviProprieta(MD, "StatiDocumento", Me.ListaStati)
        GestioneOgetti.ScriviProprieta(MD, "Codice", txt_Codice.Text)
        GestioneOgetti.ScriviProprieta(MD, "IDTipoDocumento", ddl_Tipo.SelectedValue)
        GestioneOgetti.ScriviProprieta(MD, "Nome", txt_Nome.Text)
        GestioneOgetti.ScriviProprieta(MD, "Descrizione", txt_Descrizione.Text)
        GestioneOgetti.ScriviProprieta(MD, "DataAutomatica", chk_DataBloc.Checked)
        GestioneOgetti.ScriviProprieta(MD, "NumeroAutomatico", chk_NumDoc.Checked)
        GestioneOgetti.ScriviProprieta(MD, "CodiceAutoIncrementanteNellAnno", chk_Reset.Checked)
        GestioneOgetti.ScriviProprieta(MD, "OggettoAutomatico", chk_Oggetto.Checked)
        GestioneOgetti.ScriviProprieta(MD, "PrefissoCodiceAutoIncrementante", txt_Prefisso.Text)
        GestioneOgetti.ScriviProprieta(MD, "SuffissoCodiceAutoIncrementante", txt_Suffisso.Text)
        GestioneOgetti.ScriviProprieta(MD, "PathAscx", txt_ControlloUtil.Text)
        GestioneOgetti.ScriviProprieta(MD, "CodiceRicerca", txt_ControlloRicerche.Text)
        GestioneOgetti.ScriviProprieta(MD, "Controller", txt_Controller.Text)
        GestioneOgetti.ScriviProprieta(MD, "Entita", txt_Entita.Text)

        MD.Sezioni = Me.ListaSezioni
        Try
            dm.BeginTrans()
            MD = ModelloDocumentoController.Aggiorna(dm, MD)
            dm.CommitTrans()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = "Il Documento è stato salvato correttamente"
            Me.PopUp.Mostra()
        Catch ex As Exception
            dm.RollbackTrans()
        Finally
            dm.Dispose()
        End Try
    End Sub

#Region "Liste"
    Public Property ModelloDocumenti() As ModelloDocumento
        Get
            Return ViewState("ModelloDocumento")
        End Get
        Set(ByVal Value As ModelloDocumento)
            ViewState("ModelloDocumento") = Value
        End Set
    End Property
    Private Property ListaReport() As List(Of Stampa)
        Get
            If ViewState("ListaReport") Is Nothing Then Return New List(Of Stampa)
            Return Serializzazione.LeggiDatiTemporanei(ViewState("ListaReport"))
        End Get
        Set(ByVal value As List(Of Stampa))
            ViewState("ListaReport") = Serializzazione.SalvaDatiTemporanei(value)
        End Set
    End Property
    Private Property ListaStati() As List(Of TipoGenerico)
        Get
            If ViewState("ListaStati") Is Nothing Then Return New List(Of TipoGenerico)
            Return Serializzazione.LeggiDatiTemporanei(ViewState("ListaStati"))
        End Get
        Set(ByVal value As List(Of TipoGenerico))
            ViewState("ListaStati") = Serializzazione.SalvaDatiTemporanei(value)
        End Set
    End Property
    Private Property ListaSezioni() As List(Of Sezione)
        Get
            If ViewState("ListaSezioni") Is Nothing Then Return New List(Of Sezione)
            Return Serializzazione.LeggiDatiTemporanei(ViewState("ListaSezioni"))
        End Get
        Set(ByVal value As List(Of Sezione))
            ViewState("ListaSezioni") = Serializzazione.SalvaDatiTemporanei(value)
        End Set
    End Property
    Public Sub BindaReport()
        gv_Report.DataSource = Me.ListaReport
        gv_Report.DataBind()
    End Sub
    Public Sub BindaStati()
        gv_StatiDoc.DataSource = Me.ListaStati
        gv_StatiDoc.DataBind()
    End Sub
    Public Sub BindaSezioni()
        gv_Sezioni.DataSource = Me.ListaSezioni
        gv_Sezioni.DataBind()
    End Sub
#End Region

#Region "LinkButton"
    Private Sub lb_AggiungiReport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lb_AggiungiReport.Click
        Dim listaAppo As List(Of Stampa) = Me.ListaReport
        Dim NuovoReport As New Stampa
        listaAppo.Add(NuovoReport)
        Me.ListaReport = listaAppo
        gv_Report.EditIndex = Me.ListaReport.Count - 1
        BindaReport()
    End Sub

    Private Sub lb_AggiungiStati_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lb_AggiungiStati.Click
        Dim listaAppo As List(Of TipoGenerico) = Me.ListaStati
        Dim NuovoStato As New TipoGenerico
        listaAppo.Add(NuovoStato)
        Me.ListaStati = listaAppo
        gv_StatiDoc.EditIndex = Me.ListaStati.Count - 1
        BindaStati()
    End Sub
#End Region

#Region "GridView_Report"
    Private Sub gv_Report_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles gv_Report.RowCancelingEdit
        gv_Report.EditIndex = -1
        Dim lista As List(Of Stampa) = Me.ListaReport
        If String.IsNullOrEmpty(lista(e.RowIndex).Descrizione) Then
            lista.RemoveAt(e.RowIndex)
            Me.ListaReport = lista
        End If
        BindaReport()
    End Sub

    Private Sub gv_Report_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gv_Report.RowDeleting
        Dim listaAppo As List(Of Stampa) = Me.ListaReport()
        listaAppo.RemoveAt(e.RowIndex)
        Me.ListaReport = listaAppo
        BindaReport()
    End Sub

    Private Sub gv_Report_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gv_Report.RowEditing
        gv_Report.EditIndex = e.NewEditIndex
        BindaReport()
    End Sub

    Private Sub gv_Report_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles gv_Report.RowUpdating
        Dim txt_Descrizione As TextBox = gv_Report.Rows(e.RowIndex).FindControl("txt_Descrizione")
        Dim txt_FileStampa As TextBox = gv_Report.Rows(e.RowIndex).FindControl("txt_FileStampa")
        Dim _Report As Stampa = Me.ListaReport(e.RowIndex)
        _Report.Descrizione = txt_Descrizione.Text
        _Report.FileStampa = txt_FileStampa.Text
        Dim ListaAppo As List(Of Stampa) = Me.ListaReport
        ListaAppo(e.RowIndex) = _Report
        Me.ListaReport = ListaAppo
        gv_Report.EditIndex = -1
        BindaReport()
    End Sub
#End Region

#Region "GridView_Stati"
    Private Sub gv_StatiDoc_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles gv_StatiDoc.RowCancelingEdit
        gv_StatiDoc.EditIndex = -1
        Dim lista As List(Of TipoGenerico) = Me.ListaStati
        If String.IsNullOrEmpty(lista(e.RowIndex).Codice) Then
            lista.RemoveAt(e.RowIndex)
            Me.ListaStati = lista
        End If
        BindaStati()
    End Sub

    Private Sub gv_StatiDoc_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gv_StatiDoc.RowDeleting
        Dim listaAppo As List(Of TipoGenerico) = Me.ListaStati()
        listaAppo.RemoveAt(e.RowIndex)
        Me.ListaStati = listaAppo
        BindaStati()
    End Sub

    Private Sub gv_StatiDoc_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gv_StatiDoc.RowEditing
        gv_StatiDoc.EditIndex = e.NewEditIndex
        BindaStati()
    End Sub

    Private Sub gv_StatiDoc_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles gv_StatiDoc.RowUpdating
        Dim txt_Codice As TextBox = gv_StatiDoc.Rows(e.RowIndex).FindControl("txt_Codice")
        Dim txt_Descrizione As TextBox = gv_StatiDoc.Rows(e.RowIndex).FindControl("txt_Descrizione")
        Dim txt_Stato As TextBox = gv_StatiDoc.Rows(e.RowIndex).FindControl("txt_Stato")
        Dim _Stato As TipoGenerico = Me.ListaStati(e.RowIndex)
        _Stato.Codice = txt_Codice.Text
        _Stato.DescrizioneTipo = txt_Descrizione.Text
        _Stato.Stato = txt_Stato.Text
        Dim ListaAppo As List(Of TipoGenerico) = Me.ListaStati
        ListaAppo(e.RowIndex) = _Stato
        Me.ListaStati = ListaAppo
        gv_StatiDoc.EditIndex = -1
        BindaStati()
    End Sub
#End Region

    Private Sub txt_ControlloUtil_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_ControlloUtil.TextChanged
        Me.ListaSezioni = New List(Of Sezione)
        CaricaSezioni()
        BindaSezioni()
    End Sub
    Private Sub CaricaSezioni()
        Dim _URL As String = "../Documenti/" & txt_ControlloUtil.Text
        Dim _Control As Control = Nothing
        Try
            _Control = DirectCast(Me.LoadControl(_URL), ControlloDocumentoBase)
        Catch ex As Exception

        End Try

        If _Control IsNot Nothing Then
            Dim _ListaSezioni As List(Of Sezione) = Me.ListaSezioni
            _ListaSezioni = RaccogliSezioni(_Control, _ListaSezioni)
            Me.ListaSezioni = _ListaSezioni
        Else
            Me.ManagerErrori.Errori.Push(New Errore("Errore", "Ascx non valido", Nothing, Me.IdentitaCorrente, Errore.Severity.Info))
            MostraErrore(Nothing, Nothing)
        End If
    End Sub
    Public Shared Function RaccogliSezioni(ByVal _Control As Control, ByVal _List As List(Of Sezione)) As List(Of Sezione)

        For Each _ControlFig As Control In _Control.Controls
            Dim _GeSez As GeSezione = TryCast(_ControlFig, GeSezione)
            If _GeSez IsNot Nothing Then
                If Not String.IsNullOrEmpty(_GeSez.CodiceSezione) Then
                    Dim index As Integer = _List.FindIndex(Function(Sez) Sez.Codice = _GeSez.CodiceSezione)
                    If index = -1 Then
                        Dim _Sez As New Sezione
                        _Sez.Codice = _GeSez.CodiceSezione
                        _Sez.Descrizione = _GeSez.Descrizione
                        _List.Add(_Sez)
                    End If
                End If
            ElseIf _ControlFig.Controls.Count > 0 Then
                _List = RaccogliSezioni(_ControlFig, _List)
            End If
        Next
        Return _List
    End Function
    Private Sub MostraErrore(ByVal sender As Object, ByVal e As EventArgs)
        Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
        Me.PopUp.Messaggio = Me.ManagerErrori.RenderErrori(Errore.Severity.Info)
        Me.PopUp.Mostra()
    End Sub

    Private Sub btnSalva_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSalva.Click
        Salva(False)
    End Sub
End Class