Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti
Imports System.Text
Imports SAApplication.Utility
Namespace Controller.Documenti
    Public Class CiccioMiccioController

        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?) As CiccioMiccio
            Dim _CiccioMiccio As New CiccioMiccio
            _CiccioMiccio.ModelloDocumento.Codice = "Ciccio"
            _CiccioMiccio = DocumentoController.getOggetto(IDUtente, IDCommittente, _CiccioMiccio)
            Return _CiccioMiccio
        End Function
        Public Shared Function GetOggetto(ByVal IDUtente As Integer?, ByVal IDCommittente As Integer?, ByVal Codice As String) As CiccioMiccio
            Dim _CiccioMiccio As New CiccioMiccio
            _CiccioMiccio.ModelloDocumento.Codice = Codice
            _CiccioMiccio = DocumentoController.getOggetto(IDUtente, IDCommittente, _CiccioMiccio)
            Return _CiccioMiccio
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDUtente As Integer?, ByVal IDDatiDocumento As Integer?) As CiccioMiccio
            Dim _StrSql As StringBuilder
            Dim _CiccioMiccio As New CiccioMiccio
            _CiccioMiccio.ID = IDDatiDocumento
            _CiccioMiccio = DocumentoController.getOggetto(DM, _CiccioMiccio, IDUtente)
            Try
                _StrSql = New StringBuilder
                _StrSql.Append(" select  *")
                _StrSql.Append(" from")
                _StrSql.Append(" CiccioMiccio CM")
                '_StrSql.Append(" LEFT OUTER JOIN UTENTI U ON CM.IDPersona=U.IDUtente ")
                _StrSql.Append(" Where IDDatiDocumento=" & IDDatiDocumento.ToString)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    _CiccioMiccio.GetOggetto(DT.Rows(0))
                Else
                    Throw New GretaEasyEccezione("Documento CiccioMiccio non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            End Try
            Return _CiccioMiccio
        End Function
        Protected Friend Shared Function Inserisci(ByVal DM As DataManager, ByVal _CiccioMiccio As CiccioMiccio) As CiccioMiccio
            Dim _StrSql As StringBuilder
            Try
                _CiccioMiccio = DocumentoController.Inserisci(DM, _CiccioMiccio)
                _StrSql = New StringBuilder("Select * from CiccioMiccio where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _CiccioMiccio.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
               
            Catch Gex As GretaEasyEccezione
                Throw Gex
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)

            End Try
            Return _CiccioMiccio
        End Function
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _CiccioMiccio As CiccioMiccio) As CiccioMiccio
            Dim _StrSql As StringBuilder
            If _CiccioMiccio.ID > 0 Then
                _CiccioMiccio = DocumentoController.Aggiorna(DM, _CiccioMiccio)

                _StrSql = New StringBuilder("Select * from CiccioMiccio where IDDatiDocumento=" & _CiccioMiccio.ID)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    DR = _CiccioMiccio.PutOggetto(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)

                   
                Else
                    Throw New GretaEasyEccezione("Documento non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                End If
            Else
                _CiccioMiccio = Inserisci(DM, _CiccioMiccio)
            End If

            Return _CiccioMiccio


        End Function
       
        Public Shared Function Ricerca(ByVal _CiccioMiccio As CiccioMiccio) As System.Collections.Generic.List(Of CiccioMiccio)
            Dim DM As New DataManager
            Dim listaDocumenti As New List(Of CiccioMiccio)
            Try
                Dim _StrSql As New StringBuilder
              
                _StrSql.Append("SELECT * FROM CiccioMiccio")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                For Each Dr As DataRow In DT.Rows
                    Dim _Doc As New CiccioMiccio
                    _Doc.GetOggetto(Dr)
                    listaDocumenti.Add(_Doc)
                Next

            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return listaDocumenti
        End Function

        Public Shared Function Stampa(ByVal IDDatiDocumento As Integer) As Byte()
            Dim Dm As New DataManager
            Try
                Return Stampa(Dm, IDDatiDocumento)
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                Dm.Dispose()
            End Try
            Return Nothing
        End Function
        Public Shared Function Stampa(ByVal DM As DataManager, ByVal IDDatiDocumento As Integer) As Byte()
            'Dim _DS As New DataSet
            'Dim _par As New Hashtable
            '_par.Add("@IDDatiDocumento", IDDatiDocumento)

            '_DS = DM.GetDataSetByProcedure("up_StampaCiccioMiccio", _par)
            '_DS.Tables(0).TableName = "Pratiche_CiccioMiccio"
            '_DS.Tables(1).TableName = "Pratiche_Fornitori"
            '_DS.Tables(2).TableName = "Pratiche_Corpi"
            '_DS.Tables(3).TableName = "Pratiche_Veicoli"
            'Dim d As New DocumentoController
            'Return d.Stampa(c  "CiccioMiccio.rdlc", _DS)
            Return Nothing
        End Function
    End Class
End Namespace