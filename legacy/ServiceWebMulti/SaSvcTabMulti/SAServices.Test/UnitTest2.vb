Imports System.Text
Imports SAServices.Entity.Model.Documenti
Imports SAServices.Entity.Model.ComponentiDocumenti
Imports SAServices.Entity.Model.Anagrafica

<TestClass()>
Public Class UnitTest2

    <TestMethod()>
    Public Sub TestMethod1()
    End Sub
    <TestMethod()>
    Public Sub InserisciTrasparenza()

        Using proxy As New ServiceDocumentoTrasparenza.ServiceTrasparenzaClient

            Dim Req As New ServiceDocumentoTrasparenza.TrasparenzaInsertRequest
            Dim Res As New ServiceDocumentoTrasparenza.TrasparenzaInsertResponse
            Req.AuthorizationToken = TestAuthorization.GetAuthorizationToken()

            Dim Pra As New Trasparenza
            ' Pra.ID = 1
            'Pra.Protocollo = "12"
            Pra.AccelerazioneMassima = 2.33
            Pra.IDUtenteChiamante = 7512
            Pra.DataIncidente = Now
            Pra.ComuneIncidente = "ROMA"
            Pra.DenominazioneChiamante = "Pippo"
            Pra.TipoStrada = "CC"
            Pra.TipoChiamante = "Scatola Nera"
            Pra.IndirizzoIncidente = "Via Vestricio Spurinna 105"
            Pra.Latitudine = 12.25684
            Pra.Longitudine = 42.569844

            'Lista Veicoli *~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*
            '   Se la Trasparenza prevede veicoli
            Dim ListaVeicoli As New List(Of VeicoloTrasparenza)
            Dim Veicolo1Tr As New VeicoloTrasparenza
            Dim Veicolo1 As New Veicolo
            Veicolo1.IdModello = 1
            Veicolo1.Targa = "12345"
            Veicolo1.IdAssicurazione = 2
            Veicolo1Tr.Veicolo = Veicolo1
            Dim Veicolo2Tr As New VeicoloTrasparenza
            Dim Veicolo2 As New Veicolo
            Veicolo2.IdModello = 2
            Veicolo2.Targa = "54321"
            Veicolo2.IdAssicurazione = 1
            Veicolo2Tr.Veicolo = Veicolo2
            ListaVeicoli.Add(Veicolo1Tr)
            ListaVeicoli.Add(Veicolo2Tr)

            Pra.ListaVeicoliTrasparenza = ListaVeicoli
            '*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*


            Req.Trasparenza = Pra

            Res = proxy.TrasparenzaInsert(Req)

            Assert.IsNotNull(Res.Trasparenza)



        End Using



    End Sub

    <TestMethod()>
    Public Sub UpdateTrasparenza()

        Using proxy As New ServiceDocumentoTrasparenza.ServiceTrasparenzaClient

            Dim Req As New ServiceDocumentoTrasparenza.TrasparenzaGetRequest
            Dim Res As New ServiceDocumentoTrasparenza.TrasparenzaGetResponse
            Req.AuthorizationToken = TestAuthorization.GetAuthorizationToken()
            Req.Protocollo = "7970"
            Res = proxy.TrasparenzaGet(Req)
            Dim Pra As Trasparenza = Res.Trasparenza
            ' Pra.ID = 1
            'Pra.Protocollo = "12"
            Pra.AccelerazioneMassima = 2.33
            Pra.IDUtenteChiamante = 7512
            Pra.DataIncidente = Now
            Pra.ComuneIncidente = "ROMA"
            Pra.DenominazioneChiamante = "Pippo4"
            Pra.TipoStrada = "CC"
            Pra.TipoChiamante = "Scatola Nera"
            Pra.IndirizzoIncidente = "Via Vestricio Spurinna 106"
            Pra.Latitudine = 12.25684
            Pra.Longitudine = 42.569844

            Dim Req1 As New ServiceDocumentoTrasparenza.TrasparenzaUpdateRequest
            Dim Res1 As New ServiceDocumentoTrasparenza.TrasparenzaUpdateResponse
            Req1.AuthorizationToken = Req.AuthorizationToken
            Req1.Trasparenza = Pra

            Res1 = proxy.TrasparenzaUpdate(Req1)

            Assert.IsNotNull(Res1.IsSuccess)



        End Using



    End Sub




End Class
