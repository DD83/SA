Namespace Utility
    Public Class CodiceFiscale

        ''' <summary>
        ''' Valida un codice fiscale
        ''' </summary>
        ''' <param name="Cognome"></param>
        ''' <param name="Nome"></param>
        ''' <param name="DataNascita"></param>
        ''' <param name="Sesso"></param>
        ''' <param name="Comune"></param>
        ''' <param name="Provincia"></param>
        ''' <param name="CF"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Shared Function ControllaCodiceFiscale(ByVal Cognome As String, ByVal Nome As String, ByVal DataNascita As Date, ByVal Sesso As String, ByVal Comune As String, ByVal SiglaProvincia As String, ByVal CF As String) As Boolean

            Try

                Dim CFBase As String = CalcolaCodiceFiscale(Cognome, Nome, DataNascita, Sesso, Comune, SiglaProvincia)

                CF = UCase(CF)

                If CF = CFBase Then
                    Return True

                Else
                    Dim codici(9) As String
                    codici(0) = "L"
                    codici(1) = "M"
                    codici(2) = "N"
                    codici(3) = "O"
                    codici(4) = "P"
                    codici(5) = "R"
                    codici(6) = "S"
                    codici(7) = "T"
                    codici(8) = "U"
                    codici(9) = "V"


                    'controllo gli omocodici
                    'sostituisco i caratteri numerici a partire dal fondo e ricalcolo il carattere di controllo
                    Dim CFMod As String
                    Dim Indice As Integer

                    Indice = CInt(CFBase.Substring(14, 1))
                    CFMod = CFBase.Substring(0, 14)
                    CFMod += codici(Indice)
                    CFMod += CodiceControllo(CFMod)
                    If CF = CFMod Then
                        Return True
                    Else
                        Return False
                    End If

                End If

            Catch ex As Exception
                Return False

            End Try
            Return True


        End Function
        Private Shared Function CodiceControllo(ByVal CF As String) As String
            'Ultima lettera (F)
            Dim TempNum As Integer = 0
            Dim AppoNum As Integer
            Dim i As Integer = 1
            Do
                ' I DISPARI
                AppoNum = InStr("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX", Mid(CF, i, 1))
                TempNum = TempNum + CInt(((AppoNum - 1) And &H7FFE) / 2)
                i += 1
                If i > 15 Then Exit Do

                ' I PARI
                AppoNum = InStr("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ", Mid(CF, i, 1))
                TempNum = TempNum + CInt(((AppoNum - 1) And &H7FFE) / 2)
                i += 1
            Loop
            TempNum = TempNum Mod 26
            Return Mid$("ABCDEFGHIJKLMNOPQRSTUVWXYZ", CInt(TempNum + 1), 1)
        End Function


        ''' <summary>
        ''' Calcola il codice fiscale
        ''' </summary>
        ''' <param name="Cognome"></param>
        ''' <param name="Nome"></param>
        ''' <param name="DataNascita"></param>
        ''' <param name="Sesso"></param>
        ''' <param name="Comune"></param>
        ''' <param name="SiglaProvincia"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Shared Function CalcolaCodiceFiscale(ByVal Cognome As String, ByVal Nome As String, ByVal DataNascita As Date, ByVal Sesso As String, ByVal Comune As String, ByVal SiglaProvincia As String) As String
            Cognome = Cognome.Replace("'", "''")
            Nome = Nome.Replace("'", "''")

            Dim CF As String = ""
            Dim Vocali As String = ""
            Dim Consonanti As String = ""
            Dim i As Integer

            ' RICAVO IL COGNOME (123)
            Cognome = Cognome.ToUpper
            Vocali = ""
            Consonanti = ""
            For i = 1 To Cognome.Length
                If InStr("AEIOU", Mid(Cognome, i, 1)) > 0 Then
                    Vocali = Vocali + Mid(Cognome, i, 1)
                ElseIf InStr("BCDFGHJKLMNPQRSTVWXYZ", Mid(Cognome, i, 1)) > 0 Then
                    Consonanti = Consonanti + Mid(Cognome, i, 1)
                Else
                    ' E' uno spazio, un apostrofo o altro che non va considerato
                End If
                If Consonanti.Length = 3 Then Exit For
            Next
            If Consonanti.Length < 3 Then Consonanti = Consonanti + Left(Vocali, 3 - Consonanti.Length)
            If Consonanti.Length < 3 Then Consonanti = Left(Consonanti & "XXX", 3)
            CF += Consonanti
            '********************************************************************************

            ' RICAVO IL NOME (456)
            Nome = Nome.ToUpper
            Vocali = ""
            Consonanti = ""
            For i = 1 To Nome.Length
                If InStr("AEIOU", Mid(Nome, i, 1)) > 0 Then
                    Vocali = Vocali + Mid(Nome, i, 1)
                ElseIf InStr("BCDFGHJKLMNPQRSTVWXYZ", Mid(Nome, i, 1)) > 0 Then
                    Consonanti = Consonanti + Mid(Nome, i, 1)
                Else
                    ' E' uno spazio, un apostrofo o altro che non va considerato
                End If
            Next i
            If Consonanti.Length >= 4 Then
                ' isolo la prima, terza e quarta consonante
                Consonanti = Left(Consonanti, 1) & Mid(Consonanti, 3, 2)
            ElseIf Consonanti.Length = 3 Then
                ' Va bene cosi'
            Else
                ' Aggiungo le vocali
                Consonanti = Left(Consonanti & Vocali, 3)
                ' se non basta, aggiungo le X
                If Consonanti.Length < 3 Then Consonanti = Left(Consonanti & "XXX", 3)
            End If
            CF += Consonanti
            '***************************************************************************************

            'Anno di nascita (78)
            CF += Right(Year(DataNascita).ToString, 2)
            '***************************************************************************************

            'Mese di nascita(9)
            CF += Mid("ABCDEHLMPRST", Month(DataNascita), 1)
            '***************************************************************************************

            'Giorno di nascita(0A)
            If Sesso.ToUpper = "F" Then
                CF += (Day(DataNascita) + 40).ToString.PadLeft(2, "0"c)
            Else
                CF += Day(DataNascita).ToString.PadLeft(2, "0"c)
            End If

            'Località di nascita (BCDE)
            Dim dm As New DataManager()
            Try
                CF += dm.ExScalarSql("SELECT CodiceBelfiore FROM VistaComuni WHERE Comune='" & Comune.Replace("'", "''") & "' and Provincia='" & SiglaProvincia & "'").ToString
            Catch ex As Exception
            Finally
                dm.Dispose()
            End Try

            'Ultima lettera (F)
            CF += CodiceControllo(CF)

            'dm.Dispose()
            Return CF

        End Function

    End Class
End Namespace
