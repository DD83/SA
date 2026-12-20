Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel
Imports SAApplication.Oggetti.Supporto
Imports Obj = SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Documenti

' Per consentire la chiamata di questo servizio Web dallo script utilizzando ASP.NET AJAX, rimuovere il commento dalla riga seguente.
' <System.Web.Script.Services.ScriptService()> _
<WebService(Namespace:="http://localhost/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<System.Web.Script.Services.ScriptService()> _
Public Class AutoCompleter
    Inherits System.Web.Services.WebService

    Public Sub New()
        If Not Me.User.Identity.IsAuthenticated Then Throw New Exception("Autenticati")
    End Sub
    <System.Web.Services.WebMethod()> _
    <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetAssicurazioni(ByVal prefixText As String, ByVal count As Integer) As String()

        Dim l As List(Of Obj.Assicurazione) = AssicurazioneController.GetAssicurazioni()
        Dim Elementi As New List(Of String)
        For Each c As Obj.Assicurazione In l
            Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Persona.Denominazione.ToString, c.ID.ToString))
        Next

        Return Elementi.ToArray
    End Function
    <System.Web.Services.WebMethod()> _
   <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetFornitoriTipo(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()

        Dim Elementi As New List(Of String)
        Try
            Dim l As List(Of Obj.Fornitore) = FornitoreController.GetFornitori(prefixText, contextKey, count)
            For Each c As Obj.Fornitore In l
                Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Persona.Denominazione.ToString, c.ID.ToString))
            Next
        Catch ex As Exception
        End Try

        Return Elementi.ToArray
    End Function


    <System.Web.Services.WebMethod()> _
 <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetCorpi(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()

        Dim Elementi As New List(Of String)
        Try
            Dim l As List(Of Obj.Fornitore) = FornitoreController.GetFornitori(prefixText, contextKey, count)
            For Each c As Obj.Fornitore In l
                Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Persona.Denominazione.ToString & " " & c.Persona.IndirizzoResidenza.Comune, c.ID.ToString))
            Next
        Catch ex As Exception
        End Try

        Return Elementi.ToArray
    End Function

    <System.Web.Services.WebMethod()> _
   <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetFornitoriIntervenuti(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()

        Dim Elementi As New List(Of String)
        Try

            Dim IDComune As String = contextKey.Split(",")(0)
            Dim TipoForn As String = contextKey.Split(",")(1)
            Dim IDTipoForn As Integer? = Nothing
            Dim l As List(Of Obj.Fornitore) = Nothing
            Dim Index As Integer? = Nothing
            If Not String.IsNullOrEmpty(IDComune) AndAlso Integer.Parse(IDComune) > -1 Then _
              Index = Integer.Parse(IDComune)
            If Not String.IsNullOrEmpty(TipoForn) AndAlso Not IsNumeric(TipoForn) Then
                l = FornitoreController.GetFornitoriIntervenuti(Index, TipoForn.Split("|"), prefixText, count)
            Else
                If Not String.IsNullOrEmpty(TipoForn) AndAlso Integer.Parse(TipoForn) > -1 Then _
                    IDTipoForn = Integer.Parse(TipoForn)
                l = FornitoreController.GetFornitoriIntervenuti(Index, IDTipoForn, prefixText, count)
            End If

            For Each c As Obj.Fornitore In l
                Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Persona.Denominazione.ToString, c.ID.ToString))
            Next
        Catch ex As Exception

        End Try

        Return Elementi.ToArray
    End Function

    <System.Web.Services.WebMethod()> _
<System.Web.Script.Services.ScriptMethod()> _
    Public Function GetFornitoriCompetenza(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()

        Dim Elementi As New List(Of String)
        Try

            Dim IDUtente As String = contextKey.Split(",")(0)
            Dim TipoForn As String = contextKey.Split(",")(1)
            Dim IDTipoForn As Integer? = Nothing
            Dim l As List(Of Obj.Fornitore) = Nothing
            Dim Index As Integer? = Nothing
            If Not String.IsNullOrEmpty(IDUtente) AndAlso Integer.Parse(IDUtente) > -1 Then _
              Index = Integer.Parse(IDUtente)
            If Not String.IsNullOrEmpty(TipoForn) AndAlso Not IsNumeric(TipoForn) Then
                l = FornitoreController.GetFornitoriCompetenza(Index, TipoForn.Split("|"), prefixText, count)
           
            End If

            For Each c As Obj.Fornitore In l
                Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Persona.Denominazione.ToString & " - " & c.Persona.IndirizzoResidenza.Comune, c.ID.ToString))
            Next
        Catch ex As Exception

        End Try

        Return Elementi.ToArray
    End Function

    <System.Web.Services.WebMethod()> _
  <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetVeicoloFornitore(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()

        Dim Elementi As New List(Of String)
        Try

            If Not String.IsNullOrEmpty(contextKey) Then
                Dim l As List(Of Veicolo) = VeicoloController.GetVeicoliFornitore(Integer.Parse(contextKey), count)
                For Each c As Veicolo In l
                    Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Targa.ToString, c.ID.ToString))
                Next
            End If
        Catch ex As Exception
        End Try

        Return Elementi.ToArray
    End Function

    <System.Web.Services.WebMethod()> _
   <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetRegione(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
        Dim Elementi As New List(Of String)
        Try

            Dim l As List(Of Obj.Zona) = ZonaController.GetRegioni(prefixText, count)
            For Each c As Obj.Zona In l
                Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Regione.ToString, c.IdRegione.ToString))
            Next
        Catch ex As Exception

        End Try

        Return Elementi.ToArray
    End Function

    <System.Web.Services.WebMethod()> _
    <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetProvince(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
        Dim Elementi As New List(Of String)
        Try

            Dim Index As Integer? = Nothing
            If Not String.IsNullOrEmpty(contextKey) AndAlso _
                Integer.Parse(contextKey) > -1 Then Index = Integer.Parse(contextKey)
            Dim l As List(Of Obj.Zona) = ZonaController.GetProvince(Index, prefixText, count)

            For Each c As Obj.Zona In l
                Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Provincia.ToString, c.IdProvincia.ToString))
            Next
        Catch ex As Exception

        End Try

        Return Elementi.ToArray
    End Function

    <System.Web.Services.WebMethod()> _
    <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetLiquidatori(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
        Dim Elementi As New List(Of String)
        Try

            Dim Index As Integer? = Nothing
            If Not String.IsNullOrEmpty(contextKey) AndAlso _
                Integer.Parse(contextKey) > -1 Then Index = Integer.Parse(contextKey)
            Dim l As List(Of Obj.Liquidatore) = LiquidatoreController.GetLiquidatori(prefixText, count)

            For Each c As Obj.Liquidatore In l
                Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Denominazione.ToString, c.ID.ToString))
            Next
        Catch ex As Exception

        End Try

        Return Elementi.ToArray
    End Function

    <System.Web.Services.WebMethod()> _
<System.Web.Script.Services.ScriptMethod()> _
    Public Function GetPecPratica(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
        Dim Elementi As New List(Of String)
        Try

            Dim k() As String = contextKey.Split("_")
            If k.Count = 2 Then
                Dim l As List(Of String) = PraticaController.GetPecPratica(prefixText, k(0), k(1), count)

                For Each c As String In l
                    Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c, c))
                Next
            End If

        Catch ex As Exception

        End Try

        Return Elementi.ToArray
    End Function

    <System.Web.Services.WebMethod()> _
    <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetCentriLiquidazione(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
        Dim Elementi As New List(Of String)
        Try

            Dim Index As Integer? = Nothing
            If Not String.IsNullOrEmpty(contextKey) AndAlso _
                Integer.Parse(contextKey) > -1 Then Index = Integer.Parse(contextKey)
            Dim l As List(Of Obj.Fornitore) = FornitoreController.GetFornitori(prefixText, "CeLi", count)

            For Each c As Obj.Fornitore In l
                Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Persona.Denominazione.ToString, c.ID.ToString))
            Next
        Catch ex As Exception

        End Try

        Return Elementi.ToArray
    End Function
    <System.Web.Services.WebMethod()> _
   <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetComuni(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()

        Dim Elementi As New List(Of String)
        Try
            Dim Index As Integer? = Nothing
            If Not String.IsNullOrEmpty(contextKey) AndAlso Integer.Parse(contextKey) > -1 Then _
               Index = Integer.Parse(contextKey)
            Dim l As List(Of Obj.Zona) = ZonaController.GetComuni(Index, prefixText, count)
            For Each c As Obj.Zona In l
                Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Comune.ToString, c.IdComune.ToString))
            Next
        Catch ex As Exception
            'DM.Dispose()
        End Try

        Return Elementi.ToArray
    End Function

    <System.Web.Services.WebMethod()> _
   <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetNumeroStrada(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()

        Dim Elementi As New List(Of String)
        Try
            Dim Index As Integer? = Nothing
            If Not String.IsNullOrEmpty(contextKey) AndAlso Integer.Parse(contextKey) > -1 Then _
               Index = Integer.Parse(contextKey)
            Dim l As List(Of Obj.Zona) = ZonaController.GetNumeroStrade(Index, Nothing, Nothing, prefixText, count)
            For Each c As Obj.Zona In l
                Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.NumeroStrada.ToString, c.IDStrada.ToString))
            Next
        Catch ex As Exception
        End Try

        Return Elementi.ToArray
    End Function


    <System.Web.Services.WebMethod()> _
    <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetTipiRifiuti(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()

        Dim Elementi As New List(Of String)
        Try
            Dim l As List(Of Obj.TipoRifiuto) = TipoRifiutoController.ListaTipoRifiuti(prefixText, Boolean.Parse(contextKey), count)
            For Each c As Obj.TipoRifiuto In l
                Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Codice.ToString, c.ID.ToString))
            Next
        Catch ex As Exception

        End Try

        Return Elementi.ToArray
    End Function

    '  <System.Web.Services.WebMethod()> _
    '<System.Web.Script.Services.ScriptMethod()> _
    'Public Function GetRuoli(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
    '      Dim l As New List(Of Ruolo)

    '      l = RuoloController.ListaRuoli(contextKey)

    '      Dim Elementi As New List(Of String)

    '      For Each c As Ruolo In l
    '          Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Nome, c.ID.ToString))
    '      Next
    '      Return Elementi.ToArray
    '  End Function
    <System.Web.Services.WebMethod()> _
   <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetUtenti(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
        Dim l As New List(Of Utente)

        l = UtenteController.ListaUtenti(contextKey, False, prefixText, count)

        Dim Elementi As New List(Of String)

        For Each c As Utente In l
            Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Persona.Denominazione, c.Persona.ID.ToString))
        Next
        Return Elementi.ToArray
    End Function
    '    <System.Web.Services.WebMethod()> _
    '  <System.Web.Script.Services.ScriptMethod()> _
    '   Public Function GetUtentiInterni(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
    '        Dim l As New List(Of Utente)

    '        l = UtenteController.ListaUtenti(contextKey, True, prefixText, count)

    '        Dim Elementi As New List(Of String)

    '        For Each c As Utente In l
    '            Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Persona.Denominazione, c.Persona.ID.ToString))
    '        Next
    '        Return Elementi.ToArray
    '    End Function
    '    <System.Web.Services.WebMethod()> _
    ' <System.Web.Script.Services.ScriptMethod()> _
    ' Public Function GetUtentiDominio(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
    '        Dim l As New List(Of Utente)
    '        l = UtenteController.ListaUtentiDominio(contextKey, False, prefixText, count)

    '        Dim Elementi As New List(Of String)

    '        For Each c As Utente In l
    '            Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Persona.Denominazione, c.Persona.ID.ToString))
    '        Next
    '        Return Elementi.ToArray
    '    End Function
    '    <System.Web.Services.WebMethod()> _
    '<System.Web.Script.Services.ScriptMethod()> _
    'Public Function GetUtentiInterniDominio(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
    '        Dim l As New List(Of Utente)
    '        l = UtenteController.ListaUtentiDominio(contextKey, True, prefixText, count)

    '        Dim Elementi As New List(Of String)

    '        For Each c As Utente In l
    '            Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Persona.Denominazione, c.Persona.ID.ToString))
    '        Next
    '        Return Elementi.ToArray
    '    End Function
    '    <System.Web.Services.WebMethod()> _
    '  <System.Web.Script.Services.ScriptMethod()> _
    '  Public Function GetMittenti(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
    '        Dim a As Utente = DirectCast(Me.User, Utente)
    '        Dim l As New List(Of Persona)
    '        If contextKey = "-1" Then
    '            l = PersonaController.ListaMittenti(a.IDDominio, prefixText, count)
    '        Else
    '            l = PersonaController.ListaPersoneFornitoriCommittente(CInt(contextKey), prefixText, count)
    '        End If

    '        Dim Elementi As New List(Of String)

    '        For Each c As Persona In l
    '            Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Cognome, c.ID.ToString))
    '        Next
    '        Return Elementi.ToArray
    '    End Function
    '    <System.Web.Services.WebMethod()> _
    ' <System.Web.Script.Services.ScriptMethod()> _
    ' Public Function GetDestinatari(ByVal prefixText As String, ByVal count As Integer) As String()
    '        Dim a As Utente = DirectCast(Me.User, Utente)
    '        Dim l As New List(Of Persona)
    '        l = PersonaController.ListaDestinatari(a.IDDominio, prefixText, count)
    '        Dim Elementi As New List(Of String)

    '        For Each c As Persona In l
    '            Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Cognome, c.ID.ToString))
    '        Next
    '        Return Elementi.ToArray
    '    End Function
    <System.Web.Services.WebMethod()> _
 <System.Web.Script.Services.ScriptMethod()> _
    Public Function GetModelliDocumenti(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
        Dim a As Utente = DirectCast(Me.User, Utente)
        Dim l As New List(Of ModelloDocumento)

        Dim DM As New SAApplication.DataManager
        Try
            Dim _Hash As New Hashtable
            _Hash.Add("Codice", prefixText)
            l = ModelloDocumentoController.RicercaModelliDocumenti(DM, Integer.Parse(contextKey), a.ID, _Hash, count)
        Catch ex As Exception
        Finally
            DM.Dispose()
        End Try

        Dim Elementi As New List(Of String)

        For Each c As ModelloDocumento In l
            Elementi.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(c.Nome, c.ID.ToString))
        Next
        Return Elementi.ToArray
    End Function
End Class