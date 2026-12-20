Imports System.Data
Imports System.Data.SqlClient
Imports System.Web
Imports System.Configuration

<Serializable()> _
Public Class DataManager
    Implements IDisposable

    Private StrConnessione As String = String.Empty
    Private Transazione As SqlTransaction = Nothing
    Private TransConn As SqlConnection = Nothing
    Private ListaConnessioniAttive As List(Of SqlConnection)



#Region "          Costruttori"
    Public Sub New()
        MyClass.New(False)
    End Sub
    Public Sub New(ByVal Risorse As Boolean)
        MyClass.New(DataUtility.GetStringaConnessione(Risorse))
    End Sub
    Public Sub New(ByVal StringaDiConnessione As String)
        Me.StrConnessione = StringaDiConnessione
        ListaConnessioniAttive = New List(Of SqlConnection)
    End Sub

#End Region

#Region "          Transazioni"

    Public Sub BeginTrans()
        Try
            TransConn = GetConnessione()
            Transazione = TransConn.BeginTransaction(IsolationLevel.ReadCommitted)
        Catch ex As Exception
            Throw ex  '"TransazioneNonCreata"
        End Try
    End Sub
    Public Sub CommitTrans()

        If Transazione Is Nothing Then
            Throw New ArgumentNullException("Transazione Non Aperta")
            Return
        End If

        Try
            Transazione.Commit()
        Catch ex As Exception
            Throw ex '"CommitInErrore"
        Finally
            Transazione.Dispose()
            Transazione = Nothing
            TransConn.Close()
            TransConn = Nothing
        End Try

    End Sub
    Public Sub RollbackTrans()
        If Transazione Is Nothing Then
            Throw New ArgumentNullException("Transazione Non Aperta")
            Return
        End If

        Try
            Transazione.Rollback()
        Catch ex As Exception
            Throw ex '"RollbackInErrore")
        Finally
            Transazione.Dispose()
            Transazione = Nothing
            TransConn.Close()
            TransConn = Nothing
        End Try
    End Sub

#End Region

#Region "          Proprietà"
    Private ReadOnly Property GetConnessione() As SqlConnection
        Get
            If String.IsNullOrEmpty(StrConnessione) Then Throw New ArgumentNullException("Stringa Connessione Non Presente")
            'controllo per stringa di connessione non valida
            Dim t_conn As New SqlConnection

            ' Aggiungo la connessione alla lista per poterla chiudere in caso di dimenticanza sul dispose di questo oggetto
            ListaConnessioniAttive.Add(t_conn)

            t_conn.ConnectionString = StrConnessione
            Try
                t_conn.Open()
            Catch ex As Exception
                t_conn = Nothing
                Throw ex
            End Try

            Return t_conn
        End Get
    End Property
    Public ReadOnly Property GetTransazione() As SqlTransaction
        Get
            Return Transazione
        End Get
    End Property
    Public ReadOnly Property GetStrConnessione() As String
        Get
            Return StrConnessione
        End Get
    End Property
#End Region


    Public Sub ExSql(ByVal StringaSQL As String)
        If String.IsNullOrEmpty(StringaSQL) Then Throw New ArgumentNullException("Stringa Sql Vuota")

        ' Creazione del comando sql
        Dim command1 As SqlCommand = GetSqlCommand()

        Try
            'Prova l'esecuzione del comando
            command1.CommandText = StringaSQL
            command1.CommandType = CommandType.Text
            command1.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex '"Esecuzione sql in errore"
        Finally
            EliminaSqlCommand(command1)
        End Try
    End Sub
    Public Function ExScalarSql(ByVal StringaSQL As String) As Object

        If String.IsNullOrEmpty(StringaSQL) Then Throw New ArgumentNullException("Stringa Sql Vuota")

        ' Creazione del comando sql
        Dim command1 As SqlCommand = GetSqlCommand()

        Try
            'Prova l'esecuzione del comando
            command1.CommandText = StringaSQL
            command1.CommandType = CommandType.Text
            Return command1.ExecuteScalar()
        Catch ex As Exception  '"Esecuzione sql in errore"
            Throw ex
        Finally
            EliminaSqlCommand(command1)
        End Try
    End Function


    Public Function GetDataTable(ByVal StringaSQL As String) As DataTable
        Return GetDataTable(StringaSQL, Nothing)
    End Function
    Public Function GetDataTable(ByVal StringaSQL As String, CommandTimeout As Integer?) As DataTable
        Dim dt As New DataTable
        RiempiDataTable(dt, StringaSQL, CommandTimeOut)
        Return dt
    End Function
    Public Function GetDataSet(ByVal StringaSQL As String) As DataSet
        Dim DS As New DataSet
        RiempiDataSet(DS, StringaSQL)
        Return DS
    End Function
    Public Function GetDataSet(ByVal StringaSQL As String, CommandTimeout As Integer?) As DataSet
        Dim DS As New DataSet
        RiempiDataSet(DS, StringaSQL, CommandTimeout)
        Return DS
    End Function

    Private Sub RiempiDataSet(ByVal DS As DataSet, ByVal StringaSQL As String)
        If String.IsNullOrEmpty(StringaSQL) Then Throw New ArgumentNullException("Stringa Sql Vuota")

        Dim command1 As SqlCommand = GetSqlCommand()
        command1.CommandText = StringaSQL
        command1.CommandType = CommandType.Text
        Dim adapter1 As SqlDataAdapter = New SqlDataAdapter(command1)
        Try
            adapter1.Fill(DS)
        Catch ex As Exception  '"Esecuzione sql in errore"
            Throw ex
        Finally
            adapter1.Dispose()
            EliminaSqlCommand(command1)
        End Try
    End Sub

    Private Sub RiempiDataSet(ByVal DS As DataSet, ByVal StringaSQL As String, CommandTimeout As Integer?)
        If String.IsNullOrEmpty(StringaSQL) Then Throw New ArgumentNullException("Stringa Sql Vuota")

        Dim command1 As SqlCommand = GetSqlCommand()
        If CommandTimeout.HasValue Then command1.CommandTimeout = CommandTimeout
        command1.CommandText = StringaSQL
        command1.CommandType = CommandType.Text
        Dim adapter1 As SqlDataAdapter = New SqlDataAdapter(command1)
        Try
            adapter1.Fill(DS)
        Catch ex As Exception  '"Esecuzione sql in errore"
            Throw ex
        Finally
            adapter1.Dispose()
            EliminaSqlCommand(command1)
        End Try
    End Sub

    Private Sub RiempiDataTable(ByVal DT As DataTable, ByVal StringaSQL As String, CommandTimeout As Integer?)
        If String.IsNullOrEmpty(StringaSQL) Then Throw New ArgumentNullException("Stringa Sql Vuota")

        Dim command1 As SqlCommand = GetSqlCommand()
        If CommandTimeout.HasValue Then command1.CommandTimeout = CommandTimeout
        command1.CommandText = StringaSQL
        command1.CommandType = CommandType.Text
        Dim adapter1 As SqlDataAdapter = New SqlDataAdapter(command1)
        Try
            adapter1.Fill(DT)
        Catch ex As Exception  '"Esecuzione sql in errore"
            Throw ex
        Finally
            adapter1.Dispose()
            EliminaSqlCommand(command1)
        End Try

    End Sub

    Public Sub UpdateDataTable(ByVal DT As DataTable, ByVal StringaSQL As String)
        UpdateDRDT(DT, StringaSQL)
    End Sub
    Public Sub UpdateDataRow(ByVal Dr As DataRow, ByVal StringaSQL As String)
        UpdateDRDT(Dr, StringaSQL)
    End Sub

    Private Sub UpdateDRDT(ByVal o As Object, ByVal StringaSQL As String)

        If StringaSQL Is Nothing OrElse StringaSQL.Length = 0 Then Throw New ArgumentNullException("Stringa Sql Vuota")

        Dim command1 As SqlCommand = GetSqlCommand()
        command1.CommandText = StringaSQL
        command1.CommandType = CommandType.Text

        Dim adapter1 As SqlDataAdapter = New SqlDataAdapter(command1)
        Dim builder1 As SqlCommandBuilder = New SqlCommandBuilder(adapter1)

        builder1.QuotePrefix = "["
        builder1.QuoteSuffix = "]"

        Try

            'Prova a eseguire l'update
            adapter1.UpdateCommand = builder1.GetUpdateCommand
            adapter1.InsertCommand = builder1.GetInsertCommand
            adapter1.DeleteCommand = builder1.GetDeleteCommand

            If TypeOf o Is DataRow Then
                Dim dr1(0) As DataRow
                dr1(0) = DirectCast(o, DataRow)
                adapter1.Update(dr1)
            ElseIf TypeOf o Is DataTable Then
                Dim dt As DataTable = DirectCast(o, DataTable)
                adapter1.Update(dt)
            End If
        Catch ex As Exception  '"Esecuzione sql in errore"
            Throw ex
        Finally
            builder1.Dispose()
            adapter1.Dispose()
            EliminaSqlCommand(command1)

        End Try
    End Sub

    Private Function GetSqlCommand() As SqlCommand
        Dim command1 As New SqlCommand
        'Se c'è una transazione uso la connessione della transazione
        If Transazione IsNot Nothing Then
            command1 = Transazione.Connection.CreateCommand()
            command1.Transaction = Transazione
        Else
            command1 = GetConnessione().CreateCommand()
        End If
        Return command1
    End Function

    Public Sub EliminaSqlCommand(ByVal command1 As SqlCommand)
        ' Se non sono in transazione chiudo la connessione e elimino il comando
        If Transazione Is Nothing Then
            command1.Connection.Close()
            command1.Connection.Dispose()
            command1.Dispose()
        Else
            'Altrimenti Elimino soltanto il comando
            command1.Dispose()
        End If

    End Sub


    Public Function ExScalarByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametro As SqlParameter) As Object
        Return ExScalarByProcedure(NomeStoredProcedure, New List(Of SqlParameter)({Parametro}), Nothing)
    End Function
    Public Function ExScalarByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametro As SqlParameter, ByVal Timeout As Integer) As Object
        Return ExScalarByProcedure(NomeStoredProcedure, New List(Of SqlParameter)({Parametro}), Timeout)
    End Function
    Public Function ExScalarByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametri As List(Of SqlParameter)) As Object
        Return ExScalarByProcedure(NomeStoredProcedure, Parametri, Nothing)
    End Function
    Public Function ExScalarByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametri As List(Of SqlParameter), ByVal Timeout As Integer?) As Object
        If String.IsNullOrEmpty(NomeStoredProcedure) Then Throw New ArgumentNullException("NomeStoredProcedureVuota")

        Dim command1 As SqlCommand = GetSqlCommand()
        With command1
            If Timeout.HasValue Then command1.CommandTimeout = Timeout
            .CommandText = NomeStoredProcedure
            .CommandType = CommandType.StoredProcedure
            If Parametri IsNot Nothing AndAlso Parametri.Count > 0 Then .Parameters.AddRange(Parametri.ToArray)
        End With

        Try
            Return command1.ExecuteScalar()
        Catch ex As Exception  'Esecuzione sql in errore
            Throw ex
        Finally
            EliminaSqlCommand(command1)
        End Try

    End Function


    Public Function ExNonQueryByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametro As SqlParameter) As List(Of SqlParameter)
        Return ExNonQueryByProcedure(NomeStoredProcedure, New List(Of SqlParameter)({Parametro}), Nothing)
    End Function
    Public Function ExNonQueryByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametro As SqlParameter, ByVal Timeout As Integer) As List(Of SqlParameter)
        Return ExNonQueryByProcedure(NomeStoredProcedure, New List(Of SqlParameter)({Parametro}), Timeout)
    End Function
    Public Function ExNonQueryByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametri As List(Of SqlParameter)) As List(Of SqlParameter)
        Return ExNonQueryByProcedure(NomeStoredProcedure, Parametri, Nothing)
    End Function
    Public Function ExNonQueryByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametri As List(Of SqlParameter), ByVal Timeout As Integer?) As List(Of SqlParameter)
        If String.IsNullOrEmpty(NomeStoredProcedure) Then Throw New ArgumentNullException("NomeStoredProcedureVuota")

        Dim command1 As SqlCommand = GetSqlCommand()

        With command1
            If Timeout.HasValue Then command1.CommandTimeout = Timeout
            .CommandText = NomeStoredProcedure
            .CommandType = CommandType.StoredProcedure
            If Parametri IsNot Nothing AndAlso Parametri.Count > 0 Then .Parameters.AddRange(Parametri.ToArray)
        End With

        Try
            command1.ExecuteNonQuery()
            Return Parametri.FindAll(Function(p) p.Direction = ParameterDirection.Output)
        Catch ex As Exception  '"Esecuzione sql in errore"
            Throw ex
        Finally
            EliminaSqlCommand(command1)
        End Try
    End Function

    Public Function GetDataSetByProcedure(ByVal NomeStoredProcedure As String) As DataSet
        Return GetDataSetByProcedure(NomeStoredProcedure, New List(Of SqlParameter))
    End Function
    Public Function GetDataSetByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametro As SqlParameter) As DataSet
        Return GetDataSetByProcedure(NomeStoredProcedure, New List(Of SqlParameter)({Parametro}), Nothing)
    End Function
    Public Function GetDataSetByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametro As SqlParameter, ByVal Timeout As Integer) As DataSet
        Return GetDataSetByProcedure(NomeStoredProcedure, New List(Of SqlParameter)({Parametro}), Timeout)
    End Function
    Public Function GetDataSetByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametri As List(Of SqlParameter)) As DataSet
        Return GetDataSetByProcedure(NomeStoredProcedure, Parametri, Nothing)
    End Function
    Public Function GetDataSetByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametri As List(Of SqlParameter), ByVal Timeout As Integer?) As DataSet
        If String.IsNullOrEmpty(NomeStoredProcedure) Then Throw New ArgumentNullException("NomeStoredProcedureVuota")


        Dim DA As New SqlDataAdapter
        Dim DS As New DataSet
        Dim command1 As SqlCommand = GetSqlCommand()

        With command1
            If Timeout.HasValue Then command1.CommandTimeout = Timeout
            .CommandText = NomeStoredProcedure
            .CommandType = CommandType.StoredProcedure
            If Parametri IsNot Nothing AndAlso Parametri.Count > 0 Then .Parameters.AddRange(Parametri.ToArray)
        End With

        Try
            DA.SelectCommand = command1
            DA.Fill(DS)
        Catch ex As Exception  '"Esecuzione sql in errore"
            Throw ex
        Finally
            DA.Dispose()
            EliminaSqlCommand(command1)
        End Try

        Return DS

    End Function


    Public Function GetDataTableByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametro As SqlParameter) As DataTable
        Return GetDataTableByProcedure(NomeStoredProcedure, New List(Of SqlParameter)({Parametro}), Nothing)
    End Function
    Public Function GetDataTableByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametro As SqlParameter, ByVal Timeout As Integer) As DataTable
        Return GetDataTableByProcedure(NomeStoredProcedure, New List(Of SqlParameter)({Parametro}), Timeout)
    End Function
    Public Function GetDataTableByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametri As List(Of SqlParameter)) As DataTable
        Return GetDataTableByProcedure(NomeStoredProcedure, Parametri, Nothing)
    End Function
    Public Function GetDataTableByProcedure(ByVal NomeStoredProcedure As String, ByVal Parametri As List(Of SqlParameter), ByVal Timeout As Integer?) As DataTable
        Dim ds As DataSet = GetDataSetByProcedure(NomeStoredProcedure, Parametri, Timeout)
        Dim dt As DataTable = ds.Tables(0)
        Return dt
    End Function


    Public Sub Dispose() Implements System.IDisposable.Dispose

        For Each conn As SqlConnection In ListaConnessioniAttive
            If conn IsNot Nothing Then
                Try
                    ' Tenta di chiudere e distruggere la connessione
                    conn.Close()
                    conn.Dispose()
                Catch ex As Exception
                    Throw ex
                End Try
            End If
        Next

    End Sub

    '  Nuovo Codice scritto Da giorgia
    Public Sub updateDataTable(ByVal DT As DataTable, ByVal sqlSelect As String, ByVal parameters As Hashtable)

        If sqlSelect Is Nothing OrElse sqlSelect.Length = 0 Then
            Throw New Exception("StringaSqlVuota")
        End If

        Dim command1 As SqlCommand = GetSqlCommand()
        Dim adapter1 As SqlDataAdapter = Nothing
        Dim builder1 As SqlCommandBuilder = Nothing
        Try
            command1.CommandText = sqlSelect
            command1.CommandType = CommandType.Text
            If parameters IsNot Nothing Then
                For Each i As String In parameters.Keys
                    Dim objs As Object() = DirectCast(parameters(i), Object())
                    command1.Parameters.Add(i, DirectCast(objs(0), System.Data.SqlDbType), objs(1).ToString().Length).Value = objs(1)
                Next
            End If
            adapter1 = New SqlDataAdapter(command1)
            builder1 = New SqlCommandBuilder(adapter1)
            builder1.QuotePrefix = "["
            builder1.QuoteSuffix = "]"
            adapter1.UpdateCommand = builder1.GetUpdateCommand()
            adapter1.InsertCommand = builder1.GetInsertCommand()
            adapter1.DeleteCommand = builder1.GetDeleteCommand()
            adapter1.Update(DT)

        Catch e As Exception
            Throw e
        Finally
            builder1.Dispose()
            adapter1.Dispose()
            EliminaSqlCommand(command1)
        End Try


    End Sub
    Public Sub FillDataTable(ByVal DT As DataTable, ByVal sqlSelect As String, ByVal parameters As Hashtable, ByVal WithSchema As Boolean)


        If sqlSelect Is Nothing OrElse sqlSelect.Length = 0 Then
            Throw New Exception("StringaSqlVuota")
        End If

        Dim command1 As SqlCommand = GetSqlCommand()

        command1.CommandType = CommandType.Text
        command1.CommandText = sqlSelect
        If parameters IsNot Nothing Then
            For Each i As String In parameters.Keys
                Dim objs As SqlParameter = DirectCast(parameters(i), SqlParameter)
                command1.Parameters.Add(objs)
            Next
        End If

        Try
            Dim adapter1 As New SqlDataAdapter(command1)
            adapter1.Fill(DT)
            If WithSchema Then
                adapter1.FillSchema(DT, SchemaType.Mapped)
            End If

            adapter1.Dispose()
        Catch ex As Exception
            Throw ex
        Finally
            command1.Parameters.Clear()
            EliminaSqlCommand(command1)
        End Try

    End Sub
    Public Function GetDataTableByPreparedStatement(ByVal sqlSelect As String, ByVal parameters As Hashtable) As DataTable
        Dim table1 As New DataTable()
        FillDataTable(table1, sqlSelect, parameters, False)
        Return table1
    End Function

End Class



