Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Controller.Supporto
Imports System.Web
Imports SAControl.Controlli
Imports SAControl.Componenti
Imports SAApplication.Controller
Imports SAApplication.Eccezioni
Imports SAApplication.DataUtility.Serializzazione
Imports SAWeb.Componenti
Imports SAApplication

Partial Public Class Fascicolo
    Inherits System.Web.UI.UserControl

    'Dim _Fascicolo As GretaEasyApplication.Oggetti.Supporto.Fascicolo
    Private _IDDatiDocumento As Integer?
    Private _IdentitaCorrente As Utente
    Const AltezzaCarattere As Integer = 14
    Private _IDTraccia As Integer?

    Public Delegate Sub AddElementoFascicoloHandler(ByVal sender As Object, ByVal Value As ElementoFascicolo)
    Public Event AddElementoFascicolo As AddElementoFascicoloHandler
    Public Delegate Sub DeleteElementoFascicoloHandler(ByVal sender As Object, ByVal Value As ElementoFascicolo)
    Public Event DeleteElementoFascicolo As DeleteElementoFascicoloHandler

    Public Property NascondiNote() As Boolean
        Get
            Return ViewState("NascondiNote")
        End Get
        Set(ByVal Value As Boolean)
            ViewState("NascondiNote") = Value
        End Set
    End Property

    Public Property NascondiDocumenti() As Boolean
        Get
            Return ViewState("NascondiDocumenti")
        End Get
        Set(ByVal Value As Boolean)
            ViewState("NascondiDocumenti") = Value
        End Set
    End Property
    Public Property NascondiAllegati() As Boolean
        Get
            Return ViewState("NascondiAllegati")
        End Get
        Set(ByVal Value As Boolean)
            ViewState("NascondiAllegati") = Value
        End Set
    End Property


    Public Property StatoDocumento() As String
        Get
            Return ViewState("StatoDocumento")
        End Get
        Set(ByVal Value As String)
            ViewState("StatoDocumento") = Value
        End Set
    End Property


    Public Property IDTraccia() As Integer?
        Get
            Return _IDTraccia
        End Get
        Set(ByVal Value As Integer?)
            _IDTraccia = Value
        End Set
    End Property

    Private _IDStep As Integer?

    Public Property IDStep() As Integer?
        Get
            Return _IDStep
        End Get
        Set(ByVal Value As Integer?)
            _IDStep = Value
        End Set
    End Property

    Public Property IdentitaCorrente() As Utente
        Get
            Return (Me._IdentitaCorrente)
        End Get
        Set(ByVal Value As Utente)
            Me._IdentitaCorrente = Value
        End Set
    End Property
    Public ReadOnly Property Sicurezza() As Sicurezza
        Get
            Return Me.MioFascicolo.Sicurezza
        End Get
    End Property
    Public Property SicurezzaFascicoloStato As Sicurezza
        Get
            Return LeggiDatiTemporanei(ViewState("SicurezzaFascicoloStato"))
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Supporto.Sicurezza)
            ViewState("SicurezzaFascicoloStato") = SalvaDatiTemporanei(Value)
        End Set
    End Property
    Public Property IDDatiDocumento() As Integer?
        Get
            Return _IDDatiDocumento
        End Get
        Set(ByVal Value As Integer?)
            _IDDatiDocumento = Value
        End Set
    End Property
    Public Property MioFascicolo() As SAApplication.Oggetti.Supporto.Fascicolo
        Get
            Return LeggiDatiTemporanei(ViewState("MioFascicolo"))
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Supporto.Fascicolo)
            ViewState("MioFascicolo") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim DM As New SAApplication.DataManager

        Try
            If Not IsPostBack Then

                If IDStep.HasValue Then
                    MioFascicolo = FascicoloController.GetOggetto(DM, Me.IdentitaCorrente.ID, Me.IDStep, Me.IDDatiDocumento)
                Else
                    If Me.IDDatiDocumento.HasValue Then
                        Try
                            If IDTraccia.HasValue Then
                                MioFascicolo = FascicoloController.GetOggetto(DM, Me.IDTraccia)
                            Else
                                MioFascicolo = FascicoloController.GetOggetto(DM, SicurezzaUtente.IdentitaCorrente.ID, Me.IDDatiDocumento)
                                Me.SicurezzaFascicoloStato = FascicoloController.GetSicurezzaFascicoloPerStato(DM, Me.IDDatiDocumento, Me.IdentitaCorrente.ID)
                            End If
                        Catch ex As GretaEasyEccezione
                            If ex.Type = GretaEasyEccezione.TipiErrore.NOT_FOUND Then
                                MioFascicolo = New SAApplication.Oggetti.Supporto.Fascicolo
                            Else
                                Throw ex
                            End If
                        End Try
                    Else
                        MioFascicolo = New SAApplication.Oggetti.Supporto.Fascicolo
                    End If
                End If

                BindaElementi()
                'Dim CodRuoli As List(Of Ruolo) = RuoloController.ListaRuoli(Me.IdentitaCorrente.ID, Me.IdentitaCorrente.IdCommittente)
                'If CodRuoli.FindIndex(Function(RO) RO.Codice = "Amm" Or RO.Codice = "Ver" Or RO.Codice = "TecCon") = -1 And Not String.IsNullOrEmpty(Me.StatoDocumento) AndAlso Me.StatoDocumento <> "Aperta" Then _
                '    Me.Sicurezza.Inserisci = False
                cmd_AggAllegato.Visible = If(Me.SicurezzaFascicoloStato IsNot Nothing, Me.SicurezzaFascicoloStato.Inserisci, Me.Sicurezza.Inserisci)
                Agg_Allegato.SolaLettura = Not If(Me.SicurezzaFascicoloStato IsNot Nothing, Me.SicurezzaFascicoloStato.Modifica, Me.Sicurezza.Modifica)
                cmd_AggDoc.Visible = cmd_AggAllegato.Visible
                cmd_AggNota.Visible = cmd_AggDoc.Visible


            End If

        Catch ex As Exception
            'Throw ex
        Finally
            DM.Dispose()
        End Try
    End Sub




    Public Sub Salva(ByVal DM As SAApplication.DataManager, ByVal _SalvaInBozza As Boolean)

        If Me.MioFascicolo IsNot Nothing Then
            Dim _Fasc As SAApplication.Oggetti.Supporto.Fascicolo = Me.MioFascicolo
            _Fasc.ElementiFascicolo.ForEach(AddressOf SbiancaIDCalcolati)
            _Fasc.IDUtente = SicurezzaUtente.IdentitaCorrente.ID
            _Fasc.IDDatiDocumento = Me.IDDatiDocumento
            FascicoloController.Aggiorna(DM, _Fasc)
            Me.MioFascicolo = _Fasc
        End If
    End Sub
    Protected Sub SbiancaIDCalcolati(ByVal _Ele As ElementoFascicolo)
        If _Ele.ID < 0 Then _Ele.ID = Nothing
    End Sub
    Public Function NewID() As Integer
        Return -(Math.Abs(BitConverter.ToInt32(Guid.NewGuid().ToByteArray(), 0)))

    End Function

    Protected Sub AggiungiElemento(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As GeLinkButton = CType(sender, GeLinkButton)

        Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo = Me.MioFascicolo
        Try
            Dim _ElementoFascicolo As ElementoFascicolo = Nothing
            Select Case _control.ID.ToLower
                Case "cmd_AggNota".ToLower
                    If Not String.IsNullOrEmpty(txt_Nota.Text) Then
                        _ElementoFascicolo = New ElementoFascicolo
                        _ElementoFascicolo.ID = NewID()

                        _ElementoFascicolo.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Nota
                        _ElementoFascicolo.IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                        _ElementoFascicolo.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _ElementoFascicolo.Descrizione = txt_Nota.Text
                        _Fascicolo.ElementiFascicolo.Add(_ElementoFascicolo)
                        txt_Nota.Text = ""
                    End If

                Case "cmd_AggDoc".ToLower
                    txt_Rif.Text = txt_Rif.Text.Trim
                    If Not String.IsNullOrEmpty(txt_Rif.Text) AndAlso IsNumeric(txt_Rif.Text) Then
                        Dim DM As New SAApplication.DataManager
                        Dim _Documento As Documento = Nothing
                        Try
                            _Documento = DocumentoController.getOggetto(DM, Me.IdentitaCorrente.ID, CInt(txt_Rif.Text))
                        Catch ex As Exception
                        Finally
                            DM.Dispose()
                        End Try
                        If _Documento IsNot Nothing Then
                            Dim _Index As Integer = _Fascicolo.ElementiFascicolo.FindIndex(Function(_Doc) _Doc.ID.HasValue AndAlso _Doc.ID = _Documento.ID)
                            If _Index = -1 Then
                                _ElementoFascicolo = New ElementoFascicolo
                                _ElementoFascicolo.ID = NewID()
                                _ElementoFascicolo.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Documento
                                _ElementoFascicolo.DocumentoAllegato = _Documento
                                _ElementoFascicolo.IDDatiDocumentoAllegato = _Documento.ID
                                _ElementoFascicolo.Risorsa.NomeFile = _Documento.Numero
                                _ElementoFascicolo.Descrizione = txt_NotaDoc.Text
                                _ElementoFascicolo.IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                                _ElementoFascicolo.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                                _Fascicolo.ElementiFascicolo.Add(_ElementoFascicolo)
                                txt_NotaDoc.Text = ""
                                txt_Rif.Text = ""
                            End If
                        End If
                    End If
                    'Case "cmd_AggProtocollo".ToLower
                    '    If Not String.IsNullOrEmpty(txt_NumeroProtocollo.Text) Then
                    '        Dim _Protocollo As Protocollo = ProtocolloController.getOggetto(txt_NumeroProtocollo.Text.Trim)
                    '        If _Protocollo IsNot Nothing Then
                    '            Dim _Index As Integer = _Fascicolo.ElementiFascicolo.FindIndex(Function(_Prot) _Prot.Protocollo.ID.HasValue AndAlso _Prot.Protocollo.ID = _Protocollo.ID)
                    '            If _Index = -1 Then
                    '                Dim _ElementoFascicolo As New ElementoFascicolo
                    '                _ElementoFascicolo.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Protocollo
                    '                _ElementoFascicolo.Protocollo = _Protocollo
                    '                _ElementoFascicolo.IDDatiDocumentoAllegato = _Protocollo.ID
                    '                _ElementoFascicolo.Risorsa.NomeFile = _Protocollo.Numero
                    '                _ElementoFascicolo.Descrizione = txt_NotaProtocollo.Text
                    '                _ElementoFascicolo.IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                    '                _ElementoFascicolo.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    '                _ElementoFascicolo.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Protocollo
                    '                _Fascicolo.ElementiFascicolo.Insert(0, _ElementoFascicolo)
                    '                txt_NumeroProtocollo.Text = ""
                    '                txt_NotaProtocollo.Text = ""
                    '            End If
                    '        End If
                    '    End If
                Case "cmd_AggAllegato".ToLower
                    If Agg_Allegato.ValoreDB IsNot Nothing AndAlso DirectCast(Agg_Allegato.ValoreDB, Risorsa).ID.HasValue Then
                        _ElementoFascicolo = New ElementoFascicolo
                        _ElementoFascicolo.ID = NewID()
                        _ElementoFascicolo.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                        _ElementoFascicolo.IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
                        _ElementoFascicolo.IDDatiDocumento = Me.IDDatiDocumento
                        _ElementoFascicolo.Risorsa = Agg_Allegato.ValoreDB
                        _ElementoFascicolo.Descrizione = Agg_NotaAll.Text
                        _ElementoFascicolo.DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                        _Fascicolo.ElementiFascicolo.Insert(0, _ElementoFascicolo)

                        Agg_Allegato.ValoreDB = New Risorsa
                        Agg_NotaAll.Text = ""
                    End If
            End Select

            Me.MioFascicolo = _Fascicolo
            BindaElementi()
            RaiseEvent AddElementoFascicolo(Me, _ElementoFascicolo)
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub EliminaElemento(ByVal sender As Object, ByVal e As EventArgs)
        Dim _control As GeLinkButton = CType(sender, GeLinkButton)
        Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo = Me.MioFascicolo
        Dim _Item As GeHidden = DirectCast(StrumentiControllo.GetParent(sender, GetType(GridViewRow)), GridViewRow).FindControl("HF_ID")
        Dim _ID As Integer = Integer.Parse(_Item.ValoreDB)

        Select Case _control.ID.ToLower
            Case "cmd_Rimuovi".ToLower
                Dim _Elemento As ElementoFascicolo = _Fascicolo.ElementiFascicolo.Find(Function(Ele) Ele.ID = _ID)
                If _Elemento.ID.HasValue AndAlso _Elemento.ID > 0 Then
                    _Elemento.DataCancellazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    _Elemento.IdUtenteCancellazione = SicurezzaUtente.IdentitaCorrente.ID
                Else
                    If _Elemento.Risorsa.ID.HasValue Then
                        RisorsaController.Elimina(_Elemento.Risorsa.ID)
                    End If
                    _Fascicolo.ElementiFascicolo.Remove(_Elemento)
                End If
                Me.MioFascicolo = _Fascicolo
                BindaElementi()
                RaiseEvent DeleteElementoFascicolo(Me, _Elemento)
        End Select
    End Sub

    Protected Sub ModificaElemento(ByVal sender As Object, ByVal e As EventArgs)



        Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo = Me.MioFascicolo
        Dim _Item As GeHidden = DirectCast(StrumentiControllo.GetParent(sender, GetType(GridViewRow)), GridViewRow).FindControl("HF_ID")
        Dim _ID As Integer = Integer.Parse(_Item.ValoreDB)
        Dim _ef As ElementoFascicolo = _Fascicolo.ElementiFascicolo.Find(Function(Ele) Ele.ID = _ID)
        Select Case sender.id.ToLower
            Case "txt_Nota".ToLower
                Dim _control As GeTextBox = CType(sender, GeTextBox)
                _ef.Descrizione = _control.Text

            Case "chk_Star".ToLower
                Dim _control As CheckBox = CType(sender, CheckBox)
                _ef.Evidenza = _control.Checked

                'BindaElementi()
        End Select
        Me.MioFascicolo = _Fascicolo
    End Sub

    Private Sub gv_ListaElementi_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_ListaElementi.PageIndexChanging
        gv_ListaElementi.PageIndex = e.NewPageIndex
        BindaElementi()
    End Sub

    'Private Sub gv_ListaElementi_RowCreated(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_ListaElementi.RowCreated
    '    If Not IsPostBack Then


    '        Select Case e.Row.RowType
    '            Case DataControlRowType.DataRow
    '                Dim chk_Star As CheckBox = DirectCast(e.Row.FindControl("chk_Star"), CheckBox)
    '                'Dim HF_ID As GeHidden = DirectCast(e.Row.FindControl("HF_ID"), GeHidden)
    '                chk_Star.Attributes.Add("onclick", "AggiornaStar(" & e.Row.DataItem.id & ",this.checked,this)")


    '        End Select
    '    End If
    'End Sub



    Private Sub gv_ListaElementi_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_ListaElementi.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim All As GeRisorsaManager = DirectCast(e.Row.FindControl("Fasc_Allegato"), GeRisorsaManager)
                Dim cmd_Rimuovi As GeLinkButton = DirectCast(e.Row.FindControl("cmd_Rimuovi"), GeLinkButton)
                Dim txt_Nota As GeTextBox = DirectCast(e.Row.FindControl("txt_Nota"), GeTextBox)
                Dim chk_Star As CheckBox = DirectCast(e.Row.FindControl("chk_Star"), CheckBox)

                Dim Link As GeHyperLink = DirectCast(e.Row.FindControl("Link"), GeHyperLink)
                Dim ltr_Oggetto As GeLiteral = DirectCast(e.Row.FindControl("ltr_Oggetto"), GeLiteral)
                Dim el As ElementoFascicolo = DirectCast(e.Row.DataItem, ElementoFascicolo)
                Dim MioModifica As Boolean = (If(Me.SicurezzaFascicoloStato IsNot Nothing, Me.SicurezzaFascicoloStato.Modifica, Me.Sicurezza.Modifica) And ((Me.Sicurezza.Generati AndAlso el.IdUtenteCreazione = Me.IdentitaCorrente.ID) OrElse Not Me.Sicurezza.Generati))
                If el.Cancellato Then
                    e.Row.Visible = False
                Else
                    If el.ID.HasValue Then
                        cmd_Rimuovi.Visible = False
                        If MioModifica Then
                            If Me.Sicurezza.ProteggiVecchi Then
                                If DateDiff(DateInterval.Day, el.DataCreazione.Value, Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))) < 7 Then
                                    cmd_Rimuovi.Visible = True
                                End If
                            Else
                                cmd_Rimuovi.Visible = True
                            End If
                        End If

                        chk_Star.Enabled = MioModifica
                        txt_Nota.SolaLettura = Not MioModifica
                    End If
                    If el.ID > 0 Then
                        chk_Star.Attributes.Add("onclick", "AggiornaStar(" & el.ID & ",this.checked,this)")
                        'Else
                        '    chk_Star.AutoPostBack = True
                    End If
                    Select Case el.TipoCollegamentoDocumenti
                        Case ElementoFascicolo.TipiCollegamentoDocumenti.Allegato
                            All.ValoreDB = el.Risorsa
                            Link.Visible = False
                        Case ElementoFascicolo.TipiCollegamentoDocumenti.Documento
                            All.Visible = False
                            Link.ToolTip = "Vai al documento"
                            Link.Text = "rif. " & el.IDDatiDocumentoAllegato
                            Link.NavigateUrl = "~/WorkFlow/Turing.aspx?CodFun=turing&IdDatiDoc=" & el.IDDatiDocumentoAllegato
                            ltr_Oggetto.Text = "<br /><i>" & el.DocumentoAllegato.ModelloDocumento.Nome & " n. " & el.DocumentoAllegato.Numero & "/" & el.DocumentoAllegato.Anno & "</i>"
                        Case ElementoFascicolo.TipiCollegamentoDocumenti.Nota
                            All.Visible = False
                            Link.Visible = False
                            'Case ElementoFascicolo.TipiCollegamentoDocumenti.Protocollo
                            '    All.ValoreDB = el.Risorsa
                            '    Link.ToolTip = "Vai al protocollo"
                            '    Link.Text = "Protocollo n° " & el.Protocollo.Numero
                            '    If el.Protocollo.Entrata Then
                            '        Link.NavigateUrl = "~/Protocollo/ProtocolloEntrata.aspx?CodFun=ModProtE&IDProtocollo=" & el.Protocollo.ID
                            '    Else
                            '        Link.NavigateUrl = "~/Protocollo/ProtocolloUscita.aspx?CodFun=ModProtU&IDProtocollo=" & el.Protocollo.ID
                            '    End If
                            '    ltr_Oggetto.Text = "<br /><i>" & el.Protocollo.Oggetto & "</i>"
                    End Select
                    End If

                    Dim Ritorni As Integer = txt_Nota.Text.Split(vbCrLf).Length - 1
                    Dim altezza As Integer = CInt(((txt_Nota.Text.Length + 20) / txt_Nota.Columns) + 0.5) * AltezzaCarattere
                    If altezza < AltezzaCarattere Then altezza = AltezzaCarattere
                    altezza += Ritorni * AltezzaCarattere
                    txt_Nota.Height = altezza

        End Select


    End Sub
    Public Sub ChkboxChecked(ByVal Sender As Object, ByVal e As System.EventArgs)

        Dim lsthold As CheckBox = CType(Sender, CheckBox)

        Dim a As String

        a = "Test"

    End Sub
    Private Sub BindaElementi()
        Dim ListaElementi As New List(Of ElementoFascicolo)
        If Not Me.NascondiAllegati Then _
        ListaElementi.AddRange(Me.MioFascicolo.ElementiFascicolo.FindAll(Function(Ele) Ele.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato))

        If Not Me.NascondiNote Then _
        ListaElementi.AddRange(Me.MioFascicolo.ElementiFascicolo.FindAll(Function(Ele) Ele.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Nota))

        If Not Me.NascondiDocumenti Then _
        ListaElementi.AddRange(Me.MioFascicolo.ElementiFascicolo.FindAll(Function(Ele) Ele.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Documento))
        Dim Dic As New Dictionary(Of String, SAApplication.Utility.GenericComparer(Of Global.SAApplication.Oggetti.Supporto.ElementoFascicolo).TipiComparazioni)
        'LDD ho invertito i dic per ordinate per prima cosa per data 04/11/2018
        Dic.Add("DataCreazione", SAApplication.Utility.GenericComparer(Of Global.SAApplication.Oggetti.Supporto.ElementoFascicolo).TipiComparazioni.ComparazioneDate)
        Dic.Add("TipoCollegamentoDocumenti", SAApplication.Utility.GenericComparer(Of Global.SAApplication.Oggetti.Supporto.ElementoFascicolo).TipiComparazioni.ComparazioneNumeri)
        Dim _Generic As New SAApplication.Utility.GenericComparer(Of ElementoFascicolo)(Dic)

        ListaElementi.Sort(_Generic)

        gv_ListaElementi.DataSource = ListaElementi
        gv_ListaElementi.DataBind()
    End Sub


    Public Sub scaricafile()
        Using memoryStream As System.IO.MemoryStream = New System.IO.MemoryStream()

            Using zip As IO.Compression.ZipArchive = New System.IO.Compression.ZipArchive(memoryStream, System.IO.Compression.ZipArchiveMode.Create, True)

                Dim _Fascicolo As Oggetti.Supporto.Fascicolo = Nothing
                Try
                    _Fascicolo = FascicoloController.GetOggetto(Me.IdentitaCorrente.ID, _IDDatiDocumento)
                Catch ex As Exception
                    Throw ex
                Finally
                End Try

                For Each elemento As ElementoFascicolo In _Fascicolo.ElementiFascicolo.FindAll(Function(f) f.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)
                    Dim risorsa As Byte() = RisorsaController.GetOggettoAZURE(elemento.Risorsa.ID).ByteData
                    'Dim Risorsa As Byte() = elemento.Risorsa.ByteData
                    Dim zipItem As System.IO.Compression.ZipArchiveEntry = zip.CreateEntry(elemento.Risorsa.NomeFile)

                    Using originalFileMemoryStream As System.IO.MemoryStream = New System.IO.MemoryStream(risorsa)
                        Using entryStream As System.IO.Stream = zipItem.Open()
                            originalFileMemoryStream.CopyTo(entryStream)
                        End Using
                    End Using
                Next
            End Using
            Dim _risorsa As New Oggetti.Supporto.Risorsa
            _risorsa.ByteData = memoryStream.ToArray()
            _risorsa.NomeFile = _IDDatiDocumento.ToString + ".zip"
            _risorsa.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
            _risorsa.Chiave2 = _IDDatiDocumento.ToString
            _risorsa.Chiave3 = "FascicoloPratica"
            _risorsa.Chiave4 = "zip"
            _risorsa.Versione = 999

            Using DM As New SAApplication.DataManager
                RisorsaController.Aggiorna(_risorsa, False) '',DM) da controllare
            End Using
            Dim Script As New StringBuilder
            Dim Path As String = Utility.Varie.RootApplicazione & _risorsa.GetUrl(True)
            Script.AppendLine("PopUp('" & Path & "','" & _risorsa.NomeFileSenzaEstensione & "');")

            ScriptManager.RegisterClientScriptBlock(UP_ListaElementi, Me.GetType(), "SCRIPT", Script.ToString, True)

        End Using
    End Sub

End Class