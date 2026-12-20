Imports System.IO
Imports System.Text
Imports System.Security.Cryptography
Namespace Utility

    Public Class Crypt

        Private Shared DES As New TripleDESCryptoServiceProvider
        Private Shared MD5 As New MD5CryptoServiceProvider
        Const Key As String = "***RIMOSSO***"
        Const KeyQueryString As String = "***RIMOSSO***"

        Private Shared key2() As Byte = {}
        Private Shared IV() As Byte = {&H12, &H34, &H56, &H78, &H90, &HAB, &HCD, &HEF}


        Public Shared Function MD5Hash(ByVal value As String) As Byte()
            Return MD5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(value))
        End Function


        Public Shared Function Encrypt(ByVal StringaInChiaro As String) As String
            DES.Key = Crypt.MD5Hash(Key)
            DES.Mode = CipherMode.ECB
            Dim Buffer As Byte() = ASCIIEncoding.ASCII.GetBytes(StringaInChiaro)
            Return Convert.ToBase64String(DES.CreateEncryptor().TransformFinalBlock(Buffer, 0, Buffer.Length))
        End Function

        Public Shared Function Decrypt(ByVal StringaCriptata As String) As String
            Try
                DES.Key = Crypt.MD5Hash(Key)
                DES.Mode = CipherMode.ECB
                Dim Buffer As Byte() = Convert.FromBase64String(StringaCriptata)
                Return ASCIIEncoding.ASCII.GetString(DES.CreateDecryptor().TransformFinalBlock(Buffer, 0, Buffer.Length))
            Catch ex As Exception
                Throw New Exception("decrittazione fallita")
            End Try
        End Function

        Public Shared Function EncryptQueryString(ByVal s As String) As String
            'Return System.Web.HttpUtility.UrlEncode(Encrypt(s))

            Try
                key2 = System.Text.Encoding.UTF8.GetBytes(Left(KeyQueryString, 8))
                Dim des As New DESCryptoServiceProvider()
                Dim inputByteArray() As Byte = Encoding.UTF8.GetBytes(s)
                Dim ms As New MemoryStream()
                Dim cs As New CryptoStream(ms, des.CreateEncryptor(key2, IV), CryptoStreamMode.Write)
                cs.Write(inputByteArray, 0, inputByteArray.Length)
                cs.FlushFinalBlock()
                Return Convert.ToBase64String(ms.ToArray())
            Catch ex As Exception
                Return ex.Message
            End Try
            'Dim rand As New Random 'used for randomize operations on the byte
            'Dim _count As Integer '0=sub/1=xor/2=add/3=xor ...only your creativity :-)))
            'Dim _valCrypt As Integer = 0 'temporary value
            'Dim _value As Integer 'single char value
            ''Dim strCrypt As StringBuilder
            ''Dim _myStr As String
            '''<<<
            ''Dim st As Stack(CStr(s.Length - 1))
            ''Dim bCrypt As Integer = 0 'init value 0
            '''<<<
            'For i As Integer = s.Length To 1 Step -1 'from last char (stack inverse order)
            '    _count = rand.Next(0, 3) 'random value
            '    _value = Asc(Mid(s, i, 1))
            '    '+ generation
            '    _valCrypt = PolyEngineWrite(_valCrypt, _count, _value)
            '    '_myStr = PolyEngineWrite(_valCrypt, _count, _value)
            '    'strCrypt.Append(_myStr)
            'Next
            'Return _valCrypt
        End Function

        'Private Shared Function PolyEngineWrite(ByVal valCrypt As Integer, ByVal count As Integer, ByVal value As Integer) As Integer
        '    'Dim tempVal As Integer

        '    Select Case count
        '        'SUB
        '        Case 0
        '            valCrypt = (valCrypt - value)
        '            'XOR
        '        Case 1, 3
        '            valCrypt = (valCrypt Xor value)
        '            'ADD
        '        Case 2
        '            valCrypt = (value - valCrypt)
        '    End Select
        '    valCrypt = valCrypt And 255

        '    Return valCrypt
        'End Function

        'Private Function StackDecrypt(ByVal bCrypt As Integer, ByVal iOpCode As Integer, ByVal iSalt As Integer) As Integer
        '    Select Case iOpCode
        '        'SUB 
        '        Case 0
        '            bCrypt = (bCrypt - iSalt)
        '            'XOR 
        '        Case 1, 3
        '            bCrypt = bCrypt Xor iSalt
        '            'ADD 
        '        Case 2
        '            bCrypt = (bCrypt + iSalt)
        '    End Select
        '    bCrypt = bCrypt And 255
        '    Return bCrypt
        'End Function

        Public Shared Function DecryptQueryString(ByVal s As String) As String
            'Return System.Web.HttpUtility.UrlDecode(Decrypt(s))
            Dim inputByteArray(s.Length) As Byte
            Try
                key2 = System.Text.Encoding.UTF8.GetBytes(Left(KeyQueryString, 8))
                Dim des As New DESCryptoServiceProvider()
                'inputByteArray = Convert.FromBase64String(s)
                inputByteArray = Convert.FromBase64String(s.Replace(" ", "+"))
                Dim ms As New MemoryStream()
                Dim cs As New CryptoStream(ms, des.CreateDecryptor(key2, IV), CryptoStreamMode.Write)
                cs.Write(inputByteArray, 0, inputByteArray.Length)
                cs.FlushFinalBlock()
                Dim encoding As System.Text.Encoding = System.Text.Encoding.UTF8
                Return encoding.GetString(ms.ToArray())
            Catch ex As Exception
                Return ex.Message
            End Try

        End Function

    End Class
End Namespace

'Imports System.Text.RegularExpressions
'Imports System.Web
'Module Module1

'    Sub Main()
'        Dim s As String = "01"
'        Dim c As String = EncryptQueryString(s)
'        Console.WriteLine("stringa:" & s)
'        Console.WriteLine("crypt:" & c)
'        Console.WriteLine("decript:" & DecryptQueryString(c))
'        Console.ReadKey()
'    End Sub

'    Const Numero = 2


'    Public Function EncryptQueryString(ByVal s As String) As String
'        'Dim sb As New System.Text.StringBuilder(Integer.Parse(s.Length * Numero))
'        'Dim Carattere As Char
'        'Dim CodiceCarattere As Integer
'        'Dim CodiceComplementato As Integer
'        'Dim Esadecimale As String

'        'For i As Integer = 0 To s.Length - 1
'        '    Carattere = s.Chars(i)
'        '    CodiceCarattere = Asc(Carattere)
'        '    CodiceComplementato = CodiceCarattere
'        '    If i Mod 2 Then CodiceComplementato = 255 - CodiceCarattere
'        '    Esadecimale = Hex(CodiceComplementato) '.PadLeft("3", "9")
'        '    sb.Append(Esadecimale)
'        'Next
'        'Return sb.ToString()

'        Dim EncodedString As String = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(s))

'        'Dim DecodedString As String = System.Text.Encoding.UTF8.GetString(FromBase64(EncodedString))

'        Return System.Web.HttpUtility.HtmlEncode(EncodedString)

'    End Function

'    Public Function DecryptQueryString(ByVal s As String) As String

'        'Dim sb As New System.Text.StringBuilder(Integer.Parse(s.Length / Numero))
'        'Dim Esadecimale As String
'        'Dim CodiceComplementato As Integer
'        'Dim CodiceCarattere As Integer
'        'Dim Carattere As Char

'        'Dim myRegex As New Regex("(?<Name>\w{" & Numero & "})")
'        'Dim myMatches As MatchCollection = myRegex.Matches(s)
'        'For i As Integer = 0 To myMatches.Count - 1
'        '    Esadecimale = myMatches(i).Value '.TrimStart("9")
'        '    CodiceComplementato = CInt("&H" & Esadecimale)
'        '    CodiceCarattere = CodiceComplementato
'        '    If i Mod 2 Then CodiceCarattere = 255 - CodiceComplementato
'        '    Carattere = Chr(CodiceCarattere)
'        '    sb.Append(Carattere)
'        'Next

'        'Return sb.ToString()

'        'Dim S As String = "Hello world"
'        'Dim EncodedString As String = ToBase64(System.Text.Encoding.UTF8.GetBytes(S))
'        s = System.Web.HttpUtility.HtmlDecode(s)
'        Dim DecodedString As String = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(s))
'        Return DecodedString
'    End Function
'End Module

