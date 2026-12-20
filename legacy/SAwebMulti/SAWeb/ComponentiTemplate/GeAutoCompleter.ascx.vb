Imports AjaxControlToolkit.AutoCompleteExtender
Imports SAControl

Namespace Componenti
    Public Class GeAutoCompleter
        Inherits System.Web.UI.UserControl
        Implements IGeControllo ', System.Web.UI.ICallbackEventHandler

        Public Delegate Sub ValoreSettatoHandler(ByVal sender As Object, ByVal Value As Object)
        Public Event ValoreSettato As ValoreSettatoHandler
        Public Delegate Sub ValoreNonSelezionatoHandler(ByVal sender As Object, ByVal Value As Object)
        Public Event ValoreNonSelezionato As ValoreNonSelezionatoHandler
        Public Property TabIndex() As Short
            Get
                Return txt_Label.TabIndex
            End Get
            Set(ByVal Value As Short)
                txt_Label.TabIndex = Value
            End Set
        End Property

        Public Property Columns() As Integer
            Get
                Return txt_Label.Columns
            End Get
            Set(ByVal Value As Integer)
                txt_Label.Columns = Value
            End Set
        End Property
        Public Property ServicePath() As String
            Get
                Return AutoCompleteExtender1.ServicePath
            End Get
            Set(ByVal Value As String)
                AutoCompleteExtender1.ServicePath = Value
            End Set
        End Property
        Public Property ServiceMethod() As String
            Get
                Return AutoCompleteExtender1.ServiceMethod
            End Get
            Set(ByVal Value As String)
                AutoCompleteExtender1.ServiceMethod = Value
            End Set
        End Property
        Public Property CompletionInterval() As String
            Get
                Return AutoCompleteExtender1.CompletionInterval
            End Get
            Set(ByVal Value As String)
                AutoCompleteExtender1.CompletionInterval = Value
            End Set
        End Property
        Public Property MinimumPrefixLength() As String
            Get
                Return AutoCompleteExtender1.MinimumPrefixLength
            End Get
            Set(ByVal Value As String)
                AutoCompleteExtender1.MinimumPrefixLength = Value
            End Set
        End Property
        Public Property EnableCaching() As String
            Get
                Return AutoCompleteExtender1.EnableCaching
            End Get
            Set(ByVal Value As String)
                AutoCompleteExtender1.EnableCaching = Value
            End Set
        End Property
        Public Property CompletionSetCount() As String
            Get
                Return AutoCompleteExtender1.CompletionSetCount
            End Get
            Set(ByVal Value As String)
                AutoCompleteExtender1.CompletionSetCount = Value
            End Set
        End Property
        Public Property ContextKey() As String
            Get

                Return ViewState("ContextKey")
            End Get
            Set(ByVal Value As String)
                ViewState("ContextKey") = Value
                AutoCompleteExtender1.ContextKey = ViewState("ContextKey")
            End Set
        End Property


        Public Property Text() As String
            Get
                Return txt_Label.Text
            End Get
            Set(ByVal Value As String)
                txt_Label.Text = Value
            End Set
        End Property
        Public Property SelezioneObbligatoria() As Boolean
            Get
                Return ViewState("SelezioneObbligatoria")
            End Get
            Set(ByVal value As Boolean)
                ViewState("SelezioneObbligatoria") = value
            End Set
        End Property
        'Public Overrides ReadOnly Property ClientID As String
        '    Get
        '        Return hdf_Value.ClientID
        '    End Get
        'End Property

        Public ReadOnly Property ClientIDText As String
            Get
                Return txt_Label.ClientID
            End Get
        End Property
        Public Property EseguiPostBack() As Boolean
            Get
                If ViewState("EseguiPostBack") Is Nothing Then ViewState("EseguiPostBack") = True
                Return ViewState("EseguiPostBack")
            End Get
            Set(ByVal value As Boolean)
                ViewState("EseguiPostBack") = value
            End Set
        End Property
        Public Overrides Property Visible As Boolean
            Get
                Return MyBase.Visible
            End Get
            Set(ByVal value As Boolean)
                ' txt_Label.Attributes.Add("style", "display:none;")
                txt_Label.Enabled = value
                AutoCompleteExtender1.Enabled = value
                AutoComplete_Validator.Enabled = value
                MyBase.Visible = value
            End Set
        End Property





#Region "Interfaccia"
        Private _CampoDB As String
        Private _SolaLettura As Boolean = False
        Private _Obbligatorio As Boolean = False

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
                Return _Obbligatorio
            End Get
            Set(ByVal value As Boolean)
                _Obbligatorio = value
            End Set
        End Property

        Public Property SolaLettura() As Boolean Implements SAControl.IGeControllo.SolaLettura
            Get
                Return txt_Label.SolaLettura
            End Get
            Set(ByVal value As Boolean)
                txt_Label.SolaLettura = value
            End Set
        End Property
        Public Property ValoreDB() As Object Implements SAControl.IGeControllo.ValoreDB
            Get
                Return hdf_Value.ValoreDB
            End Get
            Set(ByVal value As Object)
                hdf_Value.ValoreDB = value
                If String.IsNullOrWhiteSpace(value) Then Me.Text = ""
            End Set
        End Property

        Protected catalog As ListDictionary
        Protected returnValue As String
        'Public Function GetCallbackResult() As String Implements System.Web.UI.ICallbackEventHandler.GetCallbackResult
        '    Return returnValue
        'End Function

        'Public Sub RaiseCallbackEvent(ByVal eventArgument As String) Implements System.Web.UI.ICallbackEventHandler.RaiseCallbackEvent
        '    If Not String.IsNullOrEmpty(eventArgument) Then
        '        hdf_Value.ValoreDB = eventArgument
        '        returnValue = eventArgument
        '        ' RaiseEvent ValoreSettato(Me, returnValue)
        '    End If

        'End Sub

#End Region

        Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
            '  AutoCompleteExtender1.OnClientItemSelected = "SelezionaElementoCompleter"
        End Sub

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Me.Visible Then
                If Not EseguiPostBack Then txt_Label.AutoPostBack = True

                Dim callbackScript As String = ""
                callbackScript &= "function ReceiveServerData(eventArgs) {  var args=eventArgs.split('||'); $get(args[0]).value=args[1]; " & _
                   "} ;"
                If Not Page.ClientScript.IsStartupScriptRegistered("ReceiveServerData") Then
                    ScriptManager.RegisterStartupScript(Me.Page, Me.Page.GetType(), _
                        "ReceiveServerData", callbackScript, True)
                End If


                Dim cbReference2 As String


                cbReference2 = " ReceiveServerData(ele+'_hdf_Value||'+eventArgs.get_value());"
                callbackScript = "function SetItemCompleter(source, eventArgs) {"
                callbackScript &= "var ele=source.get_element().id.replace('_txt_Label',''); "
                callbackScript &= "var ele1=source.get_element().name.replace('$txt_Label','');"
                callbackScript &= cbReference2 & ";source.get_element().blur();"
                If EseguiPostBack Then callbackScript &= " __doPostBack('" & btnStkNumSelectedTrigger.ClientID & "', 'Click');"
                callbackScript &= " } ;"
                If Not Page.ClientScript.IsStartupScriptRegistered("SetItemCompleter") Then
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), _
                    "SetItemCompleter", callbackScript, True)
                End If


                cbReference2 = " ReceiveServerData(ele+'_hdf_Value||');"
                callbackScript &= "function CancellaSelezione(me,e) {if(e!=9){"
                callbackScript &= " var ele=me.id.replace('_txt_Label',''); "
                callbackScript &= " var ele1=me.name.replace('$txt_Label','');"
                callbackScript &= cbReference2 & " ;}} ;"

                If Not Page.ClientScript.IsStartupScriptRegistered("CancellaSelezione") Then
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), _
                        "CancellaSelezione", callbackScript, True)
                End If
                txt_Label.Attributes.Add("onkeydown ", "CancellaSelezione(this,event.keyCode)")
            End If
        End Sub


        Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
            txt_Label.SolaLettura = Me.SolaLettura
        End Sub

        Private Sub AutoComplete_Validator_ServerValidate(ByVal source As Object, ByVal args As System.Web.UI.WebControls.ServerValidateEventArgs) Handles AutoComplete_Validator.ServerValidate
            args.IsValid = False

            If (Not Obbligatorio And hdf_Value.Value = "" And txt_Label.Text <> "") Or _
                (Not SelezioneObbligatoria And txt_Label.Text <> "") Or _
                (hdf_Value.Value <> "" And txt_Label.Text <> "") Then
                args.IsValid = True
            Else
                If SelezioneObbligatoria Then
                    AutoComplete_Validator.ErrorMessage = "Selezione Obbligatoria"
                Else
                    AutoComplete_Validator.ErrorMessage = "Obbligatorio"
                End If
            End If




        End Sub

        Private Sub txt_Label_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Label.TextChanged
            If Not String.IsNullOrEmpty(hdf_Value.ValoreDB) Then
                RaiseEvent ValoreSettato(Me, hdf_Value.ValoreDB)
            Else
                RaiseEvent ValoreNonSelezionato(Me, txt_Label.ValoreDB)
            End If
        End Sub


     
    End Class

End Namespace