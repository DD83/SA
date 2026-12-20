Public Class GeFormattazioni

    Public Shared Function getTestoFormattato(ByVal ctrl As IGeText) As String
        Dim risultato As String = ctrl.Testo


        Select Case ctrl.TipoCampo
            Case Enumeratori.TipiCampi.Intero
                risultato = MinValue(GetType(Integer), risultato)
            Case Enumeratori.TipiCampi.Numerico, Enumeratori.TipiCampi.Valuta
                risultato = MinValue(GetType(Decimal), risultato)
            Case Enumeratori.TipiCampi.DataBreve
                risultato = IIf(risultato.StartsWith("__/__/____"), String.Empty, MinValue(GetType(DateTime), risultato))
            Case Enumeratori.TipiCampi.DataEstesa
                risultato = IIf(risultato.StartsWith("__/__/____"), String.Empty, MinValue(GetType(DateTime), risultato))
        End Select

        If Not String.IsNullOrEmpty(risultato) Then

            Select Case ctrl.TipoCampo
                'Case Enumeratori.TipiCampi.Intero ': risultato = FormatNumber(ctrl.Testo)
                Case Enumeratori.TipiCampi.Numerico : FormatNumber(ctrl.Testo, ctrl.Decimali).Replace(" "c, "")
                Case Enumeratori.TipiCampi.Valuta : risultato = FormatCurrency(ctrl.Testo, ctrl.Decimali)
                Case Enumeratori.TipiCampi.DataBreve : risultato = CDate(ctrl.Testo).ToString("dd/MM/yyyy")
                Case Enumeratori.TipiCampi.DataEstesa
                    'risultato = DateTime.Parse(ctrl.Testo, "dd/MM/yyyy HH:mm:ss")
                    risultato = CDate(ctrl.Testo).ToString("dd/MM/yyyy HH:mm:ss")
                Case Enumeratori.TipiCampi.Codicefiscale, _
                     Enumeratori.TipiCampi.Protocollo : risultato = ctrl.Testo.ToUpper
            End Select

        End If

        Return risultato
    End Function

    Private Shared Function MinValue(ByVal Tipo As Type, ByVal Valore As String) As String
        If Valore.Equals(Tipo.GetField("MinValue").GetValue(Tipo).ToString) Then Valore = String.Empty
        Return Valore
    End Function


End Class


