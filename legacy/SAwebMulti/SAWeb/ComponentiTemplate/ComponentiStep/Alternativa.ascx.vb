Imports SAControl
Imports Obj = SAApplication.Oggetti
Imports ObjP = SAApplication.Oggetti.EntitaWorkFlow.Passi
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Controller.EntitaWorkFlow
Imports Ctrl = SAApplication.Controller
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Utility
Imports SAApplication.Oggetti
'Imports SAApplication.Controller
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication
'Imports System.Reflection
Namespace Componenti
    Partial Public Class Alternativa
        Inherits System.Web.UI.UserControl
        Implements IControlloPasso, IGeControllo

        Private _IdentitaCorrente As Utente
        Private _Passo As Obj.EntitaWorkFlow.Passo
        'Private _Modello As ModelloDocumento
        'Private _PassoAlternativa As Obj.EntitaWorkFlow.Passi.Alternativa
        Private Property ModelloDoc() As ModelloDocumento
            Get
                Return LeggiDatiTemporanei(ViewState("ModelloDoc"))
            End Get
            Set(ByVal value As ModelloDocumento)
                ViewState("ModelloDoc") = SalvaDatiTemporanei(value)
            End Set
        End Property

        Public Property IdentitaCorrente() As Utente Implements IControlloPasso.IdentitaCorrente
            Get
                Return (Me._IdentitaCorrente)
            End Get
            Set(ByVal Value As Utente)
                Me._IdentitaCorrente = Value
            End Set
        End Property
        Public Property Passo() As Obj.EntitaWorkFlow.Passo Implements IControlloPasso.Passo
            Get
                Return _Passo
            End Get
            Set(ByVal value As Obj.EntitaWorkFlow.Passo)
                _Passo = value
            End Set
        End Property
        Private Property ListaCondizioniEsecuzione() As List(Of ObjP.CondizioneAlternativa)
            Get
                If ViewState("ListaCondizioniEsecuzione") Is Nothing Then Return New List(Of ObjP.CondizioneAlternativa)
                Return LeggiDatiTemporanei(ViewState("ListaCondizioniEsecuzione"))
            End Get
            Set(ByVal value As List(Of ObjP.CondizioneAlternativa))
                ViewState("ListaCondizioniEsecuzione") = SalvaDatiTemporanei(value)
            End Set
        End Property
        Private Property PassiPadri() As List(Of Passo)
            Get
                Return LeggiDatiTemporanei(ViewState("PassiPadre"))
            End Get
            Set(ByVal value As List(Of Passo))
                ViewState("PassiPadre") = SalvaDatiTemporanei(value)
            End Set
        End Property

        Private Property ListaCondizioniProprieta() As List(Of ObjP.CondizioneAlternativa)
            Get
                If ViewState("ListaCondizioniProprieta") Is Nothing Then Return New List(Of ObjP.CondizioneAlternativa)
                Return LeggiDatiTemporanei(ViewState("ListaCondizioniProprieta"))
            End Get
            Set(ByVal value As List(Of ObjP.CondizioneAlternativa))
                ViewState("ListaCondizioniProprieta") = SalvaDatiTemporanei(value)
            End Set
        End Property
        
        Private Property ListaRuoliOrganizzativi() As List(Of RuoloOrganizzativo)
            Get
                Return LeggiDatiTemporanei(ViewState("ListaRuoliOrganizzativi"))
            End Get
            Set(ByVal value As List(Of RuoloOrganizzativo))
                ViewState("ListaRuoliOrganizzativi") = SalvaDatiTemporanei(value)
            End Set
        End Property
        Private Property ListaProprieta() As List(Of String)
            Get
                Return LeggiDatiTemporanei(ViewState("ListaProprieta"))
            End Get
            Set(ByVal value As List(Of String))
                ViewState("ListaProprieta") = SalvaDatiTemporanei(value)
            End Set
        End Property
        Private Sub RiempiListaCondizioniCampo(ByVal items As ListItemCollection)
            Dim Tipo As Type = GetType(Obj.EntitaWorkFlow.Passi.CondizioneAlternativa.CondizioniCampo)
            Dim Nomi As Array = System.Enum.GetNames(Tipo)
            items.Add(New ListItem("", ""))
            For i As Integer = 0 To Nomi.Length - 1
                Dim value As Integer = Integer.Parse([Enum].Parse(Tipo, Nomi(i)))
                items.Add(New ListItem(Nomi(i), value))
            Next
        End Sub
        Private Sub RiempiListaCondizioniProp(ByVal items As ListItemCollection)
            items.Add(New ListItem(""))
            For Each s As String In Me.ListaProprieta
                items.Add(New ListItem(s))
            Next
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


        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

            If Not IsPostBack Then
                AutoCompleteExtender1.ContextKey = Me.IdentitaCorrente.IdCommittente


                Try
                    If Me.Passo.Documento.ID.HasValue Then
                        _IDModelloDocumento_Hidden.Value = Me.Passo.Documento.ID
                        _IDModelloDocumento.ValoreDB = Me.Passo.Documento.Nome
                        txt_Descrizione.ValoreDB = Me.Passo.Descrizione
                        _IDModelloDocumento_TextChanged(_IDModelloDocumento_Hidden, Nothing)
                        If DirectCast(Me.Passo, ObjP.Alternativa).Condizioni.Count > 0 Then
                            ddl_CondizioniAndOr.ValoreDB = DirectCast(Me.Passo, ObjP.Alternativa).Condizioni(0).OperatoreLogico
                            Me.ListaCondizioniEsecuzione = DirectCast(Me.Passo, ObjP.Alternativa).Condizioni.FindAll(Function(Cond) Cond.IDStepEseguito.HasValue)
                            Me.ListaCondizioniProprieta = DirectCast(Me.Passo, ObjP.Alternativa).Condizioni.FindAll(Function(Cond) Not Cond.IDStepEseguito.HasValue)
                            BindaCondizioniEsecuzione()
                            BindaCondizioniProprietà()
                        End If
                    End If

                Catch ex As Exception
                    Throw ex
                Finally
                End Try



            End If
        End Sub
        Private Sub BindaCondizioniEsecuzione()
            Dim ListaCondizioniEsecuzione As List(Of Obj.EntitaWorkFlow.Passi.CondizioneAlternativa) = Me.ListaCondizioniEsecuzione 'PassoAlternativa.Condizioni.FindAll(Function(PA) String.IsNullOrEmpty(PA.Proprieta))
            gv_CondizioniEsecuzione.DataSource = ListaCondizioniEsecuzione
            gv_CondizioniEsecuzione.DataBind()
        End Sub
        Private Sub BindaCondizioniProprietà()
            Dim ListaCondizioniProprietà As List(Of Obj.EntitaWorkFlow.Passi.CondizioneAlternativa) = Me.ListaCondizioniProprieta 'PassoAlternativa.Condizioni.FindAll(Function(PA) Not String.IsNullOrEmpty(PA.Proprieta))
            gv_CondizioniProprietà.DataSource = ListaCondizioniProprietà
            gv_CondizioniProprietà.DataBind()
        End Sub
        Public Sub Salva(ByVal DM As DataManager) Implements IControlloPasso.Salva
            Dim _Passo As ObjP.Alternativa = Me.Passo
            _Passo.SalvataggioTotale = True
            GestioneOgetti.ScriviProprieta(_Passo, "Documento.ID", _IDModelloDocumento_Hidden.ValoreDB)
            GestioneOgetti.ScriviProprieta(_Passo, "Descrizione", txt_Descrizione.ValoreDB)
            _Passo.Condizioni.Clear()
            _Passo.Condizioni.AddRange(Me.ListaCondizioniProprieta)
            _Passo.Condizioni.AddRange(Me.ListaCondizioniEsecuzione)
            _Passo.Condizioni.ForEach(AddressOf SettaOperatoreLogico)
            Me.Passo = PassoController.Aggiorna(DM, _Passo)
        End Sub

        Private Sub _IDModelloDocumento_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles _IDModelloDocumento.TextChanged

            If Not String.IsNullOrEmpty(_IDModelloDocumento.Text) AndAlso IsNumeric(_IDModelloDocumento_Hidden.Value) Then
                Dim DM As New SAApplication.DataManager
                Try

                    Me.ModelloDoc = ModelloDocumentoController.getOggetto(DM, Integer.Parse(_IDModelloDocumento_Hidden.Value))
                    _IDModelloDocumento.Text = Me.ModelloDoc.Nome
                    Me.PassiPadri = Ctrl.EntitaWorkFlow.PassoController.CaricaPassi(Me.Passo.IDWorkflow).toList
                    Dim _TipWork As Obj.EntitaWorkFlow.TipoWorkFlow = Ctrl.EntitaWorkFlow.TipoWorkFlowController.GetOggetto(Me.Passo.IDWorkflow, False)
                    Me.ListaRuoliOrganizzativi = RuoloOrganizzativoController.ListaRuoliOrganizzativi(_TipWork.Organigramma.ID)
                    Dim lis As New List(Of String)
                    For Each _Prop As System.Reflection.PropertyInfo In Me.ModelloDoc.ListaProprieta
                        lis.Add(_Prop.Name)
                    Next
                    Me.ListaProprieta = lis
                Catch ex As Exception
                    Throw ex
                    '_Modello = Nothing
                Finally
                    DM.Dispose()
                End Try
            End If

        End Sub

        Private Sub cmd_AggiungiCondizioneEsecuzione_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_AggiungiCondizioneEsecuzione.Click
            Dim _Condizioni As List(Of ObjP.CondizioneAlternativa) = Me.ListaCondizioniEsecuzione
            Dim c As New Obj.EntitaWorkFlow.Passi.CondizioneAlternativa
            c.Proprieta = String.Empty
            _Condizioni.Add(c)
            Me.ListaCondizioniEsecuzione = _Condizioni
            BindaCondizioniEsecuzione()
        End Sub

        Private Sub cmd_AggiungiCondizioneProprietà_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_AggiungiCondizioneProprietà.Click
            Dim _Condizioni As List(Of ObjP.CondizioneAlternativa) = Me.ListaCondizioniProprieta
            Dim c As New Obj.EntitaWorkFlow.Passi.CondizioneAlternativa
            c.Proprieta = "Nuova Proprietà"
            _Condizioni.Add(c)
            Me.ListaCondizioniProprieta = _Condizioni
            BindaCondizioniProprietà()
        End Sub

        Private Sub gv_CondizioniEsecuzione_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_CondizioniEsecuzione.RowDataBound
            Select Case e.Row.RowType
                Case DataControlRowType.DataRow
                    Dim ddl_Passo As Controlli.GeDropDownList = e.Row.FindControl("ddl_Passo")
                    Dim ddl_EsecutorePasso As Controlli.GeDropDownList = e.Row.FindControl("ddl_EsecutorePasso")
                    Dim chk_Eseguito As Controlli.GeCheckBox = e.Row.FindControl("chk_Eseguito")
                    StrumentiControllo.RiempiListe(ddl_Passo.Items, Me.PassiPadri.ToArray, "ID", "Nome", True)
                    StrumentiControllo.RiempiListe(ddl_EsecutorePasso.Items, Me.ListaRuoliOrganizzativi.ToArray, "ID", "Nome", True)

                    Dim c As Obj.EntitaWorkFlow.Passi.CondizioneAlternativa = e.Row.DataItem
                    If c.IDStepEseguitaDa.HasValue Then ddl_Passo.SelectedValue = c.IDStepEseguitaDa
                    If c.IDRuoloStepEseguitaDa.HasValue Then ddl_EsecutorePasso.SelectedValue = c.IDRuoloStepEseguitaDa
                    If c.StepEseguito.HasValue Then chk_Eseguito.Checked = c.StepEseguito
            End Select

        End Sub

        Private Sub gv_CondizioniProprietà_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_CondizioniProprietà.RowDataBound
            Select Case e.Row.RowType
                Case DataControlRowType.DataRow
                    Dim ddl_Proprietà As Controlli.GeDropDownList = e.Row.FindControl("ddl_Proprietà")
                    Dim ddl_Condizione As Controlli.GeDropDownList = e.Row.FindControl("ddl_Condizione")
                    Dim txt_Valore As Controlli.GeTextBox = e.Row.FindControl("txt_valore")
                    RiempiListaCondizioniProp(ddl_Proprietà.Items)
                    RiempiListaCondizioniCampo(ddl_Condizione.Items)
                    Dim c As Obj.EntitaWorkFlow.Passi.CondizioneAlternativa = e.Row.DataItem
                    txt_Valore.ValoreDB = c.Valore
                    If Not String.IsNullOrEmpty(c.Proprieta) Then ddl_Proprietà.SelectedValue = c.Proprieta
                    ddl_Condizione.SelectedValue = c.CondizioneCampo
            End Select
        End Sub

        Protected Sub Modificato(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim _row As GridViewRow = StrumentiControllo.GetParent(sender, GetType(GridViewRow))
            Dim _Gv As GridView = StrumentiControllo.GetParent(_row, GetType(GridView))
            Select Case _Gv.ID.ToLower
                Case "gv_CondizioniEsecuzione".ToLower
                    Dim _Lista As List(Of ObjP.CondizioneAlternativa) = Me.ListaCondizioniEsecuzione
                    Dim _index As Integer = _row.DataItemIndex
                    GestioneOgetti.ScriviProprieta(_Lista(_index), DirectCast(sender, IGeControllo).CampoDB, DirectCast(sender, IGeControllo).ValoreDB)
                    Me.ListaCondizioniEsecuzione = _Lista
                Case "gv_CondizioniProprietà".ToLower
                    Dim _Lista As List(Of ObjP.CondizioneAlternativa) = Me.ListaCondizioniProprieta
                    Dim _index As Integer = _row.DataItemIndex
                    GestioneOgetti.ScriviProprieta(_Lista(_index), DirectCast(sender, IGeControllo).CampoDB, DirectCast(sender, IGeControllo).ValoreDB)
                    Me.ListaCondizioniProprieta = _Lista
            End Select

        End Sub

        Protected Sub SettaOperatoreLogico(ByVal _Cond As ObjP.CondizioneAlternativa)
            GestioneOgetti.ScriviProprieta(_Cond, "OperatoreLogico", ddl_CondizioniAndOr.SelectedValue)
        End Sub

        Private Sub gv_CondizioniProprietà_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gv_CondizioniProprietà.RowDeleting
            Dim lis As List(Of ObjP.CondizioneAlternativa) = Me.ListaCondizioniProprieta
            lis.RemoveAt(e.RowIndex)
            Me.ListaCondizioniProprieta = lis
            BindaCondizioniProprietà()
        End Sub

        Private Sub gv_CondizioniEsecuzione_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gv_CondizioniEsecuzione.RowDeleting

            Dim lis As List(Of ObjP.CondizioneAlternativa) = Me.ListaCondizioniEsecuzione
            lis.RemoveAt(e.RowIndex)
            Me.ListaCondizioniEsecuzione = lis
            BindaCondizioniEsecuzione()
        End Sub
    End Class
End Namespace