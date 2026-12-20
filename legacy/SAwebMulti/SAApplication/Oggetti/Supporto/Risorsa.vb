Imports System.IO
Imports System.Text
Imports System.Data.SqlClient
Imports System.Web
Imports SAApplication.Utility
Namespace Oggetti.Supporto
    <Serializable()> _
Public Class Risorsa
        Implements IOggetto, ICloneable

#Region "Costruttori"
        Sub New(ByVal PathFisicoFile As String)
            Me._NomeFile = Path.GetFileName(PathFisicoFile)
            Me.ByteData = File.ReadAllBytes(PathFisicoFile)
        End Sub
        Sub New()

        End Sub
#End Region
#Region "Interfaccia IOggetto"
        Private _ContentType As String
        Private _RisorsaGrafica As Boolean
        Private _NomeFile As String
        Private _LinkIcona As String

        Public Property IDUtente() As Integer? Implements IOggetto.IdUtente
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
        Public Property Descrizione() As String Implements IOggetto.Descrizione
        Public Property ID() As Integer? Implements IOggetto.ID
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
        Public Property Stato() As String Implements IOggetto.Stato

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDRisorsaImmagine", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Chiave1", "Chiave1")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Chiave2", "Chiave2")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Chiave3", "Chiave3")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Chiave4", "Chiave4")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeFile", "NomeFile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Versione", "Versione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Anteprima", "AnteprimaPresente")
        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDRisorsaImmagine", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Chiave1", "Chiave1")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Chiave2", "Chiave2")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Chiave3", "Chiave3")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Chiave4", "Chiave4")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NomeFile", "NomeFile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Versione", "Versione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            Return _dr
        End Function
#End Region


        Public ReadOnly Property Separatore() As Char
            Get
                Return ","c
            End Get
        End Property
        Public ReadOnly Property Chiavi() As String
            Get
                Return String.Join(Separatore, New String() {Me.Chiave1, Me.Chiave2, Me.Chiave3, Me.Chiave4})
            End Get
        End Property
        Public ReadOnly Property ChiaviVuote() As Boolean
            Get
                Return Me.Chiavi.Replace(Separatore, "").Trim = String.Empty
            End Get
        End Property
        Public Property Versione() As Integer?
        Public Property Chiave4() As String
        Public Property Chiave3() As String
        Public Property Chiave2() As String
        Public Property Chiave1() As String
        Public Property NomeFile() As String
            Get
                Return _NomeFile
            End Get
            Set(ByVal Value As String)
                _NomeFile = Value
                If Value <> "" Then ElaboraMimeType()
            End Set
        End Property
        Public Property ByteData() As Byte()
        Public Property ByteDataAnteprima() As Byte()
        Public Property AnteprimaPresente() As Boolean

        Public ReadOnly Property Estensione() As String
            Get
                Return Path.GetExtension(Me.NomeFile).ToLower.TrimStart("."c)
            End Get
        End Property
        Public ReadOnly Property Immagine() As System.Drawing.Image
            Get
                Return Utility.Immagini.ConverteArrayDiByteInImmagine(_ByteData)
            End Get
        End Property
        Public ReadOnly Property ByteDataScompattati() As Byte()
            Get
                Return Utility.GenericCompressor.DeComprimi(Me.ByteData)
            End Get
        End Property
        Public ReadOnly Property NumeroFrame() As Integer
            Get
                Dim i As Drawing.Image = Me.Immagine
                Return Immagini.NumeroFrame(i)
            End Get
        End Property
        Public ReadOnly Property Stream() As MemoryStream
            Get
                Dim ms As New MemoryStream()
                Me.Immagine.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
                Return ms
            End Get
        End Property
        Public ReadOnly Property RisorsaGrafica() As Boolean
            Get
                Return _RisorsaGrafica
            End Get
        End Property
        Public ReadOnly Property NomeFileTroncato() As String
            Get
                Dim SoloNome As String = NomeFileSenzaEstensione
                Dim Ritorno As String = Me.NomeFile
                If Not String.IsNullOrWhiteSpace(SoloNome) AndAlso SoloNome.Length > 12 Then
                    Ritorno = SoloNome.Substring(0, 9) & "[...]" & Path.GetExtension(Me.NomeFile)
                End If
                Return Ritorno
            End Get
        End Property
        Public ReadOnly Property NomeFileSenzaEstensione() As String
            Get
                Return Path.GetFileNameWithoutExtension(Me.NomeFile)
            End Get
        End Property

        'Public ReadOnly Property ByteIcona() As Byte()
        '    Get
        '        Return _ByteIcona
        '    End Get
        'End Property
        Public ReadOnly Property LinkIcona() As String
            Get
                Return _LinkIcona
            End Get
        End Property
        Public ReadOnly Property ContentType() As String
            Get
                Return _ContentType
            End Get
        End Property

        Public ReadOnly Property RisorsaMultipagina() As Boolean
            Get
                Return _ContentType = "image/tiff" Or _ContentType = "application/pdf"
            End Get
        End Property
        Public ReadOnly Property GetUrl() As String
            Get
                Return GetUrl(False)
            End Get
        End Property
        Public ReadOnly Property GetUrl(ByVal SenzaTilde As Boolean) As String
            Get
                Dim Risultato As String = String.Empty
                If Me.ID.HasValue Then
                    Risultato = "~/Handler/VisualizzaRisorsa.ashx?IdRisorsa=" & Utility.Crypt.EncryptQueryString(Me.ID.Value)
                ElseIf Not String.IsNullOrEmpty(Me.Chiavi) Then
                    Risultato = String.Format("~/Handler/VisualizzaRisorsa.ashx?Chiave1={0}&Chiave2={1}&Chiave3={2}&Chiave4={3}", _
                                  Utility.Crypt.EncryptQueryString(Me.Chiave1), _
                                  Utility.Crypt.EncryptQueryString(Me.Chiave2), _
                                  Utility.Crypt.EncryptQueryString(Me.Chiave3), _
                                  Utility.Crypt.EncryptQueryString(Me.Chiave4))
                End If

                If SenzaTilde Then Risultato = Risultato.TrimStart("~"c)
                Return Risultato
            End Get
        End Property
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property


        Public Enum Visualizzazione
            Originale = 0
            Miniatura = 1
            'Personale = 2
            Protocollo = 3
        End Enum

        Public Function CreaAnteprima() As Boolean
            If Me.RisorsaGrafica Then
                Dim ImmagineOriginale As Drawing.Image = Me.Immagine
                Dim ImmagineDaSalvare As Drawing.Image = Utility.Immagini.RidimensionaImmagine(ImmagineOriginale, 48, 48, 96)
                Dim Anteprima() As Byte = Utility.Immagini.ConverteImmagineInArrayDiByte(ImmagineDaSalvare)
                Me.ByteDataAnteprima = Anteprima
                Return True
            Else
                Return False
            End If
        End Function

        Private Sub ElaboraMimeType()

            Dim sContentType As String = ""
            Dim sLinkIcona As String = "/images/TipiFile/" & Estensione & ".png"
            'Dim bRisorsaGrafica As Boolean = False

            Select Case Estensione.ToLower
                Case "asc"
                    sContentType = "text/plain"
                Case "asf"
                    sContentType = "video/x-ms-asf"
                Case "avi"
                    sContentType = "video/avi"
                Case "bmp"
                    sContentType = "image/bmp"
                Case "doc"
                    sContentType = "application/msword"
                Case "docx"
                    sContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
                Case "dwg"
                Case "eml"
                Case "gif"
                    sContentType = "image/gif"
                Case "htm", "html"
                    sContentType = "text/html"
                Case "jpg", "jpeg"
                    sContentType = "image/jpeg"
                Case "jpg", "jpeg"
                    sContentType = "image/jpeg"
                Case "mov"
                    sContentType = "video/quicktime"
                Case "mp3"
                    sContentType = "audio/mpeg3"
                Case "mpg", "mpeg"
                    sContentType = "video/mpeg"
                Case "pdf"
                    sContentType = "application/pdf"
                Case "png"
                    sContentType = "image/png"
                Case "ppt"
                    sContentType = "application/vnd.ms-powerpoint"
                Case "pptx"
                    sContentType = "application/vnd.openxmlformats-officedocument.presentationml.presentation"
                Case "rm"
                    sContentType = "application/vnd.rn-realmedia"
                    sLinkIcona = "/images/TipiFile/real.png"
                Case "rv"
                    sContentType = "video/vnd.rn-realvideo"
                    sLinkIcona = "/images/TipiFile/real.png"
                Case "rtf"
                    sContentType = "application/rtf"
                Case "tif"
                    sContentType = "image/tiff"
                Case "tiff"
                    sContentType = "image/tiff"
                Case "wav"
                    sContentType = "audio/wav"
                Case "xls"
                    sContentType = "application/vnd.ms-excel"
                Case "xlsx"
                    sContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                Case "zip"
                    sContentType = "application/zip"
                Case Else
                    sContentType = "application/octet-stream"
                    sLinkIcona = "/images/TipiFile/else.png"
            End Select

            Me._LinkIcona = "~" & sLinkIcona
            Me._ContentType = sContentType
            'Me._ByteIcona = Nothing
            Me._RisorsaGrafica = sContentType.StartsWith("image/")

            'If Me.ByteDataAnteprima Is Nothing Then
            '    Try
            '        Dim PathIcona As String = Varie.GetPathFisicoApplicazione & sLinkIcona
            '        Dim i As System.Drawing.Image = System.Drawing.Image.FromFile(PathIcona)
            '        Me._ByteIcona = Immagini.ConverteImmagineInArrayDiByte(i, System.Drawing.Imaging.ImageFormat.Png)

            '    Catch ex As Exception

            '    End Try

            'End If


            'If Not m.RisorsaGrafica Then
            '    Dim PathIcona As String = Varie.GetPathFisicoApplicazione & sLinkIcona
            '    If File.Exists(PathIcona) Then
            '        Dim i As System.Drawing.Image = System.Drawing.Image.FromFile(PathIcona)
            '        m.ByteIcona = Immagini.ConverteImmagineInArrayDiByte(i, System.Drawing.Imaging.ImageFormat.Png)
            '    End If
            'End If

        End Sub

        Public Function Clone() As Object Implements System.ICloneable.Clone
            Dim t As Type = Me.[GetType]()
            Dim newObject As Risorsa = Activator.CreateInstance(t)
            newObject.Chiave1 = Me.Chiave1
            newObject.Chiave2 = Me.Chiave2
            newObject.Chiave3 = Me.Chiave3
            newObject.Chiave4 = Me.Chiave4
            Return newObject

        End Function
    End Class
End Namespace
