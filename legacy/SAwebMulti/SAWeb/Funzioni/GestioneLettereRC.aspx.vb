Imports System.Text
Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Oggetti.Documenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports SAApplication.Controller
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Utility
Imports SAApplication.DataUtility.Serializzazione
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Controller.Supporto.Pratica
Imports SAApplication.Oggetti.Supporto.Pratiche.VerificaLetteraRC
Imports SAWeb.Componenti
Imports SAControl.Controlli
Imports iTextSharp.text.pdf
Imports iTextSharp.text
Imports System.IO
Imports System.Drawing


Partial Public Class GestioneLettereRC
    Inherits PaginaBase

    Public Property LettereRC() As List(Of VerificaLetteraRC)
        Get
            Dim _LettereRC As List(Of VerificaLetteraRC) = LeggiDatiTemporanei(ViewState("LettereRC"))
            If _LettereRC Is Nothing Then _LettereRC = New List(Of VerificaLetteraRC)
            Return _LettereRC

        End Get
        Set(ByVal Value As List(Of VerificaLetteraRC))
            ViewState("LettereRC") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try
                Me.LettereRC = VerificaLetteraRCController.GetVerificheLettereRC(IdentitaCorrente.ID)

                If Me.LettereRC.Count = 0 Then
                    ltr_messaggio.Text = "Nessuna lettere di responsabilità controparte da verificare."
                Else

                    ltr_messaggio.Text = "Selezionate " & Me.LettereRC.Count & " lettere responsabilità controparte da verificare."
                End If

                dg_Pratiche.DataSource = Me.LettereRC
                dg_Pratiche.DataBind()

            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
        End If
    End Sub


    Private Sub cmd_Genera_Click1(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_LettereRC.Click

        Dim _LettereRC As List(Of VerificaLetteraRC) = Me.LettereRC

        Dim DM As New DataManager
        Try
            DM.BeginTrans()

            Dim ListaRisorse As New List(Of Byte())
            For Each _l As VerificaLetteraRC In _LettereRC
                If Not _l.DataVerifica.HasValue Then
                    _l.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _l.IdUtenteCancellazione = IdentitaCorrente.ID
                Else

                    For Each v As Veicolo In _l.Proforma.Pratica.Veicoli
                        If v.ResponsabileCivile Then v.DataInvioLetteraRC = Today
                        v = VeicoloController.Aggiorna(DM, v)
                        If v.ResponsabileCivile Then
                            Dim _Stampa As New Stampa
                            _Stampa.FileStampa = "LetteraRC.rdlc"
                            _Stampa.Risorsa.NomeFile = "LetteraRC"
                            ListaRisorse.Add(VerificaLetteraRCController.Stampa(DM, _l, v, _Stampa))
                            Try
                                ListaRisorse.Add(ElaboraLettera(_l.LetteraRC.ID))
                            Catch ex As Exception
                            End Try
                        End If
                    Next
                    _l = VerificaLetteraRCController.Aggiorna(DM, _l)
                End If

            Next

            Dim _r As New Risorsa
            _r.ByteData = PdfUtility.MergePdf(ListaRisorse)
            _r.NomeFile = "LetteraRC_" & Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("yyyyMMdd_HHmmss") & ".pdf"
            _r.Versione = "999"
            RisorsaController.Aggiorna(_r, True)
            MostraStampa(_r)


            DM.CommitTrans()
            Me.PopUp.Redirect = "~/blank.aspx"
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Messaggio = "I LettereRC selezionati sono stati correttamente verificati."
            Me.PopUp.Mostra()

            Me.LettereRC = _LettereRC

        Catch ex As Exception
            DM.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            DM.Dispose()
        End Try
    End Sub



    Private Function ElaboraLettera(ByVal IDRisorsa As Integer) As Byte()

        Dim MiaRisorsa As Risorsa = RisorsaController.GetOggetto(IDRisorsa)
        Dim ext As String = Path.GetExtension(MiaRisorsa.NomeFile)
        If ext = ".pdf" Then Return MiaRisorsa.ByteData

        Dim Pagine As Integer = 1
        Dim ra As RandomAccessFileOrArray

        Dim ImmagineTiff As iTextSharp.text.Image = Nothing
        Dim docPdf As Document = Nothing

        Dim bf As BaseFont = FontFactory.GetFont(FontFactory.COURIER, 60, iTextSharp.text.Font.BOLD, New iTextSharp.text.BaseColor(255, 0, 0)).GetCalculatedBaseFont(False)
        Try

            Dim MemStream As New MemoryStream

            docPdf = New Document(PageSize.A4, 50, 50, 50, 50)
            Dim writer As iTextSharp.text.pdf.PdfWriter = iTextSharp.text.pdf.PdfWriter.GetInstance(docPdf, MemStream)

            docPdf.Open()
            Dim cb As PdfContentByte = writer.DirectContent

            ra = New RandomAccessFileOrArray(MiaRisorsa.ByteData)

            If ext = ".tiff" OrElse ext = ".Tiff" Then Pagine = codec.TiffImage.GetNumberOfPages(ra)

            For k As Integer = 1 To Pagine

                Select Case ext
                    Case ".tiff", ".Tiff"
                        ImmagineTiff = codec.TiffImage.GetTiffImage(ra, k)
                    Case ".jpeg", ".jpg"
                        ImmagineTiff = iTextSharp.text.Image.GetInstance(MiaRisorsa.ByteData)
                End Select

                If ImmagineTiff.Width > ImmagineTiff.Height Then
                    ImmagineTiff.RotationDegrees = 90
                    ImmagineTiff.Rotate()
                End If
                If ImmagineTiff.ScaledWidth > ImmagineTiff.ScaledHeight Then
                    ImmagineTiff.RotationDegrees = -90
                    ImmagineTiff.Rotate()
                End If
                ImmagineTiff.ScalePercent(docPdf.PageSize.Width / ImmagineTiff.ScaledWidth() * 100.0F, docPdf.PageSize.Height / ImmagineTiff.ScaledHeight() * 100.0F)

                ImmagineTiff.SetAbsolutePosition(0, 0)

                cb.AddImage(ImmagineTiff)

                docPdf.NewPage()
            Next
            docPdf.Close()
            Return MemStream.ToArray

        Catch ex As Exception
            Throw New Exception("errore" & MiaRisorsa.ID)
        Finally
            If docPdf.IsOpen Then docPdf.Close()
        End Try

    End Function

    Protected Sub AggiornaDatiVeicoli(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As SAControl.IGeControllo = CType(sender, SAControl.IGeControllo)
        Dim _ItemIndex As Integer = CType(CType(sender, Control).Parent, RepeaterItem).ItemIndex
        Dim _DgItemIndex As Integer = CType(CType(sender, Control).Parent.Parent.Parent.Parent, GridViewRow).RowIndex
        Dim _LettereRC As List(Of VerificaLetteraRC) = Me.LettereRC
        Dim _LetteraRC As VerificaLetteraRC = _LettereRC(_DgItemIndex)
        _LetteraRC.Proforma.Pratica.Veicoli(_ItemIndex) = GestioneOgetti.ScriviProprieta(_LetteraRC.Proforma.Pratica.Veicoli(_ItemIndex), _control.CampoDB, _control.ValoreDB)
        _LetteraRC.DataVerifica = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        Me.LettereRC = _LettereRC
    End Sub

    Private Sub dg_Pratiche_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dg_Pratiche.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim el As VerificaLetteraRC = DirectCast(e.Row.DataItem, VerificaLetteraRC)
                Dim Risorsa_Allegata As GeRisorsaManager = DirectCast(e.Row.FindControl("Risorsa_Allegata"), GeRisorsaManager)
                Risorsa_Allegata.ValoreDB = el.LetteraRC
                Dim dm As New DataManager
                Try
                    Dim rp As Repeater = e.Row.FindControl("rp_Veicoli")
                    If el.Proforma.Pratica.Veicoli.Count = 0 Then
                        el.Proforma.Pratica.Veicoli.Add(New Veicolo)
                    End If
                    rp.DataSource = el.Proforma.Pratica.Veicoli
                    rp.DataBind()

                Catch ex As Exception
                Finally
                    dm.Dispose()
                End Try


        End Select

    End Sub

    Protected Sub SetNow(ByVal sender As Object, ByVal e As EventArgs)
        Dim _btn As GeLinkButton = DirectCast(sender, GeLinkButton)
        Dim _txt As GeTextBox = DirectCast(_btn.Parent.FindControl(_btn.CommandArgument), GeTextBox)
        _txt.ValoreDB = DateTime.Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("dd/MM/yyyy HH:mm:ss")
    End Sub


    Private Sub MostraStampa(ByVal _Risorsa As Risorsa)
        Dim Script As New StringBuilder

        Dim Path As String = Varie.RootApplicazione & _Risorsa.GetUrl(True)
        Script.AppendLine("PopUp('" & Path & "','" & _Risorsa.NomeFileSenzaEstensione & "');")

        If Script.Length > 0 Then ScriptManager.RegisterClientScriptBlock(Me, GetType(UpdatePanel), "PopUpStampa", Script.ToString, True)

    End Sub

End Class