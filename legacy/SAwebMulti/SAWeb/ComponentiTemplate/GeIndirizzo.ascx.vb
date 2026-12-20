Imports SAApplication
Imports SAApplication.Oggetti.Supporto
Imports SAControl.Controlli
Imports SAControl
Imports SAApplication.Utility
Imports SAApplication.Controller.Supporto
Imports SAApplication.DataUtility.Serializzazione

Namespace Componenti


    <ToolboxData("<{0}:GeIndirizzo runat=server></{0}:GeIndirizzo>")> _
    Partial Public Class GeIndirizzo
        Inherits System.Web.UI.UserControl
        Implements SAControl.IGeControllo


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

                Return Me.Indirizzo
            End Get
            Set(ByVal value As Object)
                Me.Indirizzo = value
                Leggi()
            End Set
        End Property

#End Region

        Dim NomeFunzione As String = ""

        Public Overrides Sub DataBind()
            MyBase.DataBind()
            Leggi()
            Me.DataBindChildren()
        End Sub
        Public Property Titolo() As String
            Get
                Return ViewState("Titolo")
            End Get
            Set(ByVal Value As String)
                ViewState("Titolo") = Value
            End Set
        End Property

        Public Property Indirizzo() As Indirizzo
            Get
                Return LeggiDatiTemporanei(ViewState("Indirizzo"))
            End Get
            Set(ByVal Value As Indirizzo)

                ViewState("Indirizzo") = SalvaDatiTemporanei(Value)
            End Set

        End Property


        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

            'If ViewState("Indirizzo") Is Nothing Then ViewState("Indirizzo") = SalvaDatiTemporanei(Indirizzo)
            If ViewState("Indirizzo") Is Nothing Then Indirizzo = New Indirizzo
            If ViewState("Titolo") Is Nothing Then ViewState("Titolo") = "Dati Indirizzo"
            'System.Threading.Thread.CurrentThread.Sleep(3000)
            If Not IsPostBack Then

                Leggi()
            End If

        End Sub

        Private Sub Leggi()
            Dim _Indirizzo As Indirizzo = Me.Indirizzo
            If _Indirizzo IsNot Nothing Then

                With _Indirizzo
                    txt_Indirizzo.Text = .Indirizzo
                    txt_Civico.Text = .Civico
                    txt_Cap.Text = .Cap
                    If Not .IDComune.HasValue AndAlso Not String.IsNullOrEmpty(AcComune.ValoreDB) Then .IDComune = AcComune.ValoreDB

                    If .IDComune.HasValue Then
                        Dim _Comune As Comune = ComuneController.GetComune(.IDComune)
                        _Indirizzo.Comune = _Comune.Comune
                        _Indirizzo.IDProvincia = _Comune.Provincia.ID
                        _Indirizzo.Provincia = _Comune.Provincia.Provincia
                        _Indirizzo.SiglaProvincia = _Comune.Provincia.SiglaProvincia
                        If String.IsNullOrEmpty(_Indirizzo.Cap) OrElse (Not String.IsNullOrEmpty(_Comune.Cap) AndAlso (_Indirizzo.Cap.Substring(0, 3) <> _Comune.Cap.Substring(0, 3))) Then
                            _Indirizzo.Cap = _Comune.Cap
                            _Indirizzo.CapComune = _Comune.Cap
                            txt_Cap.Text = _Comune.Cap
                        End If
                        AcComune.Text = _Comune.Comune
                        txt_ProvinciaSigla.Text = _Comune.Provincia.SiglaProvincia
                        txt_ProvinciaSigla.ToolTip = _Comune.Provincia.Provincia
                    Else
                        AcComune.Text = ""
                        txt_Cap.Text = ""
                        txt_ProvinciaSigla.Text = ""
                        txt_ProvinciaSigla.ToolTip = ""
                    End If


                End With
            Else
                _Indirizzo = New Indirizzo
            End If
            Me.Indirizzo = _Indirizzo
        End Sub

        Protected Sub ModificaIndirizzo(ByVal sender As Object, ByVal e As EventArgs)
            Dim _control As IGeControllo = CType(sender, IGeControllo)
            Dim _indirizzo As Indirizzo = Me.Indirizzo
            GestioneOgetti.ScriviProprieta(_indirizzo, _control.CampoDB, _control.ValoreDB)
            Me.Indirizzo = _indirizzo
        End Sub
        Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
            lbl_Titolo.Text = Me.Titolo
        End Sub
        'Protected Overrides Sub OnPreRender(ByVal e As System.EventArgs)
        '    'If Not Me.Page.ClientScript.IsClientScriptBlockRegistered("SelezionaElementoCompleter2") Then
        '    Dim js As New StringBuilder
        '    js.AppendLine("function SelezionaElementoCompleter2(source, eventArgs) {")
        '    js.AppendLine(" var hfield= $get(source.get_element().id + '_Hidden');")
        '    js.AppendLine(" hfield.value = eventArgs.get_value();")
        '    js.AppendLine("}")
        '    Page.ClientScript.RegisterClientScriptBlock(GetType(Page), "SelezionaElementoCompleter2", js.ToString, True)
        '    'End If

        '    MyBase.OnPreRender(e)
        'End Sub


       
        Private Sub AcComune_ValoreSettato(ByVal sender As Object, ByVal Value As Object) Handles AcComune.ValoreSettato
            If Me.Indirizzo.IDComune.ToString <> AcComune.ValoreDB Then
                Dim _indirizzo As Indirizzo = Me.Indirizzo
                If IsNumeric(AcComune.ValoreDB) Then
                    GestioneOgetti.ScriviProprieta(_indirizzo, "IdComune", AcComune.ValoreDB)

                Else
                    GestioneOgetti.ScriviProprieta(_indirizzo, "IdComune", Nothing)
                End If
                Me.Indirizzo = _indirizzo
                Leggi()
            End If
            If Not Me.Indirizzo.IDComune.HasValue Then AcComune.Text = ""

        End Sub
    End Class

End Namespace