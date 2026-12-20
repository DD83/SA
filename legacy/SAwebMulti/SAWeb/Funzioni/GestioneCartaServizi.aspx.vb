Imports SAApplication.Controller.Documenti
Imports SAApplication
Imports SAControl
Imports SAControl.Controlli
Imports SAApplication.Utility
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Supporto.Pratica

Partial Public Class GestioneCartaServizi
    Inherits PaginaBase

    Private Property IDPagamento() As Integer
        Get
            Return ViewState("IDPagamento")
        End Get
        Set(ByVal Value As Integer)
            ViewState("IDPagamento") = Value
        End Set
    End Property

    Private Property ListaIncassi() As List(Of IncassatoAgenzia)
        Get
            If ViewState("ListaIncassi") Is Nothing Then ViewState("ListaIncassi") = New List(Of IncassatoAgenzia)
            Return ViewState("ListaIncassi")
        End Get
        Set(ByVal Value As List(Of IncassatoAgenzia))
            ViewState("ListaIncassi") = Value
        End Set
    End Property
    Private Property ListaFatture() As List(Of FatturaAgenzia)
        Get
            If ViewState("ListaFatture") Is Nothing Then ViewState("ListaFatture") = New List(Of FatturaAgenzia)
            Return ViewState("ListaFatture")
        End Get
        Set(ByVal Value As List(Of FatturaAgenzia))
            ViewState("ListaFatture") = Value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        If Not IsPostBack Then
            If String.IsNullOrEmpty(Request.QueryString("IdDatiDoc")) Then
                Exit Sub
            End If
            Me.IDPagamento = CInt(Request.QueryString("IdDatiDoc"))
            Dim dm As New DataManager
            Try


                Dim ht As New List(Of SqlClient.SqlParameter)
                ht.Add(New SqlClient.SqlParameter("@IDDatiDocPagamento", IDPagamento))

                Dim ds As DataSet = dm.GetDataSetByProcedure("up_GetPartitaAgenzia", ht)

                Dim dtRiepilogo As DataTable = ds.Tables(0)
                Dim dtIncassi As DataTable = ds.Tables(1)
                Dim _l As New List(Of IncassatoAgenzia)
                For Each DR As DataRow In dtIncassi.Rows
                    Dim _i As New IncassatoAgenzia
                    _i.GetOggetto(DR)
                    _l.Add(_i)
                Next
                If _l.Count = 0 Then _l.Add(New IncassatoAgenzia)
                Me.ListaIncassi = _l
                Dim dtFatture As DataTable = ds.Tables(2)
                Dim _lf As New List(Of FatturaAgenzia)
                For Each DR As DataRow In dtFatture.Rows
                    Dim _i As New FatturaAgenzia
                    _i.GetOggetto(DR)
                    _lf.Add(_i)
                Next
                If _lf.Count = 0 Then _lf.Add(New FatturaAgenzia)
                Me.ListaFatture = _lf

                Dim dtDettaglio As DataTable = ds.Tables(3)

                StrumentiControllo.Bindatore(dtRiepilogo.Rows(0), pnl_GestAgenzia)
                hl_IdRisorsaImmagine.NavigateUrl = String.Format("~/Handler/VisualizzaRisorsa.ashx?IdRisorsa={0}&Vis=0&L=400&A=400", SAApplication.Utility.Crypt.EncryptQueryString(dtRiepilogo.Rows(0)("IDRisorsaImmagine")))

                dg_Incassi.DataSource = Me.ListaIncassi
                dg_Incassi.DataBind()
                dg_Fatture.DataSource = Me.ListaFatture
                dg_Fatture.DataBind()
                gv_dettaglio.DataSource = dtDettaglio
                gv_dettaglio.DataBind()

            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try
        End If
    End Sub


#Region "Incassi"

    Private Sub dg_Incassi_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Incassi.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.Footer
                Dim Ltr_totale As GeLiteral = DirectCast(e.Row.FindControl("Ltr_totale"), GeLiteral)

                Dim _ListaIncassi As List(Of IncassatoAgenzia) = Me.ListaIncassi
                Dim Totale As Decimal = 0
                If IsNumeric(_ListaIncassi.Sum(Function(f) f.ImportoIncassato)) Then Totale = _ListaIncassi.Sum(Function(f) f.ImportoIncassato)
                Ltr_totale.Text = Totale

        End Select

    End Sub

    Protected Sub AggiungiIncasso(ByVal sender As Object, ByVal e As EventArgs)

        Dim _ListaIncassi As List(Of IncassatoAgenzia) = Me.ListaIncassi
        Dim _IncassatoAgenzia As New IncassatoAgenzia

        _IncassatoAgenzia.IdDatiDocPagamento = Me.IDPagamento
        _IncassatoAgenzia.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _IncassatoAgenzia.IdUtente = IdentitaCorrente.ID
        _IncassatoAgenzia.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _IncassatoAgenzia.IdUtenteCreazione = IdentitaCorrente.ID

        _ListaIncassi.Add(_IncassatoAgenzia)

        Me.ListaIncassi = _ListaIncassi

        dg_Incassi.DataSource = ListaIncassi
        dg_Incassi.DataBind()

    End Sub

    Protected Sub RimuoviIncasso(ByVal sender As Object, ByVal e As EventArgs)

        Dim _DgItem As GridViewRow = StrumentiControllo.GetParent(sender, GetType(GridViewRow))

        Dim _ListaIncassi As List(Of IncassatoAgenzia) = Me.ListaIncassi
        Dim _IncassatoAgenzia As IncassatoAgenzia = _ListaIncassi(_DgItem.RowIndex)

        If _IncassatoAgenzia.ID.HasValue Then
            _IncassatoAgenzia.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _IncassatoAgenzia.IdUtenteCancellazione = IdentitaCorrente.ID
        Else
            _ListaIncassi.Remove(_IncassatoAgenzia)
        End If

        Me.ListaIncassi = _ListaIncassi

        dg_Incassi.DataSource = ListaIncassi
        dg_Incassi.DataBind()
    End Sub
#End Region

#Region "Fatture"

    Private Sub dg_Fatture_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Fatture.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.Footer
                Dim Ltr_totale As GeLiteral = DirectCast(e.Row.FindControl("Ltr_totale"), GeLiteral)

                Dim _ListaFatture As List(Of FatturaAgenzia) = Me.ListaFatture
                Dim Totale As Decimal = 0
                If IsNumeric(_ListaFatture.Sum(Function(f) f.ImportoFattura)) Then Totale = _ListaFatture.Sum(Function(f) f.ImportoFattura)
                Ltr_totale.Text = Totale

        End Select

    End Sub

    Protected Sub AggiungiFattura(ByVal sender As Object, ByVal e As EventArgs)

        Dim _ListaFatture As List(Of FatturaAgenzia) = Me.ListaFatture
        Dim _FatturaAgenzia As New FatturaAgenzia

        _FatturaAgenzia.IdDatiDocPagamento = Me.IDPagamento
        _FatturaAgenzia.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _FatturaAgenzia.IdUtente = IdentitaCorrente.ID
        _FatturaAgenzia.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        _FatturaAgenzia.IdUtenteCreazione = IdentitaCorrente.ID

        ListaFatture.Add(_FatturaAgenzia)

        Me.ListaFatture = ListaFatture

        dg_Fatture.DataSource = ListaFatture
        dg_Fatture.DataBind()

    End Sub

    Protected Sub RimuoviFattura(ByVal sender As Object, ByVal e As EventArgs)

        Dim _DgItem As GridViewRow = StrumentiControllo.GetParent(sender, GetType(GridViewRow))

        Dim _ListaFatture As List(Of FatturaAgenzia) = Me.ListaFatture
        Dim _FatturaAgenzia As FatturaAgenzia = _ListaFatture(_DgItem.RowIndex)

        If _FatturaAgenzia.ID.HasValue Then
            _FatturaAgenzia.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _FatturaAgenzia.IdUtenteCancellazione = IdentitaCorrente.ID
        Else
            _ListaFatture.Remove(_FatturaAgenzia)
        End If

        Me.ListaFatture = _ListaFatture

        dg_Fatture.DataSource = ListaFatture
        dg_Fatture.DataBind()
    End Sub
#End Region

    Protected Sub ValueChangedDG(ByVal sender As Object, ByVal e As EventArgs)

        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Try
            Dim _dg As GridView = CType(sender.Parent.parent.parent.parent, GridView)
            Dim _DgItemIndex As Integer = CType(sender.Parent.parent, GridViewRow).RowIndex

            Select Case _dg.ID.ToLower
                Case "dg_Incassi".ToLower
                    Dim _IncassatoAgenzia As List(Of IncassatoAgenzia) = Me.ListaIncassi

                    GestioneOgetti.ScriviProprieta(_IncassatoAgenzia(_DgItemIndex), _control.CampoDB, _control.ValoreDB)

                    Dim Ltr_totale As GeLiteral = DirectCast(_dg.FooterRow.FindControl("Ltr_totale"), GeLiteral)
                    Ltr_totale.Text = _IncassatoAgenzia.FindAll(Function(f) Not f.Cancellato).Sum(Function(cc) cc.ImportoIncassato)

                    Me.ListaIncassi = _IncassatoAgenzia

                Case "dg_Fatture".ToLower

                    Dim _FattureAgenzia As List(Of FatturaAgenzia) = Me.ListaFatture

                    GestioneOgetti.ScriviProprieta(_FattureAgenzia(_DgItemIndex), _control.CampoDB, _control.ValoreDB)

                    Dim Ltr_totale As GeLiteral = DirectCast(_dg.FooterRow.FindControl("Ltr_totale"), GeLiteral)
                    Ltr_totale.Text = _FattureAgenzia.FindAll(Function(f) Not f.Cancellato).Sum(Function(cc) cc.ImportoFattura)

                    Me.ListaFatture = _FattureAgenzia


            End Select

        Catch ex As Exception
        End Try
    End Sub

    Private Sub cmd_SavaInBozza_Click(sender As Object, e As EventArgs) Handles cmd_SavaInBozza.Click
        Dim DM As New DataManager
        Try
            DM.BeginTrans()
            Dim _li As List(Of IncassatoAgenzia) = Me.ListaIncassi
            Dim _lf As List(Of FatturaAgenzia) = Me.ListaFatture

            For Each i As IncassatoAgenzia In _li.FindAll(Function(f) f.ImportoIncassato.HasValue)
                If Not i.DataIncasso.HasValue Then
                    Throw New GretaEasyEccezione("Inserire la data del versamento", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                End If
                i.IdDatiDocPagamento = Me.IDPagamento
                i.IdUtente = Me.IdentitaCorrente.ID
                i.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                i = IncassatoAgenziaController.Aggiorna(DM, i)
            Next
            For Each f As FatturaAgenzia In _lf.FindAll(Function(lf) lf.ImportoFattura.HasValue)
                If Not f.DataFattura.HasValue OrElse String.IsNullOrEmpty(f.NumeroFattura) Then
                    Throw New GretaEasyEccezione("Inserire il numeto e la data della fattura", GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                End If
                f.IdDatiDocPagamento = Me.IDPagamento
                f.IdUtente = Me.IdentitaCorrente.ID
                f.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                f = FatturaAgenziaController.Aggiorna(DM, f)
            Next

            Me.ListaIncassi = _li
            Me.ListaFatture = _lf
            DM.CommitTrans()

            Me.PopUp.Messaggio = "Registrazione avvenuta con successo."
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Mostra()
        Catch ex As Exception

            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", Me.IDPagamento, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()

        Finally
            DM.Dispose()
        End Try

    End Sub
End Class