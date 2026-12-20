Imports GretaEasyApplication.Eccezioni
Imports System.Text
Namespace Oggetti.Documenti
    Public Class DocumentoProva
        Inherits Documento

        Dim _StrSql As StringBuilder
        Private _Prova As String
        Public Sub New(ByVal DM As DataManager, ByVal IDUtente As Integer)
            MyBase.New(DM, IDUtente)
        End Sub

        Public Sub New(ByVal DM As DataManager, ByVal IDUtente As Integer, ByVal IDDatiDocumento As Integer)
            MyBase.New(DM, IDUtente, IDDatiDocumento)
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select  *")
                _StrSql.Append(" from")
                _StrSql.Append(" TBProva ")
                _StrSql.Append(" Where IDDatiDocumento=" & IDDatiDocumento.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Me.GetOggetto(DT.Rows(0))
                Else
                    Throw New GretaEasyEccezione("DocumentoProva non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
        End Sub

        Public Property Prova() As String
            Get
                Return (Me._Prova)
            End Get
            Set(ByVal Value As String)
                Me._Prova = Value
            End Set
        End Property

        Protected Friend Overrides Sub Inserisci()
            Try
                MyBase.Inserisci()
                _StrSql = New StringBuilder("Select * from TBProva where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = Me.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)

            End Try
        End Sub
        Public Overrides Sub Aggiorna()
            If Me.ID > 0 Then
                MyBase.Aggiorna()
                _StrSql = New StringBuilder("SELECT * FROM TBProva Where IDDatiDocumento=" & Me.ID)
                Dim DT As DataTable = Me.DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = Me.PutOggetto(DR)
                    Me.DM.UpdateDataTable(DT, _StrSql.ToString)
                Else
                    Throw New GretaEasyEccezione("Documnento Prova non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                Me.Inserisci()
            End If
        End Sub

        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Prova", "Prova")
            
        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Prova", "Prova")
            Return _dr
        End Function
    End Class
End Namespace
