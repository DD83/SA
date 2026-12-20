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
Imports SAApplication.Oggetti.Supporto.Pratiche.RichiestaISVAP
Imports SAWeb.Componenti
Imports Microsoft.Reporting.WinForms
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Controller.Comunicazioni


Partial Public Class EmissioniRid
    Inherits PaginaBase

    Public Property RateizzazioniFornitori As List(Of RateizzazioneFornitore)
        Get
            Dim _RateizzazioniFornitori As List(Of RateizzazioneFornitore) = LeggiDatiTemporanei(ViewState("RateizzazioniFornitori"))
            If _RateizzazioniFornitori Is Nothing Then _RateizzazioniFornitori = New List(Of RateizzazioneFornitore)
            Return _RateizzazioniFornitori

        End Get
        Set(ByVal Value As List(Of RateizzazioneFornitore))
            ViewState("RateizzazioniFornitori") = SalvaDatiTemporanei(Value)
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim Dm As New SAApplication.DataManager()
            Try
                txt_data.Text = DateAdd(DateInterval.Day, -1, New Date(Year(Today), Month(Today) + 2, 1))
                Cerca()
            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
        End If
    End Sub

    Private Sub Cerca()

        If IsDate(txt_data.Text) Then
            Me.RateizzazioniFornitori = RateizzazioneFornitoreController.GetRateFornitori(CDate(txt_data.Text))

            If Me.RateizzazioniFornitori.Count = 0 Then
                ltr_messaggio.Text = "Non ci sono disposizioni RID da inviare."
            Else
                ltr_messaggio.Text = "Sono stati trovati  " & Me.RateizzazioniFornitori.Count & " CLO per i quali inviare disposizioni RID."
            End If

            dg_CLO.DataSource = Me.RateizzazioniFornitori
            dg_CLO.DataBind()
        Else
            ltr_messaggio.Text = "Inserire una data valida"
        End If


    End Sub

    Private Sub cmd_Genera_Click1(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Genera.Click

        Dim _RateizzazioniFornitori As List(Of RateizzazioneFornitore) = Me.RateizzazioniFornitori

        Dim DM As New DataManager
        Try
            DM.BeginTrans()

            If _RateizzazioniFornitori.Count > 0 Then


                Dim Causale As String = "50000"
                Dim CodiceSiaMittente As String = "AN3SR"
                Dim ABIBancaSA As String = "05584"
                Dim CABBancaSA As String = "03201"
                Dim ContoBancaSA As String = "000000018385"
                Dim IntestazioneContoBancaSA As String = "Sicurezza e Ambiente spa"
                Dim NomeSupporto As String = "RID_" & Today.ToString("ddMMyy")
                Dim DataCreazione As Date = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                Dim DataScadenza As Date
                Dim DataElaborazione As Date = CDate(txt_data.Text)
                Dim NumeroRecord As Integer = 0
                Dim NumeroDisposizioni As Integer = 0

                Dim s As New StringBuilder

                'Testa
                s.Append(Space(1))                          'Filler
                s.Append("IR")                              'TipoCampo
                s.Append(CodiceSiaMittente)
                s.Append(ABIBancaSA)
                s.Append(DataCreazione.ToString("ddMMyy"))
                s.Append(NomeSupporto.PadLeft(20, " "c))
                s.Append(Space(6))                          'Campo a disposizione
                s.Append(Space(68))                         'Filler
                s.Append("E")                          'Campo non disponibile
                s.Append(Space(6))
                s.Append(vbCrLf)

                ' SELECT   @testoRiga = ' '+ 'IR' + @SIA + @ABI + @dataStringa_6 + 'RID' + left(@Committente+space(17),17) + space(6)+ space(68)+ 'E'


                For Each rf As RateizzazioneFornitore In _RateizzazioniFornitori

                    DataScadenza = New Date(DataElaborazione.Year, DataElaborazione.Month, IIf(rf.DataPrimaRata.Value.Day > Date.DaysInMonth(DataElaborazione.Year, DataElaborazione.Month), Date.DaysInMonth(DataElaborazione.Year, DataElaborazione.Month), rf.DataPrimaRata.Value.Day))

                    'Inserimento rata
                    Dim r As New RataFornitore
                    r.RateizzazioneFornitore = rf
                    r.DataScadenza = DataScadenza
                    r.ImportoRata = rf.ImportoRata
                    r.IDUtente = IdentitaCorrente.ID
                    r.DataOperazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                    r = RataFornitoreController.Aggiorna(DM, r)



                    NumeroDisposizioni += 1
                    Dim Cf As String = If(rf.Fornitore.Persona.CodiceFiscale, rf.Fornitore.Persona.PartitaIva)

                    rf.Fornitore.Persona.IndirizzoResidenza = IndirizzoController.getOggetto(rf.Fornitore.Persona.IndirizzoResidenza.ID)



                    'Record 10
                    NumeroRecord += 1
                    s.Append(Space(1))
                    s.Append("10")
                    s.Append(NumeroDisposizioni.ToString.PadLeft(7, "0"c))
                    s.Append(Space(12))
                    s.Append(DataScadenza.ToString("ddMMyy"))
                    s.Append(Causale)
                    s.Append(CDec(rf.ImportoRata).ToString.Replace(".", "").Replace(",", "").PadLeft(13, "0"))
                    s.Append("-")
                    s.Append(ABIBancaSA)
                    s.Append(CABBancaSA)
                    s.Append(ContoBancaSA)
                    s.Append(rf.Fornitore.ABI)
                    s.Append(rf.Fornitore.CAB)
                    s.Append(rf.Fornitore.ContoCorrente.PadLeft(12, "0"c))
                    s.Append(CodiceSiaMittente)
                    s.Append(tipiCodiceIndividuale.CodiceCliente)
                    s.Append(rf.CodiceContratto.PadLeft(16, "0"c))
                    s.Append(Space(6))
                    s.Append("E")
                    s.Append(vbCrLf)

                    'Record 20
                    NumeroRecord += 1
                    s.Append(Space(1))
                    s.Append("20")
                    s.Append(NumeroDisposizioni.ToString.PadLeft(7, "0"c))
                    s.Append(IntestazioneContoBancaSA.PadRight(110, " "))
                    s.Append(vbCrLf)


                    'Record 30
                    NumeroRecord += 1
                    s.Append(Space(1))
                    s.Append("30")
                    s.Append(NumeroDisposizioni.ToString.PadLeft(7, "0"c))
                    s.Append(Left(rf.Fornitore.IntestazioneCC, 60).PadRight(60, " "))
                    s.Append(rf.Fornitore.CodiceFiscaleCC.PadRight(16, " "))
                    s.Append(Space(34))
                    s.Append(vbCrLf)


                    'Record 40
                    NumeroRecord += 1
                    s.Append(Space(1))
                    s.Append("40")
                    s.Append(NumeroDisposizioni.ToString.PadLeft(7, "0"c))
                    s.Append(Left(rf.Fornitore.Persona.IndirizzoResidenza.Indirizzo & " " & rf.Fornitore.Persona.IndirizzoResidenza.Civico, 30).PadRight(30, " "))
                    s.Append(rf.Fornitore.Persona.IndirizzoResidenza.Cap.PadLeft(5, "0"))
                    s.Append(Left(rf.Fornitore.Persona.IndirizzoResidenza.Comune, 23).PadRight(23, " "))
                    s.Append(Left(rf.Fornitore.Persona.IndirizzoResidenza.Provincia, 2).PadRight(2, " "))
                    s.Append(Space(50))
                    s.Append(vbCrLf)

                    'Record 50
                    NumeroRecord += 1
                    s.Append(Space(1))
                    s.Append("50")
                    s.Append(NumeroDisposizioni.ToString.PadLeft(7, "0"c))
                    s.Append(IntestazioneContoBancaSA.PadRight(110, " "))
                    s.Append(vbCrLf)


                    'Record 70
                    NumeroRecord += 1
                    s.Append(Space(1))                                      'Filler
                    s.Append("70")
                    s.Append(NumeroDisposizioni.ToString.PadLeft(7, "0"c))
                    s.Append(r.ID.ToString.PadLeft(15, "0"c))
                    s.Append(Space(95))
                    s.Append(vbCrLf)


                Next

                'Coda
                s.Append(Space(1))                                  'Filler
                s.Append("EF")                                      'TipoCampo
                s.Append(CodiceSiaMittente)
                s.Append(ABIBancaSA)
                s.Append(DataCreazione.ToString("ddMMyy"))
                s.Append(NomeSupporto.PadLeft(20, " "c))
                s.Append(Space(6))                                  'Campo a disposizione
                s.Append(NumeroDisposizioni.ToString.PadLeft(7, "0"c))
                s.Append(CDec(_RateizzazioniFornitori.Sum(Function(f) f.ImportoRata)).ToString.Replace(".", "").Replace(",", "").PadLeft(15, "0"))
                s.Append("0".PadLeft(15, "0"))
                s.Append((NumeroRecord + 2).ToString.PadLeft(7, "0"c))
                s.Append(Space(24))
                s.Append("E")
                s.Append(Space(6))                                  'Campo non disponibile
                s.Append(vbCrLf)

          
                Dim _r As New Risorsa
                _r.NomeFile = NomeSupporto & ".txt"
                _r.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                _r.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
                _r.Chiave3 = "DisposizioniRID"
                _r.Chiave4 = "txt"
                _r.Versione = 999

                _r.ByteData = System.Text.Encoding.ASCII.GetBytes(s.ToString)
                _r = RisorsaController.Aggiorna(_r, False)
                grm_file.ValoreDB = _r


                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
                Me.PopUp.Messaggio = "Il file delle disposizioni RID è stato creato correttamente e le anagrafiche dei CLO sono state aggiornate."
                Me.PopUp.Mostra()
                cmd_Genera.Visible = False

            Else


                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
                Me.PopUp.Messaggio = "Attenzione, non ci sono disposizioni RID da inviare."
                Me.PopUp.Mostra()

            End If

            DM.CommitTrans()
            Me.RateizzazioniFornitori = _RateizzazioniFornitori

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

    Enum tipiCodiceIndividuale
        Utenza = 1
        Matricola = 2
        CodiceFiscale_PIVA = 3
        CodiceCliente = 4
        CodiceFornitore = 5
        ProtafoglioCommerciale = 6
        Altri = 9
    End Enum

    Private Sub cmd_Cerca_Click(sender As Object, e As System.EventArgs) Handles cmd_Cerca.Click
        Cerca()
    End Sub
End Class