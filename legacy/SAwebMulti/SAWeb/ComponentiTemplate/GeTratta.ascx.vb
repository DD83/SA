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
Imports SAWeb.Componenti
Partial Public Class GeTratta
    Inherits System.Web.UI.UserControl
    Implements SAControl.IGeControllo




    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        '      StrumentiControllo.RiempiListe(ddl_Regione.Items, ZonaController.GetRegioni("").ToArray, "idregione", "Regione", True, True)
        If Not IsPostBack Then
            LeggiTratta()
        End If

    End Sub

    Public Sub LeggiTratta()
        If ValoreDB IsNot Nothing Then
            Dim Tratta As Zona = DirectCast(ValoreDB, Zona)
            If Tratta.Fornitori Is Nothing OrElse Tratta.Fornitori.Count < 1 Then
                Tratta.Fornitori = FornitoreController.GetFornitori(Tratta.IdTratta.Value)
                ValoreDB = Tratta
            End If


            If Tratta.IdRegione.HasValue Then
                AUT_Regione.ValoreDB = Tratta.IdRegione
                AUT_Regione.Text = Tratta.Regione
            End If
            ' StrumentiControllo.RiempiListe(ddl_Provincia.Items, ZonaController.GetProvincie(Tratta.IdRegione, Nothing, Nothing).ToArray, "idprovincia", "Provincia", True, True)
            If Tratta.IdProvincia.HasValue Then
                AUT_Provincia.ValoreDB = Tratta.IdProvincia
                AUT_Provincia.Text = Tratta.Provincia
            End If

            If Tratta.IdComune.HasValue Then
                AUT_Comune.ValoreDB = Tratta.IdComune
                AUT_Comune.Text = Tratta.Comune
            End If

            If Tratta.DalKm.HasValue Then TXT_DALKM.Text = Tratta.DalKm
            If Tratta.AlKm.HasValue Then TXT_ALKM.Text = Tratta.AlKm
            If Not String.IsNullOrEmpty(Tratta.Direzione) Then TXT_Direzione.Text = Tratta.Direzione
            If Not String.IsNullOrEmpty(Tratta.Uscita) Then TXT_USCITA.Text = Tratta.Uscita
            Dim Fornitori As IEnumerable(Of Fornitore) = From forn In Tratta.Fornitori Where forn.TipoFornitore.Codice = "Enti"
            If Fornitori IsNot Nothing AndAlso Fornitori.Count > 0 Then
                AUT_Gestore.Text = Fornitori(0).Persona.Denominazione
                AUT_Gestore.ValoreDB = Fornitori(0).ID

            End If
            Fornitori = From forn In Tratta.Fornitori Where forn.TipoFornitore.Codice = "Sup"
            If Fornitori IsNot Nothing AndAlso Fornitori.Count > 0 Then
                AUT_Super.Text = Fornitori(0).Persona.Denominazione
                AUT_Super.ValoreDB = Fornitori(0).ID
            End If
            Fornitori = From forn In Tratta.Fornitori Where forn.TipoFornitore.Codice = "Ref"
            If Fornitori IsNot Nothing AndAlso Fornitori.Count > 0 Then
                AUT_Referente.Text = Fornitori(0).Persona.Denominazione
                AUT_Referente.ValoreDB = Fornitori(0).ID
            End If
            Fornitori = From forn In Tratta.Fornitori Where forn.TipoFornitore.Codice = "Com"
            If Fornitori IsNot Nothing AndAlso Fornitori.Count > 0 Then
                AUT_Commerciale.Text = Fornitori(0).Persona.Denominazione
                AUT_Commerciale.ValoreDB = Fornitori(0).ID
            End If
            Fornitori = From forn In Tratta.Fornitori Where forn.TipoFornitore.Codice = "CLO"
            If Fornitori IsNot Nothing AndAlso Fornitori.Count > 0 Then
                AUT_CLO.Text = Fornitori(0).Persona.Denominazione
                AUT_CLO.ValoreDB = Fornitori(0).ID
                Dim index As Integer = Tratta.Fornitori.FindIndex(Function(forn) forn.ID = Fornitori(0).ID)
                Dim CloFornitore As Fornitore = Tratta.Fornitori(index)
                Fornitori = Nothing
                Tratta.Fornitori.RemoveAll(Function(forn) forn.TipoFornitore.Codice = "CLO")
                Tratta.Fornitori.Add(CloFornitore)
            End If
        Else
            ValoreDB = New Zona
        End If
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
            If ViewState("Tratta") Is Nothing Then ViewState("Tratta") = New Zona
            Return ViewState("Tratta")
        End Get
        Set(ByVal value As Object)
            If value IsNot Nothing Then
                DirectCast(value, Zona).Tratta = DirectCast(value, Zona).Strada & _
                If(String.IsNullOrEmpty(DirectCast(value, Zona).Uscita), "", " Uscita:" & DirectCast(value, Zona).Uscita)
            End If
            ViewState("Tratta") = value
        End Set
    End Property

    
    'Protected Sub RicercaCompleter(ByVal sender As Object, ByVal e As EventArgs)
    '    If IsPostBack Then

    '        Dim _aut As GeAutoCompleter = CType(sender, GeAutoCompleter)
    '        If _aut.Text.Trim().Length > 0 Then
    '            Dim TipiFornitori As New List(Of TipoGenerico)
    '            Dim dm As New DataManager
    '            Try


    '                Select Case _aut.ID.ToLower
    '                    Case "AUT_Regione".ToLower
    '                        StrumentiControllo.RiempiAutoCompleter(_aut.AutoCompleterItems, _
    '                                                                 ZonaController.GetRegioni(_aut.Text).ToArray, "IDRegione", "Regione")
    '                    Case "AUT_Provincia".ToLower
    '                        Dim IDRegione As Integer? = Nothing
    '                        If IsNumeric(HD_Regione.Value) Then IDRegione = CInt(HD_Regione.Value)
    '                        StrumentiControllo.RiempiAutoCompleter(_aut.AutoCompleterItems, _
    '                                                                 ZonaController.GetProvincie(IDRegione, _aut.Text, 20).ToArray, "IDProvincia", "Provincia")
    '                    Case "AUT_Comune".ToLower
    '                        Dim IDProvincia As Integer? = Nothing
    '                        If IsNumeric(HD_Provincia.Value) Then IDProvincia = CInt(HD_Provincia.Value)
    '                        StrumentiControllo.RiempiAutoCompleter(_aut.AutoCompleterItems, _
    '                                                                 ZonaController.GetComuni(IDProvincia, _aut.Text, 20).ToArray, "IDComune", "Comune")
    '                    Case "AUT_Commerciale".ToLower
    '                        TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Com", TipoGenerico.TipiGenerici.Fornitore))
    '                        StrumentiControllo.RiempiAutoCompleter(_aut.AutoCompleterItems, _
    '                                                                 FornitoreController.GetFornitori(_aut.Text, TipiFornitori).ToArray, "ID", "Persona.Denominazione")
    '                    Case "AUT_Referente".ToLower
    '                        TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Ref", TipoGenerico.TipiGenerici.Fornitore))
    '                        StrumentiControllo.RiempiAutoCompleter(_aut.AutoCompleterItems, _
    '                                                                 FornitoreController.GetFornitori(_aut.Text, TipiFornitori).ToArray, "ID", "Persona.Denominazione")
    '                    Case "AUT_Super".ToLower
    '                        TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Sup", TipoGenerico.TipiGenerici.Fornitore))
    '                        StrumentiControllo.RiempiAutoCompleter(_aut.AutoCompleterItems, _
    '                                                                 FornitoreController.GetFornitori(_aut.Text, TipiFornitori).ToArray, "ID", "Persona.Denominazione")
    '                    Case "AUT_CLO".ToLower
    '                        TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "CLO", TipoGenerico.TipiGenerici.Fornitore))
    '                        StrumentiControllo.RiempiAutoCompleter(_aut.AutoCompleterItems, _
    '                                                                 FornitoreController.GetFornitori(_aut.Text, TipiFornitori).ToArray, "ID", "Persona.Denominazione")
    '                    Case "AUT_Gestore".ToLower
    '                        TipiFornitori.Add(TipoGenericoController.GetOggetto(dm, "Enti", TipoGenerico.TipiGenerici.Fornitore))
    '                        StrumentiControllo.RiempiAutoCompleter(_aut.AutoCompleterItems, _
    '                                                                 FornitoreController.GetFornitori(_aut.Text, TipiFornitori).ToArray, "ID", "Persona.Denominazione")
    '                End Select

    '            Catch ex As Exception
    '            Finally
    '                dm.Dispose()
    '            End Try
    '        Else
    '            Dim _Tratta As Zona = ValoreDB
    '            Select Case _aut.ID.ToLower
    '                Case "AUT_Regione".ToLower
    '                    HD_Regione.Value = ""
    '                    AUT_Provincia.Text = ""
    '                    AUT_Comune.Text = ""
    '                    HD_Provincia.Value = ""
    '                    HD_Comune.Value = ""
    '                    GestioneOgetti.ScriviProprieta(_Tratta, "IDRegione", HD_Regione.Value)
    '                    GestioneOgetti.ScriviProprieta(_Tratta, "Regione", AUT_Regione.Text)
    '                    GestioneOgetti.ScriviProprieta(_Tratta, "IdProvincia", HD_Provincia.Value)
    '                    GestioneOgetti.ScriviProprieta(_Tratta, "Provincia", AUT_Provincia.Text)
    '                    GestioneOgetti.ScriviProprieta(_Tratta, "IdComune", HD_Comune.Value)
    '                    GestioneOgetti.ScriviProprieta(_Tratta, "Comune", AUT_Comune.Text)
    '                Case "AUT_Provincia".ToLower
    '                    HD_Provincia.Value = ""
    '                    AUT_Comune.Text = ""
    '                    HD_Comune.Value = ""
    '                    GestioneOgetti.ScriviProprieta(_Tratta, "IdProvincia", HD_Provincia.Value)
    '                    GestioneOgetti.ScriviProprieta(_Tratta, "Provincia", AUT_Provincia.Text)
    '                    GestioneOgetti.ScriviProprieta(_Tratta, "IdComune", HD_Comune.Value)
    '                    GestioneOgetti.ScriviProprieta(_Tratta, "Comune", AUT_Comune.Text)
    '                Case "AUT_Comune".ToLower
    '                    HD_Comune.Value = ""
    '                    GestioneOgetti.ScriviProprieta(_Tratta, "IdComune", HD_Comune.Value)
    '                    GestioneOgetti.ScriviProprieta(_Tratta, "Comune", AUT_Comune.Text)
    '                Case "AUT_Commerciale".ToLower
    '                    ModificaFornitori("Com", _Tratta, Nothing)
    '                    HD_Commerciale.Value = ""
    '                Case "AUT_Referente".ToLower
    '                    ModificaFornitori("Ref", _Tratta, Nothing)
    '                    HD_Referente.Value = ""

    '                Case "AUT_Super".ToLower
    '                    ModificaFornitori("Sup", _Tratta, Nothing)
    '                    HD_Super.Value = ""
    '                Case "AUT_CLO".ToLower
    '                    ModificaFornitori("CLO", _Tratta, Nothing)
    '                    HD_CLO.Value = ""

    '                Case "AUT_Gestore".ToLower
    '                    ModificaFornitori("Enti", _Tratta, Nothing)
    '                    HD_Gestore.Value = ""

    '            End Select
    '            ValoreDB = _Tratta
    '        End If
    '    End If
    'End Sub
    Protected Sub ValueChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As IGeControllo = CType(sender, IGeControllo)
        Dim _Tratta As Zona = ValoreDB
        GestioneOgetti.ScriviProprieta(_Tratta, _control.CampoDB, _control.ValoreDB)
        ValoreDB = _Tratta

    End Sub


    Protected Sub SetItemCompleter(ByVal sender As Object, ByVal e As Object)
        Dim Dm As New SAApplication.DataManager()

        Try
            Dim _aut As GeAutoCompleter = CType(sender, GeAutoCompleter)
            Dim _ID As Integer? = Nothing
            Dim _Tratta As Zona = ValoreDB
            Select Case _aut.ID.ToLower
                Case "AUT_Regione".ToLower
                    AUT_Provincia.Text = ""
                    AUT_Provincia.Valoredb = ""
                    AUT_Comune.Text = ""
                    AUT_Comune.Valoredb = ""
                    GestioneOgetti.ScriviProprieta(_Tratta, "IDRegione", AUT_Provincia.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Tratta, "Regione", AUT_Provincia.Text)
                    GestioneOgetti.ScriviProprieta(_Tratta, "IdProvincia", AUT_Provincia.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Tratta, "Provincia", AUT_Provincia.Text)
                    GestioneOgetti.ScriviProprieta(_Tratta, "IdComune", AUT_Comune.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Tratta, "Comune", AUT_Comune.Text)
                    AUT_Provincia.ContextKey = AUT_Regione.ValoreDB
                Case "AUT_Provincia".ToLower
                    AUT_Comune.Text = ""
                    AUT_Comune.VAloreDB = ""
                    GestioneOgetti.ScriviProprieta(_Tratta, "IdProvincia", AUT_Provincia.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Tratta, "Provincia", AUT_Provincia.Text)
                    GestioneOgetti.ScriviProprieta(_Tratta, "IdComune", AUT_Comune.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Tratta, "Comune", AUT_Comune.Text)
                    AUT_Comune.ContextKey = AUT_Provincia.ValoreDB
                Case "AUT_Comune".ToLower
                    GestioneOgetti.ScriviProprieta(_Tratta, "IdComune", AUT_Comune.ValoreDB)
                    GestioneOgetti.ScriviProprieta(_Tratta, "Comune", AUT_Comune.Text)
                Case "AUT_Gestore".ToLower
                    ModificaFornitori("Enti", _Tratta, CInt(_aut.ValoreDB))
                Case "AUT_Commerciale".ToLower
                    ModificaFornitori("Com", _Tratta, CInt(_aut.ValoreDB))
                Case "AUT_Referente".ToLower
                    ModificaFornitori("Ref", _Tratta, CInt(_aut.ValoreDB))
                Case "AUT_Super".ToLower
                    ModificaFornitori("Sup", _Tratta, CInt(_aut.ValoreDB))
                Case "AUT_CLO".ToLower
                    ModificaFornitori("CLO", _Tratta, CInt(_aut.ValoreDB))
            End Select
            ValoreDB = _Tratta
        Catch ex As Exception
            Throw ex
        Finally
            Dm.Dispose()
        End Try
    End Sub

    Private Function ModificaFornitori(ByVal TipoFornitore As String, ByVal Tratta As Zona, ByVal IDFornitore As Integer?) As Zona
        If IDFornitore.HasValue Then
            Dim NuovoFornitore As Fornitore = FornitoreController.getOggetto(IDFornitore)

            If Tratta.Fornitori IsNot Nothing Then
                Dim index As Integer? = Tratta.Fornitori.FindIndex(Function(Forn) Forn.TipoFornitore.Codice = TipoFornitore)
                If index.HasValue AndAlso index >= 0 Then
                    Tratta.Fornitori(index) = NuovoFornitore
                Else
                    Tratta.Fornitori.Add(NuovoFornitore)
                End If
            Else
                Tratta.Fornitori = New List(Of Fornitore)
                Tratta.Fornitori.Add(NuovoFornitore)
            End If
        Else
            If Tratta.Fornitori IsNot Nothing Then
                Dim index As Integer? = Tratta.Fornitori.FindIndex(Function(Forn) Forn.TipoFornitore.Codice = TipoFornitore)
                If index.HasValue AndAlso index >= 0 Then
                    Tratta.Fornitori.RemoveAt(index)
                End If
            End If
        End If
        Return Tratta
    End Function

End Class