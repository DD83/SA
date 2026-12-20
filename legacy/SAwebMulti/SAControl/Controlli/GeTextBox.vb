Imports System.Web
Imports System.Web.UI.WebControls
Imports System.Web.UI
Imports System.ComponentModel
Imports System.Drawing
Namespace Controlli

    Public Class GeTextBox
        Inherits TextBox
        Implements IGeControllo, IGeText

#Region "Proprietà Interfaccia IGeControllo"
        Dim _CampoDB As String = Nothing
        Dim _ValoreDB As Object = Nothing

        Public Property CampoDB() As String Implements IGeControllo.CampoDB
            Get
                Return Me._CampoDB
            End Get
            Set(ByVal value As String)
                Me._CampoDB = value
            End Set
        End Property

        Public Property Obbligatorio() As Boolean Implements IGeControllo.Obbligatorio
            Get
                Return ViewState("_Obbligatorio")
            End Get
            Set(ByVal value As Boolean)
                ViewState("_Obbligatorio") = value
            End Set
        End Property

        Public Property SolaLettura() As Boolean Implements IGeControllo.SolaLettura
            Get
                Return ViewState("_SolaLettura")
            End Get
            Set(ByVal value As Boolean)
                ViewState("_SolaLettura") = value
            End Set
        End Property

        Public Property ValoreDB() As Object Implements IGeControllo.ValoreDB
            Get

                Dim risultato As Object = Me.Text

                If Not String.IsNullOrEmpty(risultato) Then
                    Select Case Me.TipoCampo
                        Case Enumeratori.TipiCampi.Valuta
                            risultato = Me.Text.Replace("€", "").Trim
                            risultato = risultato.ToString.Replace(" "c, String.Empty)
                            risultato = risultato.ToString.Replace("."c, String.Empty)
                        Case Enumeratori.TipiCampi.Numerico
                            risultato = Me.Text
                            risultato = risultato.ToString.Replace(" "c, String.Empty)
                        Case Enumeratori.TipiCampi.DataBreve, Enumeratori.TipiCampi.DataEstesa
                            risultato = Me.Text
                        Case Enumeratori.TipiCampi.Protocollo
                            risultato = Me.Text.ToUpper
                    End Select
                Else
                    'Se è vuoto porto vuoto
                End If

                Return risultato
            End Get
            Set(ByVal value As Object)
                Me.Text = value
            End Set
        End Property


#End Region

#Region "Proprietà Interfaccia IGetext"
        Public Property Testo() As String Implements IGeText.Testo
            Get
                Return Me.Text
            End Get
            Set(ByVal value As String)
                Me.Text = value
            End Set
        End Property
#End Region



        Private _Minimo As String
        Private _Massimo As String
        Private _Autosize As Boolean = False
        Private _ImageUrl As String = String.Empty
        Private _ImageToolTip As String = String.Empty

        Private _TipoCampo As Enumeratori.TipiCampi
        Private VReq As RequiredFieldValidator
        Private VReg As RegularExpressionValidator
        Private VRan As RangeValidator
        Private Mee As AjaxControlToolkit.MaskedEditExtender
        Private MeV As AjaxControlToolkit.MaskedEditValidator
        Private Ftb As AjaxControlToolkit.FilteredTextBoxExtender
        Private DatePicker As GeDatePicker
        Private _Decimali As Integer = 2

        <Description("Decimali"), DefaultValue(2), Category("Appearance")> _
       Public Property Decimali() As Integer Implements IGeText.Decimali
            Get
                Return _Decimali
            End Get
            Set(ByVal value As Integer)
                Me._Decimali = value
            End Set
        End Property
        <Description("TipoCampo"), DefaultValue(Enumeratori.TipiCampi.Testuale), Category("Appearance")> _
       Public Property TipoCampo() As Enumeratori.TipiCampi Implements IGeText.TipoCampo
            Get
                Return Me._TipoCampo
            End Get
            Set(ByVal value As Enumeratori.TipiCampi)
                Me._TipoCampo = value
            End Set
        End Property
        Public Property ImageUrl() As String
            Get
                Return _ImageUrl
            End Get
            Set(ByVal value As String)
                _ImageUrl = value
            End Set
        End Property
        Public Property ImageToolTip() As String
            Get
                Return _ImageToolTip
            End Get
            Set(ByVal value As String)
                _ImageToolTip = value
            End Set
        End Property

        Public Property LarghezzaMinima() As Integer
            Get
                Return ViewState("LarghezzaMinima")
            End Get
            Private Set(ByVal value As Integer)
                ViewState("LarghezzaMinima") = value
            End Set
        End Property
        Public Property Minimo() As String
            Get
                Return _Minimo
            End Get
            Set(ByVal Value As String)
                _Minimo = Value
            End Set
        End Property
        Public Property Massimo() As String
            Get
                Return _Massimo
            End Get
            Set(ByVal Value As String)
                _Massimo = Value
            End Set
        End Property
        Public Property AutoSize() As Boolean
            Get
                Return _Autosize
            End Get
            Set(ByVal value As Boolean)
                _Autosize = value
            End Set
        End Property


        Private Sub GeTextBox_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

            Select Case Me.TipoCampo
                Case Enumeratori.TipiCampi.Testuale

                Case Enumeratori.TipiCampi.Email
                    VReg = GetVReg()
                    VReg.ValidationExpression = "^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"
                    VReg.ErrorMessage = Resources.Common.ltl_ErroreEmail
                    Me.Controls.Add(VReg)

                Case Enumeratori.TipiCampi.URL
                    VReg = GetVReg()
                    VReg.ValidationExpression = "^(((ht|f)tp(s?))\://)?(www.|[a-zA-Z].)[a-zA-Z0-9\-\.]+\.([a-z]{2,4})()(\:[0-9]+)*(/($|[a-zA-Z0-9\.\,\;\?\'\\\+&amp;%\$#\=~_\-]+))*$"
                    VReg.ErrorMessage = Resources.Common.ltl_IndirizzoInternet
                    Me.Controls.Add(VReg)

                Case Enumeratori.TipiCampi.Memo
                    Me.AutoSize = False
                    If Me.TextMode <> TextBoxMode.MultiLine Then
                        Me.TextMode = TextBoxMode.MultiLine
                        If Me.Rows = 0 Then Me.Rows = 5
                        If Me.Columns = 0 Then Me.Columns = 40
                    End If

                Case Enumeratori.TipiCampi.Codicefiscale
                    Mee = GetMee()
                    '            CPPMRC70H10H50MP"
                    Mee.Mask = "LLLLLL99L99L99CL"
                    Mee.Filtered = "LMNOPRSTUV0123456789lmnoprstuv"
                    Me.Controls.Add(Mee)

                    Me.Columns = 22

                    MeV = GetMeV()
                    MeV.InvalidValueMessage = Resources.Common.ltl_ErroreCodiceFiscale
                    MeV.EmptyValueMessage = Resources.Common.ltl_ErroreNoCodiceFiscale
                    MeV.ValidationExpression = "^[A-Za-z]{6}[0-9]{2}[A-Za-z]{1}[0-9]{2}[A-Za-z]{1}[0-9]{2}([0-9]{1}|[L-Vl-v]{1})[A-Za-z]{1}$"
                    Me.Controls.Add(MeV)

                    'Dim OnChange As String = Me.Attributes("onchange")
                    'If Not String.IsNullOrEmpty(OnChange) AndAlso Not OnChange.EndsWith(";"c) Then OnChange += ";"
                    'Me.Attributes.Add("onchange", "this.value=this.value.replace('.','').replace('€','');this.select();" & OnChange)
                    'Style="text-transform: uppercase">
                    Me.Style.Add("text-transform", "uppercase")

                Case Enumeratori.TipiCampi.DataBreve
                    Mee = GetMee()
                    Mee.Mask = "99/99/9999"
                    Mee.MaskType = AjaxControlToolkit.MaskedEditType.Date
                    'Mee.UserDateFormat = AjaxControlToolkit.MaskedEditUserDateFormat.DayMonthYear
                    Me.Controls.Add(Mee)

                    MeV = GetMeV()
                    MeV.InvalidValueMessage = Resources.Common.ltl_ErroreData
                    MeV.EmptyValueMessage = Resources.Common.ltl_ErroreNoData
                    MeV.ValidationExpression = "(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                    Me.Controls.Add(MeV)

                    Me.Columns = 11

                    DatePicker = GetDatePicker("dd/MM/yyyy")
                    Me.Controls.Add(DatePicker)

                Case Enumeratori.TipiCampi.DataEstesa
                    Mee = GetMee()
                    Mee.Mask = "99/99/9999 99:99:99"
                    Mee.MaskType = AjaxControlToolkit.MaskedEditType.DateTime
                    Me.Controls.Add(Mee)

                    'MeV NON FUNZIONA
                    'MeV = GetMeV()
                    'MeV.InvalidValueMessage = "Data e ora non valida"
                    'MeV.EmptyValueMessage = "Data e ora obbligatorie"
                    'MeV.ValidationExpression = ".*"
                    ''MeV.ValidationExpression = "^((((([0-1]?\d)|(2[0-8]))\/((0?\d)|(1[0-2])))|(29\/((0?[1,3-9])|(1[0-2])))|(30\/((0?[1,3-9])|(1[0-2])))|(31\/((0?[13578])|(1[0-2]))))\/((19\d{2})|([2-9]\d{3}))|(29\/0?2\/(((([2468][048])|([3579][26]))00)|(((19)|([2-9]\d))(([2468]0)|([02468][48])|([13579][26]))))))\s(([01]?\d)|(2[0-3]))(:[0-5]?\d){2}$"
                    ''MeV.ValidationExpression = "^(?=\d)(?:(?!(?:(?:0?[5-9]|1[0-4])(?:\.|-|\/)10(?:\.|-|\/)(?:1582))|(?:(?:0?[3-9]|1[0-3])(?:\.|-|\/)0?9(?:\.|-|\/)(?:1752)))(31(?!(?:\.|-|\/)(?:0?[2469]|11))|30(?!(?:\.|-|\/)0?2)|(?:29(?:(?!(?:\.|-|\/)0?2(?:\.|-|\/))|(?=\D0?2\D(?:(?!000[04]|(?:(?:1[^0-6]|[2468][^048]|[3579][^26])00))(?:(?:(?:\d\d)(?:[02468][048]|[13579][26])(?!\x20BC))|(?:00(?:42|3[0369]|2[147]|1[258]|09)\x20BC))))))|2[0-8]|1\d|0?[1-9])([-.\/])(1[012]|(?:0?[1-9]))\2((?=(?:00(?:4[0-5]|[0-3]?\d)\x20BC)|(?:\d{4}(?:$|(?=\x20\d)\x20)))\d{4}(?:\x20BC)?)(?:$|(?=\x20\d)\x20))?((?:(?:0?[1-9]|1[012])(?::[0-5]\d){0,2}(?:\x20[aApP][mM]))|(?:[01]\d|2[0-3])(?::[0-5]\d){1,2})?$"
                    ''MeV.ValidationExpression = "^(([0-2]\d|[3][0-1])\/([0]\d|[1][0-2])\/[2][0]\d{2})$|^(([0-2]\d|[3][0-1])\/([0]\d|[1][0-2])\/[2][0]\d{2}\s([0-1]\d|[2][0-3])\:[0-5]\d\:[0-5]\d)$"
                    ''MeV.ValidationExpression = "(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                    'Me.Controls.Add(MeV)
                    'MeV NON FUNZIONA

                    VReg = GetVReg()
                    VReg.ValidationExpression = "^((((([0-1]?\d)|(2[0-8]))\/((0?\d)|(1[0-2])))|(29\/((0?[1,3-9])|(1[0-2])))|(30\/((0?[1,3-9])|(1[0-2])))|(31\/((0?[13578])|(1[0-2]))))\/((19\d{2})|([2-9]\d{3}))|(29\/0?2\/(((([2468][048])|([3579][26]))00)|(((19)|([2-9]\d))(([2468]0)|([02468][48])|([13579][26]))))))\s(([01]?\d)|(2[0-3]))(:[0-5]?\d){2}$"
                    VReg.ErrorMessage = Resources.Common.ltl_ErroreDataOra
                    Me.Controls.Add(VReg)

                    Me.Columns = 22
                    '#####Commento Momentaneo per problema con data solare
                    'DatePicker = GetDatePicker("dd/MM/yyyy HH:mm:ss")
                    'Me.Controls.Add(DatePicker)

                Case Enumeratori.TipiCampi.PartitaIva
                    Mee = GetMee()
                    Mee.Mask = "99999999999"
                    Mee.MaskType = AjaxControlToolkit.MaskedEditType.Number
                    Me.Controls.Add(Mee)

                    Me.Columns = 15

                    MeV = GetMeV()
                    MeV.InvalidValueMessage = Resources.Common.ltl_ErrorePartitaIva
                    MeV.EmptyValueMessage = Resources.Common.ltl_ErroreNoPartitaIva
                    MeV.ValidationExpression = "^[0-9]{11}$"
                    Me.Controls.Add(MeV)

                Case Enumeratori.TipiCampi.Numerico
                    Ftb = GetFtb()
                    Ftb.FilterType = AjaxControlToolkit.FilterTypes.Custom + AjaxControlToolkit.FilterTypes.Numbers
                    Ftb.ValidChars = "-,."
                    Me.Controls.Add(Ftb)

                    VReg = GetVReg()
                    VReg.ValidationExpression = "^(-?)\d{1,3}(\.?\d{3})*(\,\d{1," & Me.Decimali & "})?$"
                    VReg.ErrorMessage = Resources.Common.ltl_ErroreFormatNumero
                    Me.Controls.Add(VReg)

                    Me.Style.Add(HtmlTextWriterStyle.TextAlign, "right")
                    Dim OnFocus As String = Me.Attributes("onfocus")
                    If Not String.IsNullOrEmpty(OnFocus) AndAlso Not OnFocus.EndsWith(";"c) Then OnFocus += ";"
                    Me.Attributes.Add("onfocus", "this.value=this.value.replace('.','');this.select();" & OnFocus)

                Case Enumeratori.TipiCampi.Valuta
                    Ftb = GetFtb()
                    Ftb.FilterType = AjaxControlToolkit.FilterTypes.Custom + AjaxControlToolkit.FilterTypes.Numbers
                    Ftb.ValidChars = "-,€. "
                    Me.Controls.Add(Ftb)

                    VReg = GetVReg()
                    VReg.ValidationExpression = "^((\-?\€?\s?)|(\-?\€?))\d{1,3}(\.?\d{3})*(\,\d{1," & Me.Decimali & "})?$"
                    VReg.ErrorMessage = Resources.Common.ltl_ErroreFormatValuta

                    Me.Controls.Add(VReg)

                    Me.Style.Add(HtmlTextWriterStyle.TextAlign, "right")
                    Dim OnFocus As String = Me.Attributes("onfocus")
                    If Not String.IsNullOrEmpty(OnFocus) AndAlso Not OnFocus.EndsWith(";"c) Then OnFocus += ";"
                    Me.Attributes.Add("onfocus", "this.value=this.value.replace('.','').replace('€','');this.select();" & OnFocus)

                Case Enumeratori.TipiCampi.Intero
                    Ftb = GetFtb()
                    Ftb.FilterType = AjaxControlToolkit.FilterTypes.Numbers + AjaxControlToolkit.FilterTypes.Custom
                    Ftb.ValidChars = "-"
                    Me.Controls.Add(Ftb)

                    VReg = GetVReg()
                    VReg.ValidationExpression = "^(-?)\d+$"
                    VReg.ErrorMessage = Resources.Common.ltl_ErroreFormatIntero
                    Me.Controls.Add(VReg)

                    Me.Style.Add(HtmlTextWriterStyle.TextAlign, "right")

                Case Enumeratori.TipiCampi.Protocollo
                    VReg = GetVReg()
                    VReg.ValidationExpression = "\d*\/\d{4}\.([e|E]|[u|U])\.([l|L]|[f|F])\.[a-zA-Z]*"
                    VReg.ErrorMessage = Resources.Common.ltl_ErroreFormatProtocollo
                    Me.Controls.Add(VReg)

                Case Enumeratori.TipiCampi.CAP
                    'Ftb = GetFtb()
                    'Ftb.FilterType = AjaxControlToolkit.FilterTypes.Custom + AjaxControlToolkit.FilterTypes.Numbers
                    'Me.Controls.Add(Ftb)

                    'VReg = GetVReg()
                    'VReg.ValidationExpression = "[0-9][a-z]{1,10}"
                    'VReg.ErrorMessage = "Cap non Valido"
                    'Me.Controls.Add(VReg)

                    Me.Columns = 7
                    Me.MaxLength = 7

            End Select


            If Me.Obbligatorio AndAlso MeV Is Nothing Then
                VReq = GetVReq()
                Me.Controls.Add(VReq)
            End If

            If Me.Minimo <> "" OrElse Me.Massimo <> "" Then
                VRan = GetVRan()
                Me.Controls.Add(VRan)
            End If

            If Me.AutoSize AndAlso Me.LarghezzaMinima = 0 Then
                Dim NuovaLarghezza As Integer

                If Not Me.Width.IsEmpty Then
                    NuovaLarghezza = Me.Width.Value
                Else
                    If Not Me.Columns > 0 Then Me.Columns = 12
                    Dim str As String = New String("M"c, Me.Columns)
                    Dim u As Unit = Utility.Stringhe.GetLarghezzaInPixel(str, Me.Font)
                    NuovaLarghezza = u.Value + 4
                End If

                Me.LarghezzaMinima = NuovaLarghezza

            End If


        End Sub

        Protected Overrides Sub Render(ByVal writer As System.Web.UI.HtmlTextWriter)

            Me.Enabled = Not Me.SolaLettura
            'Me.CausesValidation = Me.AutoPostBack

            'If Me.SolaLettura Then Me.Obbligatorio = False

            If Me.Obbligatorio Then writer.AddAttribute("class", "Obbligatorio")

            Me.Text = GeFormattazioni.getTestoFormattato(Me)

            If Me.AutoSize Then Me.Width = Utility.Stringhe.GetLarghezzaInPixel(Me)

            Dim Wrap As Boolean = (Me.ImageUrl <> String.Empty OrElse DatePicker IsNot Nothing)

            If Me.ImageUrl <> String.Empty Then
                Dim Img As New WebControls.Image
                Img.Style.Clear()
                Img.ImageUrl = Me.ImageUrl
                Img.Style.Add("padding-right", "4px")
                Img.ToolTip = Me.ImageToolTip
                'Me.Controls.Add(Img)
                Img.RenderControl(writer)
                Img.Dispose()
            End If

            If Wrap Then writer.Write("<span style='white-space:nowrap'>")

            MyBase.Render(writer)

            'Render DatePicker
            If Not Me.SolaLettura Then
                If DatePicker IsNot Nothing Then
                    If IsDate(Me.Text) Then DatePicker.SelectedDate = CDate(Me.Text)
                    writer.Write(Utility.DisegnoControlli.getRenderControl(DatePicker))
                End If
            End If

            If Wrap Then writer.Write("</span>")

            'If Not Me.SolaLettura Then
            'Non funziona perchè sola lettura è cambiato in pagina dopo il load

            'Render del masked editor
            If Mee IsNot Nothing Then
                Mee.Enabled = Not Me.SolaLettura
                writer.Write(Utility.DisegnoControlli.getRenderControl(Mee))
            End If

            'Render ValidatorimaskEdit
            If MeV IsNot Nothing Then
                MeV.ControlExtender = Mee.ID
                MeV.Enabled = Not Me.SolaLettura
                writer.Write(Utility.DisegnoControlli.getRenderControl(MeV))
            End If

            'Render del filter text
            If Ftb IsNot Nothing Then
                Ftb.Enabled = Not Me.SolaLettura
                writer.Write(Utility.DisegnoControlli.getRenderControl(Ftb))
            End If

            'Render Validatori
            If VReq IsNot Nothing Then
                VReq.Enabled = Not Me.SolaLettura
                writer.Write(Utility.DisegnoControlli.getRenderControl(VReq))
            End If

            If VReg IsNot Nothing Then
                VReg.Enabled = Not Me.SolaLettura
                writer.Write(Utility.DisegnoControlli.getRenderControl(VReg))
            End If

            If VRan IsNot Nothing Then
                VRan.Enabled = Not Me.SolaLettura
                writer.Write(Utility.DisegnoControlli.getRenderControl(VRan))
            End If


            'End If

        End Sub





        Private Function GetMee() As AjaxControlToolkit.MaskedEditExtender
            Dim MioMee As New AjaxControlToolkit.MaskedEditExtender
            With MioMee
                .InputDirection = AjaxControlToolkit.MaskedEditInputDirection.RightToLeft
                .MaskType = AjaxControlToolkit.MaskedEditType.None
                .ID = "Mee_" + Me.ID
                .TargetControlID = Me.ID
                .MessageValidatorTip = True
                '.OnFocusCssClass = "MaskedEditFocus"
                '.OnInvalidCssClass = "MaskedEditError"
                .ErrorTooltipEnabled = True
                .DisplayMoney = AjaxControlToolkit.MaskedEditShowSymbol.None
                .AcceptNegative = AjaxControlToolkit.MaskedEditShowSymbol.None
                .AutoComplete = False
                .ClearMaskOnLostFocus = True

            End With

            '9 - Only a numeric character
            'L - Only a letter
            '$ - Only a letter or a space
            'C - Only a custom character (case sensitive)
            'A - Only a letter or a custom character
            'N - Only a numeric or custom character
            '? - Any character

            '/ - Date separator
            ': - Time separator
            '. - Decimal separator
            ', - Thousand separator
            '\ - Escape character
            '{ - Initial delimiter for repetition of masks
            '} - Final delimiter for repetition of masks

            Return MioMee
        End Function
        Private Function GetFtb() As AjaxControlToolkit.FilteredTextBoxExtender
            Dim MioFtb As New AjaxControlToolkit.FilteredTextBoxExtender

            MioFtb.ID = "Ftb_" & Me.ID
            MioFtb.TargetControlID = Me.ID

            Return MioFtb
        End Function
        Private Function GetMeV() As AjaxControlToolkit.MaskedEditValidator
            Dim MioMeV = New AjaxControlToolkit.MaskedEditValidator
            With MioMeV
                .ID = "MeV" & Me.ID
                .ControlExtender = Mee.ID
                .ControlToValidate = Me.ID
                .Display = ValidatorDisplay.Dynamic
                .InvalidValueMessage = "Formato non corretto"
                .ForeColor = Color.Red
                .Style("margin") = "0 5px"
                .SetFocusOnError = True
                If Minimo <> "" Then
                    .MinimumValue = Minimo.ToString
                    .MinimumValueMessage = "Minimo: " & Minimo.ToString
                End If
                If Massimo <> "" Then
                    .MaximumValue = Massimo.ToString
                    .MaximumValueMessage = "Massimo: " & Massimo.ToString
                End If

                .IsValidEmpty = Not Me.Obbligatorio
                .EmptyValueMessage = "Obbligatorio"
            End With

            'MioMeV.ValidationExpression = GeFormattazioni.GetEspressioneValidazione(Me.TipoCampo, Me.Decimali)

            Return MioMeV

            '        'ValidationGroup="Demo1"
            '        TooltipMessage="Input a number: -100 up to 12.000"/>
        End Function
        Private Function GetVReq() As RequiredFieldValidator
            Dim MioVReq = New RequiredFieldValidator
            With MioVReq
                .ID = Me.ID & "_Req"
                .Display = ValidatorDisplay.Dynamic
                .ControlToValidate = Me.ID
                .ErrorMessage = "Dato necessario"
                '_ValidRichiesto.Text = "*"
                .SetFocusOnError = True
                .ForeColor = Color.Red
                .Style("margin") = "0 5px"
            End With


            Return MioVReq
        End Function
        Private Function GetVReg() As RegularExpressionValidator
            Dim MioVReg = New RegularExpressionValidator
            With MioVReg
                .ID = Me.ID & "_Reg"
                .Display = ValidatorDisplay.Dynamic
                .ControlToValidate = Me.ID
                .ErrorMessage = "Formato non valido"
                '_ValidRichiesto.Text = "*"
                .SetFocusOnError = True
                .ForeColor = Color.Red
                .Style("margin") = "0 5px"
            End With

            Return MioVReg
        End Function
        Private Function GetVRan() As RangeValidator
            Dim MioVRan = New RangeValidator
            With MioVRan

                .ID = Me.ID & "_VRan"
                .Display = ValidatorDisplay.Dynamic
                .ControlToValidate = Me.ID
                .MinimumValue = Me.Minimo
                .MaximumValue = Me.Massimo
                .ForeColor = Color.Red
                .Style("margin") = "0 5px"

                Select Case Me.TipoCampo
                    Case Enumeratori.TipiCampi.Intero
                        .Type = ValidationDataType.Integer
                        If Me.Minimo = "" Then .MinimumValue = Integer.MinValue.ToString
                        If Me.Massimo = "" Then .MaximumValue = Integer.MaxValue.ToString
                    Case Enumeratori.TipiCampi.DataBreve, Enumeratori.TipiCampi.DataEstesa
                        .Type = ValidationDataType.Date
                        If Me.Minimo = "" Then .MinimumValue = Date.MinValue.ToString
                        If Me.Massimo = "" Then .MaximumValue = Date.MaxValue.ToString
                    Case Enumeratori.TipiCampi.Valuta
                        .Type = ValidationDataType.Currency
                        If Me.Minimo = "" Then .MinimumValue = Decimal.MinValue.ToString
                        If Me.Massimo = "" Then .MaximumValue = Decimal.MaxValue.ToString
                    Case Enumeratori.TipiCampi.Numerico
                        .Type = ValidationDataType.Double
                        If Me.Minimo = "" Then .MinimumValue = Double.MinValue.ToString
                        If Me.Massimo = "" Then .MaximumValue = Double.MaxValue.ToString
                End Select

                .ErrorMessage = " Intervallo consentito da " & .MinimumValue & " a " & .MaximumValue
                .SetFocusOnError = True

            End With

            Return MioVRan
        End Function
        Private Function GetDatePicker(ByVal Formato As String) As GeDatePicker
            Dim MioGeDatePicker = New GeDatePicker()
            With MioGeDatePicker
                .ID = Me.ID & "_Dp"
                .TargetControlID = Me.ID
                .Format = Formato
                'If IsDate(Me.Text) Then .SelectedDate = Me.Text
            End With

            Return MioGeDatePicker
        End Function
       

    End Class

End Namespace
