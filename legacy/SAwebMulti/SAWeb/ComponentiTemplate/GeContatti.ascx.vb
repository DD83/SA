Imports SAApplication
Imports SAApplication.Utility
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAControl.Controlli
Imports SAControl
Imports SAApplication.Eccezioni
Imports SAApplication.DataUtility.Serializzazione

Namespace Componenti


    <ToolboxData("<{0}:GeContatti runat=server></{0}:GeContatti>")> _
    Partial Public Class GeContatti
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

                Return Me.ListaContatti
            End Get
            Set(ByVal value As Object)
                Me.ListaContatti = value
            End Set
        End Property


#End Region
        Public Property IDpersona() As Integer?
            Get
                Dim _IdPersona As Integer?
                If Not _IdPersona.HasValue Then _IdPersona = ViewState("IDpersona")
                Return _IdPersona
            End Get
            Set(ByVal Value As Integer?)
                ViewState("IDpersona") = Value
            End Set
        End Property

        Public Property ListaContatti() As List(Of Contatto)
            Get
                Return LeggiDatiTemporanei(ViewState("IdListaContatti"))
            End Get
            Set(ByVal value As List(Of Contatto))
                ViewState("IdListaContatti") = SalvaDatiTemporanei(value)
            End Set
        End Property


        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If ViewState("IdListaContatti") Is Nothing Then ViewState("IdListaContatti") = SalvaDatiTemporanei(New List(Of Contatto))
            If Not IsPostBack Then
                CaricaContatti()
                BindaContatti()
            End If
        End Sub
        Public Sub Leggi()
            CaricaContatti()
            BindaContatti()
        End Sub

        Private Sub CaricaContatti()
            If ViewState("IdListaContatti") Is Nothing Then
                Dim _ContattiPresenti As List(Of Contatto) = ContattoController.GetListaContatti(IDpersona)
                ViewState("IdListaContatti") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_ContattiPresenti)
            End If
        End Sub
        Public Sub BindaContatti()
            rp_Contatti.DataSource = Me.ListaContatti
            rp_Contatti.DataBind()
            If Me.ListaContatti Is Nothing Then Me.ListaContatti = New List(Of Contatto)
            ltr_messaggio.Visible = Me.ListaContatti.Count = 0
        End Sub


        Protected Sub ModificaContatto(ByVal sender As Object, ByVal e As EventArgs)
            Dim _control As IGeControllo = CType(sender, IGeControllo)
            Dim ListaContatti As List(Of Contatto) = Me.ListaContatti

            Dim RepItem As RepeaterItem = DirectCast(DirectCast(sender, Control).Parent, RepeaterItem)
            Dim _RowIndex As Integer = RepItem.ItemIndex

            Dim _Contatto As Contatto = ListaContatti(_RowIndex)

            GestioneOgetti.ScriviProprieta(ListaContatti(_RowIndex), _control.CampoDB, _control.ValoreDB)
            Me.ListaContatti = ListaContatti

            If _Contatto.TipoContatto IsNot Nothing AndAlso _Contatto.TipoContatto.ID IsNot Nothing Then
                Dim ListaLavoro As New List(Of Contatto)
                ListaLavoro = (From Conn As Contatto In ListaContatti _
                               Where Conn IsNot _Contatto _
                              And Conn.TipoContatto.ID = _Contatto.TipoContatto.ID _
                               ).ToList

                If _Contatto.Predefinito Then
                    For Each c As Contatto In ListaLavoro
                        c.Predefinito = False
                    Next
                ElseIf (From Conn As Contatto In ListaContatti _
                    Where Conn IsNot _Contatto _
                    And Conn.TipoContatto.ID = _Contatto.TipoContatto.ID _
                    And Conn.Predefinito = True _
                    ).ToList.Count = 0 Then
                    _Contatto.Predefinito = True
                End If
                GestioneOgetti.ScriviProprieta(ListaContatti(_RowIndex), "Predefinito", _Contatto.Predefinito)

            End If
            Me.ListaContatti = ListaContatti

            BindaContatti()

        End Sub

        Private Sub rp_Contatti_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles rp_Contatti.ItemCommand
            Select Case e.CommandName
                Case "Elimina"
                    Dim ListaContatti As List(Of Contatto) = SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("IdListaContatti"))
                    Dim _RowIndex As Integer = e.Item.ItemIndex
                    Dim _Contatto As Contatto = ListaContatti(_RowIndex)

                    If _Contatto.TipoContatto IsNot Nothing AndAlso _Contatto.TipoContatto.ID IsNot Nothing Then

                        Dim ListaLavoro As New List(Of Contatto)
                        ListaLavoro = (From Conn As Contatto In ListaContatti _
                                       Where Conn IsNot _Contatto _
                                       And Conn.TipoContatto.ID = _Contatto.TipoContatto.ID _
                                       And Conn.Predefinito = False _
                                       ).ToList

                        If ListaLavoro.Count > 0 AndAlso _Contatto.Predefinito Then
                            ListaLavoro.First.Predefinito = True
                        End If

                    End If

                    GestioneOgetti.ScriviProprieta(ListaContatti(_RowIndex), "Predefinito", _Contatto.Predefinito)



                    If _Contatto.ID Is Nothing Then
                        ListaContatti.RemoveAt(_RowIndex)
                    Else
                        _Contatto.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    End If

                    ViewState("IdListaContatti") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(ListaContatti)

                    BindaContatti()
            End Select
        End Sub

        Private Sub rp_Contatti_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_Contatti.ItemDataBound
            Select Case e.Item.ItemType
                Case ListItemType.AlternatingItem, ListItemType.Item
                    Dim _Contatto As Contatto = DirectCast(e.Item.DataItem, Contatto)
                    If _Contatto.Cancellato Then
                        e.Item.Visible = False
                    Else
                        Dim _ddlTipoContatto As GeDropDownList = DirectCast(e.Item.FindControl("ddl_TipoContatto"), GeDropDownList)
                        StrumentiControllo.RiempiListe(_ddlTipoContatto.Items, TipoGenericoController.GetTipiContatti().ToArray, "ID", "DescrizioneTipo", True, True)
                        If _Contatto.TipoContatto IsNot Nothing AndAlso _Contatto.TipoContatto.ID.HasValue Then
                            _ddlTipoContatto.SelectedValue = _Contatto.TipoContatto.ID
                        End If
                    End If
            End Select
        End Sub


        Private Sub cmd_AggiungiContatto_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_AggiungiContatto.Click

            Dim _ListaContatti As List(Of Contatto) = Me.ListaContatti
            Dim _Contatto As New Contatto
            _ListaContatti.Add(_Contatto)
            ViewState("IdListaContatti") = SalvaDatiTemporanei(_ListaContatti)
            BindaContatti()

        End Sub

    End Class
End Namespace