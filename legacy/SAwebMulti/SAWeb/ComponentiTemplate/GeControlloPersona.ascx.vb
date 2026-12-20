Imports System
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports SAApplication.Utility
Imports SAApplication
Imports SAControl.Controlli
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAControl.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.DataUtility.Serializzazione

Namespace Componenti

    <ToolboxData("<{0}:GeControlloPersona runat=server></{0}:GeControlloPersona>")> _
    Partial Public Class GeControlloPersona
        Inherits System.Web.UI.UserControl
        Implements SAControl.IGeControllo
        Implements INamingContainer

#Region "Interfaccia"

        Private _SolaLettura As Boolean = False
        Private _Obbligatorio As Boolean = True

        Public Property CampoDB() As String Implements SAControl.IGeControllo.CampoDB
            Get
                Return Nothing
            End Get
            Set(ByVal value As String)

            End Set
        End Property
        Public Property Obbligatorio() As Boolean Implements SAControl.IGeControllo.Obbligatorio
            Get
                If ViewState("Obbligatorio") IsNot Nothing Then _Obbligatorio = ViewState("Obbligatorio")
                Return _Obbligatorio
            End Get
            Set(ByVal Value As Boolean)
                _Obbligatorio = Value
                ViewState("Obbligatorio") = _Obbligatorio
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
                Dim _Persona As Persona = Me.Persona
                _Persona.Contatti = GeContatti1.ValoreDB
                _Persona.Risorsa = GeRisorsaManager1.ValoreDB
                _Persona.IndirizzoResidenza = GeIndirizzo_Residenza.ValoreDB
                _Persona.IndirizzoRecapito = GeIndirizzo_Recapito.ValoreDB
                Return _Persona
            End Get
            Set(ByVal value As Object)
                Me.Persona = value
                If Me.Persona Is Nothing Then Me.Persona = New Persona
                GeRisorsaManager1.ValoreDB = Me.Persona.Risorsa
                GeContatti1.ListaContatti = Me.Persona.Contatti
                Leggi(False)
            End Set
        End Property

#End Region

        Public Event Condoleezza(ByVal _Persona As Persona)

        Public Property Persona() As Persona
            Get
                Return LeggiDatiTemporanei(ViewState("Persona"))
            End Get
            Set(ByVal Value As Persona)
                ViewState("Persona") = SalvaDatiTemporanei(Value)
            End Set
        End Property

        Public Property RappresentanteLegale() As Boolean
            Get
                Return ViewState("RappresentanteLegale")
            End Get
            Set(ByVal Value As Boolean)
                ViewState("RappresentanteLegale") = Value
            End Set
        End Property




        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If ViewState("Persona") Is Nothing Then ViewState("Persona") = SalvaDatiTemporanei(New Persona)

            If Not IsPostBack Then
                StrumentiControllo.RiempiListe(ddl_Titoli.Items, TipoGenericoController.GetTitoliPersone().ToArray, "ID", "DescrizioneTipo", True)
            End If

            With Me.Persona
                If Me.RappresentanteLegale Then
                    If .TipoPersona = Persona.Tipo.Giuridica Then
                        Throw New Exception("Incongruenza Tipo Persona")
                        Return
                    Else
                        .TipoPersona = Persona.Tipo.Fisica
                        rbl_TipoPersona.Visible = False
                        lbl_TipoPersona.Visible = False
                        GeContatti1.Visible = False
                        GeIndirizzo_Recapito.Visible = False
                        GeIndirizzo_Residenza.Visible = False
                        Chk_Spedizione.Visible = False
                    End If
                End If
            End With

            If Not IsPostBack Then
                Leggi(True)
            Else
                If Persona.ID.HasValue Then
                    GeContatti1.IDpersona = Persona.ID
                End If
            End If

        End Sub
        Public Sub Leggi()
            Leggi(False)
        End Sub
        Private Sub Leggi(ByVal DaLoad As Boolean)

            With Me.Persona
                rbl_TipoPersona.SelectedValue = .TipoPersona
                AccendiSpegni()

                If .Titolo IsNot Nothing AndAlso .Titolo.ID.HasValue Then
                    ddl_Titoli.SelectedValue = .Titolo.ID
                Else
                    ddl_Titoli.SelectedIndex = -1
                End If

                txt_Cognome.Text = .Cognome
                txt_CF.Text = .CodiceFiscale
                txt_CFPG.Text = .CodiceFiscale
                txt_Piva.Text = .PartitaIva

                Select Case .TipoPersona
                    Case Persona.Tipo.Fisica 'Fisica
                        txt_Nome.Text = .Nome
                        If Not String.IsNullOrEmpty(.Sesso) Then
                            ddl_Sesso.SelectedValue = .Sesso
                        Else
                            ddl_Sesso.SelectedIndex = -1
                        End If
                        If .DataNascita.HasValue Then txt_DataNascita.Text = .DataNascita
                        GestioneComuneNascita()
                    Case Persona.Tipo.Giuridica 'Giuridica
                End Select

                Chk_Spedizione.Checked = .SpecificaIndirizzoRecapito
                GeIndirizzo_Recapito.Visible = Chk_Spedizione.Checked
                GeContatti1.IDpersona = .ID

                If DaLoad Then
                    GeIndirizzo_Residenza.Indirizzo = .IndirizzoResidenza
                    GeIndirizzo_Recapito.Indirizzo = .IndirizzoRecapito
                Else
                    GeIndirizzo_Residenza.ValoreDB = .IndirizzoResidenza
                    GeIndirizzo_Recapito.ValoreDB = .IndirizzoRecapito
                    GeContatti1.Leggi()
                End If
            End With
        End Sub


        Private Sub rbl_TipoPersona_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rbl_TipoPersona.SelectedIndexChanged
            Dim valore As Persona.Tipo = rbl_TipoPersona.SelectedValue
            Dim _persona As Persona = Me.Persona
            _persona = GestioneOgetti.ScriviProprieta(_persona, "TipoPersona", valore)
            Me.Persona = _persona
            AccendiSpegni()
            RaiseEvent Condoleezza(Me.Persona)
        End Sub


        Private Sub AccendiSpegni()
            Select Case Me.Persona.TipoPersona
                Case Persona.Tipo.Fisica
                    lbl_Cognome.Text = Resources.Common.ltl_Cognome
                    lbl_Nome.Visible = True
                    txt_Nome.Visible = True
                    lbl_Sesso.Visible = True
                    ddl_Sesso.Visible = True
                    lbl_DataNascita.Visible = True
                    txt_DataNascita.Visible = True
                    'dp_DataNascita.Visible = True
                    lbl_ProvinciaNascita.Visible = True
                    txt_ProvinciaNascita.Visible = True
                    txt_ProvinciaNascitaSigla.Visible = True
                    lbl_ComuneNascita.Visible = True
                    AcComuneNascita.Visible = True
                    GeIndirizzo_Residenza.Titolo = Resources.Common.ltl_Indirizzo_Residenza
                    lbl_Foto.Text = Resources.Common.ltl_Fotografia
                    txt_CFPG.Visible = False
                    txt_CF.Visible = True
                    Link_CF.Visible = True
                    If Me.RappresentanteLegale Then
                        txt_Cognome.Obbligatorio = False
                        txt_CF.Obbligatorio = False
                    Else
                        'txt_CF.Obbligatorio = True
                        txt_CF.Obbligatorio = False
                    End If
                    txt_Piva.Obbligatorio = False
                Case Persona.Tipo.Giuridica
                    lbl_Cognome.Text = Resources.Common.ltl_Ragione_Sociale
                    lbl_Nome.Visible = False
                    txt_Nome.Visible = False
                    lbl_Sesso.Visible = False
                    ddl_Sesso.Visible = False
                    lbl_DataNascita.Visible = False
                    txt_DataNascita.Visible = False
                    'dp_DataNascita.Visible = False
                    lbl_ProvinciaNascita.Visible = False
                    txt_ProvinciaNascita.Visible = False
                    txt_ProvinciaNascitaSigla.Visible = False
                    lbl_ComuneNascita.Visible = False
                    AcComuneNascita.Visible = False
                    GeIndirizzo_Residenza.Titolo = Resources.Common.ltl_Indirizzo_Legale
                    lbl_Foto.Text = Resources.Common.ltl_Logo
                    txt_CFPG.Visible = True
                    txt_CF.Visible = False
                    txt_CF.Obbligatorio = False
                    txt_CFPG.Obbligatorio = False

                    'txt_Piva.Obbligatorio = True
                    txt_Piva.Obbligatorio = False

                    Link_CF.Visible = False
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
            Me.Persona = GestioneOgetti.ScriviProprieta(Persona, _control.CampoDB, _control.ValoreDB)
            RaiseEvent Condoleezza(Me.Persona)
        End Sub

        Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
            If Not Me.Obbligatorio Then SettaValidatoriInTab(Me, False)
        End Sub


        Private Sub SettaValidatoriInTab(ByVal c As Control, ByVal Abilita As Boolean)
            For Each figlio As Control In c.Controls
                If TypeOf figlio Is BaseValidator Then
                    DirectCast(figlio, BaseValidator).Enabled = Abilita
                    If Abilita Then DirectCast(figlio, BaseValidator).Validate()
                End If

                If figlio.HasControls Then SettaValidatoriInTab(figlio, Abilita)
            Next

        End Sub

        Private Sub Chk_Spedizione_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Chk_Spedizione.CheckedChanged
            GeIndirizzo_Recapito.Visible = Chk_Spedizione.Checked
        End Sub

        Private Sub GestioneComuneNascita()
            With Me.Persona
                If .IdComuneNascita.HasValue AndAlso .IdComuneNascita.Value <> Integer.MinValue Then
                    Dim _Comune As Comune = ComuneController.GetComune(.IdComuneNascita)
                    .ComuneNascita = _Comune.Comune
                    .IdProvinciaNascita = _Comune.Provincia.ID
                    .ProvinciaNascita = _Comune.Provincia.Provincia
                    AcComuneNascita.Text = _Comune.Comune
                    AcComuneNascita.ValoreDB = .IdComuneNascita
                    txt_ProvinciaNascita.Text = _Comune.Provincia.Provincia
                    txt_ProvinciaNascitaSigla.Text = _Comune.Provincia.SiglaProvincia
                Else
                    .ComuneNascita = Nothing
                    .IdProvinciaNascita = Nothing
                    .ProvinciaNascita = Nothing
                    AcComuneNascita.Text = ""
                    AcComuneNascita.ValoreDB = ""
                    txt_ProvinciaNascita.Text = ""
                    txt_ProvinciaNascitaSigla.Text = ""
                End If
            End With
            Me.Persona = Persona
        End Sub
        Private Sub Link_CF_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Link_CF.Click
            If txt_Cognome.Text = "" OrElse txt_Nome.Text = "" OrElse Not IsDate(txt_DataNascita.Text) OrElse ddl_Sesso.SelectedValue = "" OrElse AcComuneNascita.Text = "" Then
                Exit Sub
            End If
            txt_CF.Text = Utility.CodiceFiscale.CalcolaCodiceFiscale(txt_Cognome.Text, txt_Nome.Text, CDate(txt_DataNascita.Text), ddl_Sesso.SelectedValue, AcComuneNascita.Text, txt_ProvinciaNascitaSigla.Text)
            ModificaPersona(txt_CF, Nothing)
        End Sub

        Private Sub AcComuneNascita_ValoreSettato(ByVal sender As Object, ByVal Value As Object) Handles AcComuneNascita.ValoreSettato
            If Not String.IsNullOrEmpty(AcComuneNascita.ValoreDB) Then

                Dim _control As SAControl.IGeControllo = CType(sender, SAControl.IGeControllo)
                Dim _Persona As Persona = Me.Persona
                _Persona = GestioneOgetti.ScriviProprieta(_Persona, "ComuneNascita", AcComuneNascita.Text)
                _Persona = GestioneOgetti.ScriviProprieta(_Persona, AcComuneNascita.CampoDB, AcComuneNascita.ValoreDB)
                Me.Persona = _Persona
                GestioneComuneNascita()
                RaiseEvent Condoleezza(Me.Persona)
            End If
        End Sub
    End Class
End Namespace