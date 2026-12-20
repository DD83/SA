Imports System.Text
Imports SAApplication.Oggetti.Supporto.Elementi
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Controller.Supporto.Elementi
    Public Class AllegatiFascicoloController
#Region "GetOggetto"
        Public Shared Function GetOggetto(ByVal IdUtente As Integer?, ByVal IDAllegatiFascicolo As Integer?) As AllegatiFascicolo
            Dim DM As New DataManager
            Dim _AllegatiFascicolo As AllegatiFascicolo = Nothing
            Try
                _AllegatiFascicolo = AllegatiFascicoloController.GetOggetto(DM, IdUtente, IDAllegatiFascicolo)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _AllegatiFascicolo
        End Function

        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IdUtente As Integer?, ByVal IDAllegatiFascicolo As Integer?) As AllegatiFascicolo
            Dim _StrSql As StringBuilder
            Dim _AllegatiFascicolo As AllegatiFascicolo = Nothing
            Try
                _AllegatiFascicolo = New AllegatiFascicolo
                _AllegatiFascicolo.IdUtente = IdUtente
                _AllegatiFascicolo.ID = IDAllegatiFascicolo
                _StrSql = New StringBuilder
                _StrSql.Append(" select ED.*,FO.IDCommittente,ECD.Nome as Categoria,ECD.Codice as CodiceCategoria,")
                _StrSql.Append(" EC.IDCategoria as IDCategoriaPadre,EC.Descrizione as DescrizionePadre,EC.Codice as CodiceCategoriaPadre")
                _StrSql.Append(" from")
                _StrSql.Append(" Elem_Documenti ED with(nolock) ")
                _StrSql.Append(" INNER JOIN Elem_ElementiCatDoc ECD  with(nolock) ON ED.IDElementiCatDoc=ECD.IDElementiCatDoc")
                _StrSql.Append(" INNER JOIN Elem_Categorie EC  with(nolock) ON ECD.IDCategoria=EC.IDCategoria")
                _StrSql.Append(" INNER JOIN Foglie FO  with(nolock) ON ED.IDFoglia=FO.IDFoglia")
                _StrSql.Append(" Where IDElemDocumento=" & IDAllegatiFascicolo.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _AllegatiFascicolo.GetOggetto(DT.Rows(0))
                    SetKeys(_AllegatiFascicolo)
                Else
                    Throw New GretaEasyEccezione("AllegatiFascicolo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _AllegatiFascicolo
        End Function
#End Region

#Region "Interfaccia IOggetto"


        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _AllegatiFascicolo As AllegatiFascicolo) As AllegatiFascicolo

            Dim _StrSql As New StringBuilder
            If Not GestioneOgetti.NothingOrMinValue(_AllegatiFascicolo.ID) AndAlso _AllegatiFascicolo.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    _AllegatiFascicolo.Categoria = TipoGenericoController.GetOggetto(DM, _AllegatiFascicolo.Categoria.ID.Value, TipoGenerico.TipiGenerici.CategoriaDocumentoFascicolo)
                    _StrSql = New StringBuilder("SELECT * FROM Elem_Documenti  with(nolock) WHERE IDElemDocumento=" & _AllegatiFascicolo.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _AllegatiFascicolo.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                        If Not String.IsNullOrEmpty(_AllegatiFascicolo.File.NomeFile) AndAlso _AllegatiFascicolo.File.ByteData IsNot Nothing Then
                            PutRisorsa(_AllegatiFascicolo)
                        End If
                    End If
                End If
            Else
                _AllegatiFascicolo = AllegatiFascicoloController.Inserisci(DM, _AllegatiFascicolo)
            End If

            Return _AllegatiFascicolo

        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _AllegatiFascicolo As AllegatiFascicolo) As Boolean
            _AllegatiFascicolo.DataCancellazione = Date.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
            _AllegatiFascicolo = AllegatiFascicoloController.Aggiorna(DM, _AllegatiFascicolo)
            RisorsaController.Elimina(_AllegatiFascicolo.File, DM)
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _AllegatiFascicolo As AllegatiFascicolo) As AllegatiFascicolo
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _AllegatiFascicolo.IdUtenteCreazione.HasValue Then _AllegatiFascicolo.IdUtenteCreazione = _AllegatiFascicolo.IdUtente
                If Not _AllegatiFascicolo.DataCreazione.HasValue Then _AllegatiFascicolo.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                _StrSql = New StringBuilder("SELECT * FROM Elem_Documenti WHERE 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _AllegatiFascicolo.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _AllegatiFascicolo.ID = CInt(DM.ExScalarSql("select @@identity"))
                If Not String.IsNullOrEmpty(_AllegatiFascicolo.File.NomeFile) Then
                    PutRisorsa(_AllegatiFascicolo)
                End If
            End If
            Return _AllegatiFascicolo
        End Function
#End Region
        Private Shared Sub PutRisorsa(ByVal _AllegatiFascicolo As AllegatiFascicolo)
            Try
                SetKeys(_AllegatiFascicolo)
                RisorsaController.Aggiorna(_AllegatiFascicolo.File, False)
            Catch ex As Exception
                Throw New Exception("Errore durante il salvataggio della risorsa")
            End Try
        End Sub
        Private Shared Sub SetKeys(ByVal _AllegatiFascicolo As AllegatiFascicolo)
            If String.IsNullOrEmpty(_AllegatiFascicolo.Categoria.CodicePadre) Then
                Dim DM As New DataManager
                _AllegatiFascicolo.Categoria = TipoGenericoController.GetOggetto(DM, _AllegatiFascicolo.Categoria.ID.Value, TipoGenerico.TipiGenerici.CategoriaDocumentoFascicolo)
                Dim CategoriaPadre As TipoGenerico = TipoGenericoController.GetOggetto(DM, _AllegatiFascicolo.Categoria.IDPadre.Value, TipoGenerico.TipiGenerici.CategoriaFascicolo)
                _AllegatiFascicolo.Categoria.DescrizionePadre = CategoriaPadre.DescrizioneTipo
                _AllegatiFascicolo.Categoria.CodicePadre = CategoriaPadre.Codice
                DM.Dispose()
            End If
            _AllegatiFascicolo.File.Chiave1 = If(_AllegatiFascicolo.IDCommittente.HasValue, _AllegatiFascicolo.IDCommittente.ToString, "")
            _AllegatiFascicolo.File.Chiave2 = "ElementiDocumenti"
            If _AllegatiFascicolo.Categoria.ID.HasValue Then _AllegatiFascicolo.File.Chiave3 = _AllegatiFascicolo.Categoria.ID
            _AllegatiFascicolo.File.Chiave4 = If(_AllegatiFascicolo.ID.HasValue, _AllegatiFascicolo.ID.ToString, "")
            _AllegatiFascicolo.File.Versione = 0
        End Sub
#Region "Liste"
        Public Shared Function getListaAllegati(ByVal IDFoglia As Integer) As List(Of AllegatiFascicolo)
            Dim DM As New DataManager
            Dim listaDatiCatastali As List(Of AllegatiFascicolo) = Nothing
            Try
                listaDatiCatastali = getListaAllegati(DM, IDFoglia)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return listaDatiCatastali
        End Function
        Public Shared Function getListaAllegati(ByVal DM As DataManager, ByVal IDFoglia As Integer) As List(Of AllegatiFascicolo)
            Dim listaDatiCatastali As List(Of AllegatiFascicolo) = Nothing
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select ED.*,FO.IDCommittente,ECD.Nome as Categoria,ECD.Codice as CodiceCategoria,")
            _StrSql.Append(" EC.IDCategoria as IDCategoriaPadre,EC.Descrizione as DescrizionePadre,EC.Codice as CodiceCategoriaPadre")
            _StrSql.Append(" from")
            _StrSql.Append(" Elem_Documenti ED with(nolock) ")
            _StrSql.Append(" INNER JOIN Elem_ElementiCatDoc ECD  with(nolock) ON ED.IDElementiCatDoc=ECD.IDElementiCatDoc")
            _StrSql.Append(" INNER JOIN Elem_Categorie EC  with(nolock) ON ECD.IDCategoria=EC.IDCategoria")
            _StrSql.Append(" INNER JOIN Foglie FO  with(nolock) ON ED.IDFoglia=FO.IDFoglia")
            _StrSql.Append(" Where EC.Codice='Liberi'")
            _StrSql.Append(" AND ED.IDFoglia=" & IDFoglia.ToString)
            _StrSql.Append(" AND (ED.Cancellato is null Or ED.Cancellato=0)")
            _StrSql.Append(" ORDER BY EC.Ordine,EC.IDCategoria,ED.IDElementiCatDoc,ECD.Codice")
            listaDatiCatastali = GetLista(DM, _StrSql.ToString)
            Return listaDatiCatastali
        End Function

        Public Shared Function getListaDocumentiFascicolo(ByVal IDFoglia As Integer, ByVal IDCategoria As Integer?) As List(Of AllegatiFascicolo)
            Dim DM As New DataManager
            Dim listaDatiCatastali As List(Of AllegatiFascicolo) = Nothing
            Try
                listaDatiCatastali = getListaDocumentiFascicolo(DM, IDFoglia, IDCategoria)
            Catch gex As GretaEasyEccezione
                Throw gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return listaDatiCatastali
        End Function
        Public Shared Function getListaDocumentiFascicolo(ByVal DM As DataManager, ByVal IDFoglia As Integer, ByVal IDCategoria As Integer?) As List(Of AllegatiFascicolo)
            Dim listaDatiCatastali As List(Of AllegatiFascicolo) = Nothing
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" select ED.*,")
            _StrSql.Append(" ECD.Nome as Categoria,ECD.Codice as CodiceCategoria, ")
            _StrSql.Append(" EC.IDCategoria as IDCategoriaPadre,EC.Descrizione as DescrizionePadre,")
            _StrSql.Append(" EC.Codice as CodiceCategoriaPadre ")
            _StrSql.Append(" from Elem_Categorie EC  with(nolock) ")
            _StrSql.Append(" INNER JOIN Elem_ElementiCatDoc ECD  with(nolock) ON EC.IDCategoria=ECD.IDCategoria ")
            _StrSql.Append(" LEFT OUTER JOIN ")
            _StrSql.Append(" (select ED.*,FO.IDCommittente from ")
            _StrSql.Append(" Elem_Documenti ED  with(nolock) ")
            _StrSql.Append(" INNER JOIN Foglie FO  with(nolock) ON ED.IDFoglia=FO.IDFoglia AND ED.IDFoglia=" & IDFoglia)
            _StrSql.Append(" AND (ED.Cancellato is null Or ED.Cancellato=0) ")
            _StrSql.Append(" ) ED ON ECD.IDElementiCatDoc=ED.IDElementiCatDoc ")
            _StrSql.Append(" Where EC.Codice<>'Liberi'  ")
            _StrSql.Append("  AND (ED.IDFoglia=" & IDFoglia & " Or ED.IDFoglia is null)")
            If IDCategoria.HasValue Then _StrSql.Append("  AND ECD.IDElementiCatDoc=" & IDCategoria)
            _StrSql.Append(" ORDER BY EC.Ordine,EC.IDCategoria,ECD.IDElementiCatDoc,ECD.Codice,ED.CodiceDocumento")
            listaDatiCatastali = GetLista(DM, _StrSql.ToString)
            Return listaDatiCatastali
        End Function
        
        Private Shared Function GetLista(ByVal DM As DataManager, ByVal _StrSql As String) As List(Of AllegatiFascicolo)
            Dim listaDatiCatastali As New List(Of AllegatiFascicolo)
            Dim _AllegatiFascicolo As AllegatiFascicolo

            Dim DT As DataTable = DM.GetDataTable(_StrSql)
            For Each DR As DataRow In DT.Rows
                _AllegatiFascicolo = New AllegatiFascicolo
                _AllegatiFascicolo.GetOggetto(DR)
                SetKeys(_AllegatiFascicolo)
                listaDatiCatastali.Add(_AllegatiFascicolo)
            Next

            Return listaDatiCatastali
        End Function
#End Region
    End Class
End Namespace