Imports SAApplication
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Utility
Imports SAControl.Controlli
Imports SAWeb.Componenti
Imports CTRL = SAApplication.Controller
Imports Obj = SAApplication.Oggetti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports System.Data.SqlClient
Imports SAApplication.Oggetti.Supporto.Pratiche
Imports SAApplication.Controller.Supporto.Pratica

Public Class InviaProformeViaPec
    Inherits PaginaBase
    Private Property _ProForma() As SAApplication.Oggetti.Documenti.Proforma
        Get
            Return ViewState("_ProForma")
        End Get
        Set(ByVal Value As SAApplication.Oggetti.Documenti.Proforma)
            ViewState("_ProForma") = Value
        End Set
    End Property
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try

                If Not Request("IdDatiDoc") Is Nothing Then
                    Dim idDatiDocProforma As Integer? = CInt(Request("IdDatiDoc"))
                    'Dim idUtenteRoot As Integer = Dm.ExScalarSql("select idutente from logins where userid='Root'")

                    _ProForma = ProFormaController.GetOggetto(Dm, Me.IdentitaCorrente.ID, idDatiDocProforma)

                    lbl_DataSinistro.Text = _ProForma.Pratica.DataCreazione
                    lbl_NumeroProforma.Text = _ProForma.Numero
                    lbl_DataProforma.Text = _ProForma.DataDocumento
                    lbl_TotaleSinistro.Text = _ProForma.ImportoTotale
                    '            lbl_NumeroSinistro.Text = p.Pratica.Veicoli(0).NumeroSinistro
                    Dim Veicoli As List(Of Veicolo) = VeicoloController.GetVeicoliPratica(Dm, _ProForma.Pratica.ID)
                    Me._ProForma.Pratica.Veicoli = Veicoli
                    rp_Veicoli.DataSource = Me._ProForma.Pratica.Veicoli
                    rp_Veicoli.DataBind()


                    Dim _Fascicolo As SAApplication.Oggetti.Supporto.Fascicolo
                    Dim _Elementi As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo)

                    _Fascicolo = FascicoloController.GetOggetto(Dm, Me.IdentitaCorrente.ID, idDatiDocProforma)

                    _Elementi = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)

                    _Fascicolo = FascicoloController.GetOggetto(Dm, Me.IdentitaCorrente.ID, _ProForma.Pratica.ID)
                    Dim _Elementi2 As List(Of SAApplication.Oggetti.Supporto.ElementoFascicolo) = _Fascicolo.ElementiFascicolo.FindAll(Function(All) All.TipoCollegamentoDocumenti = ElementoFascicolo.TipiCollegamentoDocumenti.Allegato)

                    _Elementi.AddRange(_Elementi2)
                    'For Each el As SAApplication.Oggetti.Supporto.ElementoFascicolo In _Elementi2
                    ' _Elementi.Add(el)
                    ' Next

                    gv_ListaAllegati.DataSource = _Elementi
                    gv_ListaAllegati.DataBind()

                    Dim m As ModelloIterLiquidativo = ModelloIterLiquidativoController.getOggetto("MOD1", _ProForma.Pratica.DataAcquisizioneVerbaleIntegrale.HasValue)

                    txt_testoPEC.Text = m.CodiceModello
                End If
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
        End If


    End Sub

    Private Sub gv_ListaAllegati_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gv_ListaAllegati.RowDataBound
        Select Case e.Row.RowType
            Case DataControlRowType.DataRow
                Dim el As ElementoFascicolo = DirectCast(e.Row.DataItem, ElementoFascicolo)
                Dim Risorsa_Allegata As GeRisorsaManager = DirectCast(e.Row.FindControl("Risorsa_Allegata"), GeRisorsaManager)

                If el.Cancellato Then
                    e.Row.Visible = False
                Else
                    Risorsa_Allegata.ValoreDB = el.Risorsa
                End If

        End Select
    End Sub
    Private Sub cmd_accodaProformaViaPEC_Click(sender As Object, e As System.EventArgs) Handles cmd_accodaProformaViaPEC.Click

        Dim dm As New SAApplication.DataManager
        Try
            dm.BeginTrans()

            Dim DTProforme As DataTable = dm.GetDataTable("Select * from ProformeViaPEC where 1=2")

            Dim ResponsabileCivilePresente As Boolean = False
            If _ProForma.Pratica.Veicoli.FindAll(Function(f) Not f.DataCancellazione.HasValue AndAlso (Not f.InParcheggio.HasValue OrElse Not f.InParcheggio) AndAlso f.ResponsabileCivile.HasValue AndAlso f.ResponsabileCivile).Count > 0 Then
                ResponsabileCivilePresente = True
            End If


            For Each v As Veicolo In _ProForma.Pratica.Veicoli.FindAll(Function(f) _
                                                                           Not f.DataCancellazione.HasValue _
                                                                           AndAlso (Not f.InParcheggio.HasValue OrElse Not f.InParcheggio) _
                                                                           AndAlso ( _
                                                                                    (f.ResponsabileCivile.HasValue AndAlso f.ResponsabileCivile) _
                                                                                    OrElse Not ResponsabileCivilePresente _
                                                                                    ) _
                                                                           AndAlso Not f.Assicurazione.GruppoAssicurativo.Persona.Denominazione = "GRUPPO GENERALI" _
                                                                           AndAlso (Not f.CONSAP.HasValue OrElse Not f.CONSAP) _
                                                                        )



                Dim EmailPEC As Contatto = v.Assicurazione.Persona.Contatti.Find(Function(f) Not f.Cancellato And f.TipoContatto.Codice = "PEC" And f.Predefinito)

                If EmailPEC Is Nothing Then
                    Throw New GretaEasyEccezione("Pec non censita per la compagnia assicurativa: " & v.Assicurazione.Persona.Denominazione, GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                    Return
                End If

                Dim dr As DataRow = DTProforme.NewRow
                dr("IdAssicurazione") = v.Assicurazione.ID
                dr("IdUtenteInserimento") = Me.IdentitaCorrente.ID
                dr("DataInserimento") = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                dr("idveicolo") = v.ID
                dr("IdDatiDocProforma") = _ProForma.ID


                DTProforme.Rows.Add(dr)
                dm.UpdateDataRow(dr, "Select * from ProformeViaPEC where 1=2")

                Dim _CodiceModello As String = "MOD1"

                Dim _AzioneIter As AzioneIterLiquidativo
                Dim _Parametri As New Hashtable
                _Parametri.Add("[DataProforma]", _ProForma.DataDocumento)
                _Parametri.Add("[NumeroProforma]", _ProForma.Numero)
                _Parametri.Add("[AnnoProforma]", _ProForma.Anno)

                _AzioneIter = AzioneIterLiquidativoController.InserisciSuIter(dm, _ProForma, v, _CodiceModello, "mailPEC", _Parametri, False, "", Nothing)

                Console.WriteLine("Accodato messaggio per la proforma: " & _ProForma.Numero)

                dm.ExSql("update ProformeViaPEC set DataLavorazione=dbo.PT_getdate() where IDProformaViaPEC=" & dr("IDProformaViaPEC"))

            Next

            dm.CommitTrans()

            Me.PopUp.Redirect = ("~/default.aspx?codfun=Turing&IdDatiDoc=" & _ProForma.ID)

            Me.PopUp.Messaggio = "Il messaggio PEC è stato correttamente creato ed è in fase di spedizione."
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
            Me.PopUp.Mostra()

        Catch ex As Exception
            dm.RollbackTrans()
            Me.ManagerErrori.Errori.Push(New Errore("Errore di Sistema", Nothing, ex.Message, ex.StackTrace, Me.IdentitaCorrente, Errore.Severity.Sistema))
            Me.PopUp.Messaggio = Me.ManagerErrori.SegnalaErrore()
            Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Errore
            Me.PopUp.Mostra()
        Finally
            dm.Dispose()
        End Try

    End Sub

End Class