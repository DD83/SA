Imports System.Data.SqlClient
Imports System.Text
Imports SAApplication.Oggetti.Supporto

Namespace Controller.Supporto
    Public Class RisorsaController

#Region "GetOggettoAZURE"
        Public Shared Function GetOggettoAZURE(IDRisorsa As Integer) As Risorsa
            Return GetOggettoAZURE(IDRisorsa, True)
        End Function
        Public Shared Function GetOggettoAZUREbyNome(NomeFile As String) As Risorsa
            Return GetOggettoAZUREbyNome(NomeFile, True)
        End Function
        Public Shared Function GetOggettoAZUREbyNome(NomeFile As String, ConByte As Boolean) As Risorsa

            Dim SQLStr As New StringBuilder
            SQLStr.Append("SELECT TOP (1) r.*")
            SQLStr.Append(" FROM")
            SQLStr.Append(" RisorseImmagini r with(nolock)")
            SQLStr.Append(" WHERE r.Nomefile=" & NomeFile)

            Return GetRisorsaAZURE(SQLStr.ToString, ConByte)

        End Function
        Public Shared Function GetOggettoAZURE(IDRisorsa As Integer, ConByte As Boolean, Optional AnteprimaPDF As Boolean = False) As Risorsa

            Dim SQLStr As New StringBuilder
            SQLStr.Append("SELECT TOP (1) r.*")
            SQLStr.Append(" FROM")
            SQLStr.Append(" RisorseImmagini r with(nolock)")
            SQLStr.Append(" WHERE r.IdRisorsaImmagine=" & IDRisorsa)

            Return GetRisorsaAZURE(SQLStr.ToString, ConByte, AnteprimaPDF)

        End Function
        Private Shared Function GetRisorsaAZURE(SqlStr As String, ConByte As Boolean, Optional AnteprimaPDF As Boolean = False) As Risorsa
            Dim r As Risorsa = Nothing
            Dim DT As DataTable = Nothing
            Dim azurecfg As New AzureConfig
            'PIPPO
            Using Dm As New DataManager()
                DT = Dm.GetDataTable(SqlStr.ToString)
            End Using

            If DT IsNot Nothing AndAlso DT.Rows.Count > 0 Then
                Dim dr As DataRow = DT.Rows(0)
                r = New Risorsa
                r.GetOggetto(dr)
                If ConByte Then
                    azurecfg = get_azureConfig("SaApplication")
                    Dim bs As New BlobService(azurecfg.AccountName, azurecfg.AccountKey)
                    r.ByteData = bs.GetRisorsaAZURE(r.ID.ToString())
                    Try
                        Dim ImmagineOriginale As Drawing.Image = Nothing
                        ImmagineOriginale = Utility.Immagini.ConverteArrayDiByteInImmagine(r.ByteData)
                        r.ByteDataAnteprima = Utility.Immagini.ConverteImmagineInArrayDiByte(Utility.Immagini.RidimensionaImmagine(ImmagineOriginale, 48, 48))
                    Catch ex As Exception
                        r.ByteDataAnteprima = r.ByteData
                    End Try
                    Try
                        If r.Estensione = "pdf" Then
                            If AnteprimaPDF = False Then
                                r.ByteDataAnteprima = bs.GetRisorsaAZURE(1)	'PDFLogo.png
                            Else
                                r.ByteDataAnteprima = r.ByteData
                            End If

                        End If
                    Catch
                        r.ByteDataAnteprima = r.ByteData
                    End Try
                End If
            End If

            Return r

        End Function
        Public Shared Function GetOggettoAZURE(Chiave1 As String, Chiave2 As String, Chiave3 As String, Chiave4 As String) As Risorsa
            Dim SQLStr As New StringBuilder
            SQLStr.Append("SELECT TOP (1) r.*")
            SQLStr.Append(" FROM RisorseImmagini r with(nolock)")
            If String.IsNullOrWhiteSpace(Chiave1 & Chiave2 & Chiave3 & Chiave4) Then
                SQLStr.Append(" WHERE 1=2")
            Else
                SQLStr.Append(" WHERE 1=1")
                SQLStr.Append(" AND r.Chiave1='" & Chiave1 & "'")
                SQLStr.Append(" AND r.Chiave2='" & Chiave2 & "'")
                SQLStr.Append(" AND r.Chiave3='" & Chiave3 & "'")
                SQLStr.Append(" AND r.Chiave4='" & Chiave4 & "'")
                SQLStr.Append(" AND r.Versione=0")
            End If

            Return GetRisorsaAZURE(SQLStr.ToString, True)

        End Function
#End Region


#Region "GetOggetto"

        Public Shared Function GetOggetto(IDRisorsa As Integer) As Risorsa
            'Console.WriteLine("IDRisorsa:{0}", IDRisorsa.ToString()) 'debug

            Dim r As Risorsa = GetOggettoAZURE(IDRisorsa, True)
            Return r
        End Function
        Public Shared Function GetOggetto(IDRisorsa As Integer, ConByte As Boolean, Optional AnteprimaPDF As Boolean = False) As Risorsa
            'Dim r As Risorsa = GetOggettoAZURE(IDRisorsa, True)
            Dim r As Risorsa = GetOggettoAZURE(IDRisorsa, ConByte, AnteprimaPDF)
            Return r
        End Function

        Public Shared Function GetOggetto(Chiave1 As String, Chiave2 As String, Chiave3 As String, Chiave4 As String) As Risorsa
            Return GetOggetto(Chiave1, Chiave2, Chiave3, Chiave4, True)
        End Function
        Public Shared Function GetOggetto(Chiave1 As String, Chiave2 As String, Chiave3 As String, Chiave4 As String, ConByte As Boolean) As Risorsa

            Dim SQLStr As New StringBuilder

            SQLStr.Append("SELECT TOP (1) r.idrisorsaimmagine")
            SQLStr.Append(" FROM RisorseImmagini r with(nolock)")

            If String.IsNullOrWhiteSpace(Chiave1 & Chiave2 & Chiave3 & Chiave4) Then
                SQLStr.Append(" WHERE 1=2")
            Else
                SQLStr.Append(" WHERE 1=1")
                SQLStr.Append(" AND r.Chiave1='" & Chiave1 & "'")
                SQLStr.Append(" AND r.Chiave2='" & Chiave2 & "'")
                SQLStr.Append(" AND r.Chiave3='" & Chiave3 & "'")
                SQLStr.Append(" AND r.Chiave4='" & Chiave4 & "'")
                SQLStr.Append(" AND r.Versione=0")
            End If
            Return GetRisorsaAZURE(SqlStr.ToString,ConByte)
        End Function

#End Region

#Region "Metodi Ereditati"

        Public Shared Function Aggiorna(r As Risorsa, SalvaInBozza As Boolean) As Risorsa 'add luca
            Dim DM As DataManager = New DataManager 'add luca
            Return Aggiorna(r, SalvaInBozza, DM) 'add luca
        End Function 'add luca
        Public Shared Function Aggiorna(r As Risorsa, SalvaInBozza As Boolean,DM As DataManager) As Risorsa

            If Not r.ID.HasValue Then
                Dim RisOriginale As Risorsa = GetOggetto(r.Chiave1, r.Chiave2, r.Chiave3, r.Chiave4, False)
                If RisOriginale IsNot Nothing Then r.ID = RisOriginale.ID
                Else 
            End If
            'Ripristinata da LucaS l'11/02/2017 per salvare in modo definitivo 
            'la risorsa caricata temporaneamente quando non si è in bozza.
            If r.Versione.HasValue AndAlso Integer.Parse(r.Versione) = 999 AndAlso Not SalvaInBozza Then
                r.Versione = 0
            End If

            If r.ID.HasValue Then

                Dim Blob As Byte() = Nothing
                Dim AnteprimaPresente As Boolean? = Nothing
                Dim BlobAnteprima As Byte() = Nothing
                Dim azurecfg as New AzureConfig
                azurecfg = get_azureConfig("SaApplication")
                Dim bs As New BlobService(azurecfg.AccountName, azurecfg.AccountKey)
                'il booleano nullable serve per quelle risorse che aggiornano solo i metadati senza blob
                'non so dove esiste, ma esiste visto che il codice fu modificato da Luca e Marco il 06/09/2012 come da mail di Pamela
                'Qualora il Blob esista e sia disponibile un'anteprima il booleano assume il valore e viene inserito e aggiornato nel testo della query
                'se invece il booleano non viene valorizzato, non viene indicato nel corpo della query e il valore del parametro viene solo impostato
                'ma non utilizzato

                'Using dm
                Try
                        Dim ht As List(Of SqlClient.SqlParameter) = New List(Of SqlClient.SqlParameter)
                           ht.Add(New SqlClient.SqlParameter("@idRisorsaImmagine", r.ID.Value))
                           ht.Add(New SqlClient.SqlParameter("@Chiave1", IIf(r.Chiave1 Is Nothing, DBNull.Value, r.Chiave1)))
                           ht.Add(New SqlClient.SqlParameter("@Chiave2", IIf(r.Chiave2 Is Nothing, DBNull.Value, r.Chiave2)))
                           ht.Add(New SqlClient.SqlParameter("@Chiave3", IIf(r.Chiave3 Is Nothing, DBNull.Value, r.Chiave3)))
                           ht.Add(New SqlClient.SqlParameter("@Chiave4", IIf(r.Chiave4 Is Nothing, DBNull.Value, r.Chiave4)))
                           ht.Add(New SqlClient.SqlParameter("@NomeFile", IIf(r.NomeFile Is Nothing, DBNull.Value, r.NomeFile)))
                           ht.Add(New SqlClient.SqlParameter("@Versione", r.Versione.GetValueOrDefault))
                           ht.Add(New SqlClient.SqlParameter("@Anteprima", AnteprimaPresente.GetValueOrDefault))
                        DM.ExNonQueryByProcedure("varie.UpdateRisorseImmagini", ht, 300)

                     If r.ByteData IsNot Nothing Then
                        Try
                            'Aggiorno la Risorsa su AZURE
                            Dim ms As New IO.MemoryStream(r.ByteData, False)
                            bs.UpdateBlob(azurecfg.Container, r.ID.ToString(), ms)
                        Catch ex As Exception
                            Throw
                        End Try
                    End if
                Catch ex As Exception
                     Throw
                    End Try

                '---------------------------------------------------------------------------------------------

            ElseIf r.ByteData IsNot Nothing Then 
                r = RisorsaController.Inserisci(r,DM)
            End If

            Return r

        End Function

        Public Shared Function Elimina(IDRisorsa As Integer) As Boolean 'add luca
            Dim dm As DataManager = New DataManager 'add luca
            Return Elimina(IDRisorsa, dm) 'add luca
        End Function 'add luca
        Public Shared Function Elimina(IDRisorsa As Integer, dm As DataManager) As Boolean
            Return Elimina(New Risorsa With {.ID = IDRisorsa}, dm)
        End Function

        Public Shared Function Elimina(r As Risorsa, dm As DataManager) As Boolean

            'Return True 'ae20171113: le risorse fisiche NON devono essere cancellate!!!!

            Dim esito = False

            If r IsNot Nothing AndAlso r.ID.HasValue Then
                'Using dm As New DataManager

                Try
                    'dm.BeginTrans()
                    dm.ExSql("DELETE FROM RisorseImmagini WHERE IDRisorsaImmagine=" & r.ID.Value.ToString)
                    esito = True
                    'dm.CommitTrans()
                Catch ex As Exception
                    'dm.RollbackTrans()
                    Throw ex
                End Try
                'End Using
            End If

            Return esito

        End Function
        Public Shared Function Inserisci(r As Risorsa,dm As DataManager) As Risorsa

            If Not r.IdUtenteCreazione.HasValue Then r.IdUtenteCreazione = r.IDUtente
            If Not r.DataCreazione.HasValue Then r.DataCreazione = Now
            If Not r.Versione.HasValue Then r.Versione = 0
           
            Dim Blob As Byte() = Utility.GenericCompressor.Comprimi(r.ByteData)
            r.CreaAnteprima
            Dim BlobAnteprima As Byte() = Utility.GenericCompressor.Comprimi(r.ByteDataAnteprima)

            Dim azurecfg as AzureConfig = get_azureConfig("SaApplication")
            DIM bs as New BlobService(azurecfg.AccountName,azurecfg.AccountKey)

            'Using dm
            Try
                        Dim ht As List(Of SqlClient.SqlParameter) = New List(Of SqlClient.SqlParameter)
                           ht.Add(New SqlClient.SqlParameter("@Chiave1", IIf(r.Chiave1 Is Nothing, DBNull.Value, r.Chiave1)))
                           ht.Add(New SqlClient.SqlParameter("@Chiave2", IIf(r.Chiave2 Is Nothing, DBNull.Value, r.Chiave2)))
                           ht.Add(New SqlClient.SqlParameter("@Chiave3", IIf(r.Chiave3 Is Nothing, DBNull.Value, r.Chiave3)))
                           ht.Add(New SqlClient.SqlParameter("@Chiave4", IIf(r.Chiave4 Is Nothing, DBNull.Value, r.Chiave4)))
                           ht.Add(New SqlClient.SqlParameter("@NomeFile", IIf(r.NomeFile Is Nothing, DBNull.Value, r.NomeFile)))
                           ht.Add(New SqlClient.SqlParameter("@Versione", r.Versione.GetValueOrDefault))
                           r.ID=dm.ExScalarByProcedure("varie.InsertRisorseImmagini", ht)
                            
                        If Blob IsNot Nothing Then
                                Try
                            Dim ht0 As List(Of SqlClient.SqlParameter) = New List(Of SqlClient.SqlParameter)
                           ht0.Add(New SqlClient.SqlParameter("@IDRisorsa", r.ID))
                            Dim bl As New SqlClient.SqlParameter With {
                                .ParameterName = "FileData",
                                .SqlDbType = SqlDbType.Image,
                                .Value = Blob
                            }
                            ht0.Add(bl)
                            Dim ant as new SqlClient.SqlParameter With {
                                .ParameterName = "FileDataAnteprima",
                                .SqlDbType = SqlDbType.Image,
                                .Value = IIf(BlobAnteprima Is Nothing, DBNull.Value, BlobAnteprima)
                            }
                            ht0.Add(ant)

                            Dim ms As New IO.MemoryStream(r.ByteData, False)
                            bs.UploadBlob(azurecfg.Container, r.ID.ToString, ms)
                                Catch ex As Exception
                                End Try                        
                            End If
                    Catch ex As Exception
                     Throw
                    End Try
            'End Using

            '---------------------------------------------------------------------------------------------------
            Return r

        End Function

        Public Shared Function InserisciAZURE(r As Risorsa) As Risorsa

            If Not r.IdUtenteCreazione.HasValue Then r.IdUtenteCreazione = r.IDUtente
            If Not r.DataCreazione.HasValue Then r.DataCreazione = Now
            If Not r.Versione.HasValue Then r.Versione = 0
            Dim azurecfg As AzureConfig = get_azureConfig("SaApplication")

            Dim bs As New BlobService(azurecfg.AccountName, azurecfg.AccountKey)
            Try
                Dim ms As New IO.MemoryStream(r.ByteData, False)
                bs.UploadBlob(azurecfg.Container, r.ID.ToString, ms)
            Catch ex As Exception
                Throw
            End Try
            Return r
        End Function

        Public Shared Function InserisciAZURETEST(r As Risorsa) As Risorsa

            If Not r.IdUtenteCreazione.HasValue Then r.IdUtenteCreazione = r.IDUtente
            If Not r.DataCreazione.HasValue Then r.DataCreazione = Now
            If Not r.Versione.HasValue Then r.Versione = 0
            Dim azurecfg As AzureConfig = get_azureConfig("SaApplicationTEST")

            Dim bs As New BlobService(azurecfg.AccountName, azurecfg.AccountKey)
            Try
                Dim ms As New IO.MemoryStream(r.ByteData, False)
                bs.UploadBlob(azurecfg.Container, r.ID.ToString, ms)
            Catch ex As Exception
                Throw
            End Try
            Return r
        End Function

        Public Shared Function InserisciCAIAZURE(r As Risorsa) As Risorsa

            If Not r.IdUtenteCreazione.HasValue Then r.IdUtenteCreazione = r.IDUtente
            If Not r.DataCreazione.HasValue Then r.DataCreazione = Now
            If Not r.Versione.HasValue Then r.Versione = 0
            Dim azurecfg As AzureConfig = get_azureConfig("SaApplicationCAI")

            Dim bs As New BlobService(azurecfg.AccountName, azurecfg.AccountKey)
            Try
                Dim ms As New IO.MemoryStream(r.ByteData, False)
                bs.UploadBlob(azurecfg.Container, r.ID.ToString, ms)
            Catch ex As Exception
                Throw
            End Try
            Return r
        End Function

        Public Shared Function InserisciProtEstAZURE(r As Risorsa) As Risorsa

            If Not r.IdUtenteCreazione.HasValue Then r.IdUtenteCreazione = r.IDUtente
            If Not r.DataCreazione.HasValue Then r.DataCreazione = Now
            If Not r.Versione.HasValue Then r.Versione = 0
            Dim azurecfg As AzureConfig = get_azureConfig("SaApplicationProtEst")

            Dim bs As New BlobService(azurecfg.AccountName, azurecfg.AccountKey)
            Try
                Dim ms As New IO.MemoryStream(r.ByteData, False)
                bs.UploadBlob(azurecfg.Container, r.ID.ToString, ms)
            Catch ex As Exception
                Throw
            End Try
            Return r
        End Function
        Public class AzureConfig
            public AccountKey As String
            public AccountName as String
            public Container as String
        End Class

        Public Shared Function get_azureConfig(plugin As String) As AzureConfig
            Dim AzureCfg As New AzureConfig
            Using conn As New SqlClient.SqlConnection(DataUtility.GetStringaConnessione())
                conn.Open()
                Try
                    Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                        cmd.CommandText = "Select descrizione,valore from varie.AppConfig_Keys k where k.plugin=@plugin"
                        cmd.Parameters.AddWithValue("@plugin", plugin.ToString())
                        Dim dr As SqlDataReader = cmd.ExecuteReader()
                        If dr.HasRows Then
                            Dim dict As New Dictionary(Of String, String)
                            While dr.Read()
                                dict.Add(dr("Descrizione"), dr("Valore"))
                            End While

                            AzureCfg.AccountKey = dict("AccountKey")
                            AzureCfg.AccountName = dict("AccountName")
                            AzureCfg.Container = dict("Container")
                        End If
                    End Using
                Catch ex As Exception
                    Throw
                End Try
            End Using

            Return AzureCfg
        End Function

#End Region

#Region "Liste"

        Public Shared Function GetRisorse(Chiave1 As String, Chiave2 As String, Chiave3 As String, Chiave4 As String) As List(Of Risorsa)
            Return GetRisorse(Chiave1, Chiave2, Chiave3, Chiave4, False)
        End Function

        Public Shared Function GetRisorse(Chiave1 As String, Chiave2 As String, Chiave3 As String, Chiave4 As String, ConByte As Boolean) As List(Of Risorsa)
            Dim dt As DataTable
            Dim SQLStr As New StringBuilder
            Dim l As New List(Of Risorsa)

            SQLStr.Append("SELECT r.IDRisorsaImmagine")
            SQLStr.Append(" FROM RisorseImmagini r with(nolock)")

            If String.IsNullOrWhiteSpace(Chiave1 & Chiave2 & Chiave3 & Chiave4) Then
                SQLStr.Append(" WHERE 1=2")
            Else
                SQLStr.Append(" WHERE 1=1")
                SQLStr.Append(" AND r.Chiave1='" & Chiave1 & "'")
                If Not String.IsNullOrEmpty(Chiave2) Then SQLStr.Append(" AND r.Chiave2='" & Chiave2 & "'") 
                SQLStr.Append(" AND r.Chiave3='" & Chiave3 & "'")
                    SQLStr.Append(" AND r.Chiave4='" & Chiave4 & "'")
                SQLStr.Append(" AND r.Versione=0")
                SQLStr.Append(" AND r.Chiave2<>'Cancellato'")
            End If

                Using dm As New DataManager
                dt = dm.GetDataTable(SQLStr.ToString)
            End Using

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For Each dr As DataRow In dt.Rows
                    l.Add(GetOggetto(dr("IDRisorsaImmagine"), ConByte))
                Next
            End If

            Return l

        End Function

#End Region

        Public Shared Function RidimensionaRisorsa(_r As Risorsa, x As Integer, y As Integer) As Risorsa
            Dim i As Drawing.Image = _r.Immagine
            Dim i2 As Drawing.Image = SAApplication.Utility.Immagini.RidimensionaImmagine(i, x, y)
            _r.ByteData = SAApplication.Utility.Immagini.ConverteImmagineInArrayDiByte(i2)
            Return _r
        End Function

    End Class
End Namespace