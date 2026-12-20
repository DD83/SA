Imports SAApplication.Eccezioni
Imports System.Text
Imports System.Reflection
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto
Namespace Controller.Supporto
    Public Class OggettoAnagraficaController


#Region "Ereditati"


        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _OggettoAnag As OggettoAnagrafica) As OggettoAnagrafica
            Return _OggettoAnag
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _OggettoAnag As OggettoAnagrafica) As Boolean
            Return False
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _OggettoAnag As OggettoAnagrafica) As OggettoAnagrafica
            Return _OggettoAnag
        End Function


        Public Shared Function Ricerca(ByVal DM As DataManager, ByVal _OggettoAnag As OggettoAnagrafica) As System.Collections.Generic.List(Of OggettoAnagrafica)

            Return Nothing
        End Function
#End Region


#Region "Shared Metodi"
        Public Shared Function GetOggettoAnagrafica(ByVal Codice As String, ByVal IDCommittente As Integer) As OggettoAnagrafica
            Dim DM As New DataManager
            Dim _AnagObject As OggettoAnagrafica = Nothing
            Try
                Dim _StrSql As New StringBuilder("")
                _StrSql.Append("SELECT * from OggettiAnagrafica Where CodiceOggetto='" & Codice & "' AND IDCommittente=" & IDCommittente)
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                If DT.Rows.Count > 0 Then
                    Dim DR As DataRow = DT.Rows(0)
                    Dim _TipoOggetto As Type = Type.GetType(DR("ClasseOggetto").ToString)
                    Dim _ctr As ConstructorInfo = _TipoOggetto.GetConstructor(Type.EmptyTypes)
                    _AnagObject = DirectCast(_ctr.Invoke(New Object() {}), OggettoAnagrafica)
                    _AnagObject.Descrizione = DR("Nome").ToString
                End If
            Catch ex As Exception
                Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
            Finally
                DM.Dispose()
            End Try
            Return _AnagObject
        End Function

#End Region


    End Class
End Namespace
