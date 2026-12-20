Imports SAApplication.Oggetti.Supporto
Imports SAControl.Controlli
Imports SAWeb.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication

Public Class AnagAgByVendCS
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

        End If
    End Sub

    Protected Sub lnkSearch_OnClick()
        fvwAgenzia.Visible = False
        lblMessage.Visible = False
    End Sub

    Protected Sub ShowDetailFormView()
        fvwAgenzia.ChangeMode(FormViewMode.Insert)
        gvwAgenzieByVendCS.SelectedIndex = -1
        fvwAgenzia.Visible = True
        lblMessage.Visible = False
    End Sub

    Private Sub gvwAgenzieByVendCS_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvwAgenzieByVendCS.RowCommand
        If e.CommandName = "Select" Then
            fvwAgenzia.Visible = True
            fvwAgenzia.ChangeMode(FormViewMode.Edit)
            lblMessage.Visible = False
        End If
    End Sub

    Protected Sub gvwAgenzieByVendCS_PageIndexChanged(ByVal sender As Object, ByVal e As EventArgs)
        gvwAgenzieByVendCS.SelectedIndex = 0
    End Sub

        
#Region "Select"
    Protected Sub fvwAgenzia_OnDataBound()
        If fvwAgenzia.CurrentMode = FormViewMode.Edit Then
            'Dim hfTitolo As HiddenField = CType(fvwAgenzia.FindControl("hfTitolo"), HiddenField)
            ' Dim ddlTitolo As GeDropDownList = CType(fvwAgenzia.FindControl("ddlTitolo"), GeDropDownList)
            'Dim hfSesso As HiddenField = CType(fvwAgenzia.FindControl("hfSesso"), HiddenField)
            'Dim ddlSesso As GeDropDownList = CType(fvwAgenzia.FindControl("ddlSesso"), GeDropDownList)
            Dim hfTipoAgenzia As HiddenField = CType(fvwAgenzia.FindControl("hfTipoAgenzia"), HiddenField)
            Dim ddlTipoAgenzia As GeDropDownList = CType(fvwAgenzia.FindControl("ddlTipoAgenzia"), GeDropDownList)
            Dim hfVenditoreCollegato As HiddenField = CType(fvwAgenzia.FindControl("hfVenditoreCollegato"), HiddenField)
            Dim ddl_VenditoreCollegato As GeDropDownList = CType(fvwAgenzia.FindControl("ddl_VenditoreCollegato"), GeDropDownList)

            'ddlTitolo.ValoreDB = hfTitolo.Value
            'ddlSesso.ValoreDB = hfSesso.Value
            ddlTipoAgenzia.ValoreDB = hfTipoAgenzia.Value
            ddl_VenditoreCollegato.ValoreDB = hfVenditoreCollegato.Value

            Dim hfIDIndirizzoResidenza As HiddenField = CType(fvwAgenzia.FindControl("hfIDIndirizzoResidenza"), HiddenField)
            Dim hfIndirizzoResidenza As HiddenField = CType(fvwAgenzia.FindControl("hfIndirizzoResidenza"), HiddenField)
            Dim hfCivicoResidenza As HiddenField = CType(fvwAgenzia.FindControl("hfCivicoResidenza"), HiddenField)
            Dim hfCapResidenza As HiddenField = CType(fvwAgenzia.FindControl("hfCapResidenza"), HiddenField)
            Dim hfIDComuneResidenza As HiddenField = CType(fvwAgenzia.FindControl("hfIDComuneResidenza"), HiddenField)
            Dim hfComuneResidenza As HiddenField = CType(fvwAgenzia.FindControl("hfComuneResidenza"), HiddenField)
            Dim hfSiglaResidenza As HiddenField = CType(fvwAgenzia.FindControl("hfSiglaResidenza"), HiddenField)
            Dim GeIndirizzo_Residenza As GeIndirizzo = CType(fvwAgenzia.FindControl("GeIndirizzo_Residenza"), GeIndirizzo)
            Dim _Indirizzo As New Indirizzo
            If hfIDIndirizzoResidenza.Value <> "" Then
                _Indirizzo.ID = CInt(hfIDIndirizzoResidenza.Value)
                _Indirizzo.IDComune = CInt(hfIDComuneResidenza.Value)
                _Indirizzo.Comune = hfComuneResidenza.Value
                _Indirizzo.Indirizzo = hfIndirizzoResidenza.Value
                _Indirizzo.Civico = hfCivicoResidenza.Value
                _Indirizzo.SiglaProvincia = hfSiglaResidenza.Value
                GeIndirizzo_Residenza.ValoreDB = _Indirizzo
            End If

            Dim hfIDIndirizzoRecapito As HiddenField = CType(fvwAgenzia.FindControl("hfIDIndirizzoRecapito"), HiddenField)
            Dim hfIndirizzoRecapito As HiddenField = CType(fvwAgenzia.FindControl("hfIndirizzoRecapito"), HiddenField)
            Dim hfCivicoRecapito As HiddenField = CType(fvwAgenzia.FindControl("hfCivicoRecapito"), HiddenField)
            Dim hfCapRecapito As HiddenField = CType(fvwAgenzia.FindControl("hfCapRecapito"), HiddenField)
            Dim hfIDComuneRecapito As HiddenField = CType(fvwAgenzia.FindControl("hfIDComuneRecapito"), HiddenField)
            Dim hfComuneRecapito As HiddenField = CType(fvwAgenzia.FindControl("hfComuneRecapito"), HiddenField)
            Dim hfSiglaRecapito As HiddenField = CType(fvwAgenzia.FindControl("hfSiglaRecapito"), HiddenField)
            Dim GeIndirizzo_Recapito As GeIndirizzo = CType(fvwAgenzia.FindControl("GeIndirizzo_Recapito"), GeIndirizzo)
            Dim _IndirizzoRecapito As New Indirizzo
            If hfIDIndirizzoRecapito.Value <> "" Then
                _IndirizzoRecapito.ID = CInt(hfIDIndirizzoRecapito.Value)
                _IndirizzoRecapito.IDComune = CInt(hfIDComuneRecapito.Value)
                _IndirizzoRecapito.Comune = hfComuneRecapito.Value
                _IndirizzoRecapito.Indirizzo = hfIndirizzoRecapito.Value
                _IndirizzoRecapito.Civico = hfCivicoRecapito.Value
                _IndirizzoRecapito.SiglaProvincia = hfSiglaRecapito.Value
                GeIndirizzo_Recapito.ValoreDB = _IndirizzoRecapito

                fvwAgenzia_CheckSpedizione(True)
            End If

            fvwAgenzia_CheckTipoPersona()

            fvwAgenzia_getContatti()
        End If
    End Sub

    Protected Sub fvwAgenzia_CheckTipoPersona()
        Dim rbl_TipoPersona As GeRadioButtonList = DirectCast(fvwAgenzia.FindControl("rbl_TipoPersona"), GeRadioButtonList)
        Dim lbl_Cognome As GeLabel = DirectCast(fvwAgenzia.FindControl("lbl_Cognome"), GeLabel)
        Dim lbl_Nome As GeLabel = DirectCast(fvwAgenzia.FindControl("lbl_Nome"), GeLabel)
        Dim txt_Nome As GeTextBox = DirectCast(fvwAgenzia.FindControl("txt_Nome"), GeTextBox)
        'Dim ddlTitolo As GeDropDownList = DirectCast(fvwAgenzia.FindControl("ddlTitolo"), GeDropDownList)
        'Dim lblTitolo As GeLabel = DirectCast(fvwAgenzia.FindControl("lblTitolo"), GeLabel)
        Dim pnlDatiAnagraficiPersonaFisica As Panel = DirectCast(fvwAgenzia.FindControl("pnlDatiAnagraficiPersonaFisica"), Panel)
        Dim rfvNome As RequiredFieldValidator = DirectCast(fvwAgenzia.FindControl("rfvNome"), RequiredFieldValidator)

        Select Case rbl_TipoPersona.SelectedItem.ToString
            Case "Fisica"
                lbl_Cognome.Text = "Cognome (*)"
                lbl_Nome.Visible = True
                txt_Nome.Visible = True
                rfvNome.Visible = True
                'ddlTitolo.Visible = True
                'lblTitolo.Visible = True
                'pnlDatiAnagraficiPersonaFisica.Visible = True
            Case "Giuridica"
                lbl_Cognome.Text = "Ragione Sociale (*)"
                lbl_Nome.Visible = False
                txt_Nome.Visible = False
                rfvNome.Visible = False
                'ddlTitolo.Visible = False
                'lblTitolo.Visible = False
                'pnlDatiAnagraficiPersonaFisica.Visible = False
        End Select
    End Sub

    Protected Sub ModificaPersona(ByVal sender As Object, ByVal e As EventArgs)
        Dim t As GeTextBox = TryCast(sender, GeTextBox)
        Dim d As GeDropDownList = TryCast(sender, GeDropDownList)
        If (t IsNot Nothing AndAlso t.CausesValidation) OrElse (d IsNot Nothing AndAlso d.CausesValidation) Then
            Me.Page.Validate()
            If Not Me.Page.IsValid Then Return
        End If

        Dim _control As SAControl.IGeControllo = CType(sender, SAControl.IGeControllo)

        fvwAgenzia_CheckSpedizione(False)
    End Sub

    Protected Sub fvwAgenzia_CheckSpedizione(showIndirizzoRecapito As Boolean)
        Dim Chk_Spedizione As GeCheckBox = DirectCast(fvwAgenzia.FindControl("Chk_Spedizione"), GeCheckBox)
        Dim GeIndirizzo_Recapito As GeIndirizzo = DirectCast(fvwAgenzia.FindControl("GeIndirizzo_Recapito"), GeIndirizzo)
        If Chk_Spedizione.Checked Or showIndirizzoRecapito Then
            GeIndirizzo_Recapito.Visible = True
        Else
            GeIndirizzo_Recapito.Visible = False
        End If
    End Sub

    Protected Sub rbl_TipoPersona_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        fvwAgenzia_CheckTipoPersona()
    End Sub

    Protected Sub AcComuneNascita_OnValoreSettato()
        Dim AcComuneNascita As GeAutoCompleter = CType(fvwAgenzia.FindControl("AcComuneNascita"), GeAutoCompleter)
        Dim txt_ProvinciaNascita As GeTextBox = CType(fvwAgenzia.FindControl("txt_ProvinciaNascita"), GeTextBox)
        Dim txt_ProvinciaNascitaSigla As GeTextBox = CType(fvwAgenzia.FindControl("txt_ProvinciaNascitaSigla"), GeTextBox)

        Dim _Comune As Comune = ComuneController.GetComune(CInt(AcComuneNascita.ValoreDB))
        txt_ProvinciaNascita.Text = _Comune.Provincia.Provincia
        txt_ProvinciaNascitaSigla.Text = _Comune.Provincia.SiglaProvincia
    End Sub

    Protected Sub fvwAgenzia_getContatti()
        Using connection As New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString)
            Dim command As New SqlClient.SqlCommand("dbo.pGetContattiByIDAgenzia", connection)
            command.CommandType = CommandType.StoredProcedure
            command.Parameters.AddWithValue("@IDAgenzia", gvwAgenzieByVendCS.SelectedValue)
            connection.Open()
            Dim reader As SqlClient.SqlDataReader = command.ExecuteReader()
            Try
                Dim _listContattiAgenzia As New List(Of Contatto)
                Dim ContattiAgenzia As GeContatti = CType(fvwAgenzia.FindControl("ContattiAgenzia"), GeContatti)

                While reader.Read()
                    Dim _contatto As New Contatto
                    _contatto.ID = reader(0)
                    _contatto.TipoContatto.Codice = reader(5)
                    _contatto.TipoContatto.ID = reader(1)
                    _contatto.Valore = reader(2)
                    _contatto.Referente = reader(3)
                    _contatto.Predefinito = reader(4)
                    _listContattiAgenzia.Add(_contatto)
                End While

                ContattiAgenzia.ListaContatti = _listContattiAgenzia
                ContattiAgenzia.BindaContatti()
            Finally
                reader.Close()
            End Try
        End Using




    End Sub

#End Region

#Region "Update"
    Public Sub fvwAgenzia_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles fvwAgenzia.ItemUpdating
        e.NewValues("IDTipoPersona") = DirectCast(fvwAgenzia.FindControl("rbl_TipoPersona"), GeRadioButtonList).SelectedValue
        e.NewValues("IDTitolo") = DirectCast(fvwAgenzia.FindControl("ddlTitolo"), GeDropDownList).SelectedValue
        'e.NewValues("Sesso") = DirectCast(fvwAgenzia.FindControl("ddlSesso"), GeDropDownList).SelectedValue
        'e.NewValues("IDComuneNascita") = DirectCast(fvwAgenzia.FindControl("AcComuneNascita"), GeAutoCompleter).ValoreDB

        Dim GeIndirizzo_Residenza As GeIndirizzo = CType(fvwAgenzia.FindControl("GeIndirizzo_Residenza"), GeIndirizzo)
        If GeIndirizzo_Residenza.Indirizzo.ID IsNot Nothing Then
            e.NewValues("IDIndirizzoResidenza") = GeIndirizzo_Residenza.Indirizzo.ID
        End If
        e.NewValues("IndirizzoResidenza") = GeIndirizzo_Residenza.Indirizzo.Indirizzo
        e.NewValues("CivicoResidenza") = GeIndirizzo_Residenza.Indirizzo.Civico
        e.NewValues("CAPResidenza") = GeIndirizzo_Residenza.Indirizzo.Cap
        e.NewValues("IDComuneResidenza") = GeIndirizzo_Residenza.Indirizzo.IDComune

        Dim GeIndirizzo_Recapito As GeIndirizzo = CType(fvwAgenzia.FindControl("GeIndirizzo_Recapito"), GeIndirizzo)
        If GeIndirizzo_Recapito.Indirizzo.ID IsNot Nothing Then
            e.NewValues("IDIndirizzoRecapito") = GeIndirizzo_Recapito.Indirizzo.ID
        End If
        e.NewValues("IndirizzoRecapito") = GeIndirizzo_Recapito.Indirizzo.Indirizzo
        e.NewValues("CivicoRecapito") = GeIndirizzo_Recapito.Indirizzo.Civico
        e.NewValues("CAPRecapito") = GeIndirizzo_Recapito.Indirizzo.Cap
        e.NewValues("IDComuneRecapito") = GeIndirizzo_Recapito.Indirizzo.IDComune

        e.NewValues("IDTipoAgenzia") = DirectCast(fvwAgenzia.FindControl("ddlTipoAgenzia"), GeDropDownList).SelectedValue
        e.NewValues("IDFornitoreVendCS") = DirectCast(fvwAgenzia.FindControl("ddl_VenditoreCollegato"), GeDropDownList).SelectedValue

        fvwAgenzia_SetContatti()


    End Sub

    Private Sub fvwAgenzia_ItemUpdated(sender As Object, e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles fvwAgenzia.ItemUpdated
        gvwAgenzieByVendCS.DataBind()
        lblMessage.Visible = True
    End Sub

    Protected Sub fvwAgenzia_SetContatti(Optional ByVal IDAgenziaInserted As Integer = Nothing)
        Dim ContattiAgenzia As GeContatti = CType(fvwAgenzia.FindControl("ContattiAgenzia"), GeContatti)
        Using connection As New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString)
            connection.Open()
            For Each _Contatto As Contatto In ContattiAgenzia.ListaContatti
                Dim command As New SqlClient.SqlCommand("dbo.pSetContattiByIDAgenzia", connection)
                command.CommandType = CommandType.StoredProcedure
                If IDAgenziaInserted > 0 Then
                    command.Parameters.AddWithValue("@IDAgenzia", IDAgenziaInserted)
                Else
                    command.Parameters.AddWithValue("@IDAgenzia", gvwAgenzieByVendCS.SelectedValue)
                End If

                command.Parameters.AddWithValue("@IDContatto", _Contatto.ID)
                command.Parameters.AddWithValue("@Valore", _Contatto.Valore)
                command.Parameters.AddWithValue("@IDTipoContatto", _Contatto.TipoContatto.ID)
                command.Parameters.AddWithValue("@Referente", _Contatto.Referente)
                command.Parameters.AddWithValue("@Predefinito", _Contatto.Predefinito)
                command.Parameters.AddWithValue("@Cancellato", _Contatto.Cancellato)
                command.ExecuteNonQuery()
            Next
        End Using
    End Sub
#End Region

#Region "Insert"
    Public Sub fvwAgenzia_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles fvwAgenzia.ItemInserting
        e.Values("IDTipoPersona") = DirectCast(fvwAgenzia.FindControl("rbl_TipoPersona"), GeRadioButtonList).SelectedValue
        'e.Values("IDTitolo") = DirectCast(fvwAgenzia.FindControl("ddlTitolo"), GeDropDownList).SelectedValue
        'e.Values("Sesso") = DirectCast(fvwAgenzia.FindControl("ddlSesso"), GeDropDownList).SelectedValue
        'e.Values("IDComuneNascita") = DirectCast(fvwAgenzia.FindControl("AcComuneNascita"), GeAutoCompleter).ValoreDB

        Dim GeIndirizzo_Residenza As GeIndirizzo = CType(fvwAgenzia.FindControl("GeIndirizzo_Residenza"), GeIndirizzo)
        If GeIndirizzo_Residenza.Indirizzo.ID IsNot Nothing Then
            e.Values("IDIndirizzoResidenza") = GeIndirizzo_Residenza.Indirizzo.ID
        End If
        e.Values("IndirizzoResidenza") = GeIndirizzo_Residenza.Indirizzo.Indirizzo
        e.Values("CivicoResidenza") = GeIndirizzo_Residenza.Indirizzo.Civico
        e.Values("CAPResidenza") = GeIndirizzo_Residenza.Indirizzo.Cap
        e.Values("IDComuneResidenza") = GeIndirizzo_Residenza.Indirizzo.IDComune

        Dim GeIndirizzo_Recapito As GeIndirizzo = CType(fvwAgenzia.FindControl("GeIndirizzo_Recapito"), GeIndirizzo)
        If GeIndirizzo_Recapito.Indirizzo.ID IsNot Nothing Then
            e.Values("IDIndirizzoRecapito") = GeIndirizzo_Recapito.Indirizzo.ID
        End If
        e.Values("IndirizzoRecapito") = GeIndirizzo_Recapito.Indirizzo.Indirizzo
        e.Values("CivicoRecapito") = GeIndirizzo_Recapito.Indirizzo.Civico
        e.Values("CAPRecapito") = GeIndirizzo_Recapito.Indirizzo.Cap
        e.Values("IDComuneRecapito") = GeIndirizzo_Recapito.Indirizzo.IDComune

        e.Values("IDTipoAgenzia") = DirectCast(fvwAgenzia.FindControl("ddlTipoAgenzia"), GeDropDownList).SelectedValue

        e.Values("Password") = GetNewPassword()

        Dim ContattiAgenzia As GeContatti = CType(fvwAgenzia.FindControl("ContattiAgenzia"), GeContatti)
        Dim msgContatti As Label = DirectCast(fvwAgenzia.FindControl("msgContatti"), Label)
        Dim isEmailInserted As Boolean = False
        For Each _Contatto As Contatto In ContattiAgenzia.ListaContatti
            If _Contatto.TipoContatto.ID = 1 And _Contatto.Valore IsNot Nothing Then
                isEmailInserted = True
                If IsEmail(_Contatto.Valore) = True Then
                    If CheckNomeUtenteAgenziaExist(_Contatto.Valore) Then
                        e.Cancel = True
                        msgContatti.Visible = True
                    Else
                        e.Values("NomeUtenteAgenzia") = _Contatto.Valore
                    End If
                Else
                    e.Cancel = True
                    msgContatti.Visible = True
                    msgContatti.Text = "Inserire una email valida tra i contatti."
                End If
            End If
        Next
        If isEmailInserted = False Then
            e.Cancel = True
            msgContatti.Visible = True
            msgContatti.Text = "Inserire una email valida tra i contatti."
        End If


    End Sub

    Private Sub fvwAgenzia_ItemInserted(sender As Object, e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles fvwAgenzia.ItemInserted
        fvwAgenzia.Visible = False
        gvwAgenzieByVendCS.DataBind()
        lblMessage.Visible = True
        gvwAgenzieByVendCS.SelectedIndex = -1
    End Sub

    Protected Sub sdsAgenzia_Inserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.SqlDataSourceStatusEventArgs)
        Dim IDAgenziaInserted As Integer = Convert.ToInt32(e.Command.Parameters("@NewIDAgenzia").Value)
        fvwAgenzia_SetContatti(IDAgenziaInserted)
    End Sub

    Private Function GetNewPassword() As String
        Dim CaratteriValidi As String = ""
        CaratteriValidi = "a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,x,y,z,"
        CaratteriValidi += "1,2,3,4,5,6,7,8,9,0,!,@,#,$,%,&,?"
        Dim arr() As String = CaratteriValidi.Split(","c)

        Dim NuovaPwd As String = ""
        Dim rand As Random = New Random
        Dim LunghPwd As Integer = rand.Next(5, 8)

        For i As Integer = 0 To LunghPwd
            NuovaPwd += arr(rand.Next(0, arr.Length))
        Next

        Return NuovaPwd
    End Function

    Protected Function CheckNomeUtenteAgenziaExist(txtNomeUtenteAgenzia As String) As Boolean
        Dim userCount As Integer
        Using connection As New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString)
            Dim command As New SqlClient.SqlCommand("select count(*) as UserCount from dbo.Logins where UserID = @UserID", connection)
            ' Dim txtNomeUtenteAgenzia As TextBox = CType(fvwAgenzia.FindControl("txtNomeUtenteAgenzia"), TextBox)
            command.Parameters.AddWithValue("@UserID", txtNomeUtenteAgenzia)
            connection.Open()
            Dim reader As SqlClient.SqlDataReader = command.ExecuteReader()
            Try

                While reader.Read()
                    userCount = reader(0)
                End While

            Finally
                reader.Close()
            End Try
        End Using

        If userCount = 0 Then
            Return False
        Else
            Return True
        End If
    End Function

    Function IsEmail(ByVal email As String) As Boolean
        Static emailExpression As New Regex("^[_a-z0-9-]+(.[a-z0-9-]+)@[a-z0-9-]+(.[a-z0-9-]+)*(.[a-z]{2,4})$")

        Return emailExpression.IsMatch(email.ToLower)
    End Function
#End Region





End Class