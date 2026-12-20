
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Supporto.Anagrafica
Imports System.Text
Imports SAApplication.Controller.Supporto.Pratica

Namespace Controller.Documenti.Componenti
    Public Class VeicoloController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Veicolo As Veicolo) As Veicolo
            Dim _StrSql As StringBuilder

            'salvagente (porcata) per evento su pratica non spiegato
            If _Veicolo.IdAgCliente.HasValue Then _Veicolo.EscludiDaIter = True


            If _Veicolo.ID > 0 Then

                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    If Not _Veicolo.IdUtenteCreazione.HasValue Then _Veicolo.IdUtenteCreazione = _Veicolo.IdUtente
                    If Not _Veicolo.DataCreazione.HasValue Then _Veicolo.DataCreazione = Now
                    _StrSql = New StringBuilder("SELECT * FROM Veicoli Where IDVeicolo=" & _Veicolo.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Veicolo.PutOggetto(DR)
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                    If _Veicolo.IDPratica.HasValue Then

                        _StrSql = New StringBuilder("SELECT * FROM CollegamentiPraticheVeicoli Where IDVeicolo=" & _Veicolo.ID & " and IDDatiDocPratica= " & _Veicolo.IDPratica.Value)
                        DT = DM.GetDataTable(_StrSql.ToString)
                        Dim DR As DataRow
                        If DT.Rows.Count > 0 Then
                            DR = DT.Rows(0)
                            DR = _Veicolo.PutOggetto(DR)
                        Else
                            DR = DT.NewRow
                            DR = _Veicolo.PutOggetto(DR)
                            DT.Rows.Add(DR)
                        End If

                        DM.UpdateDataTable(DT, _StrSql.ToString)

                        'ae toppa per CS
                        _Veicolo = VerificaCS(DM, _Veicolo)
                        '-----------------

                    End If

                    If _Veicolo.IDFornitore.HasValue Then

                        _StrSql = New StringBuilder("SELECT * FROM CollegamentiFornitoriVeicoli Where IDVeicolo=" & _Veicolo.ID & " and IDFornitore= " & _Veicolo.IDFornitore.Value)
                        DT = DM.GetDataTable(_StrSql.ToString)
                        Dim DR As DataRow
                        If DT.Rows.Count > 0 Then
                            DR = DT.Rows(0)
                            DR = _Veicolo.PutOggetto(DR)
                        Else
                            DR = DT.NewRow
                            DR = _Veicolo.PutOggetto(DR)
                            DT.Rows.Add(DR)
                        End If

                        DM.UpdateDataTable(DT, _StrSql.ToString)
                    End If

                    If _Veicolo.SoccorsoVeicolo IsNot Nothing AndAlso _Veicolo.SoccorsoVeicolo.TipoSoccorsoVeicolo.ID.HasValue Then
                        _Veicolo.SoccorsoVeicolo.IDCollegamentoPraticaVeicolo = _Veicolo.IDCollegamentoPraticaVeicolo
                        _Veicolo.SoccorsoVeicolo = SoccorsoVeicoloController.Aggiorna(DM, _Veicolo.SoccorsoVeicolo)
                    End If
                End If
            Else
                _Veicolo = Inserisci(DM, _Veicolo)
            End If
            Return _Veicolo
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Veicolo As Veicolo) As Boolean
            Return True
        End Function

        Private Shared Function VerificaCS(DM As DataManager, _Veicolo As Veicolo) As Veicolo

            Try

                'ae toppa per CS
                Dim _StrSql = New StringBuilder("SELECT distinct vag.idAgCliente ")
                _StrSql.AppendLine(" FROM CollegamentiPraticheVeicoli cpv ")
                _StrSql.AppendLine(" inner join veicoli v on v.idveicolo=cpv.idveicolo")
                _StrSql.AppendLine(" inner join vAgClientiVeicoli vag on vag.targa=v.targa")
                _StrSql.AppendLine(" where (vag.idRisorsaImmagine>0 OR vag.idfornitoreflotta>0)  and vag.Targa='" & _Veicolo.Targa & "'")
                _StrSql.AppendLine(" and vag.Scadenza>=(")
                _StrSql.AppendLine(" select top 1 datacreazione from datidocumenti where iddatidocumento=" & _Veicolo.IDPratica)
                _StrSql.AppendLine(" )")
                _StrSql.AppendLine(" and vag.DataFattura<=(")
                _StrSql.AppendLine(" select top 1 datacreazione from datidocumenti where iddatidocumento=" & _Veicolo.IDPratica)
                _StrSql.AppendLine(" )")
                Dim dt As DataTable = DM.GetDataTable(_StrSql.ToString)
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    Dim DR As DataRow = dt.Rows(0)
                    _Veicolo.IdAgCliente = DR("idAgCliente")
                    _Veicolo.EscludiDaIter = True

                    DM.ExSql("UPDATE CollegamentiPraticheVeicoli SET IdAgCliente=" & _Veicolo.IdAgCliente & ",EscludiDaIter=1 Where IDCollegamentoPraticaVeicolo=" & _Veicolo.IDCollegamentoPraticaVeicolo)

                End If
            Catch ex As Exception

            End Try

            Return _Veicolo
        End Function
        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Veicolo As Veicolo) As Veicolo
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Veicolo.IdUtenteCreazione.HasValue Then _Veicolo.IdUtenteCreazione = _Veicolo.IdUtente
                If Not _Veicolo.DataCreazione.HasValue Then _Veicolo.DataCreazione = Now
                _StrSql = New StringBuilder("SELECT * FROM Veicoli Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Veicolo.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Veicolo.ID = CInt(DM.ExScalarSql("select @@identity"))

                If _Veicolo.IDPratica.HasValue Then

                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiPraticheVeicoli Where 1=2")
                    DT = DM.GetDataTable(_StrSql.ToString)

                    DR = DT.NewRow
                    DR = _Veicolo.PutOggetto(DR)
                    DT.Rows.Add(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                    _Veicolo.IDCollegamentoPraticaVeicolo = CInt(DM.ExScalarSql("select @@identity"))

                    'ae toppa per CS
                    _Veicolo = VerificaCS(DM, _Veicolo)
                    '-----------------

                End If

                If _Veicolo.IDFornitore.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiFornitoriVeicoli Where 1=2")
                    DT = DM.GetDataTable(_StrSql.ToString)
                    DR = DT.NewRow
                    DR = _Veicolo.PutOggetto(DR)
                    DT.Rows.Add(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                End If
                If _Veicolo.SoccorsoVeicolo IsNot Nothing AndAlso _Veicolo.SoccorsoVeicolo.TipoSoccorsoVeicolo.ID.HasValue Then
                    _Veicolo.SoccorsoVeicolo.IDCollegamentoPraticaVeicolo = _Veicolo.IDCollegamentoPraticaVeicolo
                    _Veicolo.SoccorsoVeicolo = SoccorsoVeicoloController.Aggiorna(DM, _Veicolo.SoccorsoVeicolo)
                End If
            End If
            Return _Veicolo
        End Function

#End Region
#Region "Liste"


        Public Shared Function GetVeicoloPratica(ByVal IDVeicolo As Integer?, ByVal IDPratica As Integer?) As Veicolo
            Dim _Veicolo As New Veicolo
            Dim DM As New DataManager
            Try
                _Veicolo = GetVeicoloPratica(DM, IDVeicolo, IDPratica)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Veicolo

        End Function

        Public Shared Function GetVeicoloPratica(ByVal DM As DataManager, ByVal IDVeicolo As Integer?, ByVal IDPratica As Integer?) As Veicolo
            Dim _Veicolo As Veicolo = Nothing

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If IDPratica.HasValue Then
                    Dim _StrSql As New StringBuilder
                    _StrSql.Append(" Select * from")
                    _StrSql.Append(" VistaVeicoliPratiche pv")
                    _StrSql.Append(" where pv.DataCancellazione is null ")
                    _StrSql.Append(" and IDDatiDocPratica=" & IDPratica.ToString)
                    _StrSql.Append(" and IDVeicolo=" & IDVeicolo.ToString)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

                    For Each DR As DataRow In DT.Rows
                        _Veicolo = New Veicolo
                        _Veicolo.GetOggetto(DR)

                        '_Veicolo.Assicurazione.GetOggetto(DR)
                        If _Veicolo.IDAssicurazione.HasValue Then
                            _Veicolo.Assicurazione = AssicurazioneController.getOggetto(DM, _Veicolo.IDAssicurazione)
                        End If

                        If _Veicolo.CentroLiquidazione.ID.HasValue Then
                            _Veicolo.CentroLiquidazione = FornitoreController.getOggetto(DM, _Veicolo.CentroLiquidazione.ID)
                        End If

                        If _Veicolo.Liquidatore.ID.HasValue Then
                            _Veicolo.Liquidatore = LiquidatoreController.getOggetto(DM, _Veicolo.Liquidatore.ID)
                        End If
                    Next
                End If
            End If
            Return _Veicolo

        End Function
        Public Shared Function GetVeicoliPratica(ByVal DM As DataManager, ByVal IDPratica As Integer?, idAgFattura As Integer?) As List(Of Veicolo)
            Dim _VeicoliPratica As New List(Of Veicolo)

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Dim _StrSql As New StringBuilder
                If IDPratica.HasValue Then
                    _StrSql.Append(" Select * from")
                    _StrSql.Append(" VistaVeicoliPratiche pv")
                    _StrSql.Append(" where pv.DataCancellazione is null and IDDatiDocPratica=" & IDPratica.ToString)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    Dim _Veicolo As Veicolo
                    For Each DR As DataRow In DT.Rows
                        _Veicolo = New Veicolo
                        _Veicolo.GetOggetto(DR)

                        '_Veicolo.Assicurazione.GetOggetto(DR)
                        If _Veicolo.IDAssicurazione.HasValue Then
                            _Veicolo.Assicurazione = AssicurazioneController.getOggetto(DM, _Veicolo.IDAssicurazione)
                        End If


                        If _Veicolo.Divisione.ID.HasValue Then
                            If _Veicolo.Divisione.ID <> 0 Then
                                _Veicolo.Divisione = AssicurazioneController.getOggetto(DM, _Veicolo.Divisione.ID)
                            End If
                        End If

                        If _Veicolo.CentroLiquidazione.ID.HasValue Then
                            _Veicolo.CentroLiquidazione = FornitoreController.getOggetto(DM, _Veicolo.CentroLiquidazione.ID)
                        End If

                        If _Veicolo.Liquidatore.ID.HasValue Then
                            _Veicolo.Liquidatore = LiquidatoreController.getOggetto(DM, _Veicolo.Liquidatore.ID)
                        End If
                        _Veicolo.SoccorsoVeicolo = SoccorsoVeicoloController.getOggetto(DM, _Veicolo.IDCollegamentoPraticaVeicolo)
                        _VeicoliPratica.Add(_Veicolo)
                    Next
                ElseIf idAgFattura.HasValue Then
                    _StrSql.Append("select")
                    _StrSql.Append(" distinct")
                    _StrSql.Append(" agf.*")
                    _StrSql.Append(" ,agf.IdAgCliente")
                    _StrSql.Append(" ,agv.idMarcaVeicolo")
                    _StrSql.Append(" ,agv.idAssicurazione")
                    _StrSql.Append(" ,agv.idMarcaVeicolo")
                    _StrSql.Append(" from")
                    _StrSql.Append(" agFatture agf")
                    _StrSql.Append(" inner join agClienti agc on agc.IdAgCliente=agf.IdAgCliente")
                    _StrSql.Append(" inner join agVeicoli agv on agv.idAgCliente=agc.IdAgCliente")
                    _StrSql.Append(" where 0 = 0")
                    _StrSql.Append(" and agf.DataFattura<getdate()")
                    _StrSql.Append(" and agf.Scadenza>=getdate()")
                    _StrSql.Append(" and agf.IdAgFattura=" & idAgFattura)
                    Using dm2 As New DataManager
                        Dim dt As DataTable = dm2.GetDataTable(_StrSql.ToString)
                        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                            Dim dr As DataRow = dt.Rows(0)

                            Dim v As New Oggetti.Documenti.Componenti.Veicolo
                            If Not IsDBNull(dr("idAssicurazione")) Then v.IDAssicurazione = dr("idAssicurazione")
                            If Not IsDBNull(dr("idMarcaVeicolo")) Then v.Marca = New TipoGenerico(TipoGenerico.TipiGenerici.MarcaVeicolo) With {.ID = dr("idMarcaVeicolo")}
                            If Not IsDBNull(dr("IdAgCliente")) Then v.IdAgCliente = dr("IdAgCliente")

                            v.Targa = dr("Targa").ToString
                            _VeicoliPratica.Add(v)
                        End If
                    End Using

                End If

            End If
            Return _VeicoliPratica
        End Function

        Public Shared Function GetVeicoliPratica(ByVal DM As DataManager, ByVal IDPratica As Integer?) As List(Of Veicolo)
            Return GetVeicoliPratica(DM, IDPratica, Nothing)
        End Function


        Public Shared Function GetVeicoliFornitore(ByVal IDFornitore As Integer?) As List(Of Veicolo)
            Return VeicoloController.GetVeicoliFornitore(IDFornitore, Nothing)
        End Function

        Public Shared Function GetVeicoliFornitore(ByVal DM As DataManager, ByVal IDFornitore As Integer?) As List(Of Veicolo)
            Return VeicoloController.GetVeicoliFornitore(DM, IDFornitore, Nothing)
        End Function
        Public Shared Function GetVeicoliFornitore(ByVal IDFornitore As Integer?, ByVal count As Integer?) As List(Of Veicolo)
            Dim _Veicoli As New List(Of Veicolo)
            Dim DM As New DataManager
            Try
                _Veicoli = GetVeicoliFornitore(DM, IDFornitore, count)
            Catch ex As Exception
                Throw ex
            Finally
                DM.Dispose()
            End Try
            Return _Veicoli
        End Function
        Public Shared Function GetVeicoliFornitore(ByVal DM As DataManager, ByVal IDFornitore As Integer?, ByVal count As Integer?) As List(Of Veicolo)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select ")
            If count.HasValue Then _StrSql.Append(" TOP " & count)
            _StrSql.Append(" *")
            _StrSql.Append(" from CollegamentiFornitoriVeicoli cfv")
            _StrSql.Append(" inner join VistaVeicoli v on  cfv.idveicolo=v.idveicolo")
            _StrSql.Append(" Where IDFornitore=" & IDFornitore)
            Return VeicoloController.GetLista(DM, _StrSql.ToString)
        End Function


        Private Shared Function GetLista(ByVal DM As DataManager, ByVal _StrSql As String) As List(Of Veicolo)
            Dim _Veicoli As New List(Of Veicolo)
            Dim _Veicolo As Veicolo
            Dim DT As DataTable = DM.GetDataTable(_StrSql)
            For Each DR As DataRow In DT.Rows
                _Veicolo = New Veicolo
                _Veicolo.GetOggetto(DR)
                _Veicoli.Add(_Veicolo)
            Next
            Return _Veicoli
        End Function

        Public Shared Function GetOggetto(ByVal IDVeicolo As String) As Veicolo
            Dim dm As New DataManager
            Dim _veicolo As Veicolo = GetVeicolo(dm, Nothing, IDVeicolo, Nothing)
            dm.Dispose()
            Return _veicolo
        End Function

        Public Shared Function GetVeicolo(ByVal Targa As String) As Veicolo
            Dim dm As New DataManager
            Dim _veicolo As Veicolo = GetVeicolo(dm, Targa)
            dm.Dispose()
            Return _veicolo
        End Function
        Public Shared Function GetVeicolo(ByVal Targa As String, DataSinistro As Date?) As Veicolo
            Dim dm As New DataManager
            Dim _veicolo As Veicolo = GetVeicolo(dm, Targa, Nothing, DataSinistro)
            dm.Dispose()
            Return _veicolo
        End Function
        Public Shared Function GetVeicolo(ByVal DM As DataManager, ByVal Targa As String) As Veicolo
            Dim _veicolo As Veicolo = GetVeicolo(DM, Targa, Nothing, Nothing)
            DM.Dispose()
            Return _veicolo
        End Function
        Public Shared Function GetVeicolo(ByVal DM As DataManager, ByVal Targa As String, ByVal IDVeicolo As Integer?, DataSinistro As Date?) As Veicolo
            Dim _veicolo As New Veicolo
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                Dim _StrSql As New StringBuilder
                _StrSql.Append(" Select * from")
                _StrSql.Append(" VistaVeicoli v")
                _StrSql.Append(" where 1=1")
                If Not String.IsNullOrEmpty(Targa) Then _StrSql.Append(" AND targa ='" & Targa & "'")
                If IDVeicolo.HasValue Then _StrSql.Append(" AND IDVeicolo =" & IDVeicolo)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then _veicolo.GetOggetto(DT.Rows(0))
            End If

            If DataSinistro.HasValue Then
                Dim dt As New DataTable
                Using conn As New SqlClient.SqlConnection(Configuration.ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString)
                    conn.Open()
                    Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                        cmd.CommandText = "select IdAgCliente,idassicurazione,idmarcaveicolo" & _
                            " from vAgClientiVeicoli" & _
                            " where (idRisorsaImmagine>0 OR idfornitoreflotta>0) and Scadenza>=@DataSinistro and Targa=@Targa"
                        cmd.Parameters.AddWithValue("@DataSinistro", DataSinistro.Value)
                        cmd.Parameters.AddWithValue("@Targa", Targa)
                        Using da As New SqlClient.SqlDataAdapter(cmd)
                            da.Fill(dt)
                        End Using
                        If dt.Rows.Count > 0 Then
                            Dim dr As DataRow = dt.Rows(0)

                            If Not _veicolo.IDAssicurazione.HasValue AndAlso Not IsDBNull(dr("idAssicurazione")) Then _veicolo.IDAssicurazione = dr("idAssicurazione")
                            If Not _veicolo.Marca.ID.HasValue AndAlso Not IsDBNull(dr("idMarcaVeicolo")) Then _veicolo.Marca.ID = dr("idMarcaVeicolo")
                            _veicolo.Targa = Targa
                            _veicolo.IdAgCliente = Convert.ToInt32(dr("IdAgCliente"))
                        End If

                        Dim obj As Object = Nothing
                        cmd.CommandText = "select IDBlackListTarga from BlackListTarghe where Cancellato=0 and DataInserimento<=@DataSinistro and Targa=@Targa"
                        obj = cmd.ExecuteScalar()
                        If obj IsNot Nothing Then _veicolo.IDBlackListTarga = Convert.ToInt32(obj)
                    End Using
                End Using
            End If


            Return _veicolo
        End Function

        'DidoVeicoliSIC____________________________
        Public Shared Function SalvaSIC(iddatidoctrasparenza As Integer?, iddatidocsversamento As Integer?, SIC As Boolean, idassicurazione As Integer, idutente As Integer?,
                                        idveicolotrasparenza As Integer?, idveicolosversamento As Integer?, notetrasparenza As String, notesversamento As String, CONSAP As Boolean,
                                        IdAssicurazioneDivisione As Integer?) As Integer
            Dim result As Integer = 0
            Using conn As New SqlClient.SqlConnection(Configuration.ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString)
                conn.Open()
                Using cmd As New SqlClient.SqlCommand
                    cmd.Connection = conn
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.CommandText = "pSICSalva"
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@iddatidoctrasparenza", SqlDbType.Int)).Value = iddatidoctrasparenza
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@iddatidocsversamento", SqlDbType.Int)).Value = iddatidocsversamento
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@sic", SqlDbType.Bit)).Value = SIC
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@CONSAP", SqlDbType.Bit)).Value = CONSAP
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@idassicurazione", SqlDbType.Int)).Value = idassicurazione
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@idutente", SqlDbType.Int)).Value = idutente
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@idveicolotrasparenza", SqlDbType.Int)).Value = idveicolotrasparenza
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@idveicolosversamento", SqlDbType.Int)).Value = idveicolosversamento
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@notetrasparenza", SqlDbType.VarChar)).Value = notetrasparenza
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@notesversamento", SqlDbType.VarChar)).Value = notesversamento
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@IdAssicurazioneDivisione ", SqlDbType.Int)).Value = IdAssicurazioneDivisione
                    result = cmd.ExecuteNonQuery()
                End Using
            End Using
            Return result
        End Function

        Public Shared Function GetListaSIC(ByVal dateStart As String, ByVal dateEnd As String) As DataTable
            Dim dt As New Data.DataTable
            Using conn As New SqlClient.SqlConnection(Configuration.ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString)
                conn.Open()
                Using cmd As New SqlClient.SqlCommand
                    cmd.Connection = conn
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@startdata", SqlDbType.Date)).Value = IIf(Not String.IsNullOrWhiteSpace(dateStart), dateStart, DBNull.Value)
                    cmd.Parameters.Add(New SqlClient.SqlParameter("@enddata", SqlDbType.Date)).Value = IIf(Not String.IsNullOrWhiteSpace(dateEnd), dateEnd, DBNull.Value)

                    cmd.CommandText = "select" & _
                        " IDDatiDocumento" & _
                        ",IDDatiDocumentoCollegato" & _
                        ",Numero" & _
                        ",NumeroTRA" & _
                        ",Targa" & _
                        ",DataCreazione" & _
                        ",SIC" & _
                        ",IDAssicurazione" & _
                        ",IDAssicurazioneDivisione" & _
                        ",IDVeicolo" & _
                        ",idveicoloTRA" & _
                        ",CONSAP" & _
                        " FROM vSICDaFare" & _
                        " Where" & _
                        " CAST (DataCreazione as date) BETWEEN ISNULL(@startdata, DataCreazione) and ISNULL(@enddata,DataCreazione)" & _
                        " order by Numero /*AnnoTRA, NumeroTRA*/"

                    Using a As New SqlClient.SqlDataAdapter(cmd)
                        a.Fill(dt)
                        dt.TableName = "SIC"
                    End Using
                End Using
            End Using
            Return dt
        End Function
        '______________________________________
#End Region

        'Public Shared Function ConvenzionatoFAI(ByVal Targa As String) As Boolean

        '    Dim AppartenenteFai As Boolean = False

        '    Dim MioSoap As SAApplication.Utility.Soap = Nothing

        '    Dim Qry As New StringBuilder

        '    Try
        '        MioSoap = New SAApplication.Utility.Soap("http://fspos.faiservice.it/ws/ITSA/wsSa.asmx?WSDL")
        '        'http://fspos.faiservice.it/ws/ITSA/wsSa.asmx

        '        Qry.AppendLine("<urn:istargaok soapenv:encodingStyle=""http://schemas.xmlsoap.org/soap/encoding/"">")
        '        Qry.AppendLine("<pmtin xsi:type=""urn:Input"">")
        '        Qry.AppendLine("<user xsi:type=""xsd:string"">sausr</user>")
        '        Qry.AppendLine("<pass xsi:type=""xsd:string"">sawsfai2010</pass>")
        '        Qry.AppendLine("<targa xsi:type=""xsd:string"">" & Targa & "</targa>")
        '        Qry.AppendLine("<lang xsi:type=""xsd:string"">IT</lang>")
        '        Qry.AppendLine("</pmtin>")
        '        Qry.AppendLine("</urn:istargaok>")
        '        MioSoap.SoapBody = Qry.ToString
        '        MioSoap.Invia()

        '        Dim RispostaXML As System.Xml.XmlDocument = MioSoap.GetResponseXML
        '        Dim errcd As String = RispostaXML.GetElementsByTagName("errcd")(0).ChildNodes(0).Value
        '        Dim errdescr As String = RispostaXML.GetElementsByTagName("errdescr")(0).ChildNodes(0).Value

        '        Select Case errcd.ToUpper
        '            Case "01" : AppartenenteFai = (errdescr.ToUpper = "OK")
        '            Case "03" : AppartenenteFai = False
        '            Case "05" : Throw New Exception("Chiamata al servizio FAI non riuscita")
        '            Case Else : Throw New Exception("Errore generico del servizio FAI")
        '        End Select

        '    Catch ex As Exception
        '    Finally
        '        MioSoap.Dispose()
        '        MioSoap = Nothing
        '    End Try

        '    Return AppartenenteFai
        'End Function

    End Class
End Namespace