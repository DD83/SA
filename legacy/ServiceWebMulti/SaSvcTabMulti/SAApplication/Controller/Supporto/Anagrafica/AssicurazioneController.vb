Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports System.Text
Imports System
Imports System.Linq
Imports System.Collections
Imports System.Collections.Generic
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti

Namespace Controller.Supporto.Anagrafica

    Public Class AssicurazioneController

#Region "Costruttori"
        Public Shared Function getOggetto(ByVal IdAssicurazione As Integer?) As Assicurazione
            Dim _Assicurazione As Assicurazione = Nothing
            Dim Dm As New DataManager
            Try
                _Assicurazione = getOggetto(Dm, IdAssicurazione)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try

            Return _Assicurazione
        End Function
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IdAssicurazione As Integer?) As Assicurazione
            Dim _StrSql As StringBuilder
            Dim _Assicurazione As Assicurazione = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select a.*,Nome,Cognome,ta.*")
                _StrSql.Append(" from Assicurazioni a")
                _StrSql.Append(" inner join Utenti u on a.idutente=u.idutente")
                _StrSql.Append(" INNER JOIN TipiAssicurazioni ta on a.idtipoassicurazione=ta.idtipoassicurazione")
                _StrSql.Append(" Where IdAssicurazione=" & IdAssicurazione.ToString)

                _Assicurazione = New Assicurazione
                With _Assicurazione
                    .ID = IdAssicurazione
                    .GruppoAssicurativo = New Assicurazione
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        .GetOggetto(DR)
                        .Persona = PersonaController.getOggetto(.Persona.ID)
                        .Liquidatori = FornitoreController.GetFornitoriAssicurazioni(.ID, "Liq")
                        .CentriLiquidazioni = FornitoreController.GetFornitoriAssicurazioni(.ID, "CeLi")
                        .ZoneConsap = ZonaConsapController.GetZoneConsap(.ID)
                        .UtentiSoft = UtenteSoftController.GetUtentiAssicurazione(.ID)
                        .Allegati = RisorsaController.GetRisorse(.ID, String.Empty, "FileAssicurazione", "0")
                        .SediAssicurazioni = SedeAssicurazioneController.ListaSediAssicurazione(DM, .ID)
                        If .IDTariffario.HasValue Then .Tariffari = TariffarioController.GetTariffari(.IDTariffario, Tariffario.Tipologie.Tariffario)
                        If .GruppoAssicurativo.ID.HasValue Then .GruppoAssicurativo = AssicurazioneController.getOggetto(.GruppoAssicurativo.ID)
                    Else
                        Throw New GretaEasyEccezione("Assicurazione non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                    End If
                End With
            End If
            Return _Assicurazione
        End Function
        Public Shared Function getOggettoDaUtente(ByVal IDUtenteAssicurazione As Integer?) As Assicurazione
            Dim _Assicurazione As Assicurazione = Nothing
            Dim Dm As New DataManager
            Try
                _Assicurazione = getOggettoDaUtente(Dm, IDUtenteAssicurazione)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try

            Return _Assicurazione
        End Function
        Public Shared Function getOggettoDaUtente(ByVal DM As DataManager, ByVal IDUtenteAssicurazione As Integer?) As Assicurazione
            Dim _StrSql As StringBuilder
            Dim _Assicurazione As Assicurazione = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select a.*,Nome,Cognome,ta.*")
                _StrSql.Append(" from Assicurazioni a")
                _StrSql.Append(" inner join Utenti u on a.idutente=u.idutente")
                _StrSql.Append(" INNER JOIN TipiAssicurazioni ta on a.idtipoassicurazione=ta.idtipoassicurazione")
                _StrSql.Append(" Where a.idutente=" & IDUtenteAssicurazione.ToString)

                _Assicurazione = New Assicurazione
                With _Assicurazione
                    .Persona.ID = IDUtenteAssicurazione
                    .GruppoAssicurativo = New Assicurazione
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        .GetOggetto(DR)
                        .Persona = PersonaController.getOggetto(.Persona.ID)
                        .Liquidatori = FornitoreController.GetFornitoriAssicurazioni(.ID, "Liq")
                        .CentriLiquidazioni = FornitoreController.GetFornitoriAssicurazioni(.ID, "CeLi")
                        .Allegati = RisorsaController.GetRisorse(.ID, String.Empty, "FileAssicurazione", "0")
                        If .GruppoAssicurativo.ID.HasValue Then .GruppoAssicurativo = AssicurazioneController.getOggetto(.GruppoAssicurativo.ID)
                    Else
                        Throw New GretaEasyEccezione("Assicurazione non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                    End If
                End With
            End If
            Return _Assicurazione
        End Function
#End Region


#Region "Eraditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Assicurazione As Assicurazione) As Assicurazione
            Dim _StrSql As StringBuilder
            If _Assicurazione.ID.HasValue AndAlso _Assicurazione.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _Assicurazione.Persona = PersonaController.Aggiorna(DM, _Assicurazione.Persona)

                    If _Assicurazione.Tariffari.Count > 0 Then
                        If Not _Assicurazione.IDTariffario.HasValue Then
                            Dim _tar As New Tariffario(Tariffario.Tipologie.Tariffario)
                            _tar.Descrizione = _Assicurazione.Persona.Denominazione
                            _tar.DataInizio = Now
                            _tar.IdUtente = _Assicurazione.IDUtente
                            _tar.DataOperazione = Now
                            _tar = TariffarioController.Aggiorna(DM, _tar)
                            _Assicurazione.IDTariffario = _tar.ID
                        End If
                        For Each _t As Tariffario In _Assicurazione.Tariffari
                            _t.Tipologia = Tariffario.Tipologie.DettaglioTariffario
                            _t.IDTariffario = _Assicurazione.IDTariffario
                            _t.IdUtente = _Assicurazione.IDUtente
                            _t.DataOperazione = Now
                            _t = TariffarioController.Aggiorna(DM, _t)
                        Next
                    End If

                    _StrSql = New StringBuilder("SELECT * FROM Assicurazioni Where IDAssicurazione=" & _Assicurazione.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Assicurazione.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)

                        DT = DM.GetDataTable("select * from CollegamentiAssicurazioniFornitori where IDAssicurazione=" & _Assicurazione.ID)
                        Dim _Fornitori As List(Of Fornitore) = _Assicurazione.CentriLiquidazioni
                        _Fornitori.AddRange(_Assicurazione.Liquidatori)
                        For Each DR In DT.Rows
                            Dim IDFornitore As Integer = DR("IDFornitore")
                            Dim index As Integer = _Fornitori.FindIndex(Function(Forn) Forn.ID = IDFornitore)
                            If index < 0 Then DR.Delete()
                        Next

                        For Each _Fornit As Fornitore In _Fornitori
                            Dim DRArr() As DataRow = DT.Select(" IDFornitore=" & _Fornit.ID)
                            If DRArr.Length = 0 Then
                                DR = DT.NewRow
                                DR("IDFornitore") = _Fornit.ID
                                DR("IDAssicurazione") = _Assicurazione.ID
                                DT.Rows.Add(DR)
                            End If
                        Next
                        DM.UpdateDataTable(DT, "select * from CollegamentiAssicurazioniFornitori where IDAssicurazione=" & _Assicurazione.ID)

                        Dim _Zone As List(Of ZonaConsap) = _Assicurazione.ZoneConsap
                        For Each _Zona As ZonaConsap In _Zone
                            _Zona.IDUtente = _Assicurazione.IDUtente
                            _Zona.DataOperazione = Now
                            _Zona.IDAssicurazione = _Assicurazione.ID
                            _Zona = ZonaConsapController.Aggiorna(DM, _Zona)
                        Next
                        _Assicurazione.ZoneConsap = _Zone


                        Dim _UtentiSoft As List(Of UtenteSoft) = _Assicurazione.UtentiSoft
                        For Each _UtenteSoft As UtenteSoft In _UtentiSoft
                            _UtenteSoft.IDUtente = _Assicurazione.IDUtente
                            _UtenteSoft.DataOperazione = Now
                            _UtenteSoft.IDAssicurazione = _Assicurazione.ID
                            _UtenteSoft = UtenteSoftController.Aggiorna(DM, _UtenteSoft)
                        Next
                        _Assicurazione.UtentiSoft = _UtentiSoft

                        _Assicurazione = SetChiavi(_Assicurazione)
                        For Each r As Risorsa In _Assicurazione.Allegati
                            If r.DataCancellazione.HasValue Then
                                RisorsaController.Elimina(r.ID)
                            Else
                                r.Versione = 0
                                r = RisorsaController.Aggiorna(r, False)
                            End If
                        Next


                        For Each sede As SedeAssicurazione In _Assicurazione.SediAssicurazioni
                            sede.IDUtente = _Assicurazione.IDUtente
                            sede.DataOperazione = _Assicurazione.DataOperazione
                            sede.IDAssicurazione = _Assicurazione.ID
                            sede = SedeAssicurazioneController.Aggiorna(DM, sede)
                        Next
                        Dim DTP As DataTable = DM.GetDataTable("select * from CollegamentiSediAssicurazione where IDAssicurazione=" & _Assicurazione.ID)
                        For Each DR In DTP.Rows
                            If DataUtility.EsisteCampoDBNonDBNull(DR, "IDCollegamentoAssicurazioneSede") Then
                                Dim IDColl As Integer = DR("IDCollegamentoAssicurazioneSede")
                                Dim Index As Integer = -1
                                If _Assicurazione.SediAssicurazioni IsNot Nothing AndAlso _Assicurazione.SediAssicurazioni.Count > 0 Then
                                    Index = _Assicurazione.SediAssicurazioni.FindIndex(Function(Dot) Dot.ID.HasValue AndAlso Dot.ID = IDColl)
                                End If
                                If Index < 0 Then
                                    DR("IDUtenteCancellazione") = _Assicurazione.IDUtente
                                    DR("DataCancellazione") = Now

                                End If
                            End If

                        Next
                        DM.UpdateDataTable(DTP, "select * from CollegamentiSediAssicurazione where IDAssicurazione=" & _Assicurazione.ID)
                    End If
                End If
            Else
                _Assicurazione = Inserisci(DM, _Assicurazione)
            End If
            Return _Assicurazione
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Assicurazione As Assicurazione) As Boolean
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Assicurazione As Assicurazione) As Assicurazione
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Assicurazione.IdUtenteCreazione.HasValue Then _Assicurazione.IdUtenteCreazione = _Assicurazione.IDUtente
                If Not _Assicurazione.DataCreazione.HasValue Then _Assicurazione.DataCreazione = Now
                _Assicurazione.Persona.IDUtente = _Assicurazione.IDUtente
                _Assicurazione.Persona.DataOperazione = _Assicurazione.DataOperazione
                _Assicurazione.Persona = PersonaController.Aggiorna(DM, _Assicurazione.Persona)

                If _Assicurazione.Tariffari.Count > 0 Then
                    If Not _Assicurazione.IDTariffario.HasValue Then
                        Dim _tar As New Tariffario(Tariffario.Tipologie.Tariffario)
                        _tar.Descrizione = _Assicurazione.Persona.Denominazione
                        _tar.DataInizio = Now
                        _tar.IdUtente = _Assicurazione.IDUtente
                        _tar.DataOperazione = Now
                        _tar = TariffarioController.Aggiorna(DM, _tar)
                        _Assicurazione.IDTariffario = _tar.ID
                    End If
                    For Each _t As Tariffario In _Assicurazione.Tariffari
                        _t.Tipologia = Tariffario.Tipologie.DettaglioTariffario
                        _t.IDTariffario = _Assicurazione.IDTariffario
                        _t.IdUtente = _Assicurazione.IDUtente
                        _t.DataOperazione = Now
                        _t = TariffarioController.Aggiorna(DM, _t)
                    Next
                End If
                _StrSql = New StringBuilder("SELECT * FROM Assicurazioni Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Assicurazione.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Assicurazione.ID = CInt(DM.ExScalarSql("select @@identity"))
                DT = DM.GetDataTable("select * from CollegamentiAssicurazioniFornitori where IDAssicurazione=" & _Assicurazione.ID)
                Dim _Fornitori As List(Of Fornitore) = _Assicurazione.CentriLiquidazioni
                _Fornitori.AddRange(_Assicurazione.Liquidatori)
                For Each _Fornit As Fornitore In _Fornitori
                    DR = DT.NewRow
                    DR("IDFornitore") = _Fornit.ID
                    DR("IDAssicurazione") = _Assicurazione.ID
                    DT.Rows.Add(DR)
                Next
                DM.UpdateDataTable(DT, "select * from CollegamentiAssicurazioniFornitori where IDAssicurazione=" & _Assicurazione.ID)

                Dim _Zone As List(Of ZonaConsap) = _Assicurazione.ZoneConsap
                For Each _Zona As ZonaConsap In _Zone
                    _Zona.IDUtente = _Assicurazione.IDUtente
                    _Zona.DataOperazione = Now
                    _Zona.IDAssicurazione = _Assicurazione.ID
                    _Zona = ZonaConsapController.Aggiorna(DM, _Zona)
                Next
                _Assicurazione.ZoneConsap = _Zone

                Dim _UtentiSoft As List(Of UtenteSoft) = _Assicurazione.UtentiSoft
                For Each _UtenteSoft As UtenteSoft In _UtentiSoft
                    _UtenteSoft.IDUtente = _Assicurazione.IDUtente
                    _UtenteSoft.DataOperazione = Now
                    _UtenteSoft.IDAssicurazione = _Assicurazione.ID
                    _UtenteSoft = UtenteSoftController.Aggiorna(DM, _UtenteSoft)
                Next
                _Assicurazione.UtentiSoft = _UtentiSoft
                _Assicurazione = SetChiavi(_Assicurazione)
                For Each r As Risorsa In _Assicurazione.Allegati
                    If Not String.IsNullOrEmpty(r.NomeFile) Then
                        r.Versione = 0
                        r = RisorsaController.Aggiorna(r, False)
                    End If
                Next

                For Each sede As SedeAssicurazione In _Assicurazione.SediAssicurazioni
                    sede.IDUtente = _Assicurazione.IDUtente
                    sede.DataOperazione = _Assicurazione.DataOperazione
                    sede.IDAssicurazione = _Assicurazione.ID
                    sede = SedeAssicurazioneController.Aggiorna(DM, sede)
                Next
            End If
            Return _Assicurazione
        End Function
#End Region


#Region "Lista"
        Public Shared Function GetAssicurazioni() As List(Of Assicurazione)
            Dim _List As List(Of Assicurazione) = Nothing
            _List = AssicurazioneController.GetAssicurazioni(Nothing)
            Return _List
        End Function
        Public Shared Function GetAssicurazioni(ByVal CodTipoAssicurazione As String) As List(Of Assicurazione)
            Dim Dm As New DataManager
            Dim _List As List(Of Assicurazione) = Nothing
            Try
                _List = AssicurazioneController.GetAssicurazioni(Dm, CodTipoAssicurazione)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetAssicurazioni(ByVal Dm As DataManager, ByVal CodTipoAssicurazione As String) As List(Of Assicurazione)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select a.*, u.*, vi.*, ta.*, Email.Valore as Email, Tel.Valore as Telefono,Fax.Valore as Fax,Cel.Valore as Cellulare from Assicurazioni A")
            _StrSql.Append(" INNER JOIN UTENTI U ON A.IDUtente=U.IDUtente")
            _StrSql.Append(" INNER JOIN TipiAssicurazioni ta on a.idtipoassicurazione=ta.idtipoassicurazione")
            _StrSql.Append(" LEFT OUTER JOIN VistaIndirizzi vi on u.IDIndirizzoResidenza=vi.IDIndirizzo")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Email on Email.IDUtente=u.IDUtente and Email.Codice='Email' and Email.Predefinito=1")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Tel on Tel.IDUtente=u.IDUtente and Tel.Codice='Tel' and Tel.Predefinito=1")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Fax on Fax.IDUtente=u.IDUtente and Fax.Codice='Fax' and Fax.Predefinito=1")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Cel on Cel.IDUtente=u.IDUtente and Cel.Codice='Cel' and Cel.Predefinito=1")
            If Not String.IsNullOrEmpty(CodTipoAssicurazione) Then _StrSql.Append(" where ta.codice='" & CodTipoAssicurazione & "'")
            _StrSql.Append(" Order by Cognome")
            Return AssicurazioneController.GetLista(Dm, _StrSql.ToString)
        End Function
        'DidoAss_____________________
        Public Shared Function GetListAssicurazioni() As List(Of Assicurazione)
            Dim _StrSql As New StringBuilder
            Dim dt As DataTable
            Using dm As New DataManager
                _StrSql.Append("select IDAssicurazione, Nominativo from VistaAssicurazioni Order by Nominativo")
                dt = dm.GetDataTable(_StrSql.ToString)
            End Using
            Return ListaAss(dt)
        End Function

        Public Shared Function GetAssicurazioniFiglie(IDAssicurazionePadre As Integer?) As List(Of Assicurazione)
            If Not IDAssicurazionePadre.HasValue Then
                Return New List(Of Assicurazione)
            Else
                Dim dm As New DataManager

                Dim _StrSql As New StringBuilder
                _StrSql.Append("select a.*, u.*, vi.*, ta.*, Email.Valore as Email, Tel.Valore as Telefono,Fax.Valore as Fax,Cel.Valore as Cellulare from Assicurazioni A")
                _StrSql.Append(" INNER JOIN UTENTI U ON A.IDUtente=U.IDUtente")
                _StrSql.Append(" INNER JOIN TipiAssicurazioni ta on a.idtipoassicurazione=ta.idtipoassicurazione")
                _StrSql.Append(" LEFT OUTER JOIN VistaIndirizzi vi on u.IDIndirizzoResidenza=vi.IDIndirizzo")
                _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Email on Email.IDUtente=u.IDUtente and Email.Codice='Email' and Email.Predefinito=1")
                _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Tel on Tel.IDUtente=u.IDUtente and Tel.Codice='Tel' and Tel.Predefinito=1")
                _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Fax on Fax.IDUtente=u.IDUtente and Fax.Codice='Fax' and Fax.Predefinito=1")
                _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Cel on Cel.IDUtente=u.IDUtente and Cel.Codice='Cel' and Cel.Predefinito=1")

                _StrSql.Append(" where idassicurazionepadre=" & IDAssicurazionePadre)
                _StrSql.Append(" Order by Cognome")

                Return GetLista(dm, _StrSql.ToString)
            End If

        End Function


        Private Shared Function ListaAss(dt As DataTable) As List(Of Assicurazione)
            Dim lp As List(Of Assicurazione) = Nothing
            Dim p As Assicurazione
            If dt.Rows.Count > 0 Then
                lp = New List(Of Assicurazione)
                For Each dr As DataRow In dt.Rows
                    p = New Assicurazione With {
                                                .ID = Convert.ToInt32(dr("IDAssicurazione")),
                                                .Descrizione = StrConv(dr("Nominativo").ToString, VbStrConv.ProperCase)
                                                }
                    lp.Add(p)
                Next
            End If
            Return lp
        End Function
        '______________________________________

        Private Shared Function GetLista(ByVal DM As DataManager, ByVal _StrSql As String) As List(Of Assicurazione)
            Dim _Assicurazioni As New List(Of Assicurazione)
            Dim _Assicurazione As Assicurazione
            Dim _Persona As Persona

            Dim DT As DataTable = DM.GetDataTable(_StrSql)
            For Each DR As DataRow In DT.Rows
                _Assicurazione = New Assicurazione
                _Assicurazione.GetOggetto(DR)
                _Persona = New Persona
                _Persona.GetOggetto(DR)
                _Persona.IndirizzoResidenza.GetOggetto(DR)
                _Assicurazione.Persona = _Persona
                _Assicurazioni.Add(_Assicurazione)
            Next

            Return _Assicurazioni
        End Function
#End Region

        Public Shared Function getAssicurazione(ByVal IDUtente As Integer?) As Assicurazione
            Dim _Assicurazione As Assicurazione = Nothing
            Dim Dm As New DataManager
            Try
                _Assicurazione = getAssicurazione(Dm, IDUtente)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try


            Return _Assicurazione
        End Function
        Public Shared Function getAssicurazione(ByVal DM As DataManager, ByVal IDUtente As Integer?) As Assicurazione
            Dim _StrSql As StringBuilder
            Dim _Assicurazione As Assicurazione = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder
                _StrSql.Append("Select a.*,Nome,Cognome")
                _StrSql.Append(" from Assicurazioni a")
                _StrSql.Append(" inner join Utenti u on a.idutente=u.idutente")
                _StrSql.Append(" Where a.idutente=" & IDUtente.ToString)

                _Assicurazione = New Assicurazione
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _Assicurazione.GetOggetto(DR)
                    _Assicurazione.Persona = PersonaController.getOggetto(_Assicurazione.Persona.ID)
                    _Assicurazione.Liquidatori = FornitoreController.GetFornitoriAssicurazioni(_Assicurazione.ID, "Liq")
                    _Assicurazione.CentriLiquidazioni = FornitoreController.GetFornitoriAssicurazioni(_Assicurazione.ID, "CeLi")
                    _Assicurazione.Allegati = RisorsaController.GetRisorse(_Assicurazione.ID, "", "FileAssicurazione", "0")
                Else
                    Throw New GretaEasyEccezione("Assicurazione non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _Assicurazione
        End Function
        Public Shared Function getAssicurazioneConsap(ByVal IDPratica As Integer?) As Assicurazione
            Dim _Assicurazione As Assicurazione = Nothing
            Dim Dm As New DataManager
            Try
                _Assicurazione = getAssicurazioneConsap(Dm, IDPratica)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _Assicurazione
        End Function

        Public Shared Function GestioneCentralizzata(ByVal IDAssicurazione As Integer?) As Boolean

            Dim dm As New DataManager
            Try
                Return GestioneCentralizzata(dm, IDAssicurazione)
            Catch ex As Exception
                Throw ex
            Finally
                dm.Dispose()
            End Try

        End Function

        Public Shared Function GestioneCentralizzata(ByVal DM As DataManager, ByVal IDAssicurazione As Integer?) As Boolean
            Dim esito As Boolean = False
            Dim sql As New StringBuilder
            sql.Append(" select ")
            sql.Append(" COUNT(*)  ")
            sql.Append(" from VistaAssicurazioni vp ")
            sql.Append(" where  ")
            sql.Append(" ( ")
            sql.Append(" isnull(vp.NominativoGruppo,'') IN  ")
            sql.Append(" (   ")
            sql.Append(" 'GRUPPO GENERALI'   ")
            sql.Append(" ,'GRUPPO FONDIARIA-SAI'   ")
            sql.Append(" ,'GRUPPO HDI'   ")
            sql.Append(" ,'GRUPPO CATTOLICA'   ")
            sql.Append(" )   ")
            sql.Append(" or  ")
            'sql.Append(" isnull(vp.Nominativo,'') IN  ")
            'sql.Append(" (  ")
            'sql.Append(" 'RSA SUN INSURANCE OFFICE LTD'   ")
            'sql.Append(" ,'ERGO ITALIA SPA'   ")
            'sql.Append(" ,'QUIXA SPA'   ")
            'sql.Append(" ) ")
            'ae: ho messo le condizioni su idAssicurazioni perchè i Nominativi possono cambiarli
            sql.Append(" isnull(vp.idAssicurazione,0) IN  ")
            sql.Append(" (  ")
            sql.Append(" 252   ")    'RSA: ROYAL SUN ALLIANCE  INSURANCE PLC
            sql.Append(" ,285   ")    'ERGO ITALIA SPA'
            sql.Append(" ,301   ")      'QUIXA:  DIRECT QUIXA SYR SAU
            sql.Append(" ) ")

            sql.Append(" ) ")
            sql.Append(" and vp.IDAssicurazione= " & IDAssicurazione)
            Dim n As Integer = DM.ExScalarSql(sql.ToString)
            If n > 0 Then esito = True

            Return esito

        End Function
        Public Shared Function getAssicurazioneConsap(ByVal DM As DataManager, ByVal IDPratica As Integer?) As Assicurazione
            Dim _StrSql As StringBuilder
            Dim _Assicurazione As Assicurazione = Nothing
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _StrSql = New StringBuilder

                _StrSql.Append(" Select ")
                _StrSql.Append(" a.*,u.Nome,u.Cognome")
                _StrSql.Append(" from ")
                _StrSql.Append(" VistaPratiche p")
                _StrSql.Append(" inner join CollegamentiAssicurazioniRegioni car on p.IDRegione=car.IDRegione")
                _StrSql.Append(" inner join Assicurazioni a on car.IDAssicurazione=a.IDAssicurazione")
                _StrSql.Append(" inner join Utenti u on a.idutente=u.idutente")
                _StrSql.Append(" Where p.IDDatiDocumento=" & IDPratica)
                _StrSql.Append(" and car.Cancellato=0")
                _StrSql.Append(" and convert(date,p.DataCreazione) between car.DataInizio and isnull(car.datafine,p.DataCreazione)")


                _Assicurazione = New Assicurazione
                _Assicurazione.GruppoAssicurativo = New Assicurazione
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _Assicurazione.GetOggetto(DR)
                    _Assicurazione.Persona = PersonaController.getOggetto(_Assicurazione.Persona.ID)
                    '_Assicurazione.Liquidatori = FornitoreController.GetFornitoriAssicurazioni(_Assicurazione.ID, "Liq")
                    '_Assicurazione.CentriLiquidazioni = FornitoreController.GetFornitoriAssicurazioni(_Assicurazione.ID, "CeLi")
                    '_Assicurazione.Allegati = RisorsaController.GetRisorse(_Assicurazione.ID, "", "FileAssicurazione", "0")
                    If _Assicurazione.GruppoAssicurativo.ID.HasValue Then _Assicurazione.GruppoAssicurativo = AssicurazioneController.getOggetto(_Assicurazione.GruppoAssicurativo.ID)
                Else
                    Throw New GretaEasyEccezione("Assicurazione non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _Assicurazione
        End Function
        Public Shared Function RicercaAssicurazioni(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Assicurazione)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe)
            _StrSql.Append("  a.*, u.*, vi.*, ta.*, Email.Valore as Email, Tel.Valore as Telefono,Fax.Valore as Fax,Cel.Valore as Cellulare from Assicurazioni A")
            _StrSql.Append(" INNER JOIN UTENTI U ON A.IDUtente=U.IDUtente")
            _StrSql.Append(" INNER JOIN TipiAssicurazioni ta on a.idtipoassicurazione=ta.idtipoassicurazione")
            _StrSql.Append(" LEFT OUTER JOIN VistaIndirizzi vi on u.IDIndirizzoResidenza=vi.IDIndirizzo")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Email on Email.IDUtente=u.IDUtente and Email.Codice='Email' and Email.Predefinito=1")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Tel on Tel.IDUtente=u.IDUtente and Tel.Codice='Tel' and Tel.Predefinito=1")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Fax on Fax.IDUtente=u.IDUtente and Fax.Codice='Fax' and Fax.Predefinito=1")
            _StrSql.Append(" LEFT OUTER JOIN VistaContattiUtenti Cel on Cel.IDUtente=u.IDUtente and Cel.Codice='Cel' and Cel.Predefinito=1")
            _StrSql.Append(" where 1=1")
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Persona.Denominazione".ToLower
                        _StrSql.Append(" AND u.cognome + isnull(', ' + u.nome,'') like '%" & _HashTable(Prop).ToString & "%'")
                    Case "TipoAssicurazione.Codice".ToLower
                        _StrSql.Append(" AND ta.codice ='" & _HashTable(Prop).ToString & "'")
                End Select
            Next
            _StrSql.Append(" Order by Cognome")
            Return AssicurazioneController.GetLista(DM, _StrSql.ToString)
        End Function


        Public Shared Function SetChiavi(ByVal _Assicurazione As Assicurazione) As Assicurazione
            For Each r As Risorsa In _Assicurazione.Allegati
                With r
                    .Chiave1 = _Assicurazione.ID
                    .Chiave2 = String.Empty
                    .Chiave3 = "FileAssicurazione"
                    .Chiave4 = "0"
                End With
            Next

            Return _Assicurazione
        End Function

    End Class
End Namespace
