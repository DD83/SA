Imports SAApplication.Oggetti.Supporto.Pratiche
Imports System.Text
Imports SAApplication.Utility
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Supporto.Anagrafica

Namespace Controller.Supporto.Pratica
    Public Class SoccorsoVeicoloController
        Public Shared Function getOggetto(ByVal DM As DataManager, ByVal IDCollegamentoPraticaVeicolo As Integer?) As SoccorsoVeicolo
            Dim _Soccorso As SoccorsoVeicolo = Nothing
            If DM Is Nothing Then
                Throw New Eccezioni.GretaEasyEccezione("DataManager non trovato", Eccezioni.GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Dim _StrSql As New StringBuilder
                _StrSql.Append("SELECT * FROM SoccorsiVeicoli where IDCollegamentoPraticaVeicolo=" & IDCollegamentoPraticaVeicolo.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _Soccorso = New SoccorsoVeicolo
                    _Soccorso.GetOggetto(DT.Rows(0))
                    _Soccorso.FatturaClienteCartaServizi = GetInfoCartaServizi(DM, _Soccorso.FatturaClienteCartaServizi.IDAgVeicolo.Value)
                Else
                    ' Throw New GretaEasyEccezione("SoccorsoVeicolo non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            End If
            Return _Soccorso
        End Function
        Public Shared Function getOggetto(ByVal IDCollegamentoPraticaVeicolo As Integer?) As SoccorsoVeicolo
            Dim _Soccorso As SoccorsoVeicolo = Nothing
            Dim DM As New DataManager
            Try
                _Soccorso = getOggetto(DM, IDCollegamentoPraticaVeicolo)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Soccorso
        End Function

        Public Shared Function GetInfoCartaServizi(ByVal _Targa As String) As FatturaClienteCartaServizi
            Dim DM As New DataManager()
            Dim c As FatturaClienteCartaServizi = Nothing
            Try
                c = GetInfoCartaServizi(DM, _Targa)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try


            Return c
        End Function

        Public Shared Function GetInfoCartaServizi(ByVal DM As DataManager, ByVal _Targa As String) As FatturaClienteCartaServizi
            Dim _FatturaClienteCartaServizi As FatturaClienteCartaServizi = Nothing
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select VEI.idAgVeicolo,CLI.Cognome+isnull(', '+CLI.Nome,'') ")
            _StrSql.Append(" as NominativoCliente,VEi.Targa")
            _StrSql.Append(" ,VEI.Marca,VEI.idMarcaVeicolo,MV.Soccorso as SoccorritoreMarca,VEi.Modello")
            _StrSql.Append(" , ASS.Cognome+isnull(', '+ASS.Nome,'') as Assicurazione,agf.Scadenza,Forn.IDFornitore")
            _StrSql.Append(" ,VEI.AnnoPrimaImmatricolazione from agClienti CLI ")
            _StrSql.Append(" INNER JOIN agVeicoli VEI ON CLI.IdAgCliente=VEi.idAgCliente")
            _StrSql.Append(" inner join agFatture agf on agf.IdAgCliente=cli.IdAgCliente")
            _StrSql.Append(" LEFT OUTER JOIN VistaFornitori FORN ON CLI.IdUtenteSoccorritore=FORN.IDUtente")
            _StrSql.Append(" AND FORN.CodiceTipoFornitore='Socc' LEFT OUTER JOIN MarcheVeicoli MV")
            _StrSql.Append(" ON VEI.idMarcaVeicolo=MV.IDMarcaVeicolo")
            _StrSql.Append(" LEFT OUTER JOIN VistaAssicurazioni ASS ON Vei.idAssicurazione=ASS.IDAssicurazione")
            _StrSql.Append(" where 0=0")
            _StrSql.Append(" and agf.Scadenza>=GETDATE() ")
            _StrSql.Append(" AND agf.Targa='" & _Targa & "'")
            '_StrSql.Append(" select VEI.idAgVeicolo,CLI.Cognome+isnull(', '+CLI.Nome,'') as NominativoCliente,VEi.Targa")
            '_StrSql.Append(" ,VEI.Marca,VEI.idMarcaVeicolo,MV.Soccorso as SoccorritoreMarca,VEi.Modello,")
            '_StrSql.Append(" ASS.Cognome+isnull(', '+ASS.Nome,'') as Assicurazione,VEI.Scadenza,Forn.IDFornitore,VEI.AnnoPrimaImmatricolazione")
            '_StrSql.Append(" from agClienti CLI ")
            '_StrSql.Append(" INNER JOIN agVeicoli VEI ON CLI.IdAgCliente=VEi.idAgCliente")
            '_StrSql.Append(" LEFT OUTER JOIN VistaFornitori FORN ON CLI.IdUtenteSoccorritore=FORN.IDUtente")
            '_StrSql.Append(" AND FORN.CodiceTipoFornitore='Socc'")
            '_StrSql.Append(" LEFT OUTER JOIN MarcheVeicoli MV ON VEI.idMarcaVeicolo=MV.IDMarcaVeicolo")
            '_StrSql.Append(" LEFT OUTER JOIN VistaAssicurazioni ASS ON Vei.idAssicurazione=ASS.IDAssicurazione")
            '_StrSql.Append(" where Scadenza>=GETDATE()")
            ' _StrSql.Append(" AND Targa='" & _Targa & "'")
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                _FatturaClienteCartaServizi = New FatturaClienteCartaServizi
                _FatturaClienteCartaServizi.GetOggetto(DT.Rows(0))
                If _FatturaClienteCartaServizi.Soccorritore.ID.HasValue Then
                    _FatturaClienteCartaServizi.Soccorritore = FornitoreController.getOggetto(DM, _FatturaClienteCartaServizi.Soccorritore.ID)
                End If
            End If
            Return _FatturaClienteCartaServizi
        End Function


        Public Shared Function GetInfoCartaServizi(ByVal idAgVeicolo As Integer) As FatturaClienteCartaServizi
            Dim DM As New DataManager()
            Dim c As FatturaClienteCartaServizi = Nothing
            Try
                c = GetInfoCartaServizi(DM, idAgVeicolo)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try


            Return c
        End Function

        Public Shared Function GetInfoCartaServizi(ByVal DM As DataManager, ByVal idAgVeicolo As Integer) As FatturaClienteCartaServizi
            Dim _FatturaClienteCartaServizi As FatturaClienteCartaServizi = Nothing
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select VEI.idAgVeicolo,CLI.Cognome+isnull(', '+CLI.Nome,'') as NominativoCliente,VEi.Targa")
            _StrSql.Append(" ,VEI.Marca,VEI.idMarcaVeicolo,MV.Soccorso as SoccorritoreMarca,VEi.Modello,")
            _StrSql.Append(" ASS.Cognome+isnull(', '+ASS.Nome,'') as Assicurazione,VEI.Scadenza,Forn.IDFornitore,VEI.AnnoPrimaImmatricolazione")
            _StrSql.Append(" from agClienti CLI ")
            _StrSql.Append(" INNER JOIN agVeicoli VEI ON CLI.IdAgCliente=VEi.idAgCliente")
            _StrSql.Append(" LEFT OUTER JOIN VistaFornitori FORN ON CLI.IdUtenteSoccorritore=FORN.IDUtente")
            _StrSql.Append(" AND FORN.CodiceTipoFornitore='Socc'")
            _StrSql.Append(" LEFT OUTER JOIN MarcheVeicoli MV ON VEI.idMarcaVeicolo=MV.IDMarcaVeicolo")
            _StrSql.Append(" LEFT OUTER JOIN VistaAssicurazioni ASS ON Vei.idAssicurazione=ASS.IDAssicurazione")
            _StrSql.Append(" where ")
            _StrSql.Append(" idAgVeicolo='" & idAgVeicolo & "'")
            Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
            If DT.Rows.Count > 0 Then
                _FatturaClienteCartaServizi = New FatturaClienteCartaServizi
                _FatturaClienteCartaServizi.GetOggetto(DT.Rows(0))
                If _FatturaClienteCartaServizi.Soccorritore.ID.HasValue Then
                    _FatturaClienteCartaServizi.Soccorritore = FornitoreController.getOggetto(DM, _FatturaClienteCartaServizi.Soccorritore.ID)
                End If
            End If
            Return _FatturaClienteCartaServizi
        End Function


        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _SoccorsoVeicolo As SoccorsoVeicolo) As SoccorsoVeicolo
            Dim _StrSql As New StringBuilder
            If Not GestioneOgetti.NothingOrMinValue(_SoccorsoVeicolo.ID) Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _StrSql = New StringBuilder("SELECT * FROM SoccorsiVeicoli WHERE IDSoccorsoVeicolo=" & _SoccorsoVeicolo.ID)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _SoccorsoVeicolo.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If
                End If
            Else
                _SoccorsoVeicolo = SoccorsoVeicoloController.Inserisci(DM, _SoccorsoVeicolo)
            End If
            Return _SoccorsoVeicolo
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _SoccorsoVeicolo As SoccorsoVeicolo) As SoccorsoVeicolo
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _SoccorsoVeicolo.IdUtenteCreazione.HasValue Then _SoccorsoVeicolo.IdUtenteCreazione = _SoccorsoVeicolo.IDUtente
                If Not _SoccorsoVeicolo.DataCreazione.HasValue Then _SoccorsoVeicolo.DataCreazione = Now
                _StrSql = New StringBuilder("SELECT * FROM SoccorsiVeicoli WHERE 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _SoccorsoVeicolo.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _SoccorsoVeicolo.ID = CInt(DM.ExScalarSql("select @@identity"))
            End If
            Return _SoccorsoVeicolo
        End Function

    End Class
End Namespace
