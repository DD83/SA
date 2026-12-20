Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAControl.Controlli
Imports SAControl
Imports SAApplication.DataUtility.Serializzazione
Partial Public Class VeicoliTrasparenza
    Inherits System.Web.UI.UserControl
    Implements IGeControllo


    Public Property ListaVeicoli() As List(Of VeicoloTrasparenza)
        Get
            If ViewState("ListaVeicoli") Is Nothing Then ViewState("ListaVeicoli") = SalvaDatiTemporanei(New List(Of VeicoloTrasparenza))
            Return LeggiDatiTemporanei(ViewState("ListaVeicoli"))
        End Get
        Set(ByVal Value As List(Of VeicoloTrasparenza))
            If ViewState("ListaVeicoli") Is Nothing Then
                If Value Is Nothing Then Value = New List(Of VeicoloTrasparenza)
            End If
            ViewState("ListaVeicoli") = SalvaDatiTemporanei(Value)
        End Set
    End Property



    Public Sub BindaVeicoli()
        rp_Veicoli.DataSource = Me.ListaVeicoli
        rp_Veicoli.DataBind()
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

            Return Me.ListaVeicoli
        End Get
        Set(ByVal value As Object)
            Me.ListaVeicoli = value
            BindaVeicoli()
        End Set
    End Property



#End Region

    Private Sub GeLinkButton_AggiungiVeicolo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GeLinkButton_AggiungiVeicolo.Click
        Dim _Lista As List(Of VeicoloTrasparenza) = Me.ListaVeicoli
        Dim _Veicolo As New VeicoloTrasparenza
        _Veicolo.Veicolo.Marca = TipoGenericoController.GetMarcaVeicolo("AUTOVETTURA")
        _Veicolo.Veicolo.Modello = TipoGenericoController.GetModelloVeicolo(_Veicolo.Veicolo.Marca.ID, "SCONOSCIUTA")
        _Veicolo.Veicolo.TipoVeicolo = TipoGenericoController.GetOggetto("AUTO", TipoGenerico.TipiGenerici.TipoVeicolo)
        _Lista.Add(_Veicolo)
        Me.ListaVeicoli = _Lista
        BindaVeicoli()
    End Sub

    Private Sub rp_Veicoli_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Veicoli.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim _ddlMarca As GeDropDownList = DirectCast(e.Item.FindControl("ddl_Marca"), GeDropDownList)
                StrumentiControllo.RiempiListe(_ddlMarca.Items, TipoGenericoController.GetMarcheVeicoli().ToArray, "ID", "DescrizioneTipo", True, True)
                Dim _Veicolo As VeicoloTrasparenza = DirectCast(e.Item.DataItem, VeicoloTrasparenza)
                If _Veicolo.Veicolo.Marca.ID.HasValue Then
                    _ddlMarca.SelectedValue = _Veicolo.Veicolo.Marca.ID
                    Dim _ddlModello As GeDropDownList = DirectCast(e.Item.FindControl("ddl_Modello"), GeDropDownList)
                    StrumentiControllo.RiempiListe(_ddlModello.Items, TipoGenericoController.GetModelliVeicoli(_Veicolo.Veicolo.Marca.ID).ToArray, "ID", "DescrizioneTipo", True, True)
                    If _Veicolo.Veicolo.Modello.ID.HasValue Then _ddlModello.SelectedValue = _Veicolo.Veicolo.Modello.ID.ToString
                End If
                Dim _ddlAssicurazioni As GeDropDownList = DirectCast(e.Item.FindControl("ddl_Assicurazione"), GeDropDownList)
                StrumentiControllo.RiempiListe(_ddlAssicurazioni.Items, AssicurazioneController.GetAssicurazioni("Ass").ToArray, "ID", "Persona.Denominazione", True, True)
                If _Veicolo.Veicolo.Assicurazione.ID.HasValue Then _ddlAssicurazioni.SelectedValue = _Veicolo.Veicolo.Assicurazione.ID
                Dim rdl_TipoMezzo As GeRadioButtonList = DirectCast(e.Item.FindControl("rdl_TipoMezzo"), GeRadioButtonList)

                Dim chk_NumeroOccupantiVerificato As GeCheckBox = DirectCast(e.Item.FindControl("chk_NumeroOccupantiVerificato"), GeCheckBox)
                If _Veicolo.NumeroOccupantiVerificati.HasValue Then chk_NumeroOccupantiVerificato.ValoreDB = _Veicolo.NumeroOccupantiVerificati
                StrumentiControllo.RiempiListe(rdl_TipoMezzo.Items, TipoGenericoController.GetTipiVeicoli().ToArray, "ID", "DescrizioneTipo", False)
                rdl_TipoMezzo.ValoreDB = _Veicolo.Veicolo.TipoVeicolo.ID
                
                Dim gv_ElementiDanneggiati As GeGridView = DirectCast(e.Item.FindControl("gv_ElementiDanneggiati"), GeGridView)
                gv_ElementiDanneggiati.DataSource = _Veicolo.ElementiDanneggiati
                gv_ElementiDanneggiati.DataBind()
                Dim cmd_RimuoviVeicolo As GeLinkButton = e.Item.FindControl("cmd_RimuoviVeicolo")
                Dim lnk_AggiungiElemento As GeLinkButton = e.Item.FindControl("lnk_AggiungiElemento")
                cmd_RimuoviVeicolo.Visible = Not Me.SolaLettura
                lnk_AggiungiElemento.Visible = Not Me.SolaLettura

        End Select
    End Sub


    Protected Sub gv_ElementiDanneggiati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim _ElementoDanneggiato As ElementoDanneggiato = DirectCast(e.Row.DataItem, ElementoDanneggiato)
            Dim rd_GradoDanno As GeRadioButtonList = e.Row.FindControl("rd_GradoDanno")
            Dim cmd_Delete As GeLinkButton = e.Row.FindControl("cmd_Delete")
            cmd_Delete.Visible = Not Me.SolaLettura
            StrumentiControllo.RiempiListe(rd_GradoDanno.Items, TipoGenericoController.GeListaGradiDanni().ToArray, "ID", "DescrizioneTipo", False, True)
            If _ElementoDanneggiato.GradoDanno.ID.HasValue Then _
                rd_GradoDanno.ValoreDB = _ElementoDanneggiato.GradoDanno.ID
        End If
    End Sub

    Protected Sub gv_ElementiDanneggiati_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs)
        Dim _indexElem As Integer = e.RowIndex
        Dim _indexVeic As Integer = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem).ItemIndex
        Dim _Lista As List(Of VeicoloTrasparenza) = Me.ListaVeicoli
        _Lista(_indexVeic).ElementiDanneggiati.RemoveAt(_indexElem)
        Me.ListaVeicoli = _Lista
        BindaVeicoli()
    End Sub

    Protected Sub lnk_AggiungiElemento_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim _Lista As List(Of VeicoloTrasparenza) = Me.ListaVeicoli
        Dim _indexVeic As Integer = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem).ItemIndex
        _Lista(_indexVeic).ElementiDanneggiati.Add(New ElementoDanneggiato)
        Me.ListaVeicoli = _Lista
        BindaVeicoli()
    End Sub
    Protected Sub EliminaVeicoli(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim _Lista As List(Of VeicoloTrasparenza) = Me.ListaVeicoli
        Dim _indexVeic As Integer = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem).ItemIndex
        _Lista.RemoveAt(_indexVeic)
        Me.ListaVeicoli = _Lista
        BindaVeicoli()
    End Sub
    Protected Sub ModificaElementoVeicoli(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim _row As RepeaterItem = StrumentiControllo.GetParent(sender, GetType(RepeaterItem))
        ' Dim _rp As Repeater = StrumentiControllo.GetParent(_row, GetType(Repeater))
        Dim _Lista As List(Of VeicoloTrasparenza) = Me.ListaVeicoli
        Dim _index As Integer = _row.ItemIndex
        If Not String.IsNullOrEmpty(DirectCast(sender, IGeControllo).CampoDB) Then _
            GestioneOgetti.ScriviProprieta(_Lista(_index), DirectCast(sender, IGeControllo).CampoDB, DirectCast(sender, IGeControllo).ValoreDB)
        Select Case sender.ID.ToLower
            Case "ddl_Marca".ToLower
                Dim _ddlModello As GeDropDownList = DirectCast(_row.FindControl("ddl_Modello"), GeDropDownList)
                StrumentiControllo.RiempiListe(_ddlModello.Items, TipoGenericoController.GetModelliVeicoli(_Lista(_index).Veicolo.Marca.ID).ToArray, "ID", "DescrizioneTipo", True, True)
            Case "rdl_TipoMezzo".ToLower
                Dim rdl_TipoMezzo As GeRadioButtonList = DirectCast(sender, GeRadioButtonList)
                
            Case "ddl_Assicurazione".ToLower
                Dim _lbl As GeLiteral = DirectCast(_row.FindControl("ltr_gruppoassicurativo"), GeLiteral)
                If _Lista(_index).Veicolo.Assicurazione.ID.HasValue Then
                    Dim ass As Assicurazione = AssicurazioneController.getOggetto(_Lista(_index).Veicolo.Assicurazione.ID)
                    _lbl.Text = ass.GruppoAssicurativo.Persona.Denominazione
                Else
                    _lbl.Text = ""
                End If
        End Select
        Me.ListaVeicoli = _Lista
    End Sub
    Protected Sub ModificaCampoGV(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim _row As GridViewRow = StrumentiControllo.GetParent(sender, GetType(GridViewRow))
        Dim _item As RepeaterItem = StrumentiControllo.GetParent(_row, GetType(RepeaterItem))
        Dim _Lista As List(Of VeicoloTrasparenza) = Me.ListaVeicoli
        GestioneOgetti.ScriviProprieta(_Lista(_item.ItemIndex).ElementiDanneggiati(_row.RowIndex), DirectCast(sender, IGeControllo).CampoDB, DirectCast(sender, IGeControllo).ValoreDB)
        Me.ListaVeicoli = _Lista
    End Sub

    Private Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GeLinkButton_AggiungiVeicolo.Visible = Not Me.SolaLettura

    End Sub
End Class