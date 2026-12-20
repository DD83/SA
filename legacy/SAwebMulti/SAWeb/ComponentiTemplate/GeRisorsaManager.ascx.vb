Imports SAApplication.Utility
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto
Imports System.ComponentModel
Imports SAApplication.Oggetti.Supporto.Risorsa
Imports System.Text.RegularExpressions
Imports SAApplication

Namespace Componenti


    <ToolboxData("<{0}:GeRisorsaManager runat=server></{0}:GeRisorsaManager>")> _
    Partial Public Class GeRisorsaManager
        Inherits System.Web.UI.UserControl
        Implements SAControl.IGeControllo

        Private Const KBTOBYTE As Integer = 1024
        Private MaxMb As Integer = 3
        Private LunghezzaMassimaByte As Integer = KBTOBYTE * KBTOBYTE * MaxMb
        Private SizeIcona As New Drawing.Size(48, 48)
        Private SizeProtocollo As New Drawing.Size(500, 500)
        Private DimensioniAnteprima As New Drawing.Size
        Public Delegate Sub RisorsaCaricataHandler(ByVal sender As Object, ByVal _Risorsa As Risorsa)
        Public Event RisorsaCaricata As RisorsaCaricataHandler

#Region "Interfaccia"

        Private _CampoDB As String
        Private _SolaLettura As Boolean = False

        Public Property CampoDB() As String Implements SAControl.IGeControllo.CampoDB
            Get
                Return _CampoDB
            End Get
            Set(ByVal value As String)
                _CampoDB = value
            End Set
        End Property
        Public Property SolaLettura() As Boolean Implements SAControl.IGeControllo.SolaLettura
            Get
                Return _SolaLettura
            End Get
            Set(ByVal value As Boolean)
                _SolaLettura = value
            End Set
        End Property
        Public Property ValoreDB() As Object Implements SAControl.IGeControllo.ValoreDB
            Get
                Return Me.Risorsa
            End Get
            Set(ByVal value As Object)
                Me.Risorsa = value
                With Me.Risorsa
                    Try
                        Dim Ris As Risorsa
                        If Not .ID.HasValue Then
                            Ris = RisorsaController.GetOggetto(.Chiave1, .Chiave2, .Chiave3, .Chiave4, Me.VisualizzaCome = Visualizzazione.Protocollo)
                        Else
                            Ris = RisorsaController.GetOggetto(.ID, Me.VisualizzaCome = Visualizzazione.Protocollo)
                        End If

                        If Ris IsNot Nothing Then Me.Risorsa = Ris
                    Catch ex As Exception

                    End Try
                End With
            End Set
        End Property

        Public Property Obbligatorio() As Boolean Implements SAControl.IGeControllo.Obbligatorio
            Get
                Return Nothing
            End Get
            Set(ByVal value As Boolean)

            End Set
        End Property

#End Region


        Private _ImmagineDefault As String
        Private _Apribile As Boolean = True
        Private _SoloImmagini As Boolean = False
        Private _Risorsa As Risorsa = Nothing
        'Private _FileLocaleCaricato As String = String.Empty




        Private Property FileLocaleCaricato() As String
            Get
                Return ViewState("FileLocaleCaricato")
            End Get
            Set(ByVal value As String)
                ViewState("FileLocaleCaricato") = value
            End Set
        End Property

        Public Property EstensioniValide() As String
            Get
                Return ViewState("EstensioniValide")
            End Get
            Set(ByVal value As String)
                ViewState("EstensioniValide") = value
            End Set
        End Property
        Public Property Ricaricato() As Boolean
            Get
                Return ViewState("Ricaricato")
            End Get
            Set(ByVal value As Boolean)
                ViewState("Ricaricato") = value
            End Set
        End Property

        Public Property Chiavi() As String
            Get
                Return ViewState("Chiavi")
            End Get
            Set(ByVal value As String)
                Dim ris As Risorsa = Me.Risorsa
                If Not String.IsNullOrEmpty(value) Then
                    If ris Is Nothing Then ris = New Risorsa
                    Dim arr() As String = value.Split(Risorsa.Separatore)
                    If arr.Length = 4 Then
                        ris.Chiave1 = arr(0)
                        ris.Chiave2 = arr(1)
                        ris.Chiave3 = arr(2)
                        ris.Chiave4 = arr(3)
                    End If
                    Me.Risorsa = ris
                    ValoreDB = Me.Risorsa
                End If
            End Set
        End Property

        Protected Property Risorsa() As Risorsa
            Get
                If ViewState("Risorsa") Is Nothing Then
                    Return New Risorsa
                Else
                    Return SAApplication.DataUtility.Serializzazione.LeggiDatiTemporanei(ViewState("Risorsa"))
                End If
            End Get
            Set(ByVal Value As Risorsa)
                _Risorsa = Value
                ViewState("Risorsa") = SAApplication.DataUtility.Serializzazione.SalvaDatiTemporanei(_Risorsa)

            End Set
        End Property
        Public Property MostraLinkTestuale() As Boolean
            Get
                Return ViewState("_MostraLinkTestuale")
            End Get
            Set(ByVal value As Boolean)
                ViewState("_MostraLinkTestuale") = value
            End Set
        End Property

        Public Property Zoom() As Single
            Get
                Return ViewState("_Zoom")
            End Get
            Set(ByVal value As Single)
                ViewState("_Zoom") = value
            End Set
        End Property
        Public Property FrameAttuale() As Integer
            Get
                Return ViewState("_FrameAttuale")
            End Get
            Set(ByVal value As Integer)
                ViewState("_FrameAttuale") = value
            End Set
        End Property
        Public Property FrameTotali() As Integer
            Get
                Return ViewState("_FrameTotali")
            End Get
            Set(ByVal value As Integer)
                ViewState("_FrameTotali") = value
            End Set
        End Property

        Public Property VisualizzaCome() As Risorsa.Visualizzazione
            Get
                If String.IsNullOrEmpty(ViewState("VisualizzaCome")) Then ViewState("VisualizzaCome") = Risorsa.Visualizzazione.Miniatura
                Return ViewState("VisualizzaCome")
            End Get
            Set(ByVal Value As Risorsa.Visualizzazione)
                ViewState("VisualizzaCome") = Value
            End Set
        End Property

        Public Property ImmagineDefault() As String
            Get
                If _ImmagineDefault = "" Then _ImmagineDefault = "~/images/simboli/attachment.png"
                Return _ImmagineDefault
            End Get
            Set(ByVal Value As String)
                _ImmagineDefault = Value
            End Set
        End Property
        Public Property Apribile() As Boolean
            Get
                Return _Apribile
            End Get
            Set(ByVal Value As Boolean)
                _Apribile = Value
            End Set
        End Property
        Public Property SoloImmagini() As Boolean
            Get
                Return _SoloImmagini
            End Get
            Set(ByVal value As Boolean)
                _SoloImmagini = value
            End Set
        End Property

        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            'My.Computer.FileSystem.CurrentDirectory = "c:\temp\"
            MyBase.OnLoad(e)
            If Not IsPostBack Or Not Ricaricato Then
                Div_Upload.Style("display") = "none"
                cmd_undo.Visible = False
                'LinkImmagine.ImageUrl = ImmagineDefault
                'pnl_immagine.BackImageUrl = ImmagineDefault
                Ricaricato = True
            End If
        End Sub

        Public Sub Mostra()

            Dim UrlNavigazione As String = String.Empty
            Dim UrlVisualizzazione As String = String.Empty

            dse.Enabled = False
            tbl_Paginatore.Visible = False
            tbl_Ruotatore.Visible = False
            tbl_Zoomatore.Visible = False
            'LinkTestuale.Visible = False
            cmd_elimina.Visible = False

            If Slider_Zoom.Text = "" Then Slider_Zoom.Text = 0

            pnl_immagine.BackImageUrl = ImmagineDefault
            pnl_immagine.Style("background-repeat") = "no-repeat"
            pnl_immagine.Style("background-position") = "center center"

            Select Case VisualizzaCome
                Case Visualizzazione.Miniatura
                    DimensioniAnteprima = SizeIcona

                Case Visualizzazione.Protocollo
                    DimensioniAnteprima = SizeProtocollo

                    If Not Single.IsNaN(Me.Zoom) Then
                        DimensioniAnteprima.Width += (DimensioniAnteprima.Width * (Me.Zoom * 2) / 100)
                        DimensioniAnteprima.Height += (DimensioniAnteprima.Height * (Me.Zoom * 2) / 100)
                    End If

                    pnl_immagine.CssClass = "Bordo"
                    pnl_immagine.BackImageUrl = "~/images/Protocollo/NoAnteprima.png"
                    LinkImmagine.ImageUrl = ""
            End Select

            pnl_immagine.Width = DimensioniAnteprima.Width
            pnl_immagine.Height = DimensioniAnteprima.Height

            If Me.Risorsa IsNot Nothing AndAlso Me.Risorsa.ID.HasValue Then
                pnl_immagine.BackImageUrl = ""

                UrlNavigazione = Me.Risorsa.GetUrl
                UrlVisualizzazione = UrlNavigazione & "&Vis=" & Me.VisualizzaCome & "&A=" & Me.DimensioniAnteprima.Height & "&L=" & Me.DimensioniAnteprima.Width

                If FrameTotali > 1 Then UrlVisualizzazione &= "&Frame=" & Me.FrameAttuale.ToString

                LinkImmagine.ImageUrl = UrlVisualizzazione & "&Fk=" & Utility.Varie.GetStringaCasuale()
                If Me.Apribile Then
                    LinkImmagine.NavigateUrl = UrlNavigazione
                    LinkImmagine.Target = "_blank"
                    LinkImmagine.ToolTip = "Apri il file"
                Else
                    LinkImmagine.ToolTip = Me.Risorsa.NomeFile
                End If

                LinkTestuale.NavigateUrl = UrlNavigazione & "&Fk=" & Utility.Varie.GetStringaCasuale()
                LinkTestuale.Target = "_blank"
                LinkTestuale.Text = Me.Risorsa.NomeFileTroncato

                Select Case VisualizzaCome
                    Case Visualizzazione.Protocollo
                        pnl_immagine.CssClass = ""
                        Dim tempImg As System.Drawing.Image = Nothing

                        Select Case Risorsa.Estensione.ToLower
                            Case "tiff", "tif"
                                tempImg = Immagini.RidimensionaImmagine(Me.Risorsa.Immagine, DimensioniAnteprima, True)
                                tbl_Ruotatore.Visible = Not Me.SolaLettura
                                FrameTotali = Me.Risorsa.NumeroFrame
                            Case "pdf"
                                FrameTotali = PdfUtility.ContaPaginePdf(Me.Risorsa.ByteData)
                                Dim byteAnteprima As Byte() = PdfUtility.GetAnteprima(Me.Risorsa.ByteData, Pdf2ImageFormat.PNG, DimensioniAnteprima, FrameAttuale + 1)
                                tempImg = Utility.Immagini.ConverteArrayDiByteInImmagine(byteAnteprima)
                        End Select

                        If tempImg IsNot Nothing Then

                            tbl_Zoomatore.Visible = True
                            Slider_Zoom.Text = Me.Zoom

                            LinkImmagine.Bordo = True

                            If FrameTotali > 1 Then
                                tbl_Paginatore.Visible = True
                                cmd_PaginaAvanti.SolaLettura = Not (FrameAttuale < FrameTotali - 1) 'FrameTotale in base 1 FrameAttuale in base 0
                                cmd_PaginaIndietro.SolaLettura = Not (FrameAttuale > 0)
                                ltr_paginatura.Text = String.Format("Pagina {0} di {1}", FrameAttuale + 1, FrameTotali)
                            End If

                            pnl_immagine.Width = tempImg.Width
                            pnl_immagine.Height = tempImg.Height + 5
                        Else
                            LinkImmagine.Bordo = False
                            LinkImmagine.ImageUrl = Me.Risorsa.LinkIcona

                            pnl_immagine.Width = SizeIcona.Width
                            pnl_immagine.Height = SizeIcona.Height

                        End If


                    Case Visualizzazione.Miniatura
                        If Not Me.Risorsa.AnteprimaPresente Then
                            LinkImmagine.ImageUrl = Me.Risorsa.LinkIcona
                            LinkImmagine.Bordo = False
                        Else
                            LinkImmagine.Bordo = True
                        End If
                       
                        'LinkImmagine.Bordo = (Me.Risorsa.ByteDataAnteprima IsNot Nothing)
                End Select

                'dse.Enabled = (VisualizzaCome <> Visualizzazione.Protocollo) _
                '                And (Me.Risorsa.RisorsaMultipagina Or Me.Risorsa.RisorsaGrafica)

                cmd_elimina.Visible = True
            Else
                cmd_elimina.Visible = False
            End If

        End Sub

        Private Sub cmd_Carica_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Carica.Click
            Me.FileLocaleCaricato = FileUpload1.PostedFile.FileName
            If FileUpload1.PostedFile Is Nothing Then Return

            If FileUpload1.FileBytes.Length = 0 Then
                lbl_messaggio.Text = "File vuoto"
                Return
            End If
            If FileUpload1.FileBytes.Length > LunghezzaMassimaByte Then
                lbl_messaggio.Text = "File troppo grande massimo " & MaxMb & "Mb"
                Return
            End If

            Dim Estensione As String = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName)
            If Estensione = String.Empty Then
                lbl_messaggio.Text = "Il file non ha estensione"
                Return
            End If

            If Not String.IsNullOrEmpty(Me.EstensioniValide) Then
                If Not Me.EstensioniValide.ToUpperInvariant.Contains(Estensione.ToUpperInvariant) Then
                    lbl_messaggio.Text = "Ammessi solo file " & Me.EstensioniValide.Replace("|"c, ",&nbsp")
                    Return
                End If
            End If

            Dim RisorsaAttuale As Risorsa = Me.Risorsa
            Dim r As Risorsa = Nothing
            If Not RisorsaAttuale.Versione.HasValue OrElse RisorsaAttuale.Versione = 0 Then
                r = Me.Risorsa.Clone
                r.Versione = 999
            Else
                r = Me.Risorsa
            End If

            r.NomeFile = FileUpload1.FileName
            r.ByteData = FileUpload1.FileBytes

            If Me.SoloImmagini AndAlso Not r.RisorsaGrafica Then
                lbl_messaggio.Text = "Formato non valido, ammesse solo immagini"
                Return
            End If

            'dse.Enabled = r.RisorsaGrafica
            Me.Risorsa = RisorsaController.Aggiorna(r, True)

            Div_Upload.Style("display") = "none"
            cmd_edit.Visible = True
            cmd_undo.Visible = False
            cmd_elimina.Visible = True

            FrameAttuale = 0
            Slider_Zoom.Text = 0
            Me.Zoom = 0
            RaiseEvent RisorsaCaricata(Me, r)
        End Sub

        Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
            Mostra()
            If Me.SolaLettura Then
                Div_Upload.Visible = False
                div_Pulsanti.Visible = False
                'cmd_edit.Visible = False
                'cmd_elimina.Visible = False
                tbl_Ruotatore.Visible = False
                LinkTestuale.Visible = (Me.VisualizzaCome = Visualizzazione.Miniatura And Me.MostraLinkTestuale)
            Else
                LinkTestuale.Visible = False
            End If

        End Sub

        Private Sub cmd_edit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_edit.Click
            cmd_edit.Visible = False
            cmd_elimina.Visible = False

            Div_Upload.Style.Remove("display")
            tbl_Paginatore.Visible = False
            tbl_Zoomatore.Visible = False
            tbl_Ruotatore.Visible = False
            cmd_undo.Visible = True
            lbl_messaggio.Text = "Massimo 3Mb"

            If Not String.IsNullOrEmpty(Me.EstensioniValide) Then
                lbl_messaggio.Text &= ". Ammessi solo file " & Me.EstensioniValide.Replace("|"c, ",&nbsp")
            End If

            lbl_messaggio.Visible = True

        End Sub

        Private Sub cmd_undo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_undo.Click
            cmd_undo.Visible = False
            lbl_messaggio.Visible = False
            cmd_elimina.Visible = True
            Div_Upload.Style("display") = "none"

            cmd_edit.Visible = True
            'RaiseEvent Undo()
        End Sub

        Private Sub cmd_elimina_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_elimina.Click

            'Me.Risorsa = RisorsaController.GetOggetto(Me.Risorsa.ID, False)
            'With Me.Risorsa
            '    RisorsaController.EliminaRisorse(.Chiave1, .Chiave2, .Chiave3, .Chiave4)
            'End With
            'Me.Risorsa = Nothing

            Dim r As Risorsa = RisorsaController.GetOggetto(Me.Risorsa.ID, False)
            'Me.Risorsa = r
            Using dm As New SAApplication.DataManager()
                RisorsaController.Elimina(r, dm)
            End Using
            Me.Risorsa = Nothing
        End Sub


        Public Sub CancellaFileLocale()
            Try
                System.IO.File.Delete(Me.FileLocaleCaricato)
            Catch ex As Exception
            End Try

        End Sub

#Region "Paginatore"

        Private Sub cmd_PaginaAvanti_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_PaginaAvanti.Click
            If Me.FrameAttuale < FrameTotali - 1 Then Me.FrameAttuale += 1
        End Sub
        Private Sub cmd_PaginaIndietro_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_PaginaIndietro.Click
            If Me.FrameAttuale > 0 Then Me.FrameAttuale -= 1
        End Sub

#End Region


#Region "Ruotatore"

        Private Sub cmd_RuotaAntiorario_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_RuotaAntiorario.Click
            Ruota(Drawing.RotateFlipType.Rotate270FlipNone)
        End Sub

        Private Sub cmd_RuotaOrario_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_RuotaOrario.Click
            Ruota(Drawing.RotateFlipType.Rotate90FlipNone)
        End Sub

        Private Sub Ruota(ByVal Tipo As Drawing.RotateFlipType)
            Dim r As Risorsa = Me.Risorsa
            If FrameTotali > 1 Then
                Dim m As System.IO.MemoryStream
                Dim Tu As New SAApplication.Utility.Tiff
                m = Tu.Ruota(r.Immagine, Tipo)
                r.ByteData = m.ToArray
            Else
                Dim immagine As Drawing.Image = r.Immagine
                immagine.RotateFlip(Tipo)
                r.ByteData = Immagini.ConverteImmagineInArrayDiByte(immagine)
            End If
            Me.Risorsa = RisorsaController.Aggiorna(r, True)
        End Sub
#End Region

#Region "Zoomatore"
        'Private Sub cmd_ZoomIn_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_ZoomIn.Click
        '    If Me.Zoom < SliderExtender1.Maximum Then Me.Zoom += SliderExtender1.Steps
        'End Sub
        'Private Sub cmd_ZoomOut_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_ZoomOut.Click
        '    If Me.Zoom > SliderExtender1.Minimum Then Me.Zoom -= SliderExtender1.Steps
        'End Sub
        Private Sub Slider_Zoom_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Slider_Zoom.TextChanged
            Me.Zoom = CShort(Slider_Zoom.Text)
        End Sub
#End Region

    End Class
 

End Namespace