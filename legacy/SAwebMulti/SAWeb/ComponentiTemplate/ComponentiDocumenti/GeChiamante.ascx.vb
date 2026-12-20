Imports SAControl
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAWeb.Componenti
Imports SAControl.Controlli

Public Class GeChiamante
    Inherits System.Web.UI.UserControl
    Implements IGeControllo

    Public Property IDUtente() As Integer?
        Get
            Return ViewState("IDUtente")
        End Get
        Set(ByVal Value As Integer?)

            ViewState("IDUtente") = Value
        End Set
    End Property
    Public Property IDCommittente() As Integer?
        Get
            Return ViewState("IDCommittente")
        End Get
        Set(ByVal Value As Integer?)

            ViewState("IDCommittente") = Value
        End Set
    End Property

    Private Property IDComune() As Integer?
        Get
            Return ViewState("IDComune")
        End Get
        Set(ByVal Value As Integer?)

            ViewState("IDComune") = Value
        End Set
    End Property

    Public Property NoteVisibili() As Boolean
        Get
            If ViewState("NoteVisibili") Is Nothing Then ViewState("NoteVisibili") = True
            Return ViewState("NoteVisibili")
        End Get
        Set(ByVal Value As Boolean)

            ViewState("NoteVisibili") = Value
        End Set
    End Property
    

    Public Property Chiamante() As Chiamante
        Get
            If ViewState("Chiamante") Is Nothing Then ViewState("Chiamante") = SalvaDatiTemporanei(New Chiamante)
            Return LeggiDatiTemporanei(ViewState("Chiamante"))
        End Get
        Set(ByVal Value As Chiamante)
            If ViewState("Chiamante") Is Nothing Then
                If Value Is Nothing Then Value = New Chiamante

            Else
                If Value.TipoChiamante IsNot Nothing AndAlso Value.TipoChiamante.ID.HasValue AndAlso String.IsNullOrEmpty(Value.TipoChiamante.Codice) Then
                    Value.TipoChiamante = TipoGenericoController.GetOggetto(Value.TipoChiamante.ID.Value, TipoGenerico.TipiGenerici.TipoChiamante)
                End If


            End If
            ViewState("Chiamante") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Private Sub NascondiRighe()
        tr_assicurazione.Visible = False
        tr_cittadino.Visible = False
        tr_corpo.Visible = False
        tr_Scatola.Visible = False
    End Sub
    Public Sub Bind()
        NascondiRighe()
        If Me.Chiamante.TipoChiamante.ID.HasValue Then
            If ddl_tipochiamante.Items.Count = 0 Then _
            StrumentiControllo.RiempiListe(ddl_tipochiamante.Items, TipoGenericoController.GeListaTipiChiamanti().ToArray, "ID", "DescrizioneTipo", False)
            ddl_tipochiamante.ValoreDB = Me.Chiamante.TipoChiamante.ID
            Select Case Chiamante.TipoChiamante.Codice.ToUpper
                Case "1".ToUpper, "5".ToUpper, "6".ToUpper, "8".ToUpper, "7".ToUpper, "9".ToUpper
                    tr_corpo.Visible = True
                    If Me.Chiamante.Zona.IdComune.HasValue Then
                        AUT_Comune.ValoreDB = Me.Chiamante.Zona.IdComune
                        AUT_Comune.Text = Me.Chiamante.Zona.Comune
                    ElseIf IDComune.HasValue Then
                        Dim _Chiamante As Chiamante = Me.Chiamante
                        Dim _Comune As Zona = ZonaController.GetComune(IDComune)
                        _Chiamante.Zona = _Comune
                        AUT_Comune.ValoreDB = IDComune
                        AUT_Comune.Text = _Comune.Comune
                        Me.Chiamante = _Chiamante
                    End If
                    If Not String.IsNullOrEmpty(AUT_Comune.ValoreDB) Then
                        Dim _Lista As List(Of TipoGenerico) = TipoGenericoController.GetTipiFornitori(Me.Chiamante.Zona.IdComune)
                        Select Case Chiamante.TipoChiamante.Codice.ToUpper
                            Case "1".ToUpper, "8".ToUpper
                                StrumentiControllo.RiempiListe(ddl_TipoFornitore.Items, _Lista.FindAll(Function(TF) TF.Codice = "PC" OrElse TF.Codice = "PS" OrElse
                                                                                                           TF.Codice = "PP" OrElse TF.Codice = "PM" OrElse TF.Codice = "VVFF" OrElse
                                                                                                           TF.Codice = "CFS" OrElse TF.Codice = "GF" OrElse TF.Codice = "CC" _
                                                                                                           OrElse TF.Codice = "AHBV" _
                                                                                                           OrElse TF.Codice = "ANBP" _
                                                                                                           OrElse TF.Codice = "ANPC").ToArray, "ID", "DescrizioneTipo", True, True)
                                AUT_Fornitore.ContextKey = AUT_Comune.ValoreDB & ",PC|PS|PP|PM|VVFF|CFS|GF|CC"
                            Case "5".ToUpper, "7".ToUpper
                                StrumentiControllo.RiempiListe(ddl_TipoFornitore.Items, _Lista.FindAll(Function(TF) TF.Codice = "CLO" OrElse TF.Codice = "Fe" OrElse TF.Codice = "Com" OrElse TF.Codice = "Ref").ToArray, "ID", "DescrizioneTipo", True, True)
                                AUT_Fornitore.ContextKey = AUT_Comune.ValoreDB & ",CLO|Fe|Com|Ref"
                            Case "6".ToUpper, "9".ToUpper
                                StrumentiControllo.RiempiListe(ddl_TipoFornitore.Items, _Lista.FindAll(Function(TF) TF.Codice = "118" OrElse TF.Codice = "Enti" OrElse TF.Codice = "EntConv").ToArray, "ID", "DescrizioneTipo", True, True)
                                AUT_Fornitore.ContextKey = AUT_Comune.ValoreDB & ",118|Enti|EntConv"
                        End Select

                    End If
                    If Me.Chiamante.Persona.ID.HasValue Then
                        Dim _Fornitore As Fornitore = FornitoreController.getOggettoDaUtente(Me.Chiamante.Persona.ID)
                        If _Fornitore.TipoFornitore.ID.HasValue Then
                            ddl_TipoFornitore.ValoreDB = _Fornitore.TipoFornitore.ID
                            AUT_Fornitore.ContextKey = AUT_Comune.ValoreDB & "," & ddl_TipoFornitore.ValoreDB
                        End If
                        AUT_Fornitore.ValoreDB = _Fornitore.ID
                        AUT_Fornitore.Text = _Fornitore.Persona.Denominazione
                        img_contatti.Visible = True And (Me.NoteVisibili) And Not Me.SolaLettura
                        img_NoteSalaOperativa.Visible = Not String.IsNullOrEmpty(_Fornitore.NoteSalaOperativa) And (Me.NoteVisibili) And Not Me.SolaLettura
                        ltr_NoteSalaOperativa.Visible = (Me.NoteVisibili) And Not Me.SolaLettura
                        ltr_NoteSalaOperativa.Text = _Fornitore.NoteSalaOperativa
                        hm_contatti.DynamicContextKey = _Fornitore.ID
                        'Else
                        '    AUT_Fornitore.ValoreDB = ""
                        '    AUT_Fornitore.Text = ""
                        '    hm_contatti.DynamicContextKey = -1
                    End If

                Case "4".ToUpper, "11".ToUpper
                    tr_cittadino.Visible = True
                    txt_Cognome.ValoreDB = Chiamante.Persona.Cognome
                    txt_telefono.ValoreDB = Chiamante.Telefono
                Case "10".ToUpper
                    tr_assicurazione.Visible = True
                    StrumentiControllo.RiempiListe(ddl_Assicurazione.Items, AssicurazioneController.GetAssicurazioni("Ass").ToArray, "Persona.ID", "Persona.Denominazione", True)
                    If Chiamante.Persona.ID.HasValue Then _
                        ddl_Assicurazione.ValoreDB = Chiamante.Persona.ID
                Case "3".ToUpper
                    tr_Scatola.Visible = True
                    StrumentiControllo.RiempiListe(ddl_scatolanera.Items, FornitoreController.GetFornitori("SCNERA").ToArray, "Persona.ID", "Persona.Denominazione", True)
                    If Chiamante.Persona.ID.HasValue Then _
                           ddl_scatolanera.ValoreDB = Chiamante.Persona.ID
                    txt_ScatolaNera.ValoreDB = Me.Chiamante.Persona.Cognome
            End Select
        Else
            NascondiRighe()
        End If

    End Sub

    Private Sub Salva()
        Dim _Chiamante As Chiamante = Me.Chiamante
        NascondiRighe()
        If Chiamante.TipoChiamante.ID.HasValue Then
            'ddl_tipochiamante.ValoreDB = Chiamante.TipoChiamante.ID
            'GestioneOgetti.ScriviProprieta(_Chiamante, "TipoChiamante.ID", ddl_tipochiamante.ValoreDB)
            Select Case Chiamante.TipoChiamante.Codice.ToUpper
                Case "1".ToUpper, "5".ToUpper, "6".ToUpper, "8".ToUpper, "7".ToUpper, "9".ToUpper
                    If Not String.IsNullOrEmpty(AUT_Fornitore.ValoreDB) Then
                        Dim _Fornitore As Fornitore = FornitoreController.getOggetto(Integer.Parse(AUT_Fornitore.ValoreDB))
                        GestioneOgetti.ScriviProprieta(_Chiamante, "Persona.ID", _Fornitore.Persona.ID)
                        GestioneOgetti.ScriviProprieta(_Chiamante, "Persona.Cognome", _Fornitore.Persona.Denominazione)
                    End If
                    GestioneOgetti.ScriviProprieta(_Chiamante, "Zona.Comune", AUT_Comune.Text)
                    GestioneOgetti.ScriviProprieta(_Chiamante, "Zona.IDComune", AUT_Comune.ValoreDB)
                Case "4".ToUpper, "11".ToUpper
                    GestioneOgetti.ScriviProprieta(_Chiamante, "Persona.Cognome", txt_Cognome.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Chiamante, "Telefono", txt_telefono.ValoreDB)
                Case "10".ToUpper
                    GestioneOgetti.ScriviProprieta(_Chiamante, "Persona.ID", ddl_Assicurazione.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Chiamante, "Persona.Cognome", ddl_Assicurazione.SelectedItem.Text)
                Case "3".ToUpper
                    GestioneOgetti.ScriviProprieta(_Chiamante, "Persona.ID", ddl_scatolanera.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Chiamante, "Persona.Cognome", txt_ScatolaNera.ValoreDB)
            End Select
        End If

        Me.Chiamante = _Chiamante
    End Sub

    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        Dim Dm As New SAApplication.DataManager()
        Try
            Dim _aut As GeAutoCompleter = DirectCast(sender, GeAutoCompleter)
            Select Case _aut.ID.ToLower
                Case "AUT_Comune".ToLower
                    StrumentiControllo.RiempiListe(ddl_TipoFornitore.Items, TipoGenericoController.GetTipiFornitori(If(_aut.ValoreDB = "", Nothing, Integer.Parse(_aut.ValoreDB))).ToArray, "ID", "DescrizioneTipo", True, True)
                    _AUT_Fornitore.Text = ""
                    _AUT_Fornitore.ValoreDB = ""
                    If IsNumeric(_aut.ValoreDB) Then IDComune = Integer.Parse(_aut.ValoreDB)
                    Dim _Lista As List(Of TipoGenerico) = TipoGenericoController.GetTipiFornitori(IDComune)
                    Select Case Chiamante.TipoChiamante.Codice.ToUpper
                        Case "1".ToUpper, "8".ToUpper
                            StrumentiControllo.RiempiListe(ddl_TipoFornitore.Items, _Lista.FindAll(Function(TF) TF.Codice = "PC" OrElse TF.Codice = "PS" OrElse _
                                                                                                       TF.Codice = "PP" OrElse TF.Codice = "PM" OrElse TF.Codice = "VVFF" OrElse _
                                                                                                       TF.Codice = "CFS" OrElse TF.Codice = "GF" OrElse TF.Codice = "CC").ToArray, "ID", "DescrizioneTipo", True, True)
                            AUT_Fornitore.ContextKey = AUT_Comune.ValoreDB & ",PC|PS|PP|PM|VVFF|CFS|GF|CC"
                        Case "5".ToUpper, "7".ToUpper
                            StrumentiControllo.RiempiListe(ddl_TipoFornitore.Items, _Lista.FindAll(Function(TF) TF.Codice = "CLO" OrElse TF.Codice = "Fe" OrElse TF.Codice = "Com" OrElse TF.Codice = "Ref").ToArray, "ID", "DescrizioneTipo", True, True)
                            AUT_Fornitore.ContextKey = AUT_Comune.ValoreDB & ",CLO|Fe|Com|Ref"
                        Case "6".ToUpper, "9".ToUpper
                            StrumentiControllo.RiempiListe(ddl_TipoFornitore.Items, _Lista.FindAll(Function(TF) TF.Codice = "118" OrElse TF.Codice = "Enti" OrElse TF.Codice = "EntConv").ToArray, "ID", "DescrizioneTipo", True, True)
                            AUT_Fornitore.ContextKey = AUT_Comune.ValoreDB & ",118|Enti|EntConv"
                    End Select
                    AUT_Fornitore.ContextKey = AUT_Comune.ValoreDB & "," & ddl_TipoFornitore.ValoreDB
                    img_Contatti.Visible = False
                    img_NoteSalaOperativa.Visible = False
                Case "AUT_Fornitore".ToLower
                    Dim _NuovoFornitore As Fornitore = FornitoreController.getOggetto(Integer.Parse(_aut.ValoreDB))
                    hm_contatti.DynamicContextKey = _NuovoFornitore.ID.ToString
                    img_contatti.Visible = True
                    ltr_NoteSalaOperativa.Text = _NuovoFornitore.NoteSalaOperativa
                    img_NoteSalaOperativa.Visible = Not String.IsNullOrEmpty(_NuovoFornitore.NoteSalaOperativa)
            End Select
        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try
    End Sub
    Public Sub CambiaComune(ByVal IDComune As Integer?)
        If Not Me.Chiamante.Zona.IdComune.HasValue OrElse Me.Chiamante.Zona.IdComune <> If(IDComune, -1) Then
            Dim Boo As Boolean = False
            If ddl_tipochiamante.SelectedIndex > -1 Then
                Dim tipoChiam As TipoGenerico = TipoGenericoController.GetOggetto(Integer.Parse(ddl_tipochiamante.SelectedItem.Value), TipoGenerico.TipiGenerici.TipoChiamante)
                Select Case tipoChiam.Codice.ToUpper
                    Case "1".ToUpper, "5".ToUpper, "6".ToUpper, "8".ToUpper, "7".ToUpper, "9".ToUpper
                        If Not String.IsNullOrEmpty(AUT_Fornitore.ValoreDB) Then Boo = True
                    Case "4".ToUpper, "11".ToUpper
                        If Not String.IsNullOrEmpty(txt_Cognome.ValoreDB) Then Boo = True
                    Case "10".ToUpper
                        If ddl_Assicurazione.SelectedIndex > 0 Then Boo = True
                    Case "3".ToUpper
                        If Not String.IsNullOrEmpty(txt_ScatolaNera.ValoreDB) Then Boo = True
                End Select
            End If
            If Not Boo Then
                Me.IDComune = IDComune
                Dim _Chiamante As New Chiamante
                _Chiamante.Zona = ZonaController.GetComune(IDComune)
                If tr_corpo.Visible Then
                    AUT_Comune.ValoreDB = _Chiamante.Zona.IdComune
                    AUT_Comune.Text = _Chiamante.Zona.Comune
                End If
                If ddl_tipochiamante.Items.Count > 0 Then
                    ddl_tipochiamante.Items.FindByValue("1").Selected = True
                    _Chiamante.TipoChiamante = TipoGenericoController.GetOggetto(Integer.Parse(ddl_tipochiamante.ValoreDB), TipoGenerico.TipiGenerici.TipoChiamante)
                End If
                Me.Chiamante = _Chiamante
                Bind()
            End If
        End If
    End Sub

    Protected Sub CambioFornitore(ByVal sender As Object, ByVal e As EventArgs)
        _AUT_Fornitore.Text = ""
        _AUT_Fornitore.ValoreDB = ""
        _AUT_Fornitore.ContextKey = _AUT_Comune.ValoreDB & "," & ddl_TipoFornitore.ValoreDB
        img_contatti.Visible = False
        img_NoteSalaOperativa.Visible = False
    End Sub







#Region "Ereditati"



    Public Property CampoDB As String Implements SAControl.IGeControllo.CampoDB
        Get
            Return Nothing
        End Get
        Set(ByVal value As String)

        End Set
    End Property

    Public Property Obbligatorio As Boolean Implements SAControl.IGeControllo.Obbligatorio
        Get
            Return Nothing
        End Get
        Set(ByVal value As Boolean)

        End Set
    End Property

    Public Property SolaLettura As Boolean Implements SAControl.IGeControllo.SolaLettura
        Get
            Return ViewState("SolaLettura")
        End Get
        Set(ByVal value As Boolean)
            ViewState("SolaLettura") = value
        End Set
    End Property

    Public Property ValoreDB As Object Implements SAControl.IGeControllo.ValoreDB
        Get
            Salva()
            Return Me.Chiamante
        End Get
        Set(ByVal value As Object)
            Me.Chiamante = value
            Bind()
        End Set
    End Property
#End Region

    Private Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Not Me.Chiamante.ID.HasValue Then
                StrumentiControllo.RiempiListe(ddl_tipochiamante.Items, TipoGenericoController.GeListaTipiChiamanti().ToArray, "ID", "DescrizioneTipo", False)
                ddl_tipochiamante.Items.FindByValue("1").Selected = True
                ddl_tipochiamante_SelectedIndexChanged(ddl_tipochiamante, Nothing)
            End If
        End If
    End Sub

    Private Sub ddl_tipochiamante_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddl_tipochiamante.SelectedIndexChanged
        
        Dim _Chiamante As New Chiamante
        If Me.IDComune.HasValue Then
            _Chiamante.Zona = ZonaController.GetComune(Me.IDComune)
        End If
        _Chiamante.TipoChiamante = TipoGenericoController.GetOggetto(Integer.Parse(ddl_tipochiamante.ValoreDB), TipoGenerico.TipiGenerici.TipoChiamante)
        Me.Chiamante = _Chiamante
        CambioFornitore(Nothing, Nothing)
        Bind()
    End Sub
End Class