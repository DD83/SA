Imports System.Collections.Generic
Imports System.Text
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Eccezioni
Imports System.IO
Imports SAApplication.Utility

Namespace Controller.Supporto
    Public Class FascicoloController
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As Fascicolo
            Dim DM As New DataManager
            Dim _Fascicolo As Fascicolo = Nothing
            Try
                _Fascicolo = GetOggetto(DM, IDUtente, IDDatiDocumento)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
                DM = Nothing
            End Try
            Return _Fascicolo
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As Fascicolo
            Dim _Fascicolo As Fascicolo = Nothing
            _Fascicolo = New Fascicolo
            _Fascicolo.IDDatiDocumento = IDDatiDocumento
            _Fascicolo.IDUtente = IDUtente
            Dim _StrSql As New StringBuilder
            If IDDatiDocumento.HasValue Then

                _StrSql.Append(" Select")
                _StrSql.Append(" D.IDDatiDocumento")
                _StrSql.Append(" ,Convert(bit,Min(convert(int,Fasc_SoloGenerati))) AS SoloGenerati ")
                _StrSql.Append(" ,Convert(bit,Min(convert(int,Fasc_SoloLavorati))) AS SoloLavorati")
                _StrSql.Append(" ,Convert(bit,Max(convert(int,Fasc_Visualizza))) AS Visualizza")
                _StrSql.Append(" ,Convert(bit,Max(convert(int,Fasc_Modifica))) AS Modifica")
                _StrSql.Append(" ,Convert(bit,Max(convert(int,Fasc_ProteggiVecchi))) AS ProteggiVecchi")
                _StrSql.Append(" ,Convert(bit,Max(convert(int,Fasc_AggiuntaObbligatoria))) AS AggiuntaObbligatoria")
                _StrSql.Append(" ,Convert(bit,Max(convert(int,Fasc_VisualizzaNoteInterne))) AS VisualizzaNoteInterne")
                _StrSql.Append(" ,Convert(bit,Max(convert(int,Fasc_MostraPulsanti))) AS MostraPulsanti")
                _StrSql.Append(" from DatiDocumenti D with(nolock) ")
                _StrSql.Append(" INNER JOIN SicurezzaDocumenti SD  with(nolock) ON SD.IDDocumento=D.IDDocumento")
                _StrSql.Append(" INNER JOIN SicurezzaRuoloOrganizzativoAccesso SROA ON SROA.IDSicurezzaDocumento=SD.IDSicurezzaDocumento")
                _StrSql.Append(" INNER JOIN")
                _StrSql.Append("   (select IDRuoloOrganizzativo from ")
                _StrSql.Append("   RuoliOrganizzativi_Utenti ")
                _StrSql.Append("   where idutente=" & _Fascicolo.IDUtente)
                _StrSql.Append("   UNION")
                _StrSql.Append("   select IDRuoloOrganizzativo from RuoliOrganizzativi_Ruoli ROR ")
                _StrSql.Append("   INNER JOIN UtentiCommittenti UC ON ROR.IDRuolo=UC.IDRuolo and (UC.idutente=" & _Fascicolo.IDUtente & " or " & _Fascicolo.IDUtente & "=-1) )")
                _StrSql.Append("   ROU ON SROA.IDRuoloOrganizzativo=ROU.IDRuoloOrganizzativo ")

                _StrSql.Append(" where")
                _StrSql.Append(" D.IDDatiDocumento=" & _Fascicolo.IDDatiDocumento.ToString)
                _StrSql.Append(" group by d.IDDatiDocumento")
                _StrSql.Append(" having Max(convert(int,Fasc_Visualizza))>0")

                _Fascicolo = GetFascicolo(DM, _Fascicolo, _StrSql)

            End If
            Return _Fascicolo
        End Function

        Public Shared Function GetOggetto(ByVal _DM As DataManager, ByVal IDTraccia As Integer) As Fascicolo
            Dim _Fascicolo As Fascicolo = Nothing
            _Fascicolo = New Fascicolo
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select N.IDDatiDocumento,   ")
            _StrSql.Append(" convert(bit,Max(convert(int,Fasc_Visualizza))) AS Visualizza,  ")
            _StrSql.Append(" convert(bit,Max(convert(int,Fasc_Modifica))) AS Modifica, ")
            _StrSql.Append("  convert(bit,Max(convert(int,Fasc_ProteggiVecchi))) AS ProteggiVecchi,  ")
            _StrSql.Append(" convert(bit,Max(convert(int,Fasc_AggiuntaObbligatoria))) AS AggiuntaObbligatoria,  ")
            _StrSql.Append(" convert(bit,Max(convert(int,Fasc_VisualizzaNoteInterne))) AS VisualizzaNoteInterne,  ")
            _StrSql.Append(" convert(bit,Max(convert(int,Fasc_MostraPulsanti))) AS Inserisci,  ")
            _StrSql.Append(" convert(bit,Max(convert(int,Fasc_SoloGenerati))) AS SoloGenerati  ")
            _StrSql.Append(" from ")
            _StrSql.Append(" Step S with(nolock) ")
            _StrSql.Append(" INNER JOIN NaStro N with(nolock)  ON S.IDStep=N.IDStep ")
            _StrSql.Append(" where IDNastro= " & IDTraccia)
            _StrSql.Append(" group by N.IDDatiDocumento  ")
            _StrSql.Append(" having Max(convert(int,Fasc_Visualizza))>0")

            _Fascicolo = GetFascicolo(_DM, _Fascicolo, _StrSql)
            Return _Fascicolo
        End Function

        Public Shared Function GetOggetto(ByVal _DM As DataManager, ByVal _IDUtente As Integer?, ByVal _IDStep As Integer, ByVal _IDDatiDocumento As Integer?) As Fascicolo
            Dim _Fascicolo As Fascicolo = Nothing
            _Fascicolo = New Fascicolo
            _Fascicolo.IDUtente = _IDUtente
            _Fascicolo.IDDatiDocumento = _IDDatiDocumento
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select IDStep,")
            _StrSql.Append(" convert(bit,Max(convert(int,Fasc_Visualizza))) AS Visualizza, ")
            _StrSql.Append(" convert(bit,Max(convert(int,Fasc_Modifica))) AS Modifica, ")
            _StrSql.Append(" convert(bit,Max(convert(int,Fasc_ProteggiVecchi))) AS ProteggiVecchi, ")
            _StrSql.Append(" convert(bit,Max(convert(int,Fasc_AggiuntaObbligatoria))) AS AggiuntaObbligatoria, ")
            _StrSql.Append(" convert(bit,Max(convert(int,Fasc_VisualizzaNoteInterne))) AS VisualizzaNoteInterne, ")
            _StrSql.Append(" convert(bit,Max(convert(int,Fasc_MostraPulsanti))) AS Inserisci ")
            _StrSql.Append(" from Step S  with(nolock) ")
            _StrSql.Append(" where IDStep=" & _IDStep)
            _StrSql.Append(" group by IDStep ")
            _StrSql.Append(" having Max(convert(int,Fasc_Visualizza))>0")


            _Fascicolo = GetFascicolo(_DM, _Fascicolo, _StrSql)


            'Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)
            'If DT.Rows.Count > 0 Then
            '    Dim DR As DataRow = DT.Rows(0)
            '    _Fascicolo.GetOggetto(DR)
            '    Dim _Sicurezza As New Sicurezza
            '    _Sicurezza.GetOggetto(DR)
            '    _Fascicolo.Sicurezza = _Sicurezza
            'End If
            'If _IDDatiDocumento.HasValue Then
            '    _Fascicolo.ElementiFascicolo = FascicoloController.GetElementiDocumenti(_Fascicolo.IDUtente, _Fascicolo.IDDatiDocumento)
            '    _Fascicolo.ElementiFascicolo = FascicoloController.GetElementiAllegati(_Fascicolo.IDUtente, _Fascicolo.IDDatiDocumento)
            '    _Fascicolo.ElementiFascicolo = FascicoloController.GetElementiNote(_Fascicolo.IDUtente, _Fascicolo.IDDatiDocumento)
            '    _Fascicolo.ElementiFascicolo = FascicoloController.GetElementiProtocolli(_Fascicolo.IDUtente, _Fascicolo.IDDatiDocumento)
            'End If
            Return _Fascicolo
        End Function
        Private Shared Function GetFascicolo(ByVal _DM As DataManager, ByVal _Fascicolo As Fascicolo, ByVal _StrSql As StringBuilder) As Fascicolo
            If _DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim DT As DataTable = _DM.GetDataTable(_StrSql.ToString)

            If DT.Rows.Count > 0 Then
                Dim DR As DataRow = DT.Rows(0)
                _Fascicolo.GetOggetto(DR)
                Dim _Sicurezza As New Sicurezza
                _Sicurezza.GetOggetto(DR)
                _Fascicolo.Sicurezza = _Sicurezza
                If _Fascicolo.IDDatiDocumento.HasValue Then _
                _Fascicolo.ElementiFascicolo = FascicoloController.GetElementi(_DM, _Fascicolo.IDUtente, _Fascicolo.IDDatiDocumento)

            Else
                Throw New GretaEasyEccezione("Fscicolo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
            Return _Fascicolo

        End Function

#Region "Interfaccia IOggetto"


        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Fascicolo As Fascicolo) As Fascicolo
            Dim _StrSql As New StringBuilder

            For index As Integer = 0 To _Fascicolo.ElementiFascicolo.Count - 1
                If Not _Fascicolo.ElementiFascicolo(index).IdUtenteCreazione.HasValue Then _Fascicolo.ElementiFascicolo(index).IdUtenteCreazione = _Fascicolo.IDUtente
                _Fascicolo.ElementiFascicolo(index).IDDatiDocumento = _Fascicolo.IDDatiDocumento
                _Fascicolo.ElementiFascicolo(index) = ElementoFascicoloController.Aggiorna(DM, _Fascicolo.ElementiFascicolo(index))
            Next

            Return _Fascicolo
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Fascicolo As Fascicolo) As Boolean
            Dim _StrSql As New StringBuilder
            For index As Integer = 0 To _Fascicolo.ElementiFascicolo.Count - 1
                ElementoFascicoloController.Elimina(DM, _Fascicolo.ElementiFascicolo(index))
            Next
            Return True
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Fascicolo As Fascicolo) As Fascicolo
            Return _Fascicolo
        End Function


#End Region
#Region "Metodi"
        Public Shared Function GetElementi(ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As List(Of ElementoFascicolo)
            Dim _ListaElementi As New List(Of ElementoFascicolo)
            Dim DM As New DataManager
            Try
                _ListaElementi = GetElementi(DM, IDUtente, IDDatiDocumento)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _ListaElementi
        End Function
        Public Shared Function GetElementi(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As List(Of ElementoFascicolo)
            Dim _ListaElementi As New List(Of ElementoFascicolo)
            Dim _StrSql As StringBuilder
            _StrSql = New StringBuilder("")
            _StrSql.Append(" select * from VistaElementiFascicolo VF")
            _StrSql.Append(" LEFT OUTER JOIN VistaRisorseImmagini VSI ON ")
            _StrSql.Append(" Chiave1='-1' and chiave2='CollegamentiDocumenti' and Chiave3='Allegato'")
            _StrSql.Append(" and Chiave4=CONVERT(varchar(50),VF.IDCollegamentoDocumenti)")
            _StrSql.Append(" where")
            _StrSql.Append(" IDDatiDocumento=" & IDDatiDocumento)
            _StrSql.Append(" Order by VF.DataInserimento desc")

            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            For Each DR As DataRow In DT.Rows
                Dim _ElementoFascicolo As New ElementoFascicolo()
                _ElementoFascicolo.IDUtente = IDUtente
                _ElementoFascicolo.GetOggetto(DR)
                _ElementoFascicolo.Risorsa.GetOggetto(DR)
                '_ElementoFascicolo.Risorsa = RisorsaController.GetOggetto("-1", "CollegamentiDocumenti", "Allegato", DR("IDCollegamentoDocumenti"))
                Select Case _ElementoFascicolo.TipoCollegamentoDocumenti
                    Case ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                        ElementoFascicoloController.SetChiavi(_ElementoFascicolo)
                    Case ElementoFascicolo.TipiCollegamentoDocumenti.Protocollo
                        ElementoFascicoloController.SetChiavi(_ElementoFascicolo)
                    Case ElementoFascicolo.TipiCollegamentoDocumenti.Documento
                        Try
                            _ElementoFascicolo.DocumentoAllegato = DocumentoController.getOggetto(DM, IDUtente, _ElementoFascicolo.IDDatiDocumentoAllegato)
                        Catch ex As Exception
                            _ElementoFascicolo = Nothing
                        End Try
                End Select
                If _ElementoFascicolo IsNot Nothing Then _ListaElementi.Add(_ElementoFascicolo)
            Next
            Return _ListaElementi
        End Function

        Public Shared Function GetSicurezzaFascicoloPerStato(ByVal IDDocumento As Integer?, ByVal IDUtente As Integer) As Sicurezza
            Dim _Sicurezza As Sicurezza = Nothing
            Dim DM As New DataManager
            Try
                _Sicurezza = GetSicurezzaFascicoloPerStato(DM, IDDocumento, IDUtente)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try

            Return _Sicurezza
        End Function
        Public Shared Function GetSicurezzaFascicoloPerStato(ByVal DM As DataManager, ByVal IDDocumento As Integer?, ByVal IDUtente As Integer) As Sicurezza
            Dim _Sicurezza As Sicurezza = Nothing
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select Convert(bit,Max(convert(int,Modifica))) as Modifica")
            _StrSql.Append(" ,Convert(bit,Max(convert(int,Inserimento))) as Inserimento")
            _StrSql.Append(" ,Convert(bit,Max(convert(int,Elimina))) as Elimina")
            _StrSql.Append(" from ")
            _StrSql.Append(" VistaDocumenti D")
            _StrSql.Append(" INNER JOIN SicurezzaDocumenti SD  with(nolock) ON SD.IDDocumento=D.IDDocumento")
            _StrSql.Append(" INNER JOIN SicurezzaRuoloOrganizzativoAccesso SROA ON SROA.IDSicurezzaDocumento=SD.IDSicurezzaDocumento")
            _StrSql.Append(" INNER JOIN (")
            _StrSql.Append(" select IDRuoloOrganizzativo")
            _StrSql.Append(" from")
            _StrSql.Append("  RuoliOrganizzativi_Utenti ROU ")
            _StrSql.Append("  where")
            _StrSql.Append("  ROU.idutente=" & IDUtente)
            _StrSql.Append("  UNION")
            _StrSql.Append("  select IDRuoloOrganizzativo")
            _StrSql.Append(" from")
            _StrSql.Append(" RuoliOrganizzativi_Ruoli ROR")
            _StrSql.Append(" INNER JOIN UtentiCommittenti UC ON ROR.IDRuolo=UC.IDRuolo and UC.idutente=" & IDUtente)
            _StrSql.Append("  ) RO ON SROA.IDRuoloOrganizzativo=RO.IDRuoloOrganizzativo ")
            _StrSql.Append(" INNER JOIN SicurezzaFascicoloStati SFS ON SROA.IDSicurezzaRuoloOrganizzativoAccesso=SFS.IDSicurezzaRuoloOrganizzativoAccesso")
            _StrSql.Append(" and d.IDStatoDocumento=SFS.IDStato")
            _StrSql.Append(" where")
            _StrSql.Append(" IDDatiDocumento=" & IDDocumento)
            Dim Dt As DataTable = DM.GetDataTable(_StrSql.ToString)
            If Dt.Rows.Count > 0 Then
                If DataUtility.EsisteCampoDBNonDBNull(Dt.Rows(0), "Modifica") Or _
                    DataUtility.EsisteCampoDBNonDBNull(Dt.Rows(0), "Inserimento") Or _
                    DataUtility.EsisteCampoDBNonDBNull(Dt.Rows(0), "Elimina") Then
                    _Sicurezza = New Sicurezza
                    _Sicurezza.GetOggetto(Dt.Rows(0))
                End If
            End If
            Return _Sicurezza
        End Function

        Public Shared Function GetSicurezzaFascicolo(ByVal IDDocumento As Integer?, ByVal IDRuoloOrganizzativo As Integer?) As Sicurezza
            Dim _Sicurezza As New Sicurezza
            Dim _StrSql As StringBuilder
            Dim DM As New DataManager
            Try
                _StrSql = New StringBuilder("")
                _StrSql.Append(" select ")
                _StrSql.Append(" Fasc_Visualizza , ")
                _StrSql.Append(" Fasc_Modifica , ")
                _StrSql.Append(" Fasc_ProteggiVecchi , ")
                _StrSql.Append(" Fasc_AggiuntaObbligatoria  , ")
                _StrSql.Append(" Fasc_SoloGenerati , ")
                _StrSql.Append(" Fasc_MostraPulsanti  ")
                _StrSql.Append(" from SicurezzaRuoloOrganizzativoAccesso SROA ")
                _StrSql.Append(" INNER JOIN  SicurezzaDocumenti SD ON SROA.IDSicurezzaDocumento=SD.IDSicurezzaDocumento ")
                _StrSql.Append(" where SD.IDDocumento=" & IDDocumento)
                _StrSql.Append(" AND SROA.IDRuoloOrganizzativo=" & IDRuoloOrganizzativo)

                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each DR As DataRow In DT.Rows
                    _Sicurezza.GetOggetto(DR)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Sicurezza
        End Function
        Public Shared Function AggiornaSicurezzaFascicolo(ByVal IDSicurezzaDocumento As Integer?, ByVal IDRuoloOrganizzativo As Integer?, ByVal _Sicurezza As Sicurezza) As Sicurezza
            Dim _StrSql As StringBuilder
            Dim DM As New DataManager
            Try
                _StrSql = New StringBuilder("")
                _StrSql.Append(" select * ")
                _StrSql.Append(" from SicurezzaRuoloOrganizzativoAccesso SROA ")
                _StrSql.Append(" where SROA.IDSicurezzaDocumento=" & IDSicurezzaDocumento)
                _StrSql.Append(" AND SROA.IDRuoloOrganizzativo=" & IDRuoloOrganizzativo)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = Nothing
                If DT.Rows.Count > 0 Then
                    DR = DT.Rows(0)
                    DR("IDSicurezzaDocumento") = IDSicurezzaDocumento
                    DR("IDRuoloOrganizzativo") = IDRuoloOrganizzativo
                    DR = _Sicurezza.PutOggetto(DR)
                Else
                    DR = DT.NewRow
                    DR = _Sicurezza.PutOggetto(DR)
                    DR("IDSicurezzaDocumento") = IDSicurezzaDocumento
                    DR("IDRuoloOrganizzativo") = IDRuoloOrganizzativo
                    DT.Rows.Add(DR)
                End If
                DM.UpdateDataTable(DT, _StrSql.ToString)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Sicurezza
        End Function
#End Region
    End Class
End Namespace
