Imports System.IO
Imports System.Text


Namespace Utility

    Public Class Flussi

        Public Shared Function GetFileDelimitatoDaDT(ByVal DT As DataTable, ByVal Separatore As Char, ByVal CaratteriNonValidi As List(Of Char), ByVal ConIntestazioni As Boolean) As Byte()
            Return GetFilePiattoDaDT(DT, Nothing, FormatoUscita.ConSeparatore, Separatore, CaratteriNonValidi, ConIntestazioni)
        End Function
        Public Shared Function GetFilePiattoDaDT(ByVal DT As DataTable, ByVal DTstruttura As DataTable, ByVal CaratteriNonValidi As List(Of Char), ByVal ConIntestazioni As Boolean) As Byte()
            Return GetFilePiattoDaDT(DT, DTstruttura, FormatoUscita.LarghezzaFissa, Nothing, CaratteriNonValidi, ConIntestazioni)
        End Function

        Private Shared Function GetFilePiattoDaDT(ByVal DT As DataTable, _
                                                  ByVal DTstruttura As DataTable, _
                                                  ByVal Formato As FormatoUscita, _
                                                  ByVal Separatore As Char, _
                                                  ByVal CaratteriNonValidi As List(Of Char), _
                                                  ByVal ConIntestazioni As Boolean) As Byte()


            If Formato = FormatoUscita.LarghezzaFissa Then
                DTstruttura.PrimaryKey = New DataColumn() {DTstruttura.Columns("Colonna")}
            End If

            Dim Risultato As Byte()
            Dim Testo As New StringBuilder


            Testo.Append(ScriviRighe(DT, dtStruttura, Formato, Separatore, CaratteriNonValidi, ConIntestazioni))


            Dim enc As New ASCIIEncoding
            Dim b() As Byte = enc.GetBytes(Testo.ToString)

            Dim ms As New MemoryStream
            Try
                ms.Write(b, 0, b.Length)
            Catch ex As Exception
                Throw ex
            Finally
                ms.Close()
            End Try
            Risultato = ms.ToArray


            Return Risultato

        End Function

        Public Shared Function GetFilePiattoDaDS(ByVal ds As DataSet) As Byte()
            Dim dtTestata As DataTable = ds.Tables(0)
            Dim dtDati As DataTable = ds.Tables(1)
            Dim dtCoda As DataTable = ds.Tables(2)
            Dim dtStruttura As DataTable = ds.Tables(3)

            dtStruttura.PrimaryKey = New DataColumn() {dtStruttura.Columns("Colonna")}

            Dim Risultato As Byte()
            Dim Testo As New StringBuilder

            Testo.Append(ScriviRighe(dtTestata, dtStruttura))
            Testo.Append(ScriviRighe(dtDati, dtStruttura))
            Testo.Append(ScriviRighe(dtCoda, dtStruttura))


            Dim enc As New ASCIIEncoding
            Dim b() As Byte = enc.GetBytes(Testo.ToString.TrimEnd(vbLf))

            Dim ms As New MemoryStream
            Try
                ms.Write(b, 0, b.Length)
            Catch ex As Exception
                Throw ex
            Finally
                ms.Close()
            End Try
            Risultato = ms.ToArray


            Return Risultato

        End Function


        Private Shared Function ScriviRighe(ByVal dt As DataTable, ByVal dtStruttura As DataTable) As String
            Dim Righe As String = String.Empty
            Dim Riga As String = String.Empty
            Dim Lunghezza As Integer

            For Each dr As DataRow In dt.Rows
                Riga = String.Empty
                For Each c As DataColumn In dt.Columns
                    Lunghezza = dtStruttura.Rows.Find(c.ColumnName)("Lunghezza")
                    If c.DataType Is GetType(Decimal) Then
                        Riga &= dr(c).ToString.Replace("."c, String.Empty).Replace(","c, String.Empty).PadLeft(Lunghezza, "0"c)
                    ElseIf c.DataType Is GetType(String) Then
                        Riga &= PulisciAccenti(dr(c).ToString).PadRight(Lunghezza, " "c)
                    End If
                Next
                Righe &= Riga & vbLf
            Next

            Return Righe
        End Function


        Private Shared Function ScriviRighe(ByVal dt As DataTable, _
                                            ByVal dtStruttura As DataTable, _
                                            ByVal Formato As FormatoUscita, _
                                            ByVal Separatore As Char, _
                                            ByVal CaratteriNonValidi As List(Of Char), _
                                            ByVal ConIntestazione As Boolean) As String
            Dim Righe As New StringBuilder
            Dim Riga As StringBuilder
            Dim Lunghezza As Integer

            If ConIntestazione Then
                Riga = New StringBuilder
                For Each c As DataColumn In dt.Columns
                    Select Case Formato
                        Case FormatoUscita.LarghezzaFissa
                            Lunghezza = dtStruttura.Rows.Find(c.ColumnName)("Lunghezza")
                            Riga.Append(TrattaCaratteriNonValidi(PulisciAccenti(c.ColumnName), CaratteriNonValidi).PadRight(Lunghezza, " "c))
                        Case FormatoUscita.ConSeparatore
                            Riga.Append(TrattaCaratteriNonValidi(PulisciAccenti(c.ColumnName), CaratteriNonValidi))
                            Riga.Append(Separatore)
                    End Select
                Next
                Righe.Append(Riga)
                Righe.Append(vbCrLf)
            End If

            For Each dr As DataRow In dt.Rows
                Riga = New StringBuilder
                For Each c As DataColumn In dt.Columns
                    If dr(c) Is DBNull.Value Then Continue For
                    Dim t As System.Type = c.DataType
                    Select Case Formato
                        Case FormatoUscita.LarghezzaFissa
                            Lunghezza = dtStruttura.Rows.Find(c.ColumnName)("Lunghezza")
                            If t Is GetType(Decimal) Then
                                Riga.Append(dr(c).ToString.Replace("."c, String.Empty).Replace(","c, String.Empty).PadLeft(Lunghezza, "0"c))
                            ElseIf t Is GetType(String) Then
                                Riga.Append(TrattaCaratteriNonValidi(PulisciAccenti(dr(c).ToString), CaratteriNonValidi).PadRight(Lunghezza, " "c))
                            End If

                        Case FormatoUscita.ConSeparatore
                            If t Is GetType(Decimal) Then
                                Riga.Append(dr(c).ToString.Replace(","c, "."c))
                            ElseIf t Is GetType(String) Then
                                Riga.Append(TrattaCaratteriNonValidi(PulisciAccenti(dr(c).ToString), CaratteriNonValidi))
                            ElseIf t Is GetType(Integer) Then
                                Riga.Append(dr(c).ToString)
                            ElseIf t Is GetType(Date) Then
                                Riga.Append(CDate(dr(c)).ToShortDateString)
                            End If
                            Riga.Append(Separatore)
                    End Select



                    'If c.DataType Is GetType(Decimal) Then
                    ' Riga &= dr(c).ToString.Replace("."c, String.Empty).Replace(","c, String.Empty).PadLeft(Lunghezza, "0"c)
                    'ElseIf c.DataType Is GetType(String) Then
                    'Riga &= PulisciAccenti(dr(c).ToString).PadRight(Lunghezza, " "c)
                    'End If
                Next
                Righe.Append(Riga)
                Righe.Append(vbCrLf)
            Next

            Return Righe.ToString.TrimEnd(vbCrLf)
        End Function
        Private Shared Function TrattaCaratteriNonValidi(ByVal s As String, ByVal CaratteriNonValidi As List(Of Char)) As String
            Dim ris As String = s
            If CaratteriNonValidi IsNot Nothing Then
                For Each c As Char In CaratteriNonValidi
                    ris = ris.Replace(c, " "c)
                Next
            End If
            Return ris
        End Function

        Private Shared Function PulisciAccenti(ByVal s As String) As String
            s = s.Replace("à", "a'")
            s = s.Replace("è", "e'")
            s = s.Replace("é", "e'")
            s = s.Replace("ì", "i'")
            s = s.Replace("ò", "o'")
            Return s
        End Function

        Private Enum FormatoUscita
            LarghezzaFissa
            ConSeparatore
        End Enum

    End Class
End Namespace
