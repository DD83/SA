Imports System.Text
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Namespace Controller.Supporto.Anagrafica
    Public Class TipoGenericoController
        Public Shared Function GetOggetto(ByVal Codice As String, ByVal Tipo As TipoGenerico.TipiGenerici) As TipoGenerico
            Dim _TipoGenerico As TipoGenerico = Nothing
            Dim DM As New DataManager
            Try
                _TipoGenerico = GetOggetto(DM, Codice, Tipo)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _TipoGenerico
        End Function


        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal Codice As String, ByVal Tipo As TipoGenerico.TipiGenerici) As TipoGenerico
            Dim _TipoGenerico As TipoGenerico = Nothing
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoGenerico = New TipoGenerico
                _TipoGenerico.Codice = Codice
                _TipoGenerico.Tipo = Tipo
                _StrSql = New StringBuilder
                _StrSql.Append(" SELECT * from " & _TipoGenerico.Tabella & " where Codice='" & Codice & "'")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _TipoGenerico.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("TipoGenerico non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _TipoGenerico
        End Function


        Public Shared Function GetOggetto(ByVal ID As Integer, ByVal Tipo As TipoGenerico.TipiGenerici) As TipoGenerico
            Dim _TipoGenerico As TipoGenerico = Nothing
            Dim DM As New DataManager
            Try
                _TipoGenerico = GetOggetto(DM, ID, Tipo)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _TipoGenerico
        End Function


        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal ID As Integer, ByVal Tipo As TipoGenerico.TipiGenerici) As TipoGenerico
            Dim _TipoGenerico As TipoGenerico = Nothing
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoGenerico = New TipoGenerico
                _TipoGenerico.ID = ID
                _TipoGenerico.Tipo = Tipo
                _StrSql = New StringBuilder
                _StrSql.Append(" SELECT * from " & _TipoGenerico.Tabella & " where " & _TipoGenerico.IDTabella & "=" & ID & "")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _TipoGenerico.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("TipoGenerico non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _TipoGenerico
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _TipoGenerico As TipoGenerico) As TipoGenerico
            Dim _StrSql As StringBuilder
            If _TipoGenerico.ID.HasValue AndAlso _TipoGenerico.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM " & _TipoGenerico.Tabella & " Where " & _TipoGenerico.IDTabella & "=" & _TipoGenerico.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _TipoGenerico.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _TipoGenerico = Inserisci(DM, _TipoGenerico)
            End If
            Return _TipoGenerico
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _TipoGenerico As TipoGenerico) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _TipoGenerico As TipoGenerico) As TipoGenerico
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _TipoGenerico.IdUtenteCreazione.HasValue Then _TipoGenerico.IdUtenteCreazione = _TipoGenerico.IDUtente
                If Not _TipoGenerico.DataCreazione.HasValue Then _TipoGenerico.DataCreazione = Now
                _StrSql = New StringBuilder("SELECT * FROM " & _TipoGenerico.Tabella & " Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _TipoGenerico.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _TipoGenerico.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _TipoGenerico
        End Function


#Region "Shared"
        Public Shared Function GetTipiFornitori(ByVal IDComune As Integer?) As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetTipiFornitori(Dm, IDComune)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetTipiContatti() As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetTipiContatti(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetTipiRichiami() As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetTipiRichiami(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function


        Public Shared Function GetMarcheVeicoli() As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetMarcheVeicoli(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetModelliVeicoli(ByVal IDMarcaVeicolo As Integer?) As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetModelliVeicoli(Dm, IDMarcaVeicolo)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetTitoliPersone() As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetTitoliPersone(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetTipiMateriali() As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetTipiMateriali(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetTipiConvenzioni() As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetTipiConvenzioni(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetTipiConvenzioni(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select IDTipoConvenzione,TipoConvenzione from TipiConvenzioni")

            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.TipoConvenzione)
        End Function



        Public Shared Function GetCasualitaIncidenti() As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetCasualitaIncidenti(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetCasualitaIncidenti(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * from CasualitaIncidenti")

            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.CasualitaIncidenti)
        End Function


        Public Shared Function GetStatiAmministrativi() As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetStatiAmministrativi(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetStatiAmministrativi(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * from StatiAmministrativi order by IDStatoAmministrativo")

            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.StatoAmministrativo)
        End Function


        Public Shared Function GetTipiRateizzazioni() As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetTipiRateizzazioni(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetTipiRateizzazioni(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * from TipiRateizzazioni")

            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.TipoRateizzazione)
        End Function

        Public Shared Function GetDettagliStatiAmministrativi() As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetDettagliStatiAmministrativi(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetDettagliStatiAmministrativi(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * from DettagliStatiAmministrativi order by IDDettaglioStatoAmministrativo")

            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.DettaglioStatoAmministrativo)
        End Function
        Public Shared Function GetTitoliPersone(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select IDTitolo,Titolo from Titoli")
            _StrSql.Append("  Order by Titolo")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.TitoloPersona)
        End Function
        Public Shared Function GetTipiFornitori(ByVal DM As DataManager, ByVal IDComune As Integer?) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * from (")
            _StrSql.Append("select distinct T.IDTipoFornitore,T.TipoFornitore,T.Codice from TipiFornitori T")
            If IDComune.HasValue Then
                _StrSql.Append(" INNER JOIN VistaFornitoriPerZona v ON T.IDTipoFornitore=v.IDTipoFornitore")
                _StrSql.Append(" Where v.IDComune=" & IDComune)
            End If
            _StrSql.Append("  UNION ")
            _StrSql.Append("  select distinct T.IDTipoFornitore,T.TipoFornitore,T.Codice from TipiFornitori T")
            _StrSql.Append("  where")
            _StrSql.Append("  Codice='EntConv' ) T")
            _StrSql.Append("  Order by TipoFornitore")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.Fornitore)
        End Function

        Public Shared Function GetMarcheVeicoli(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("SELECT * from MarcheVeicoli order by Marca")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.MarcaVeicolo)
        End Function
        Public Shared Function GetModelliVeicoli(ByVal DM As DataManager, ByVal IDMarcaVeicolo As Integer?) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("SELECT Mov.IDMarcaVeicolo,Marca,MOV.IDModelloVeicolo,Modello from ModelliVeicoli MOV ")
            _StrSql.Append(" INNER JOIN MarcheVeicoli MV ON MOV.IDMarcaVeicolo=MV.IDMarcaVeicolo")
            If IDMarcaVeicolo.HasValue Then
                _StrSql.Append(" Where MV.IDMarcaVeicolo=" & IDMarcaVeicolo.ToString)
            End If
            _StrSql.Append("  Order by Marca,Modello")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.ModelloVeicolo)
        End Function
        Public Shared Function GetTipiContatti(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select IDTipoContatto,TipoContatto from TipiContatti")
            _StrSql.Append("  Order by TipoContatto")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.Contatto)
        End Function
        Public Shared Function GetTipiRichiami(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select IDTipoRichiamo,TipoRichiamo from TipiRichiami")
            _StrSql.Append("  Order by IDTipoRichiamo")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.Contatto)
        End Function
        Public Shared Function GetTipiMateriali(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct IDTipoMateriale,TipoMateriale,Codice from TipiMateriali")
            _StrSql.Append("  Order by TipoMateriale")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.Materiale)
        End Function

        Private Shared Function GetLista(ByVal DM As DataManager, ByVal _StrSql As String, ByVal Tipo As TipoGenerico.TipiGenerici) As List(Of TipoGenerico)
            Dim _TipiGenerici As New List(Of TipoGenerico)
            Dim _TipoGenerico As TipoGenerico

            Dim DT As DataTable = DM.GetDataTable(_StrSql)
            For Each DR As DataRow In DT.Rows
                _TipoGenerico = New TipoGenerico
                _TipoGenerico.GetOggetto(DR)
                _TipoGenerico.Tipo = Tipo
                _TipiGenerici.Add(_TipoGenerico)
            Next

            Return _TipiGenerici
        End Function

        Public Shared Function GetFunzioni() As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetFunzioni(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetFunzioni(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select IDFunzione, DescrizioneEstesa from Funzioni Order by DescrizioneEstesa")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.Funzione)
        End Function

        Public Shared Function GetFunzioniPadre() As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetFunzioniPadre(Dm)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetFunzioniPadre(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select distinct f.IDFunzione ")
            _StrSql.Append(" , f.Funzione as DescrizioneEstesa ")
            _StrSql.Append(" from Funzioni as f  ")
            _StrSql.Append(" INNER JOIN Funzioni as ff on ff.IDFunzionePadre = f.IDFunzione ")
            _StrSql.Append(" ORDER BY f.Funzione ")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.Funzione)
        End Function

        Public Shared Function GetRuoli(ByVal _IDCommittente As Integer) As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetRuoli(Dm, _IDCommittente)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetRuoli(ByVal DM As DataManager, ByVal _IDCommittente As Integer) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("Select IDRuolo, Ruolo from Ruoli where idcommittente=" & _IDCommittente & "Order by Ruolo")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.Ruolo)
        End Function

        Public Shared Function GetTipiPagamenti(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct T.IDTipoPagamento,T.TipoPagamento from TipiPagamenti T")
            _StrSql.Append("  Order by IDTipoPagamento")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.TipiPagamenti)
        End Function


        Public Shared Function GetCategorieModelliDocumenti(ByVal IDCommittente As Integer) As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetCategorieModelliDocumenti(Dm, IDCommittente)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetCategorieModelliDocumenti(ByVal DM As DataManager, ByVal IDCommittente As Integer) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder

            _StrSql.Append("Select * from TipiDocumenti" & _
                           " Where IDCommittente=" & IDCommittente & " Order by TipoDocumento")

            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.CategoriaModelloDocumento)
        End Function

        Public Shared Function GetCategorieModelliDocumenti(ByVal IDCommittente As Integer, ByVal IDUtente As Integer) As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetCategorieModelliDocumenti(Dm, IDCommittente, IDUtente)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetCategorieModelliDocumenti(ByVal DM As DataManager, ByVal IDCommittente As Integer, ByVal IDUtente As Integer) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder

            _StrSql.Append(" SELECT distinct TD.*")
            _StrSql.Append(" FROM Documenti D ")
            _StrSql.Append(" INNER JOIN TipiDocumenti TD ON D.IDTipoDocumento=TD.IDTipoDocumento ")
            _StrSql.Append(" INNER JOIN ")
            _StrSql.Append(" (")
            _StrSql.Append("  Select SD.* from SicurezzaDocumenti SD ")
            _StrSql.Append(" INNER JOIN AutorizzazioniDocumenti ASD ON ")
            _StrSql.Append(" SD.IDSicurezzaDocumento=ASD.IDSicurezzaDocumento AND Visualizza=1  ")
            _StrSql.Append(" LEFT OUTER JOIN RuoliOrganizzativi_Utenti ROU ON ASD.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo and idutente=" & IDUtente)
            _StrSql.Append(" LEFT OUTER JOIN ")
            _StrSql.Append(" (select ROR.* from")
            _StrSql.Append(" RuoliOrganizzativi_Ruoli ROR  ")
            _StrSql.Append("  INNER JOIN UtentiCommittenti UC ON ROR.IDRuolo=UC.IDRuolo and UC.idutente=" & IDUtente & ") ROR ON ASD.IDRuoloOrganizzativo=ROR.IDRuoloOrganizzativo")
            _StrSql.Append(" ")
            _StrSql.Append(" where (ROU.IDRuoloOrganizzativo is not null OR ROR.IDRuolo is not null)")
            _StrSql.Append("  )")
            _StrSql.Append(" SD ON D.IDDocumento=SD.IDDocumento ")
            _StrSql.Append(" Where D.IDCommittente=" & IDCommittente.ToString)
            _StrSql.Append(" order by TipoDocumento")

            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.CategoriaModelloDocumento)
        End Function

        Public Shared Function GetCategorieWorkFlow(ByVal IDCommittente As Integer) As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetCategorieWorkFlow(Dm, IDCommittente)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function
        Public Shared Function GetCategorieWorkFlow(ByVal DM As DataManager, ByVal IDCommittente As Integer) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select IDCategoriaWorkFlow,CategoriaWorkFlow from CategorieWorkFlow where IDCommittente=" & IDCommittente.ToString)
            _StrSql.Append("  Order by CategoriaWorkFlow")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.Contatto)
        End Function

        Public Shared Function GetTipiDocumenti(ByVal _IdCommittente As Integer) As List(Of TipoGenerico)
            Dim Dm As New DataManager
            Dim _List As List(Of TipoGenerico) = Nothing
            Try
                _List = TipoGenericoController.GetTipiDocumenti(Dm, _IdCommittente)
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
            Return _List
        End Function

        Public Shared Function GetTipiDocumenti(ByVal DM As DataManager, ByVal _IdCommittente As Integer) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select IDTipoDocumento, TipoDocumento from TipiDocumenti")
            _StrSql.Append("  where IdCommittente = " & _IdCommittente)
            _StrSql.Append("  Order by TipoDocumento")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.CategoriaModelloDocumento)
        End Function

        Public Shared Function GetListaStati(ByVal IDDocumento As Integer?) As List(Of TipoGenerico)
            Dim dm As New DataManager
            Dim r As List(Of TipoGenerico) = Nothing
            Try
                r = GetListaStati(dm, IDDocumento)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return r
        End Function
        Public Shared Function GetListaStati(ByVal DM As DataManager, ByVal IDDocumento As Integer?) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" Select *")
            _StrSql.Append(" from DocumentiStati DS")
            _StrSql.Append(" where IDDocumento = " & IDDocumento)
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.Stati)
        End Function

        Public Shared Function GeListaGradiDanni() As List(Of TipoGenerico)
            Dim dm As New DataManager
            Dim r As List(Of TipoGenerico) = Nothing
            Try
                r = GeListaGradiDanni(dm)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return r
        End Function
        Public Shared Function GeListaGradiDanni(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" Select *")
            _StrSql.Append(" from GradiDanni DS")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.GradoDanno)
        End Function
        Public Shared Function GetGradoDanno(ByVal Descrizione As String) As TipoGenerico
            Dim dm As New DataManager
            Dim r As TipoGenerico = Nothing
            Try
                r = GetGradoDanno(dm, Descrizione)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return r
        End Function
        Public Shared Function GetGradoDanno(ByVal DM As DataManager, ByVal Descrizione As String) As TipoGenerico
            Dim _StrSql As New StringBuilder
            Dim _TipoGenerico As TipoGenerico = Nothing
            _StrSql.Append(" Select *")
            _StrSql.Append(" from GradiDanni DS")
            _StrSql.Append(" Where DS.GradoDanno='" & Descrizione & "'")
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoGenerico = New TipoGenerico
                _TipoGenerico.Tipo = TipoGenerico.TipiGenerici.GradoDanno
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _TipoGenerico.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("TipoGenerico non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _TipoGenerico
        End Function
        Public Shared Function GetGravitaIncidente(ByVal Descrizione As String) As TipoGenerico
            Dim dm As New DataManager
            Dim r As TipoGenerico = Nothing
            Try
                r = GetGravitaIncidente(dm, Descrizione)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return r
        End Function
        Public Shared Function GetGravitaIncidente(ByVal DM As DataManager, ByVal Descrizione As String) As TipoGenerico
            Dim _StrSql As New StringBuilder
            Dim _TipoGenerico As TipoGenerico = Nothing
            _StrSql.Append(" Select *")
            _StrSql.Append(" from GravitaIncidente DS")
            _StrSql.Append(" Where DS.Descrizione='" & Descrizione & "'")
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoGenerico = New TipoGenerico
                _TipoGenerico.Tipo = TipoGenerico.TipiGenerici.GravitaIncidente
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _TipoGenerico.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("TipoGenerico non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _TipoGenerico
        End Function

        Public Shared Function GetTipoChiamante(ByVal Codice As String) As TipoGenerico
            Dim dm As New DataManager
            Dim r As TipoGenerico = Nothing
            Try
                r = GetTipoChiamante(dm, Codice)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return r
        End Function
        Public Shared Function GetTipoChiamante(ByVal DM As DataManager, ByVal Codice As String) As TipoGenerico
            Dim _StrSql As New StringBuilder
            Dim _TipoGenerico As TipoGenerico = Nothing
            _StrSql.Append(" Select *")
            _StrSql.Append(" from TipiChiamanti TC")
            _StrSql.Append(" Where TC.CodiceTipoChiamante='" & Codice & "'")
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoGenerico = New TipoGenerico
                _TipoGenerico.Tipo = TipoGenerico.TipiGenerici.TipoChiamante
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _TipoGenerico.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("TipoGenerico non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _TipoGenerico
        End Function



        Public Shared Function GeListaTipiChiamanti() As List(Of TipoGenerico)
            Dim dm As New DataManager
            Dim r As List(Of TipoGenerico) = Nothing
            Try
                r = GeListaTipiChiamanti(dm)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return r
        End Function
        Public Shared Function GeListaTipiChiamanti(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" Select *")
            _StrSql.Append(" from TipiChiamanti TC")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.TipoChiamante)
        End Function

        Public Shared Function GetMeteo(ByVal Descrizione As String) As TipoGenerico
            Dim dm As New DataManager
            Dim r As TipoGenerico = Nothing
            Try
                r = GetMeteo(dm, Descrizione)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return r
        End Function
        Public Shared Function GetMeteo(ByVal DM As DataManager, ByVal Descrizione As String) As TipoGenerico
            Dim _StrSql As New StringBuilder
            Dim _TipoGenerico As TipoGenerico = Nothing
            _StrSql.Append(" Select *")
            _StrSql.Append(" from Metei DS")
            _StrSql.Append(" Where DS.Meteo='" & Descrizione & "'")
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoGenerico = New TipoGenerico
                _TipoGenerico.Tipo = TipoGenerico.TipiGenerici.Meteo
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _TipoGenerico.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("TipoGenerico non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _TipoGenerico
        End Function

        Public Shared Function GetFondoStradale(ByVal Descrizione As String) As TipoGenerico
            Dim dm As New DataManager
            Dim r As TipoGenerico = Nothing
            Try
                r = GetFondoStradale(dm, Descrizione)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return r
        End Function
        Public Shared Function GetFondoStradale(ByVal DM As DataManager, ByVal Descrizione As String) As TipoGenerico
            Dim _StrSql As New StringBuilder
            Dim _TipoGenerico As TipoGenerico = Nothing
            _StrSql.Append(" Select *")
            _StrSql.Append(" from FondiStradali DS")
            _StrSql.Append(" Where DS.FondoStradale='" & Descrizione & "'")
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoGenerico = New TipoGenerico
                _TipoGenerico.Tipo = TipoGenerico.TipiGenerici.FondoStradale
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _TipoGenerico.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("TipoGenerico non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _TipoGenerico
        End Function



        Public Shared Function GetTipoSoccorso() As List(Of TipoGenerico)
            Dim dm As New DataManager
            Dim r As List(Of TipoGenerico) = Nothing
            Try
                r = GetTipoSoccorso(dm)
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try
            Return r
        End Function
        Public Shared Function GetTipoSoccorso(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" Select *")
            _StrSql.Append(" from TipiSoccorsoVeicolo DS")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.TipoSoccorsoVeicolo)
        End Function

#End Region
        'Public GetMarcheVeico As IEnumerable(Of TipoGenerico) = From _TipoGenerico In GetMarcheVeicoli()
        'Public GetModelliVeico As IEnumerable(Of TipoGenerico) = From _TipoGenerico In GetModelliVeicoli(Nothing)
        'Public GetMate As IEnumerable(Of TipoGenerico) = From _TipoGenerico In GetTipiMateriali()
        'Public GetListaTipiRifiuti As IEnumerable(Of TipoGenerico) = From _TipoGenerico In GetTipiRifiuti("", Nothing)



        Public Shared Function GetTipiVeicoli() As List(Of TipoGenerico)
            Dim _TipiGenerici As List(Of TipoGenerico) = Nothing
            Dim DM As New DataManager
            Try
                _TipiGenerici = GetTipiVeicoli(DM)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _TipiGenerici
        End Function


        Public Shared Function GetTipiVeicoli(ByVal DM As DataManager) As List(Of TipoGenerico)
            Dim _TipoGenerico As TipoGenerico = Nothing
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoGenerico = New TipoGenerico
                _TipoGenerico.Tipo = TipoGenerico.TipiGenerici.MarcaVeicolo
                _StrSql = New StringBuilder
                _StrSql.Append(" SELECT * from TipiVeicoli ")
            End If
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.TipoVeicolo)
        End Function



        Public Shared Function GetMarcaVeicolo(ByVal Descrizione As String) As TipoGenerico
            Dim _TipoGenerico As TipoGenerico = Nothing
            Dim DM As New DataManager
            Try
                _TipoGenerico = GetMarcaVeicolo(DM, Descrizione)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _TipoGenerico
        End Function


        Public Shared Function GetMarcaVeicolo(ByVal DM As DataManager, ByVal Descrizione As String) As TipoGenerico
            Dim _TipoGenerico As TipoGenerico = Nothing
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoGenerico = New TipoGenerico
                _TipoGenerico.DescrizioneTipo = Descrizione
                _TipoGenerico.Tipo = TipoGenerico.TipiGenerici.MarcaVeicolo
                _StrSql = New StringBuilder
                _StrSql.Append(" SELECT * from MarcheVeicoli where Marca='" & Descrizione & "'")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _TipoGenerico.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("TipoGenerico non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _TipoGenerico
        End Function

        Public Shared Function GetModelloVeicolo(ByVal IDMarca As Integer, ByVal Descrizione As String) As TipoGenerico
            Dim _TipoGenerico As TipoGenerico = Nothing
            Dim DM As New DataManager
            Try
                _TipoGenerico = GetModelloVeicolo(DM, IDMarca, Descrizione)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _TipoGenerico
        End Function


        Public Shared Function GetModelloVeicolo(ByVal DM As DataManager, ByVal IDMarca As Integer, ByVal Descrizione As String) As TipoGenerico
            Dim _TipoGenerico As TipoGenerico = Nothing
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoGenerico = New TipoGenerico
                _TipoGenerico.DescrizioneTipo = Descrizione
                _TipoGenerico.Tipo = TipoGenerico.TipiGenerici.ModelloVeicolo
                _StrSql = New StringBuilder
                _StrSql.Append(" SELECT * from ModelliVeicoli where Modello='" & Descrizione & "' AND IDMarcaVeicolo=" & IDMarca)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _TipoGenerico.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("TipoGenerico non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _TipoGenerico
        End Function
        Public Shared Function RicercaModelliVeicoli(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of TipoGenerico)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select  ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe)
            _StrSql.Append(" Mov.IDMarcaVeicolo,Marca,MOV.IDModelloVeicolo,Modello from ModelliVeicoli MOV ")
            _StrSql.Append(" INNER JOIN MarcheVeicoli MV ON MOV.IDMarcaVeicolo=MV.IDMarcaVeicolo")
            _StrSql.Append(" where 1=1")
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "DescrizionePadre".ToLower
                        _StrSql.Append(" AND Marca ='" & _HashTable(Prop).ToString & "'")
                    Case "DescrizioneTipo".ToLower
                        _StrSql.Append(" AND Modello ='" & _HashTable(Prop).ToString & "'")
                End Select
            Next
            _StrSql.Append("  Order by Marca,Modello")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.ModelloVeicolo)
        End Function
        Public Shared Function RicercaMarcheVeicoli(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of TipoGenerico)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select  ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe)
            _StrSql.Append("  * from MarcheVeicoli ")
            _StrSql.Append(" where 1=1")
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "DescrizioneTipo".ToLower
                        _StrSql.Append(" AND Marca ='" & _HashTable(Prop).ToString & "'")
                End Select
            Next
            _StrSql.Append(" order by Marca")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.MarcaVeicolo)
        End Function
        Public Shared Function RicercaMateriali(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of TipoGenerico)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct ")
            If TopRighe.HasValue Then _StrSql.Append(" TOP " & TopRighe)
            _StrSql.Append(" IDTipoMateriale,TipoMateriale,Codice from TipiMateriali")
            _StrSql.Append(" where 1=1")
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Codice".ToLower
                        _StrSql.Append(" AND Codice ='" & _HashTable(Prop).ToString & "'")
                End Select
            Next
            _StrSql.Append("  Order by TipoMateriale")
            Return TipoGenericoController.GetLista(DM, _StrSql.ToString, TipoGenerico.TipiGenerici.Materiale)
        End Function
        Public Shared Function GetStato(ByVal DM As DataManager, ByVal IDDocumento As Integer, ByVal Codice As String) As TipoGenerico
            Dim _TipoGenerico As TipoGenerico = Nothing
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                _TipoGenerico = New TipoGenerico
                _TipoGenerico.Codice = Codice
                _TipoGenerico.Tipo = TipoGenerico.TipiGenerici.Stati
                _StrSql = New StringBuilder
                _StrSql.Append(" SELECT * from DocumentiStati where Codice='" & Codice & "' AND IDDocumento=" & IDDocumento)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    _TipoGenerico.GetOggetto(DR)
                Else
                    Throw New GretaEasyEccezione("TipoGenerico non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _TipoGenerico
        End Function
        Public Shared Function GetTipiAgenzie() As List(Of TipoGenerico)
            Dim _List As List(Of TipoGenerico) = Nothing
            Using dm As New DataManager
                Dim _StrSql As New StringBuilder
                _StrSql.Append("select distinct idTipoAgenzia,TipoAgenzia from TipiAgenzia")
                _StrSql.Append(" Order by TipoAgenzia")
                _List = TipoGenericoController.GetLista(dm, _StrSql.ToString, TipoGenerico.TipiGenerici.TipoAgenzia)
            End Using

            Return _List
        End Function
        Public Shared Function GetTipiCauseSversamento() As List(Of TipoGenerico)
            Dim _List As List(Of TipoGenerico) = Nothing
            Using dm As New DataManager
                Dim _StrSql As New StringBuilder
                _StrSql.Append("select idTipoCausaSversamento,TipoCausaSversamento from TipiCauseSversamento")
                _StrSql.Append(" Order by idTipoCausaSversamento")
                _List = TipoGenericoController.GetLista(dm, _StrSql.ToString, TipoGenerico.TipiGenerici.CauseSversamento)
            End Using

            Return _List
        End Function

        Public Shared Function GetRegimiFiscali() As List(Of TipoGenerico)
            Dim _List As List(Of TipoGenerico) = Nothing
            Using dm As New DataManager
                Dim _StrSql As New StringBuilder
                _StrSql.Append("select  IDTipoRegimeFiscale,DescrizioneTipoRegimeFiscale from TipiRegimiFiscali")
                _StrSql.Append(" Order by ordine")
                _List = TipoGenericoController.GetLista(dm, _StrSql.ToString, TipoGenerico.TipiGenerici.RegimeFiscale)
            End Using

            Return _List
        End Function
        Public Shared Function GetFrequenzeCompensi() As List(Of TipoGenerico)
            Dim _List As List(Of TipoGenerico) = Nothing
            Using dm As New DataManager
                Dim _StrSql As New StringBuilder
                _StrSql.Append("select  IDFrequenzaCompensi,FrequenzaCompensi from FrequenzeCompensi")
                _StrSql.Append(" Order by ordine")
                _List = TipoGenericoController.GetLista(dm, _StrSql.ToString, TipoGenerico.TipiGenerici.FrequenzaCompensi)
            End Using

            Return _List
        End Function

        Public Shared Function GetTipiAnnullamneto() As List(Of TipoGenerico)
            Dim _List As List(Of TipoGenerico) = Nothing
            Using dm As New DataManager
                Dim _StrSql As New StringBuilder
                _StrSql.Append("select  idTipoAnnullamento,TipoAnnullamento from TipiAnnullamenti")
                _List = TipoGenericoController.GetLista(dm, _StrSql.ToString, TipoGenerico.TipiGenerici.TipoAnnullamento)
            End Using

            Return _List
        End Function
    End Class
End Namespace
