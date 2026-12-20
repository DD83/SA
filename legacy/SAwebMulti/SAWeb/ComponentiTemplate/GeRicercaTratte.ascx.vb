Imports System
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports SAApplication.Utility
Imports SAApplication
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.DataUtility.Serializzazione
Imports SAWeb.Componenti
Partial Public Class GeRicercaTratte
    Inherits System.Web.UI.UserControl
    Implements SAControl.IGeControllo

    Public Enum TipiVisualizzazione
        None
        Regione
        Provincia
        Comune
        Tratta
    End Enum

    Public Property Comune() As String
        Get
            Return ViewState("Comune")
        End Get
        Set(ByVal Value As String)
            ViewState("Comune") = Value
        End Set
    End Property

    Public Property IDComune() As Integer?
        Get
            Return ViewState("IDComune")
        End Get
        Set(ByVal Value As Integer?)
            ViewState("IDComune") = Value
        End Set
    End Property



    Public Property TipoVisualizzazione() As TipiVisualizzazione
        Get
            If ViewState("TipoVisualizzazione") Is Nothing Then Return TipiVisualizzazione.None
            Return ViewState("TipoVisualizzazione")
        End Get
        Set(ByVal Value As TipiVisualizzazione)
            ViewState("TipoVisualizzazione") = Value
        End Set
    End Property

    'Public Property Fornitore() As Fornitore
    '    Get
    '        If ViewState("Fornitore") Is Nothing Then Return New Fornitore
    '        Return ViewState("Fornitore")
    '    End Get
    '    Set(ByVal Value As Fornitore)
    '        ViewState("Fornitore") = Value
    '    End Set
    'End Property


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Select Case TipoVisualizzazione
            Case TipiVisualizzazione.None, TipiVisualizzazione.Tratta
                Tr_Comune.Visible = True
                Tr_Provincia.Visible = False
                Tr_Regione.Visible = False
                Tr_Tratta.Visible = True
            Case TipiVisualizzazione.Provincia
                Tr_Comune.Visible = False
                Tr_Provincia.Visible = True
                Tr_Regione.Visible = False
                Tr_Tratta.Visible = False
            Case TipiVisualizzazione.Comune
                Tr_Comune.Visible = True
                Tr_Provincia.Visible = False
                Tr_Regione.Visible = False
                Tr_Tratta.Visible = False

            Case Else
                Tr_Comune.Visible = False
                Tr_Provincia.Visible = False
                Tr_Regione.Visible = True
                Tr_Tratta.Visible = False
        End Select

        If ValoreDB Is Nothing AndAlso InInsert Then
            Dim Tratta As New Zona
            Tratta.Fornitori = New List(Of Fornitore)
            ValoreDB = Tratta
        End If
        If InInsert Then
            rp_Ordine.DataSource = DirectCast(ValoreDB, Zona).Fornitori
            rp_Ordine.DataBind()
        End If
    End Sub

    Public Sub LeggiTratta()
        If ValoreDB IsNot Nothing Then
            Dim Tratta As Zona = DirectCast(ValoreDB, Zona)
            If Tratta.IdRegione.HasValue Then
                AUT_Regione.ValoreDB = Tratta.IdRegione
                AUT_Regione.Text = Tratta.Regione
            End If
            If Tratta.IdProvincia.HasValue Then
                AUT_Provincia.ValoreDB = Tratta.IdProvincia
                AUT_Provincia.Text = Tratta.Provincia
            End If
            If Not Tratta.IdComune.HasValue Then
                Tratta.IdComune = IDComune
                Tratta.Comune = Comune
            End If
            If Tratta.IdComune.HasValue Then
                AUT_Comune.ValoreDB = Tratta.IdComune
                AUT_Comune.Text = Tratta.Comune
                GestioneOgetti.ScriviProprieta(Tratta, "Comune", AUT_Comune.Text)
                Dim Circos As List(Of Zona) = ZonaController.GetCircoscizioni(Tratta.IdComune)
                If Circos IsNot Nothing AndAlso Circos.Count > 0 Then
                    DDL_Circoscrizione.SolaLettura = False
                    StrumentiControllo.RiempiListe(DDL_Circoscrizione.Items, Circos.ToArray, "IDCircoscrizione", "Circoscrizione", True, True)
                    If Tratta.IdCircoscrizione.HasValue Then DDL_Circoscrizione.SelectedValue = Tratta.IdCircoscrizione.ToString
                Else
                    DDL_Circoscrizione.SelectedIndex = -1
                    DDL_Circoscrizione.Items.Clear()
                    DDL_Circoscrizione.SolaLettura = True
                End If
            End If
            StrumentiControllo.RiempiListe(DDL_TipoStrada.Items, ZonaController.GetTipiStrade(Nothing, Nothing, Tratta.IdComune, Tratta.IdCircoscrizione, True).ToArray, "IDTipoStrada", "TipoStrada", True, True)
            If Tratta.IDTipoStrada.HasValue Then
                DDL_TipoStrada.SelectedValue = Tratta.IDTipoStrada
                StrumentiControllo.RiempiListe(DDL_Tratta.Items, ZonaController.GetTratte(Tratta.IdComune, Tratta.IdCircoscrizione, Tratta.IDTipoStrada, Nothing, Nothing, Nothing, Nothing, Nothing).ToArray, "IDTratta", "Tratta", True, True)
                If Tratta.IdTratta.HasValue Then
                    DDL_Tratta.SelectedValue = Tratta.IdTratta
                End If
            End If
            If Tratta.Fornitori IsNot Nothing AndAlso Tratta.Fornitori.Count > 0 Then

                rp_Ordine.DataSource = Tratta.Fornitori
                rp_Ordine.DataBind()

            End If


        End If

    End Sub
   
    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        Dim Dm As New SAApplication.DataManager()

        Try
            Dim _aut As GeAutoCompleter = CType(sender, GeAutoCompleter)
            Dim _Tratta As Zona = ValoreDB
            If _Tratta Is Nothing Then _Tratta = New Zona
            Select Case _aut.ID.ToLower
                Case "AUT_Regione".ToLower
                    GestioneOgetti.ScriviProprieta(_Tratta, "IdRegione", AUT_Regione.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Tratta, "Regione", AUT_Regione.Text)
                    AUT_Provincia.ContextKey = AUT_Regione.ValoreDB
                Case "AUT_Provincia".ToLower
                    GestioneOgetti.ScriviProprieta(_Tratta, "IdProvincia", AUT_Provincia.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Tratta, "Provincia", AUT_Provincia.Text)
                    AUT_Comune.ContextKey = AUT_Provincia.ValoreDB
                Case "AUT_Comune".ToLower
                    GestioneOgetti.ScriviProprieta(_Tratta, "IdComune", AUT_Comune.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Tratta, "Comune", AUT_Comune.Text)
                    GestioneOgetti.ScriviProprieta(_Tratta, "Tratta", AUT_Comune.Text)
                    IDComune = _Tratta.IdComune
                    Comune = _Tratta.Comune
                    Dim Circos As List(Of Zona) = ZonaController.GetCircoscizioni(_Tratta.IdComune)
                    If Circos IsNot Nothing AndAlso Circos.Count > 0 Then
                        DDL_Circoscrizione.SolaLettura = False

                        StrumentiControllo.RiempiListe(DDL_Circoscrizione.Items, Circos.ToArray, "IDCircoscrizione", "Circoscrizione", True, True)
                        If Not GestioneOgetti.NothingOrMinValue(_Tratta.IdCircoscrizione) Then DDL_Circoscrizione.SelectedValue = _Tratta.IdCircoscrizione.ToString
                    Else
                        DDL_Circoscrizione.SelectedIndex = -1
                        DDL_Circoscrizione.Items.Clear()
                        DDL_Circoscrizione.SolaLettura = True
                    End If
                    StrumentiControllo.RiempiListe(DDL_TipoStrada.Items, ZonaController.GetTipiStrade(Nothing, Nothing, _Tratta.IdComune, Nothing, True).ToArray, "IDTipoStrada", "TipoStrada", True, True)
                    DDL_Tratta.SelectedIndex = -1
                    DDL_Circoscrizione.SelectedIndex = -1
                    DDL_TipoStrada.SelectedIndex = -1
                    DDL_Tratta.Items.Clear()
                    GestioneOgetti.ScriviProprieta(_Tratta, "IDCircoscrizione", DDL_Circoscrizione.SelectedValue)
                    GestioneOgetti.ScriviProprieta(_Tratta, "IDTipoStrada", DDL_TipoStrada.SelectedValue)
                    GestioneOgetti.ScriviProprieta(_Tratta, "IDTratta", DDL_Tratta.SelectedValue)
            End Select
            ValoreDB = _Tratta
        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try
    End Sub
    Protected Sub ValueChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _Tratta As Zona = ValoreDB
        If _control.CampoDB IsNot Nothing Then GestioneOgetti.ScriviProprieta(_Tratta, _control.CampoDB, _control.ValoreDB)
        ValoreDB = _Tratta
        Select Case CType(sender, Control).ID.ToLower
            Case "DDL_Circoscrizione".ToLower
                DDL_TipoStrada.SelectedIndex = -1
                StrumentiControllo.RiempiListe(DDL_TipoStrada.Items, ZonaController.GetTipiStrade(Nothing, Nothing, _Tratta.IdComune, _Tratta.IdCircoscrizione, True).ToArray, "IDTipoStrada", "TipoStrada", True, True)
                DDL_Tratta.SelectedIndex = -1
                DDL_Tratta.Items.Clear()
                'GestioneOgetti.ScriviProprieta(_Tratta, "IDCircoscrizione", DDL_Circoscrizione.SelectedValue)
                GestioneOgetti.ScriviProprieta(_Tratta, "IDTipoStrada", DDL_TipoStrada.SelectedValue)
                GestioneOgetti.ScriviProprieta(_Tratta, "IDTratta", DDL_Tratta.SelectedValue)
            Case "DDL_TipoStrada".ToLower
                DDL_Tratta.SelectedIndex = -1
                If DDL_TipoStrada.SelectedValue = "" Then
                    DDL_Tratta.Items.Clear()
                Else
                    '   GestioneOgetti.ScriviProprieta(_Tratta, "IDTipoStrada", DDL_TipoStrada.SelectedValue)
                    StrumentiControllo.RiempiListe(DDL_Tratta.Items, ZonaController.GetTratte(_Tratta.IdComune, _Tratta.IdCircoscrizione, _Tratta.IDTipoStrada, Nothing, Nothing, Nothing, Nothing, Nothing).ToArray, "IDTratta", "Tratta", True, True)
                End If
                GestioneOgetti.ScriviProprieta(_Tratta, "IDTratta", DDL_Tratta.SelectedValue)
            Case "DDL_Tratta".ToLower
                If DDL_Tratta.SelectedIndex <> -1 Then



                    '  GestioneOgetti.ScriviProprieta(_Tratta, "IDTratta", DDL_Tratta.SelectedValue)
                    GestioneOgetti.ScriviProprieta(_Tratta, "Tratta", DDL_Tratta.SelectedItem.Text)

                    Dim f As List(Of Fornitore) = FornitoreController.GetFornitori(_Tratta.IdTratta.Value, Nothing, "CLO")

                    If Not f.Contains(Fornitore) Then
                        Dim _Fornitore As New Fornitore
                        _Fornitore = FornitoreController.getOggetto(Fornitore.ID)
                        f.Add(_Fornitore)
                    End If

                    For Each fo As Fornitore In f
                        fo.Zone.Add(ZonaController.GetTratta(_Tratta.IdTratta, fo.ID))
                    Next
                    _Tratta.Fornitori = f

                    ValoreDB = _Tratta
                   
                End If
            Case "TXT_OrdineClo".ToLower

                Dim Rp As Repeater = DirectCast(StrumentiControllo.GetParent(sender, GetType(Repeater)), Repeater)
                Dim RepItem As RepeaterItem = DirectCast(StrumentiControllo.GetParent(sender, GetType(RepeaterItem)), RepeaterItem)
                Dim TXT_OrdineClo As GeTextBox = CType(RepItem.FindControl("TXT_OrdineClo"), GeTextBox)
                Dim fo As Fornitore = _Tratta.Fornitori(RepItem.ItemIndex)
                Dim _Zona As Zona = fo.Zone.Find(Function(a) a.IdTratta = _Tratta.IdTratta)
                GestioneOgetti.ScriviProprieta(_Zona, "Ordine", TXT_OrdineClo.Text)
                For Each _Forni As Fornitore In _Tratta.Fornitori
                    If _Forni.ID <> fo.ID Then
                        Dim _Tra As Zona = _Forni.Zone.Find(Function(_T) _T.IdTratta = _Tratta.IdTratta)
                        If _Tra.Ordine >= _Zona.Ordine Then _Tra.Ordine = _Tra.Ordine + 1
                    End If
                Next
                ValoreDB = _Tratta
        End Select
        rp_Ordine.DataSource = _Tratta.Fornitori
        rp_Ordine.DataBind()
    End Sub


    Public Property CampoDB() As String Implements SAControl.IGeControllo.CampoDB
        Get
            Return Nothing
        End Get
        Set(ByVal value As String)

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
            Return Nothing
        End Get
        Set(ByVal value As Boolean)

        End Set
    End Property

    Public Property ValoreDB() As Object Implements SAControl.IGeControllo.ValoreDB
        Get
            Return LeggiDatiTemporanei(ViewState("IDViewStateTratta"))
        End Get
        Set(ByVal value As Object)
            ViewState("IDViewStateTratta") = SalvaDatiTemporanei(value)
        End Set
    End Property


    Public Property Fornitore() As Fornitore
        Get
            Return LeggiDatiTemporanei(ViewState("Fornitore"))
        End Get
        Set(ByVal value As Fornitore)
            ViewState("Fornitore") = SalvaDatiTemporanei(value)
        End Set
    End Property
    Public Property InInsert() As Boolean
        Get
            Return If(ViewState("InInsert") Is Nothing, False, True)
        End Get
        Set(ByVal value As Boolean)
            ViewState("InInsert") = value
        End Set
    End Property

    Private Sub rp_Ordine_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Ordine.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.EditItem, ListItemType.Item, ListItemType.AlternatingItem
                Dim _Tratta As Zona = ValoreDB

                Dim RepItem As RepeaterItem = DirectCast(e.Item, RepeaterItem)
                Dim TXT_OrdineClo As GeTextBox = CType(RepItem.FindControl("TXT_OrdineClo"), GeTextBox)
                Dim fo As Fornitore = _Tratta.Fornitori(RepItem.ItemIndex)
                If fo.Zone IsNot Nothing AndAlso fo.Zone.Count > 0 AndAlso fo.Zone(0).Ordine.HasValue Then TXT_OrdineClo.Text = fo.Zone(0).Ordine
        End Select
    End Sub
End Class