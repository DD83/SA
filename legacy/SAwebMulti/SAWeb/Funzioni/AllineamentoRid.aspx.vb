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


Partial Public Class AllineamentoRid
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

                Me.RateizzazioniFornitori = RateizzazioneFornitoreController.GetRateizzazioniFornitore(Nothing, True)

                If Me.RateizzazioniFornitori.Count = 0 Then
                    ltr_messaggio.Text = "Non ci sono Allineamenti RID da inviare."
                Else
                    ltr_messaggio.Text = "Sono stati trovati  " & Me.RateizzazioniFornitori.Count & " CLO per i quali inviare Allineamenti."
                End If

                dg_CLO.DataSource = Me.RateizzazioniFornitori
                dg_CLO.DataBind()

            Catch ex As Exception
            Finally
                Dm.Dispose()
            End Try
        End If
    End Sub


    Private Sub cmd_Genera_Click1(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_Genera.Click

        Dim _RateizzazioniFornitori As List(Of RateizzazioneFornitore) = Me.RateizzazioniFornitori

        Dim DM As New DataManager
        Try
            DM.BeginTrans()

            If _RateizzazioniFornitori.Count > 0 Then


                Dim Causale As String = "90211"
                Dim CodiceSiaMittente As String = "AN3SR"
                Dim ABIBancaDiAllineamento As String = "05584"
                Dim NomeSupporto As String = "AEA_RID_" & Today.ToString("ddMMyy")
                Dim DataCreazione As Date = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
                Dim NumeroRecord As Integer = 0
                Dim NumeroDisposizioni As Integer = 0

                Dim s As New StringBuilder

                'Testa
                s.Append(Space(1))                          'Filler
                s.Append("AL")                              'TipoCampo
                s.Append(CodiceSiaMittente)
                s.Append(ABIBancaDiAllineamento)
                s.Append(DataCreazione.ToString("ddMMyy"))
                s.Append(NomeSupporto.PadLeft(20, " "c))
                s.Append(Space(6))                          'Campo a disposizione
                s.Append(Space(70))                         'Filler
                s.Append(Space(5))                          'Campo non disponibile
                s.Append(vbCrLf)

                For Each rf As RateizzazioneFornitore In _RateizzazioniFornitori
                    NumeroDisposizioni += 1
                    Dim Cf As String = If(rf.Fornitore.Persona.CodiceFiscale, rf.Fornitore.Persona.PartitaIva)

                    rf.Fornitore.Persona.IndirizzoResidenza = IndirizzoController.getOggetto(rf.Fornitore.Persona.IndirizzoResidenza.ID)

                    'Record 12
                    NumeroRecord += 1
                    s.Append(Space(1))
                    s.Append("12")
                    s.Append(NumeroDisposizioni.ToString.PadLeft(7, "0"c))
                    s.Append(DataCreazione.ToString("ddMMyy"))
                    s.Append(Space(12))                                             'Filler
                    s.Append(Causale)
                    s.Append(Space(10))                                             'Filler
                    s.Append(rf.Fornitore.CodicePaese)                                                  'CodicePaese
                    s.Append(rf.Fornitore.CheckDigitBanca)                                              'CheckDigitBancaAddebito
                    s.Append(ABIBancaDiAllineamento)
                    s.Append(Space(16))                                             'Filler
                    s.Append(rf.Fornitore.CIN)                                              'CINCoordinateBancarieContoAddebito
                    s.Append(rf.Fornitore.ABI)
                    s.Append(rf.Fornitore.CAB)
                    s.Append(rf.Fornitore.ContoCorrente.PadLeft(12, "0"c))
                    s.Append(CodiceSiaMittente)
                    s.Append(tipiCodiceIndividuale.CodiceCliente)
                    s.Append(rf.CodiceContratto.PadLeft(16, "0"c))
                    s.Append(Space(7))                                                   'Filler
                    s.Append(vbCrLf)

                    'Record 30
                    NumeroRecord += 1
                    s.Append(Space(1))
                    s.Append("30")
                    s.Append(NumeroDisposizioni.ToString.PadLeft(7, "0"c))
                    s.Append(Left(rf.Fornitore.IntestazioneCC, 74).PadRight(74, " "))
                    s.Append(rf.Fornitore.CodiceFiscaleCC.PadRight(16, " "))
                    s.Append(Cf.PadRight(16, " "))
                    s.Append(Space(4))
                    s.Append(vbCrLf)


                    'Record 40
                    NumeroRecord += 1
                    s.Append(Space(1))
                    s.Append("40")
                    s.Append(NumeroDisposizioni.ToString.PadLeft(7, "0"c))
                    s.Append(Left(rf.Fornitore.Persona.IndirizzoResidenza.Indirizzo & " " & rf.Fornitore.Persona.IndirizzoResidenza.Civico, 30).PadRight(30, " "))
                    s.Append(rf.Fornitore.Persona.IndirizzoResidenza.Cap.PadLeft(5, "0"))
                    s.Append(Left(rf.Fornitore.Persona.IndirizzoResidenza.Comune, 25).PadRight(25, " "))
                    s.Append(Left(rf.Fornitore.IntestazioneCC, 50).PadRight(50, " "))
                    s.Append(vbCrLf)



                    'Record 70
                    NumeroRecord += 1
                    s.Append(Space(1))                                      'Filler
                    s.Append("70")
                    s.Append(NumeroDisposizioni.ToString.PadLeft(7, "0"c))
                    s.Append(rf.CodiceContratto.PadLeft(15, "0"c))
                    s.Append("%")                                     'Descrizione
                    s.Append(rf.NumeroRate.ToString.PadLeft(4, "0"))
                    s.Append(CDec(rf.ImportoRata).ToString.Replace(".", "").Replace(",", "").PadLeft(9, "0"))
                    s.Append(CDate(rf.DataPrimaRata).ToString("ddMMyy"))
                    s.Append(CDate(rf.DataUltimaRata).ToString("ddMMyy"))
                    s.Append(Space(44))                                     'Filler
                    s.Append("9")                                     'Filler
                    s.Append("E")                                     'Filler
                    s.Append(Space(23))                                     'Filler
                    s.Append(vbCrLf)

                    rf.AllineamentoRidInviato = True
                    rf = RateizzazioneFornitoreController.Aggiorna(DM, rf)

                Next

                'Coda
                s.Append(Space(1))                                  'Filler
                s.Append("EF")                                      'TipoCampo
                s.Append(CodiceSiaMittente)
                s.Append(ABIBancaDiAllineamento)
                s.Append(DataCreazione.ToString("ddMMyy"))
                s.Append(NomeSupporto.PadLeft(20, " "c))
                s.Append(Space(6))                                  'Campo a disposizione
                s.Append(NumeroDisposizioni.ToString.PadLeft(7, "0"c))
                s.Append(Space(30))                                 'filler
                s.Append((NumeroRecord + 2).ToString.PadLeft(7, "0"c))
                s.Append(Space(25))                                 'filler
                s.Append(Space(6))                                  'Campo non disponibile
                s.Append(vbCrLf)

                Dim _r As New Risorsa
                _r.NomeFile = NomeSupporto & ".txt"
                _r.Chiave1 = SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                _r.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
                _r.Chiave3 = "AllineamentoRid"
                _r.Chiave4 = "txt"
                _r.Versione = 999

                _r.ByteData = System.Text.Encoding.ASCII.GetBytes(s.ToString)
                _r = RisorsaController.Aggiorna(_r, False)
                grm_file.ValoreDB = _r


                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
                Me.PopUp.Messaggio = "Il file di allinamento RID è stato creato correttamente e le anagrafiche dei CLO sono state aggiornate."
                Me.PopUp.Mostra()
                cmd_Genera.Visible = False

            Else


                Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
                Me.PopUp.Messaggio = "Attenzione, non ci sono Allineamenti RID da inviare."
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
End Class