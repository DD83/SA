Partial Class DsStampaTrasparenza
    Partial Class ModelloTrasparenzaDataTable

        Private Sub ModelloSearsamentoDataTable_ColumnChanging(sender As System.Object, e As System.Data.DataColumnChangeEventArgs) Handles Me.ColumnChanging
            If (e.Column.ColumnName = Me.IndirizzoChiamanteColumn.ColumnName) Then
                'Aggiungere qui il codice utente
            End If

        End Sub

    End Class

End Class
