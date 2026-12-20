Imports System.Text
Imports System.Security.Cryptography
Namespace Utility
    Public Class Hashing
        Public Shared Function CalcolaHash(Testo As String, ByVal TipoHash As TipiHash) As String

            Dim Algoritmo As HashAlgorithm
            Select Case TipoHash
                Case TipiHash.MD5
                    Algoritmo = MD5.Create
                Case TipiHash.SHA1
                    Algoritmo = SHA1.Create
                Case TipiHash.SHA256
                    Algoritmo = SHA256.Create
                Case TipiHash.SHA384
                    Algoritmo = SHA384.Create
                Case TipiHash.SHA512
                    Algoritmo = SHA512.Create
                Case Else
                    Throw New Exception("Tipo algoritmo errato")
            End Select

            Dim ByteTesto As Byte() = Encoding.UTF8.GetBytes(Testo)
            Dim hash As Byte() = Algoritmo.ComputeHash(ByteTesto)
            Dim HashHex As String = BitConverter.ToString(hash).Replace("-", String.Empty)

            'For Each b As Byte In hash
            ' Hex.AppendFormat("{0:x2}", b)
            'Next

            Return HashHex

        End Function
        Public Shared Function VerificaHash(Testo As String, ByVal TipoHash As TipiHash, HashHex As String) As Boolean
            'Dim HashByte = Esadecimale2Bytes(Testo)
            Dim Risultato As String = CalcolaHash(Testo, TipoHash)
            Return HashHex = Risultato
        End Function

        Public Enum TipiHash
            MD5
            SHA1
            SHA256
            SHA384
            SHA512

        End Enum

        Private Shared Function Esadecimale2Bytes(hexString As String) As Byte()

            Dim NumBytes As Integer = hexString.Length / 2
            Dim b() As Byte = New Byte(NumBytes) {}
            ' loop through the string - 2 bytes at a time converting it to decimal equivalent and store in byte array
            For x As Integer = 0 To NumBytes
                b(x) = Convert.ToByte(hexString.Substring(x * 2, 2), 16)
            Next
            Return b

        End Function

    End Class
End Namespace