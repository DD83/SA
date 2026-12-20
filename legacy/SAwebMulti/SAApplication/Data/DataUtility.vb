Imports SAApplication.Oggetti
Imports System.Reflection
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Runtime.Serialization.Formatters.Binary
Imports System.Text
Imports System.Configuration
Imports System.Web



Public Class DataUtility
    Public Shared Function EsisteCampoDB(ByVal _dr As SqlDataReader, ByVal NomeCampo As String) As Boolean
        Return _dr.GetSchemaTable().Columns.Contains(NomeCampo)
    End Function
    Public Shared Function EsisteCampoDB(ByVal _dr As DataRow, ByVal NomeCampo As String) As Boolean
        Return _dr.Table.Columns.Contains(NomeCampo)
    End Function
    Public Shared Function EsisteCampoDBNonDBNull(ByVal _dr As DataRow, ByVal NomeCampo As String) As Boolean
        Return EsisteCampoDB(_dr, NomeCampo) AndAlso _dr(NomeCampo) IsNot DBNull.Value
    End Function
    Public Shared Function PutCampoDBInProprieta(ByVal _Object As Object, ByVal _drd As SqlDataReader, ByVal NomeCampo As String, ByVal NomeProprieta As String) As Object
        Dim dt As New DataTable
        dt.Load(_drd)
        Dim _dr As DataRow = dt.Rows(0)
        Return PutCampoDBInProprieta(_Object, _dr, NomeCampo, NomeProprieta)
    End Function
    Public Shared Function PutCampoDBInProprieta(ByVal _Object As Object, ByVal _dr As DataRow, ByVal NomeCampo As String, ByVal NomeProprieta As String) As Object

        If _Object IsNot Nothing Then
            Dim _tipo As Type = _Object.GetType()
            Dim _PropertyInfo As PropertyInfo = _tipo.GetProperty(NomeProprieta, BindingFlags.IgnoreCase + BindingFlags.Public + BindingFlags.Instance)
            If DataUtility.EsisteCampoDB(_dr, NomeCampo) And _PropertyInfo IsNot Nothing Then
                If _dr(NomeCampo) IsNot DBNull.Value Then
                    Dim _tipoProp As Type = _PropertyInfo.PropertyType
                    If _tipoProp.IsGenericType AndAlso _tipoProp.GetGenericTypeDefinition().Equals(GetType(Nullable(Of ))) Then
                        _tipoProp = Nullable.GetUnderlyingType(_tipoProp)
                    End If
                    If _tipoProp.IsEnum Then

                        _PropertyInfo.SetValue(_Object, [Enum].Parse(_tipoProp, _dr(NomeCampo)), Nothing)
                    Else
                        _PropertyInfo.SetValue(_Object, Utility.GestioneOgetti.ChangeType(_dr(NomeCampo), _PropertyInfo.PropertyType), Nothing)
                    End If
                End If
            End If
        End If
        Return _Object
    End Function


    Public Shared Function PutProprietaInCampoDB(ByVal _Object As Object, ByVal _dr As DataRow, ByVal NomeCampo As String, ByVal NomeProprieta As String) As DataRow
        If _Object IsNot Nothing Then
            Dim _tipo As Type = _Object.GetType()
            Dim ObjectValue As Object = Nothing
            Dim _PropertyInfo As PropertyInfo = _tipo.GetProperty(NomeProprieta, BindingFlags.IgnoreCase + BindingFlags.Public + BindingFlags.Instance)
            If DataUtility.EsisteCampoDB(_dr, NomeCampo) And _PropertyInfo IsNot Nothing Then
                Dim _tipoProp As Type = _PropertyInfo.PropertyType
                If _PropertyInfo.GetValue(_Object, Nothing) IsNot Nothing Then
                    ObjectValue = _PropertyInfo.GetValue(_Object, Nothing)
                    If _tipoProp.IsGenericType AndAlso _tipoProp.GetGenericTypeDefinition().Equals(GetType(Nullable(Of ))) Then
                        _tipoProp = Nullable.GetUnderlyingType(_tipoProp)
                    End If
                    If _tipoProp.GetField("MinValue") IsNot Nothing AndAlso ObjectValue.Equals(_tipoProp.GetField("MinValue").GetValue(_tipoProp)) Then
                        ObjectValue = DBNull.Value
                    End If
                    _dr(NomeCampo) = ObjectValue
                End If
            End If
        End If
        Return _dr
    End Function

    Public Shared Function GetStringaConnessione() As String
        Return GetStringaConnessione(False)
    End Function
    Public Shared Function GetStringaConnessione(ByVal Risorse As Boolean) As String
        Dim StrConnessione As String

        If HttpContext.Current IsNot Nothing Then
            If Risorse Then
                StrConnessione = ConfigurationManager.ConnectionStrings("ProduzioneFiles").ConnectionString
            Else
                StrConnessione = ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString
            End If
        Else
            If Risorse Then
                StrConnessione = ConfigurationManager.AppSettings("StringaDiConnessioneDatiSAFiles") 'da Eliminare
            Else
                StrConnessione = ConfigurationManager.AppSettings("StringaDiConnessioneDatiSA")
            End If
        End If

        Return StrConnessione
    End Function

    Public Shared Function GetSqlConnectionStringBuilder() As SqlConnectionStringBuilder
        Return GetSqlConnectionStringBuilder(False)
    End Function
    Public Shared Function GetSqlConnectionStringBuilder(ByVal Risorse As Boolean) As SqlConnectionStringBuilder
        Dim StrConnessione As String = GetStringaConnessione(Risorse)
        Return GetSqlConnectionStringBuilder(StrConnessione)
    End Function
    Public Shared Function GetSqlConnectionStringBuilder(ByVal StringaDiConnessione As String) As SqlConnectionStringBuilder
        Dim Decoder As SqlClient.SqlConnectionStringBuilder
        Decoder = New SqlClient.SqlConnectionStringBuilder(StringaDiConnessione)
        Return Decoder
    End Function

    Public Class Serializzazione
        Public Shared Function DeCodificaOggetto(ByVal Stringa64 As String) As Object
            Dim o As Object = Nothing
            If Not String.IsNullOrEmpty(Stringa64) Then
                Dim b() As Byte = Convert.FromBase64String(Stringa64)
                b = Utility.GenericCompressor.DeComprimi(b)
                Dim bf As BinaryFormatter = New BinaryFormatter
                Using ms As New MemoryStream(b)
                    o = bf.Deserialize(ms)
                End Using
            End If
            Return o
        End Function
        Public Shared Function CodificaOggetto(ByVal Oggetto As Object) As String

            Dim bf As BinaryFormatter = New BinaryFormatter()
            Dim b() As Byte
            Using ms As New MemoryStream
                bf.Serialize(ms, Oggetto)
                b = Utility.GenericCompressor.Comprimi(ms.ToArray)
            End Using

            Return Convert.ToBase64String(b)
        End Function
        'Public Shared Function LeggiDatiTemporanei(ByVal Stringa64 As String) As Object
        '    Dim o As Object = Nothing
        '    If Not String.IsNullOrEmpty(Stringa64) Then
        '        Dim b() As Byte = Convert.FromBase64String(Stringa64)
        '        b = Utility.GenericCompressor.DeComprimi(b)
        '        Dim bf As BinaryFormatter = New BinaryFormatter
        '        Using ms As New MemoryStream(b)
        '            o = bf.Deserialize(ms)
        '        End Using
        '    End If
        '    Return o
        'End Function

        'Public Shared Function SalvaDatiTemporanei(ByVal Oggetto As Object) As String

        '    Dim bf As BinaryFormatter = New BinaryFormatter()
        '    Dim b() As Byte
        '    Using ms As New MemoryStream
        '        bf.Serialize(ms, Oggetto)
        '        b = Utility.GenericCompressor.Comprimi(ms.ToArray)
        '    End Using

        '    Return Convert.ToBase64String(b)
        'End Function
        'Public Shared Function AggiornaDatiTemporanei(ByVal Stringa64 As String, ByVal Oggetto As Object) As String

        '    Dim bf As BinaryFormatter = New BinaryFormatter()
        '    Dim b() As Byte
        '    Using ms As New MemoryStream
        '        bf.Serialize(ms, Oggetto)
        '        b = Utility.GenericCompressor.Comprimi(ms.ToArray)
        '    End Using

        '    Return Convert.ToBase64String(b)
        'End Function
        '''' <summary>
        '''' Ritorna la deserializzazione dell'oggetto sul DataBase identificato dalla chiave passata
        '''' </summary>
        '''' <param name="Chiave"></param>
        '''' <returns></returns>
        '''' <remarks></remarks>
        Public Shared Function LeggiDatiTemporanei(ByVal Chiave As Integer?) As Object

            Dim Risultato As Object = Nothing
            If Chiave.HasValue Then

                Dim cmd_Select As New SqlCommand
                Dim Conn_Select As New SqlConnection(GetStringaConnessione(False))
                With cmd_Select
                    .Connection = Conn_Select
                    .CommandType = CommandType.Text
                    .CommandText = "Select ValoreBinario from DatiTemporanei with(nolock) where idTemporanea=" & Chiave
                End With

                Conn_Select.Open()
                Try
                    Risultato = cmd_Select.ExecuteScalar()
                    If Risultato IsNot Nothing AndAlso Risultato IsNot DBNull.Value Then

                        Dim b() As Byte = DirectCast(Risultato, Byte())
                        Dim bf As BinaryFormatter = New BinaryFormatter
                        Using ms As New MemoryStream(b)
                            Risultato = bf.Deserialize(ms)
                        End Using
                    Else
                        Risultato = Nothing
                    End If
                Catch ex As Exception
                    Throw ex
                Finally
                    cmd_Select.Dispose()
                    Conn_Select.Close()
                    Conn_Select.Dispose()
                End Try
            End If
            Return Risultato
        End Function
        ''' <summary>
        ''' Funzione di serializzazione su database
        ''' Ritorna l'id assegnato
        ''' </summary>
        ''' <param name="Oggetto"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Shared Function SalvaDatiTemporanei(ByVal Oggetto As Object) As Integer?
            Dim Risultato As Integer? = Nothing

            If Oggetto IsNot Nothing Then
                Dim Valore As Object = DBNull.Value

                Dim bf As BinaryFormatter = New BinaryFormatter
                Using ms As New MemoryStream
                    bf.Serialize(ms, Oggetto)
                    Valore = ms.ToArray
                End Using

                Dim cmd_Insert As New SqlCommand
                Dim Conn_Insert As New SqlConnection(GetStringaConnessione())

                With cmd_Insert
                    .Connection = Conn_Insert
                    .CommandType = CommandType.Text
                    .CommandText = "INSERT INTO DatiTemporanei (DataInserimento,ValoreBinario) VALUES(dbo.PT_getdate(),@Valore) SET @Id=SCOPE_IDENTITY()"
                    Dim paramId As New SqlParameter("@Id", SqlDbType.Int)
                    paramId.Direction = ParameterDirection.Output
                    .Parameters.Add(paramId)
                    .Parameters.Add("@Valore", SqlDbType.Image)
                End With

                cmd_Insert.Parameters("@Valore").Value = Valore

                Conn_Insert.Open()
                Try
                    cmd_Insert.ExecuteNonQuery()
                    Risultato = cmd_Insert.Parameters("@Id").Value
                Catch ex As Exception
                    Throw ex
                Finally
                    cmd_Insert.Dispose()
                    Conn_Insert.Close()
                    Conn_Insert.Dispose()
                End Try
            End If

            Return Risultato
        End Function
        Public Shared Sub AggiornaDatiTemporanei(ByVal Id As Integer, ByVal Oggetto As Object)

            Dim Valore As Object = DBNull.Value
            Dim cmd_Update As New SqlCommand
            Dim Conn_Update As New SqlConnection(GetStringaConnessione())

            With cmd_Update
                .Connection = Conn_Update
                .CommandType = CommandType.Text
                .CommandText = "UPDATE DatiTemporanei set ValoreBinario=@Valore where idtemporanea=@Id"
                .Parameters.Add("@Id", SqlDbType.Int)
                .Parameters.Add("@Valore", SqlDbType.Image)
            End With

            Conn_Update.Open()
            Try
                If Oggetto IsNot Nothing Then
                    Using ms As New MemoryStream
                        Dim bf As BinaryFormatter = New BinaryFormatter
                        bf.Serialize(ms, Oggetto)
                        Valore = ms.ToArray
                    End Using
                End If

                cmd_Update.Parameters("@Valore").Value = Valore
                cmd_Update.Parameters("@Id").Value = Id

                cmd_Update.ExecuteNonQuery()

            Catch ex As Exception
                Throw ex
            Finally
                cmd_Update.Dispose()
                Conn_Update.Close()
                Conn_Update.Dispose()
            End Try

        End Sub

    End Class

End Class
