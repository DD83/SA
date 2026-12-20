Imports System.Collections.Generic
Imports System.Text
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Eccezioni
Imports System.IO
Imports SAApplication.Utility
Imports System.Drawing

Namespace Controller.Supporto
    Public Class RisorsaController
#Region "GetOggetto"
        Public Shared Function GetOggetto(ByVal IDRisorsa As Integer) As Risorsa
            Dim Dm As New DataManager(True)
            'Try
            Dim r As Risorsa = GetOggetto(Dm, IDRisorsa, True)
            'Catch ex As Exception
            'Throw ex
            'Finally
            Dm.Dispose()
            'End Try
            Return r
        End Function
        Public Shared Function GetOggetto(ByVal IDRisorsa As Integer, ByVal _ConByte As Boolean) As Risorsa
            Dim Dm As New DataManager(True)
            'Try
            Dim r As Risorsa = GetOggetto(Dm, IDRisorsa, _ConByte)
            'Catch ex As Exception
            'Throw ex
            'Finally
            Dm.Dispose()
            'End Try
            Return r
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal IDRisorsa As Integer, ByVal _ConByte As Boolean) As Risorsa
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            'Try
            Dim SQLStr As New StringBuilder
            SQLStr.Append("SELECT IDRisorsaImmagine,Chiave1,Chiave2,Chiave3,Chiave4")
            SQLStr.Append(",NomeFile,Versione,Anteprima")
            If _ConByte Then
                SQLStr.Append(",FileData,FileDataAnteprima")
                SQLStr.Append(" FROM RisorseImmagini with(nolock)")
            Else    'ae:2014/07/09 se non sono richiesti i blob vado sulla tabella che contiene solo le chiavi, che è allineata tramite un trigger
                SQLStr.Append(" FROM RisorseImmaginiKeys with(nolock)")
            End If
            SQLStr.Append(" WHERE IdRisorsaImmagine=" & IDRisorsa)
            Return GetRisorsa(DM, SQLStr.ToString)
            'Catch ex As Exception
            'Throw ex
            'End Try
        End Function
        Public Shared Function GetOggetto(ByVal Chiave1 As String, ByVal Chiave2 As String, ByVal Chiave3 As String, ByVal Chiave4 As String) As Risorsa
            Return GetOggetto(Chiave1, Chiave2, Chiave3, Chiave4, 0)
        End Function
        Public Shared Function GetOggetto(ByVal Chiave1 As String, ByVal Chiave2 As String, ByVal Chiave3 As String, ByVal Chiave4 As String, ByVal _ConByte As Boolean) As Risorsa
            Return GetOggetto(Chiave1, Chiave2, Chiave3, Chiave4, 0, _ConByte)
        End Function
        Public Shared Function GetOggetto(ByVal Chiave1 As String, ByVal Chiave2 As String, ByVal Chiave3 As String, ByVal Chiave4 As String, ByVal Versione As Integer) As Risorsa
            Dim Dm As New DataManager(True)
            'Try
            Dim r As Risorsa = GetOggetto(Dm, Chiave1, Chiave2, Chiave3, Chiave4, Versione, True)
            'Catch ex As Exception
            'Throw ex
            'Finally
            Dm.Dispose()
            'End Try
            Return r
        End Function
        Public Shared Function GetOggetto(ByVal Chiave1 As String, ByVal Chiave2 As String, ByVal Chiave3 As String, ByVal Chiave4 As String, ByVal Versione As Integer, ByVal _ConByte As Boolean) As Risorsa
            Dim Dm As New DataManager(True)
            'Try
            Dim r As Risorsa = GetOggetto(Dm, Chiave1, Chiave2, Chiave3, Chiave4, Versione, _ConByte)
            'Catch ex As Exception
            'Throw ex
            'Finally
            Dm.Dispose()
            'End Try
            Return r
        End Function
        Public Shared Function GetOggetto(ByVal DM As DataManager, ByVal Chiave1 As String, ByVal Chiave2 As String, ByVal Chiave3 As String, ByVal Chiave4 As String, ByVal Versione As Integer, ByVal _ConByte As Boolean) As Risorsa
            If DM Is Nothing Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            'Try
            Dim SQLStr As New StringBuilder
            SQLStr.Append("SELECT IDRisorsaImmagine,Chiave1,Chiave2,Chiave3,Chiave4")
            SQLStr.Append(",NomeFile,Versione,Anteprima")
            'If _ConByte Then SQLStr.Append(",FileData,FileDataAnteprima")
            If _ConByte Then
                SQLStr.Append(",FileData,FileDataAnteprima")
                SQLStr.Append(" FROM RisorseImmagini with(nolock)")
            Else    'ae:2014/07/09 se non sono richiesti i blob vado sulla tabella che contiene solo le chiavi, che è allineata tramite un trigger
                SQLStr.Append(" FROM RisorseImmaginiKeys with(nolock)")
            End If
            'SQLStr.Append(" FROM RisorseImmagini with(nolock) ")
            SQLStr.Append(" WHERE 1=1")
            SQLStr.Append(" AND Chiave1='" & Chiave1 & "'")
            SQLStr.Append(" AND Chiave2='" & Chiave2 & "'")
            SQLStr.Append(" AND Chiave3='" & Chiave3 & "'")
            SQLStr.Append(" AND Chiave4='" & Chiave4 & "'")
            SQLStr.Append(" AND Versione=" & Versione & "")
            Return GetRisorsa(DM, SQLStr.ToString)
            'Catch ex As Exception
            'Throw ex
            ' End Try
            'Return Nothing
        End Function

        Private Shared Function GetRisorsa(ByVal DM As DataManager, ByVal SqlStr As String) As Risorsa
            Dim r As Risorsa = Nothing
            Dim DT As DataTable = DM.GetDataTable(SqlStr.ToString)
            If DT.Rows.Count > 0 Then
                r = New Risorsa
                Dim dr As DataRow = DT.Rows(0)
                r.GetOggetto(dr)

                If DT.Columns.Contains("FileData") Then
                    r.ByteData = Utility.GenericCompressor.DeComprimi(TryCast(dr("FileData"), Byte()))
                End If
                If DT.Columns.Contains("FileDataAnteprima") AndAlso Not IsDBNull(dr("FileDataAnteprima")) Then

                    r.ByteDataAnteprima = Utility.GenericCompressor.DeComprimi(TryCast(dr("FileDataAnteprima"), Byte()))
                End If
            Else
                'Throw New GretaEasyEccezione("Risorsa non trovata", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
            Return r
        End Function



#End Region

#Region "Metodi Ereditati"


        Public Shared Function Aggiorna(ByVal _Risorsa As Risorsa, ByVal SalvaInBozza As Boolean) As Risorsa
            Dim _StrSql As StringBuilder

            If GestioneOgetti.NothingOrMinValue(_Risorsa.ID) Then
                Dim Ris As Risorsa = GetOggetto(_Risorsa.Chiave1, _Risorsa.Chiave2, _Risorsa.Chiave3, _Risorsa.Chiave4, False)
                If Ris IsNot Nothing Then _Risorsa.ID = Ris.ID
            End If

            If Not GestioneOgetti.NothingOrMinValue(_Risorsa.ID) Then
                Dim DM As New DataManager(True)
                Try
                    DM.BeginTrans()

                    _StrSql = New StringBuilder("SELECT * FROM RisorseImmagini with(nolock) where idRisorsaImmagine=" & _Risorsa.ID)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)

                        If Integer.Parse(DR("Versione")) = 999 And Not SalvaInBozza Then
                            If _Risorsa.ChiaviVuote Then RisorsaController.Elimina(_Risorsa, 0)
                            _Risorsa.Versione = 0
                        End If
                        DR = _Risorsa.PutOggetto(DR)

                        If _Risorsa.ByteData IsNot Nothing Then
                            DR("FileData") = Utility.GenericCompressor.Comprimi(_Risorsa.ByteData)
                            If _Risorsa.CreaAnteprima() Then
                                DR("FileDataAnteprima") = Utility.GenericCompressor.Comprimi(_Risorsa.ByteDataAnteprima)
                                DR("Anteprima") = 1
                            Else
                                DR("FileDataAnteprima") = DBNull.Value
                                DR("Anteprima") = 0
                            End If
                        Else
                            'cancellata da Luca e Marco il 06/09/2012 come da mail Pamela
                            ' DR("FileDataAnteprima") = DBNull.Value
                        End If

                        DM.UpdateDataTable(DT, _StrSql.ToString)

                    End If
                    DM.CommitTrans()
                Catch ex As Exception
                    DM.RollbackTrans()
                    Throw ex
                Finally
                    DM.Dispose()
                End Try

            Else
                If _Risorsa.ByteData IsNot Nothing Then _Risorsa = RisorsaController.Inserisci(_Risorsa)
            End If
            Return _Risorsa
        End Function
        Public Shared Function Elimina(ByVal IDRisorsa As Integer?) As Boolean
            Dim _r As New Risorsa
            _r.ID = IDRisorsa
            Return Elimina(_r)
        End Function
        Public Shared Function Elimina(ByVal Chiave1 As String, _
                                           ByVal Chiave2 As String, _
                                           ByVal Chiave3 As String, _
                                           ByVal Chiave4 As String) As Boolean
            Dim _Risorsa As New Risorsa
            _Risorsa.Chiave1 = Chiave1
            _Risorsa.Chiave2 = Chiave2
            _Risorsa.Chiave3 = Chiave3
            _Risorsa.Chiave4 = Chiave4
            _Risorsa.Versione = 0
            Return Elimina(_Risorsa)
        End Function
        Public Shared Function Elimina(ByVal Chiave1 As String, _
                                           ByVal Chiave2 As String, _
                                           ByVal Chiave3 As String, _
                                           ByVal Chiave4 As String, ByVal Versione As Integer) As Boolean
            Dim _Risorsa As New Risorsa
            _Risorsa.Chiave1 = Chiave1
            _Risorsa.Chiave2 = Chiave2
            _Risorsa.Chiave3 = Chiave3
            _Risorsa.Chiave4 = Chiave4
            _Risorsa.Versione = Versione
            Return Elimina(_Risorsa)
        End Function
        Public Shared Function Elimina(ByVal _Risorsa As Risorsa, ByVal Versione As Integer) As Boolean
            _Risorsa.Versione = Versione
            Return Elimina(_Risorsa)
        End Function
        Public Shared Function Elimina(ByVal _Risorsa As Risorsa) As Boolean
            Dim dm As New DataManager(True)
            Dim SQLStr As New StringBuilder
            SQLStr.Append("DELETE FROM RisorseImmagini")
            SQLStr.Append(" WHERE 1=1")
            If Not GestioneOgetti.NothingOrMinValue(_Risorsa.ID) Then SQLStr.Append(" AND IDRisorsaImmagine=" & _Risorsa.ID.ToString)
            If Not String.IsNullOrEmpty(_Risorsa.Chiave1) Then SQLStr.Append(" AND Chiave1='" & _Risorsa.Chiave1 & "'")
            If Not String.IsNullOrEmpty(_Risorsa.Chiave2) Then SQLStr.Append(" AND Chiave2='" & _Risorsa.Chiave2 & "'")
            If Not String.IsNullOrEmpty(_Risorsa.Chiave3) Then SQLStr.Append(" AND Chiave3='" & _Risorsa.Chiave3 & "'")
            If Not String.IsNullOrEmpty(_Risorsa.Chiave4) Then SQLStr.Append(" AND Chiave4='" & _Risorsa.Chiave4 & "'")
            If Not GestioneOgetti.NothingOrMinValue(_Risorsa.Versione) Then SQLStr.Append(" AND Versione=" & _Risorsa.Versione & "")
            Try
                dm.ExSql(SQLStr.ToString)
                Return True
            Catch ex As Exception
                Return False
            Finally
                dm.Dispose()
            End Try
        End Function
        Public Shared Function EliminaRisorse(ByVal Chiave1 As String, _
                                           ByVal Chiave2 As String, _
                                           ByVal Chiave3 As String, _
                                           ByVal Chiave4 As String) As Boolean
            Dim _Risorsa As New Risorsa
            _Risorsa.Chiave1 = Chiave1
            _Risorsa.Chiave2 = Chiave2
            _Risorsa.Chiave3 = Chiave3
            _Risorsa.Chiave4 = Chiave4
            Return Elimina(_Risorsa)
        End Function

        Public Shared Function Inserisci(ByVal _Risorsa As Risorsa) As Risorsa
            Dim DM As New DataManager(True)

            Try
                DM.BeginTrans()
                _Risorsa = Inserisci(DM, _Risorsa)
                DM.CommitTrans()
            Catch ex As Exception
                DM.RollbackTrans()
                Throw ex
            Finally
                DM.Dispose()
            End Try

            Return _Risorsa
        End Function

        Public Shared Function Inserisci(dm As DataManager, ByVal _Risorsa As Risorsa) As Risorsa
            Dim _StrSql As StringBuilder


            If Not _Risorsa.IdUtenteCreazione.HasValue Then _Risorsa.IdUtenteCreazione = _Risorsa.IDUtente
            If Not _Risorsa.DataCreazione.HasValue Then _Risorsa.DataCreazione = Now
            If Not _Risorsa.Versione.HasValue Then _Risorsa.Versione = 0

            _StrSql = New StringBuilder("SELECT * FROM RisorseImmagini where 1=2")
            Dim DT As DataTable = dm.GetDataTable(_StrSql.ToString)
            Dim DR As DataRow = DT.NewRow
            DR = _Risorsa.PutOggetto(DR)

            DR("FileData") = Utility.GenericCompressor.Comprimi(_Risorsa.ByteData)

            If _Risorsa.CreaAnteprima() Then
                DR("FileDataAnteprima") = Utility.GenericCompressor.Comprimi(_Risorsa.ByteDataAnteprima)
                DR("Anteprima") = 1
            Else
                DR("Anteprima") = 0 'ae_20140711
            End If

            DT.Rows.Add(DR)
            dm.UpdateDataTable(DT, _StrSql.ToString)
            _Risorsa.ID = CInt(dm.ExScalarSql("select @@identity"))

            Return _Risorsa
        End Function

#Region "Protocollo"
        'Public Shared Function Protocolla(ByVal _Protocollo As Oggetti.Protocollo) As Risorsa
        '    Dim _Risorsa = _Protocollo.Risorsa
        '    If _Risorsa Is Nothing Then
        '        Throw New GretaEasyEccezione("risorsa non presente", GretaEasyEccezione.TipiErrore.NOT_FOUND)
        '    ElseIf _Risorsa.Immagine Is Nothing Then
        '        Throw New GretaEasyEccezione("Immagine non presente", GretaEasyEccezione.TipiErrore.NOT_FOUND)
        '    End If

        '    Select Case _Risorsa.Estensione.ToLower
        '        Case "tiff", "tif"
        '        Case Else
        '            Throw New GretaEasyEccezione("Immagine non Tif/Tiff", GretaEasyEccezione.TipiErrore.GENERIC)
        '    End Select

        '    Dim RisorsaOriginale As Image = _Risorsa.Immagine
        '    Dim RisorsaTimbrata As Image = Nothing

        '    Dim appoMS As MemoryStream

        '    Dim tu As New Utility.Tiff

        '    'Split in pagine
        '    Dim Pagine As List(Of Drawing.Image) = tu.getPagineTiff(RisorsaOriginale)

        '    Dim NuovePagine As New List(Of MemoryStream)

        '    Dim g As Drawing.Graphics = Nothing
        '    Try
        '        Dim i As Integer = 0
        '        For Each Pagina As Drawing.Image In Pagine
        '            Dim objBmp As New Bitmap(Pagina, Pagina.Width, Pagina.Height)
        '            Dim objNewBmp As New Bitmap(objBmp.Width, objBmp.Height, Imaging.PixelFormat.Format16bppRgb555)
        '            g = Graphics.FromImage(objNewBmp)

        '            g.DrawImage(Pagina, New Rectangle(0, 0, Pagina.Width, objBmp.Height))

        '            Dim Timbro As Bitmap = GeneraTimbro(_Protocollo, i + 1, Pagine.Count)
        '            'Questa riga l'ho messa per adeguare il timbro alla risoluzione, sembra non funzionare
        '            'Timbro.SetResolution(Pagina.HorizontalResolution, Pagina.VerticalResolution)
        '            '*************************************************************************************

        '            g.DrawImage(Timbro, New Point(Pagina.Width - Timbro.Width - 20, 20))

        '            'Solo per debug****************************************************
        '            'objNewBmp.Save("c:\temp\" & i & ".tiff", Imaging.ImageFormat.Tiff)
        '            '******************************************************************
        '            appoMS = New MemoryStream
        '            'appoMS = tu.Salva(objBmp)
        '            objNewBmp.Save(appoMS, Imaging.ImageFormat.Tiff)
        '            NuovePagine.Add(appoMS)

        '            i += 1
        '        Next
        '    Catch ex As Exception
        '        Throw ex
        '    Finally
        '        g.Dispose()
        '    End Try

        '    Dim m As MemoryStream = Nothing
        '    Try
        '        m = tu.UnisciStreamDiPagine(NuovePagine)
        '        'Solo per debug****************************************************
        '        'm.Seek(0, SeekOrigin.Begin)
        '        'Dim fs As FileStream = File.OpenWrite("c:\temp\pippo.tiff")
        '        'm.WriteTo(fs)
        '        'fs.Close()
        '        '******************************************************************

        '        _Risorsa.ByteData = m.ToArray
        '        _Risorsa = Aggiorna(_Risorsa, True)
        '    Catch ex As Exception
        '        Throw ex
        '    Finally
        '        m.Close()
        '    End Try


        '    Return _Risorsa
        'End Function

        'Private Shared Function GeneraTimbro(ByVal _Protocollo As Oggetti.Protocollo, ByVal Pagina As Integer, ByVal Pagine As Integer) As Bitmap
        '    'Dim Adesso As String = String.Format("{0} {1}", DateTime.Now.ToString("dd/MM/yyyy"), DateTime.Now.ToString("HH:mm:ss"))
        '    Dim Posizione As New Point(0, 0)
        '    Dim DimensioniBitmap As New Size(380, 165)
        '    Dim Penna As New Pen(Color.Black)
        '    Dim Pennello As New Drawing.SolidBrush(Drawing.Color.Black)
        '    Dim Font24 As New Drawing.Font("Verdana", 24, FontStyle.Regular, Drawing.GraphicsUnit.Pixel)
        '    Dim Font26Bold As New Drawing.Font("Verdana", 26, FontStyle.Bold, Drawing.GraphicsUnit.Pixel)
        '    Dim Font20 As New Drawing.Font("Verdana", 20, FontStyle.Regular, Drawing.GraphicsUnit.Pixel)

        '    Dim Timbro As New Bitmap(DimensioniBitmap.Width, DimensioniBitmap.Height, Imaging.PixelFormat.Format16bppRgb555)

        '    Dim g As Drawing.Graphics = Graphics.FromImage(Timbro)
        '    Dim sfCentrato As New StringFormat()
        '    sfCentrato.LineAlignment = StringAlignment.Center
        '    sfCentrato.Alignment = StringAlignment.Center
        '    Dim sfDestra As New StringFormat()
        '    sfDestra.LineAlignment = StringAlignment.Center
        '    sfDestra.Alignment = StringAlignment.Far

        '    g.FillRectangle(Brushes.White, New Rectangle(Posizione, DimensioniBitmap))

        '    DimensioniBitmap.Width -= 1
        '    DimensioniBitmap.Height -= 1

        '    Utility.Grafica.CreaRettangoloArrotondato(g, Penna, New Rectangle(Posizione, DimensioniBitmap), 7)

        '    Posizione.Y += 25
        '    g.DrawString("GROMA Srl", Font26Bold, Pennello, DimensioniBitmap.Width / 2, Posizione.Y, sfCentrato)

        '    Posizione.Y += 20
        '    g.DrawLine(Penna, Posizione.X, Posizione.Y, DimensioniBitmap.Width, Posizione.Y)

        '    Posizione.Y += 20
        '    g.DrawString(_Protocollo.DataCreazione, Font24, Pennello, DimensioniBitmap.Width / 2, Posizione.Y, sfCentrato)

        '    Posizione.Y += 20
        '    g.DrawLine(Penna, Posizione.X, Posizione.Y, DimensioniBitmap.Width, Posizione.Y)

        '    Posizione.Y += 20
        '    g.DrawString("Prot. " & _Protocollo.Numero & "", Font24, Pennello, DimensioniBitmap.Width / 2, Posizione.Y, sfCentrato)

        '    Posizione.Y += 20
        '    g.DrawLine(Penna, Posizione.X, Posizione.Y, DimensioniBitmap.Width, Posizione.Y)

        '    Posizione.Y += 20
        '    g.DrawString(String.Format("pag. {0} di {1}", Pagina.ToString, Pagine.ToString), Font20, Pennello, DimensioniBitmap.Width, Posizione.Y, sfDestra)

        '    sfCentrato.Dispose()
        '    sfDestra.Dispose()
        '    g.Dispose()

        '    'Solo per debug****************************************************
        '    'Timbro.Save("c:\temp\Timbro.bmp", Imaging.ImageFormat.Bmp)
        '    '******************************************************************
        '    Dim appoMS As New MemoryStream
        '    Timbro.Save(appoMS, Imaging.ImageFormat.Bmp)

        '    Return Bitmap.FromStream(appoMS, True)

        'End Function

#End Region

#End Region
#Region "Liste"

        Public Shared Function GetRisorse(ByVal Chiave1 As String, _
                                         ByVal Chiave2 As String, _
                                         ByVal Chiave3 As String, _
                                         ByVal Chiave4 As String) As List(Of Risorsa)
            Dim DM As New DataManager(True)
            Try
                Return GetRisorse(DM, Chiave1, Chiave2, Chiave3, Chiave4)
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return Nothing
        End Function
        Public Shared Function GetRisorse(ByVal DM As DataManager, ByVal Chiave1 As String, _
                                         ByVal Chiave2 As String, _
                                         ByVal Chiave3 As String, _
                                         ByVal Chiave4 As String) As List(Of Risorsa)

            Dim SQLStr As New StringBuilder
            Dim ListaRisorse As New List(Of Risorsa)
            Dim Risorsa As Risorsa = Nothing

            SQLStr.Append("SELECT IDRisorsaImmagine,Chiave1, Chiave2, Chiave3, Chiave4,FileData,NomeFile")
            SQLStr.Append(" FROM RisorseImmagini with(nolock) ")
            SQLStr.Append(" WHERE 1=1")
            If Not String.IsNullOrEmpty(Chiave1) Then SQLStr.Append(" AND Chiave1='" & Chiave1 & "'")
            If Not String.IsNullOrEmpty(Chiave2) Then SQLStr.Append(" AND Chiave2='" & Chiave2 & "'")
            If Not String.IsNullOrEmpty(Chiave3) Then SQLStr.Append(" AND Chiave3='" & Chiave3 & "'")
            If Not String.IsNullOrEmpty(Chiave4) Then SQLStr.Append(" AND Chiave4='" & Chiave4 & "'")

            Dim dt As DataTable = DM.GetDataTable(SQLStr.ToString)
            For Each dr As DataRow In dt.Rows
                Risorsa = New Risorsa
                Risorsa.GetOggetto(dr)
                Risorsa.ByteData = Utility.GenericCompressor.DeComprimi(DirectCast(dr("FileData"), Byte()))
                ListaRisorse.Add(Risorsa)
            Next
            Return ListaRisorse
        End Function

#End Region
        Public Shared Function RidimensionaRisorsa(_r As Risorsa, x As Integer, y As Integer) As Risorsa
            Dim i As Drawing.Image = _r.Immagine
            Dim i2 As Drawing.Image = SAApplication.Utility.Immagini.RidimensionaImmagine(i, x, y)
            _r.ByteData = SAApplication.Utility.Immagini.ConverteImmagineInArrayDiByte(i2)
            Return _r
        End Function

    End Class
End Namespace
