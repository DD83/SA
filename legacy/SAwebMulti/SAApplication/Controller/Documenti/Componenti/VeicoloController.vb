
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Supporto.Anagrafica
Imports System.Text
Namespace Controller.Documenti.Componenti
    Public Class VeicoloController

#Region "Ereditati"

        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Veicolo As Veicolo) As Veicolo
            Dim _StrSql As StringBuilder
            If _Veicolo.ID > 0 Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    If Not _Veicolo.IdUtenteCreazione.HasValue Then _Veicolo.IdUtenteCreazione = _Veicolo.IdUtente
                    If Not _Veicolo.DataCreazione.HasValue Then _Veicolo.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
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


                End If
            Else
                _Veicolo = Inserisci(DM, _Veicolo)
            End If
            Return _Veicolo
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Veicolo As Veicolo) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Veicolo As Veicolo) As Veicolo
            Dim _StrSql As StringBuilder
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If Not _Veicolo.IdUtenteCreazione.HasValue Then _Veicolo.IdUtenteCreazione = _Veicolo.IdUtente
                If Not _Veicolo.DataCreazione.HasValue Then _Veicolo.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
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
                End If

                If _Veicolo.IDFornitore.HasValue Then
                    _StrSql = New StringBuilder("SELECT * FROM CollegamentiFornitoriVeicoli Where 1=2")
                    DT = DM.GetDataTable(_StrSql.ToString)
                    DR = DT.NewRow
                    DR = _Veicolo.PutOggetto(DR)
                    DT.Rows.Add(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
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
        Public Shared Function GetVeicoliPratica(ByVal DM As DataManager, ByVal IDPratica As Integer?, IdVeicoloSaMob As Integer?) As List(Of Veicolo)
            Dim _VeicoliPratica As New List(Of Veicolo)

            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else
                If IDPratica.HasValue Then
                    Dim _StrSql As New StringBuilder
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

                        If _Veicolo.CentroLiquidazione.ID.HasValue Then
                            _Veicolo.CentroLiquidazione = FornitoreController.getOggetto(DM, _Veicolo.CentroLiquidazione.ID)
                        End If

                        If _Veicolo.Liquidatore.ID.HasValue Then
                            _Veicolo.Liquidatore = LiquidatoreController.getOggetto(DM, _Veicolo.Liquidatore.ID)
                        End If

                        _VeicoliPratica.Add(_Veicolo)
                    Next
                ElseIf IdVeicoloSaMob.HasValue Then
                    Using dm2 As New DataManager(Configuration.ConfigurationManager.ConnectionStrings("SaMob").ConnectionString)
                        Dim dt As DataTable = dm2.GetDataTable("SELECT * from MobVeicoli WHERE idVeicolo=" & IdVeicoloSaMob)
                        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                            Dim dr As DataRow = dt.Rows(0)
                            Dim a As Oggetti.Supporto.Anagrafica.Assicurazione = AssicurazioneController.getAssicurazione(dr("IdUtenteAssicurazione"))
                            _VeicoliPratica.Add(New Oggetti.Documenti.Componenti.Veicolo With {
                                                .IDAssicurazione = a.ID,
                                                .Targa = dr("Targa")
                                                 })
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

            'If DataSinistro.HasValue Then
            '    Using conn As New SqlClient.SqlConnection(Configuration.ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString)
            '        conn.Open()
            '        Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
            '            cmd.CommandText = "select vAg.IdAgCliente from vAgClientiVeicoli vAg where vAg.idRisorsaImmagine>0 and Scadenza<=@DataSinistro and Targa=@Targa"
            '            cmd.Parameters.AddWithValue("@DataSinistro", DataSinistro.Value)
            '            cmd.Parameters.AddWithValue("@Targa", Targa)
            '            Dim obj As Object = cmd.ExecuteScalar()
            '            If obj IsNot Nothing Then _veicolo.IdAgCliente = Convert.ToInt32(obj)
            '        End Using
            '    End Using
            'End If


            Return _veicolo
        End Function
        'DidoVeicoliSIC____________________________
        Public Shared Function SalvaSIC(ByVal iddatidoctrasparenza As Integer?, ByVal iddatidocsversamento As Integer?, ByVal SIC As Boolean, ByVal idassicurazione As Integer, ByVal idutente As Integer?,
                                        ByVal idveicolotrasparenza As Integer?, ByVal idveicolosversamento As Integer?, ByVal notetrasparenza As String, ByVal notesversamento As String, ByVal CONSAP As Boolean) As Integer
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

                    cmd.CommandText = "select IDDatiDocumento, IDDatiDocumentoCollegato, Numero, NumeroTRA, Targa, DataCreazione, SIC, IDAssicurazione, IDVeicolo, idveicoloTRA , CONSAP FROM vSICDaFare "
                    cmd.CommandText += " Where CAST (DataCreazione as date) BETWEEN ISNULL(@startdata, DataCreazione) and ISNULL(@enddata,DataCreazione) order by Anno, Numero"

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