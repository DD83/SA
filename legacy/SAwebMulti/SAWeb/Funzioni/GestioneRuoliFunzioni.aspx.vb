Imports SAApplication
Imports SAControl.Controlli
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.DataUtility
Imports SAApplication.Oggetti.Supporto.Property
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Controller.Supporto.Anagrafica

Partial Public Class GestioneRuoliFunzioni
    Inherits PaginaBase

    Private Property ListaFunzioni() As List(Of SAApplication.Oggetti.Supporto.Funzione)
        Get
            If ViewState("ListaFunzioni") Is Nothing Then Return New List(Of SAApplication.Oggetti.Supporto.Funzione)
            Return Serializzazione.LeggiDatiTemporanei(ViewState("ListaFunzioni"))
        End Get
        Set(ByVal value As List(Of SAApplication.Oggetti.Supporto.Funzione))
            ViewState("ListaFunzioni") = Serializzazione.SalvaDatiTemporanei(value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            StrumentiControllo.RiempiListe(ddl_Ruoli.Items, TipoGenericoController.GetRuoli(Me.IdentitaCorrente.IdCommittente).ToArray, "ID", "DescrizioneTipo", False)
            StrumentiControllo.RiempiListe(ddl_Funzioni.Items, TipoGenericoController.GetFunzioni.ToArray(), "ID", "DescrizioneTipo", True)
            CaricaFunzioni()
            BindaFunzioni()
        End If
    End Sub

    Private Sub CaricaFunzioni()
        Dim DM As New DataManager
        Dim _Funzioni As New List(Of SAApplication.Oggetti.Supporto.Funzione)
        Dim _StrSql As StringBuilder
        Try
            _StrSql = New StringBuilder
            _StrSql.Append(" select * ")
            _StrSql.Append(" from ")
            _StrSql.Append(" VistaFunzioni F ")
            _StrSql.Append(" LEFT OUTER JOIN RuoliFunzioni RF ON F.IDFunzione=RF.IDFunzione")
            If Not String.IsNullOrEmpty(ddl_Ruoli.SelectedValue.ToString) Then _StrSql.Append(" and IDRuolo = " & ddl_Ruoli.SelectedValue)
            _StrSql.Append(" where 1=1")
            If Not String.IsNullOrEmpty(ddl_Funzioni.SelectedValue.ToString) Then _StrSql.Append(" and IDFunzioneNonno = " & ddl_Funzioni.SelectedValue)
            If String.IsNullOrEmpty(ddl_Funzioni.SelectedValue.ToString) Then _StrSql.Append(" and depth =0")
            _StrSql.Append(" order by sortcol ")
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim _Funzione As New SAApplication.Oggetti.Supporto.Funzione
                _Funzione.GetOggetto(DR)
                '_Funzione.Sicurezza.GetOggetto(DR)
                _Funzioni.Add(_Funzione)
            Next
        Catch ex As Exception
            Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
        Finally
            DM.Dispose()
        End Try
        Me.ListaFunzioni = _Funzioni
    End Sub
    Private Sub BindaFunzioni()
        Dim _Funzioni As List(Of SAApplication.Oggetti.Supporto.Funzione) = Me.ListaFunzioni
        For Each _funzione As SAApplication.Oggetti.Supporto.Funzione In _Funzioni
            Dim i As Integer = 0
            Dim _profondita As String = ""
            While i < _funzione.Depth
                _profondita = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + _profondita
                i = i + 1
            End While
            _funzione.Profondita = _profondita
        Next
        gv_Funzioni.DataSource = _Funzioni
        gv_Funzioni.DataBind()
    End Sub



    Public Overrides Sub Salva(ByVal _SalvaInBozza As Boolean)
        'MyBase.Salva(_SalvaInBozza)
        Dim i As Integer = 0
        Dim _funzioni As New List(Of SAApplication.Oggetti.Supporto.Funzione)
        While i < gv_Funzioni.Rows.Count
            Dim cb_Visualizza As GeCheckBox = gv_Funzioni.Rows(i).FindControl("cb_Visualizza")
            Dim cb_Inserisci As GeCheckBox = gv_Funzioni.Rows(i).FindControl("cb_Inserisci")
            Dim cb_Modifica As GeCheckBox = gv_Funzioni.Rows(i).FindControl("cb_Modifica")
            Dim cb_Elimina As GeCheckBox = gv_Funzioni.Rows(i).FindControl("cb_Elimina")
            Dim _funzione As SAApplication.Oggetti.Supporto.Funzione = Me.ListaFunzioni(i)
            GestioneOgetti.ScriviProprieta(_funzione, "Sicurezza.Visualizza", cb_Visualizza.Checked)
            GestioneOgetti.ScriviProprieta(_funzione, "Sicurezza.Inserisci", cb_Inserisci.Checked)
            GestioneOgetti.ScriviProprieta(_funzione, "Sicurezza.Modifica", cb_Modifica.Checked)
            GestioneOgetti.ScriviProprieta(_funzione, "Sicurezza.Elimina", cb_Elimina.Checked)
            _funzioni.Add(_funzione)
            i = i + 1
        End While
        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            SAApplication.Controller.Supporto.FunzioneController.AggiornaRuoliFunzione(DM, ddl_Ruoli.SelectedValue, _funzioni)
            DM.CommitTrans()
        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", 1, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try
        CaricaFunzioni()
        BindaFunzioni()
    End Sub

    Private Sub ddl_Funzioni_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Funzioni.SelectedIndexChanged
        CaricaFunzioni()
        BindaFunzioni()
    End Sub

    Private Sub ddl_Ruoli_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_Ruoli.SelectedIndexChanged
        CaricaFunzioni()
        BindaFunzioni()
    End Sub

    Private Sub btnSalva_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSalva.Click
        Salva(False)
    End Sub
End Class