Imports System.Runtime.CompilerServices
Imports System.Text.RegularExpressions
Imports System.Text

Public Module Estensioni

#Region "stringhe"
    <Extension()>
    Public Function ToInteger(ByVal s As String) As Integer
        Dim Valore As Integer = 0
        Integer.TryParse(s, Valore)
        Return Valore
    End Function
    <Extension()>
    Public Function IsInteger(ByVal s As String) As Boolean
        Dim r As New Regex("^-[0-9]+$|^[0-9]+$")
        Return r.Match(s).Success
    End Function
    Private Function DividiRiga(ByVal s As String, ByVal Colonne As Integer) As String
        Dim UltimoTrovato As Integer = 0
        Dim LunghezzaStringa As Integer = s.Length

        For ndx As Integer = 0 To LunghezzaStringa - 1

            ndx = s.IndexOf(" ", ndx + 1)

            If ndx <> -1 Then
                If (ndx Mod Colonne) < (UltimoTrovato Mod Colonne) Then
                    s = s.Remove(UltimoTrovato, 1)
                    s = s.Insert(UltimoTrovato, "<br/>")
                End If
                UltimoTrovato = ndx
            Else
                ndx = LunghezzaStringa
            End If
        Next

        Return s
    End Function
    <Extension()>
    Public Function WrapStringa(ByVal s As String) As String
        Return WrapStringa(s, 80)
    End Function
    <Extension()>
    Public Function WrapStringa(ByVal s As String, ByVal Colonne As Integer) As String
        Dim risultato As String = ""
        Dim righe As String() = s.Split(vbCrLf)
        For Each riga As String In righe
            riga = System.Web.HttpUtility.HtmlEncode(riga)
            riga = DividiRiga(riga, Colonne)
            risultato &= riga
        Next
        s = risultato
        Return s
    End Function
    <Extension()>
    Public Function ReplacePrimo(ByVal Originale As String, ByVal VecchioValore As String, ByVal NuovoValore As String) As String
        If [String].IsNullOrEmpty(Originale) Then
            Return [String].Empty
        ElseIf [String].IsNullOrEmpty(VecchioValore) Then
            Return Originale
        ElseIf [String].IsNullOrEmpty(NuovoValore) Then
            NuovoValore = [String].Empty
        End If

        Dim loc As Integer = Originale.IndexOf(VecchioValore, StringComparison.InvariantCultureIgnoreCase)
        If loc = -1 Then
            Return Originale
        Else
            Return Originale.Remove(loc, VecchioValore.Length).Insert(loc, NuovoValore)
        End If
    End Function
    <Extension()>
    Public Function ReplacePrimo(ByVal Originale As StringBuilder, ByVal VecchioValore As String, ByVal NuovoValore As String) As StringBuilder
        Dim loc As Integer = Originale.ToString.IndexOf(VecchioValore, StringComparison.InvariantCultureIgnoreCase)
        If loc > -1 Then
            Originale.Remove(loc, VecchioValore.Length)
            Originale.Insert(loc, NuovoValore)
        End If
        Return Originale
    End Function
    <Extension()>
    Public Function MaiusIniz(ByVal Stringa As String) As String
        Return StrConv(Stringa, VbStrConv.ProperCase)
    End Function
#End Region

#Region "numeri"
    <Extension()>
    Public Function ToMb(ByVal bytes As Double) As Double
        Dim risultato As Double = (bytes / 1024) / 1024
        Return Math.Round(risultato, 3)
    End Function
    <Extension()>
    Public Function ToMb(ByVal bytes As Integer) As Double
        Dim risultato As Double = (bytes / 1024) / 1024
        Return Math.Round(risultato, 3)
    End Function
    <Extension()>
    Public Function ToMb(ByVal bytes As Long) As Double
        Dim risultato As Double = (bytes / 1024) / 1024
        Return Math.Round(risultato, 3)
    End Function
    <Extension()>
    Public Function ToLettere(ByVal importo As Decimal) As String
        Dim result As String = ""
        Dim intero As String = importo.ToString("0.00")
        Dim resto As String = "/" + intero.Substring((intero.Length - 2))
        intero = intero.Substring(0, intero.Length - 3)

        If intero.StartsWith("-") Then intero = intero.Substring(1)

        If importo = 0 Then
            Return "zero/00"
        End If
        Dim mille As Integer = -1
        Dim k As Integer = intero.Length Mod 3

        If k <> 0 Then
            intero = intero.PadLeft(intero.Length + 3 - k, "0"c)
        End If
        While intero <> ""
            mille += 1
            Dim parziale As String = ""
            Dim tripla As String = intero.Substring((intero.Length - 3))
            Dim s As String = ""
            intero = intero.Substring(0, intero.Length - 3)
            Dim tv As Integer = Integer.Parse(tripla)
            Dim td As Integer = tv Mod 100
            Dim tc As Integer = CInt((tv - td) / 100)
            If tc <> 0 Then
                parziale = "cento"
                If tc > 1 Then
                    parziale = Unita(tc) + parziale
                End If
            End If
            If td < 20 Then
                parziale += Unita(td)
            Else
                Dim x As Integer = td Mod 10
                Dim y As Integer = CInt((td - x) / 10)
                parziale += Decine(y)
                s = Unita(x)
                If s.StartsWith("u") Or s.StartsWith("o") And y <> 0 Then
                    parziale = parziale.Substring(0, parziale.Length - 1)
                End If
                parziale += s
            End If
            s = Migliaia(mille)
            If mille > 0 And parziale <> "" Then
                k = mille
                If parziale <> "uno" Then
                    k += 4
                    s = Migliaia(k)
                    If parziale.EndsWith("uno") Then
                        parziale = parziale.Substring(0, parziale.Length - 1)
                    End If
                Else
                    parziale = ""
                End If
                parziale = parziale + s
            End If
            result = parziale + result
        End While
        If importo < 0 Then
            result = "meno" + result
        End If
        Return result + resto

    End Function
    Private Function Unita(ByVal k As Integer) As String
        Dim lettere As String() = {"", "uno", "due", "tre", "quattro", "cinque", "sei", "sette", "otto", "nove", "dieci", "undici", "dodici", "tredici", "quattordici", "quindici", "sedici", "diciassette", "diciotto", "diciannove"}

        If k < 0 Or k > lettere.Length - 1 Then
            Return ""
        End If
        Return lettere(k)

    End Function
    Private Function Decine(ByVal k As Integer) As String
        Dim lettere As String() = {"", "dieci", "venti", "trenta", "quaranta", "cinquanta", "sessanta", "settanta", "ottanta", "novanta"}

        If k < 0 Or k > lettere.Length - 1 Then
            Return ""
        End If
        Return lettere(k)
    End Function
    Private Function Migliaia(ByVal k As Integer) As String
        Dim lettere As String() = {"", "mille", "unmilione", "unmiliardo", "millemiliardi", "mila", "milioni", "miliardi", "milamiliardi", "milamiliardi", "migliaiadimiliardi"}

        If k < 0 Or k > lettere.Length - 1 Then
            Return ""
        End If
        Return lettere(k)
    End Function

#End Region

#Region "booleani"
    <Extension()>
    Public Function ToBit(ByVal Booleano As Boolean) As Byte
        Return Convert.ToByte(Booleano)
    End Function
    <Extension()>
    Public Function ToBit(ByVal Booleano As Boolean?) As Byte
        Return ToBit(Booleano.Value)
    End Function
#End Region
End Module




