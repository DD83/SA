'Imports SAApplication
'Imports System.IO
'Imports SAControl.Controlli
'Imports SAControl
'Imports SAControl.Componenti
Imports System.Web.Services

'Imports SAApplication.Oggetti
''Imports SAApplication.Oggetti.Documenti.Componenti
'Imports SAApplication.Controller
''Imports SAApplication.Controller.Documenti
''Imports SAApplication.Controller.Documenti.Componenti
'Imports SAApplication.Controller.Supporto.Anagrafica
'Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Utility
'Imports SAApplication.Eccezioni
'Imports Microsoft.Reporting.WebForms
'Imports System.Web.DynamicData
'Imports System.Data.Linq.SqlClient
''Imports GretaDoc = SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Controller.Supporto


Imports System.Text
Imports System.Web
Imports System.Text.RegularExpressions
Imports iTextSharp.text
Imports iTextSharp.text.pdf

Imports SAApplication
Imports SAApplication.Oggetti
Imports SAApplication.Controller
Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Controller.EntitaWorkFlow
Imports DocGreta = SAApplication.Oggetti.Documenti
Imports SAApplication.Oggetti.Documenti.Componenti
Imports SAApplication.Controller.Documenti

Imports SAApplication.Eccezioni

Imports SAApplication.DataUtility.Serializzazione
Imports SAControl.Controlli
Imports SAApplication.Oggetti.Comunicazioni
Imports SAApplication.Controller.Comunicazioni
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Pratica
Imports SAApplication.Controller.Documenti.Componenti



Partial Class prove
    Inherits System.Web.UI.Page


    Private Sub cmd_postback_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmd_postback.Click

        'Dim dm As New DataManager
        'Dim sql As New StringBuilder


        'Try
        '    dm.BeginTrans()

        '    sql.Append(" select l.idutente ")
        '    sql.Append(" ,isnull(titolo+' ','')+Cognome+ISNULL(' '+Nome,'') as Nominativo ")
        '    sql.Append(" ,UserID ")
        '    sql.Append(" ,Password ")
        '    sql.Append(" ,email ")
        '    sql.Append(" ,IDCommittente ")
        '    sql.Append(" from logins l ")
        '    sql.Append(" inner join vistaUtenti u on l.IDUtente=u.IDUtente ")
        '    sql.Append(" inner join UtentiCommittenti uc on l.IDUtente=uc.IDUtente ")
        '    sql.Append(" where IDDominio>=157 ")
        '    sql.Append(" and Cognome <> 'GromaSistema'")
        '    sql.Append(" order by IDDominio ")

        '    Dim dt As DataTable = dm.GetDataTable(sql.ToString)

        '    For Each dr As DataRow In dt.Rows

        '        Dim _Destinatario As Persona
        '        _Destinatario = PersonaController.getOggetto(dr("idutente"))

        '        Dim _Messaggio As New Messaggio
        '        '_Messaggio.IDOggettoInviante = -1
        '        '_Messaggio.TipoOggettoInviante = Messaggio.TipiOggettiInvianti.FascicoloAllegati
        '        _Messaggio.IDUtente = dr("idutente")
        '        _Messaggio.Mittente.ID = dr("idutente")
        '        _Messaggio.Committente.ID = dr("IDCommittente")

        '        Dim _Testo As String = ""
        '        _Testo += dr("Nominativo") & "<br />"
        '        _Testo += " " & "<br />"
        '        _Testo += "Come comunicato nella presentazione del 23/11 u.s. sono particolarmente lieto di comunicarLe che GROMASistema, nell'offrire servizi alla Categoria, Le dà la possibilità di usufruire del sistema SA (Groma Real Estate Technological Application) mettendoLe a disposizione il nuovo sistema integrato di gestione del patrimonio immobiliare per il proprio uso professionale."
        '        _Testo += "" & "<br /> "
        '        _Testo += "" & "<br /> "
        '        _Testo += "Tale sistema nasce dall’ormai collaudato software GRETA (ora alla versione 2.1) con il quale GROMA gestisce gli immobili di CIPAG e dei propri clienti, che viene oggi adattato alla gestione di patrimoni medio piccoli."
        '        _Testo += "" & "<br /> "
        '        _Testo += "" & "<br /> "
        '        _Testo += "Nell’augurare che tale strumento dia l’opportunità di ricavare nuove nicchie di mercato come gestore qualificato di patrimoni immobiliari, Le consegniamo sin da ora le credenziali d’accesso a questo sistema perché possiate testarlo e conoscerlo."
        '        _Testo += "" & "<br /> "
        '        _Testo += "" & "<br /> "
        '        _Testo += "La versione che Le viene messa a disposizione oggi è una demo e pertanto vi invitiamo a restituirci pareri e/o segnalazioni per migliorarne la qualità. "
        '        _Testo += "" & "<br /> "
        '        _Testo += "" & "<br /> "
        '        _Testo += "La versione definitiva sarà usufruibile da tutti gli iscritti CIPAG interessati all’utilizzo a partire dal 01/03/2011, mentre per voi delegati sarà aperta la possibilità di accesso, anche immediato, su precisa richiesta."
        '        _Testo += "" & "<br /> "
        '        _Testo += "" & "<br /> "
        '        _Testo += "L'indirizzo di accesso al sito è il seguente: http://SA.gromasistema.it " & "<br />"
        '        _Testo += "" & "<br /> "
        '        _Testo += "UserID: " & dr("UserID") & "<br />"
        '        _Testo += "Password: " & dr("Password") & "<br />"
        '        _Testo += " " & "<br />"
        '        _Testo += "Le ricordo che in ogni momento potrà cambiare la propria password cliccando sulla voce 'Gestione Password/Foto' del menù 'Configurazione'. " & "<br />"
        '        _Testo += " " & "<br />"
        '        _Testo += " " & "<br />"
        '        _Testo += "l'Amministratore Unico" & "<br />"
        '        _Testo += "Geom. Alessandro Benvegnù" & "<br />"
        '        _Testo += " " & "<br />"
        '        _Testo += " " & "<br />"
        '        _Testo += " " & "<br />"
        '        _Testo += " " & "<br />"



        '        Dim _Spedizione As Spedizione = New Spedizione(SAApplication.Oggetti.Comunicazioni.Spedizione.TipiInvio.Email, "Benvenuto in  SA", _Testo, _Destinatario, Nothing)
        '        _Messaggio.Spedizioni.Add(_Spedizione)
        '        MessaggioController.Aggiorna(dm, _Messaggio)

        '    Next

        '    dm.CommitTrans()
        'Catch gex As GretaEasyEccezione
        '    Throw gex
        'Catch ex As Exception
        '    dm.RollbackTrans()
        '    Throw New GretaEasyEccezione(ex.Message, GretaEasyEccezione.TipiErrore.GENERIC)
        'End Try

        System.IO.File.Delete("\\srv-fs\Scanner\cappelli\DOC.TIF")
    End Sub

    Private Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Dim dm As New SAApplication.DataManager

        'Dim idRisorsa As Integer = 379850
        'Dim r As Risorsa = RisorsaController.GetOggetto(idRisorsa)

        'My.Computer.FileSystem.WriteAllBytes("c:\temp\" & r.NomeFile, r.ByteData, False)

        'Try
        '    dm.BeginTrans()
        '    ' CityPostUtility.CreaStampeFatture(dm, 925783, SAApplication.Oggetti.Comunicazioni.Spedizione.TipiInvio.PostaPrioritariaCityPost, "01/05/2010")
        '    Response.Write(Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso")))).ToString("U"))
        '    dm.RollbackTrans()
        'Catch ex As Exception
        '    Response.Write(ex.Message)
        'Finally
        '    dm.Dispose()

        'End Try
        'Dim dt As DataTable = dm.GetDataTable("select  m.*,m1.Abi, m1.cab, m1.NumeroCC, M1.Cin from dbo.MezziPagamento m inner join greta_property.dbo.MezziPagamento m1 on m.IDMezzoPagamento=m1.IDMezzoPagamento where m.idtipobollettazione=2")
        'For Each dr As DataRow In dt.Rows
        '    Dim b As New Bancaria
        '    Dim obj As Object = b.CalcolaIBAN("IT", dr("Abi").ToString, dr("cab").ToString, dr("NumeroCC").ToString, dr("Cin").ToString)
        '    If Not String.IsNullOrEmpty(obj) Then
        '        dr("IBAN") = obj.ToString
        '    End If
        'Next
        'dm.UpdateDataTable(dt, "select * from MezziPagamento where 1=2")

        Dim dm As New DataManager
        Response.Write(dm.ExScalarSql("SELECT DATEADD(hh,-1,dbo.PT_getdate())"))

    End Sub

    Private Sub cmd_InviaPec_Click(sender As Object, e As System.EventArgs) Handles cmd_InviaPec.Click
        Dim contatore As Integer = 0
        Dim dm As New DataManager

        'Dim dt As DataTable = dm.GetDataTable("select * from Spedizioni where IDSpedizione in (713099)")
        Dim dt As DataTable = dm.GetDataTable("select * from Spedizioni where IDSpedizione in (711583,712947,710597,713290,711581,710691,711388,711389,711587,718214,713636,714181,714733,714774,712822,713079,713243,713233,712831,714186,714156,714301,714903,712736,714083,714759,714866,714306,713743,714923,713133,714751,714850,713219,713387,713165,713111,713380,713623,714053,714913,713281,713005,717971,714308,706851,713164,712857,713899,713631,713252,713166,714847,714771,712959,714769,713232,718169,718241,713726,714763,713246,713204,712889,714352,713936,706949,714045,712815,712829,713452,713051,713134,712789,712882,718218,718223,713223,713210,713656,713376,713733,714287,712946,713226,714146,713641,714020,706984,714014,714834,714189,712918,714938,713171,713247,713522,713741,710587,713513,713093,713510,718142,714065,714050,713934,714168,714933,712756,718170,718234,718111,717990,718084,710657,710508,710658,718225,718263,718201,718063,710500,710710,706952,717939,710491,712757,718061,710655,706913,706905,718072,710666,710603,718285,710494,710697,706832,706928,706835,706853,706927,710752,706961,706902,706982,706915,706871,706865,710767,710761,714315,706940,710774,706900,706892,706951,706916,706908,706837,706954,706921,706937,710595,710472,710534,710599,710667,710626,710760,710614,710562,710560,710513,710537,713396,713450,718126,710770,710504,710627,710544,710559,710547,710746,710493,710617,712940,710659,710592,710608,710668,713906,710675,714330,713292,713269,710745,710572,710490,712753,712805,712746,714343,710486,718002,713518,713312,712863,718302,714354,713384,713358,714323,713662,713217,713462,713100,713183,712793,714031,712890,713314,714028,712802,714135,713557,712853,713459,713086,714869,712800,713028,718098,712743,714318,713135,713368,714310,712759,714071,712868,712807,713668,713131,713666,712862,718303,717996,713045,713229,713448,714910,713176,712745,713738,718127,712714,712858,713026,713447,717981,712900,713445,713520,713273,713639,713366,713561,713913,712782,713295,714779,713023,712784,714854,714925,714142,718112,714947,712930,714914,713914,718176,718054,718244,718148,717970,718085,718055,718091,718259,718221,718058,718086,718007,718090,718047,717982,717935,718307,718076,718032,718217)")
        Try
            dm.BeginTrans()

            For Each dr As DataRow In dt.Rows
                Dim idspedizione As Integer = dr("idspedizione")
                Dim s As Spedizione = SpedizioneController.getOggetto(idspedizione)


                Dim inizio As Integer? = s.Oggetto.IndexOf("Iter: ") + 6
                Dim Fine As Integer? = s.Oggetto.IndexOf("/", inizio.Value)
                Dim iditer As String = s.Oggetto.Substring(inizio, Fine - inizio)
                inizio = Fine + 1
                Fine = s.Oggetto.IndexOf("(", inizio.Value)
                Dim idAzioneiter As String = s.Oggetto.Substring(inizio, Fine - inizio)

                'Dim _i As Oggetti.Supporto.Pratiche.IterLiquidativo = IterLiquidativoController.getOggetto(CInt(iditer))
                Dim _ai As Oggetti.Supporto.Pratiche.AzioneIterLiquidativo = AzioneIterLiquidativoController.getOggetto(CInt(idAzioneiter))
                Dim _i As Oggetti.Supporto.Pratiche.IterLiquidativo = IterLiquidativoController.getOggetto(_ai.IDIterLiquidativo)

                Dim _v As Veicolo = VeicoloController.GetVeicoloPratica(_ai.Veicolo.ID, _i.Pratica.ID)
                Dim _email As String = _v.Assicurazione.Persona.Contatti.Find(Function(f) f.TipoContatto.Codice.ToLower = "pec" AndAlso f.Predefinito).Valore

                Dim allegati As List(Of Risorsa) = SpedizioneController.GetAllegatiSpedizione(dm, idspedizione)
                s.Allegati = allegati
                Dim sClone As New Spedizione(dm, s.Oggetto, s.Testo, "", s.Denominazione, _email, s.Allegati)
                sClone.TipoInvio = Spedizione.TipiInvio.PEC
                sClone.IDMessaggio = s.IDMessaggio
                SpedizioneController.Aggiorna(dm, sClone)
                s.Letto = True
                SpedizioneController.Aggiorna(dm, s)
            Next

            dm.CommitTrans()

        Catch ex As Exception
            dm.RollbackTrans()
            Throw ex
        Finally
            dm.Dispose()
        End Try



        Response.Redirect("~/Ricerche/MancateConsegnePEC.aspx?" & Page.ClientQueryString)
        'Me.PopUp.Redirect = "~/blank.aspx?codfun=" & Codice
        'Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
        'If contatore = 0 Then
        '    Me.PopUp.Messaggio = "Nessuna PEC è stata selezionata per essere nuovamente spedita."
        'Else
        '    Me.PopUp.Messaggio = "Le PEC selezionate (" & contatore & ") sono state correttamente create e accodate per l'invio."
        'End If

        'Me.PopUp.Mostra()

    End Sub

End Class





