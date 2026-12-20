Imports System.Text
Imports SAServices.Entity.Model.Documenti
Imports SAServices.Entity.Model.Anagrafica

<TestClass()>
Public Class UnitTest1

    Private testContextInstance As TestContext

    '''<summary>
    '''Ottiene o imposta il contesto del test che fornisce
    '''le informazioni e le funzionalità per l'esecuzione del test corrente.
    '''</summary>
    Public Property TestContext() As TestContext
        Get
            Return testContextInstance
        End Get
        Set(ByVal value As TestContext)
            testContextInstance = value
        End Set
    End Property

#Region "Attributi di test aggiuntivi"
    '
    ' È possibile utilizzare i seguenti attributi aggiuntivi per la scrittura dei test:
    '
    ' Utilizzare ClassInitialize per eseguire il codice prima di eseguire il primo test della classe
    ' <ClassInitialize()> Public Shared Sub MyClassInitialize(ByVal testContext As TestContext)
    ' End Sub
    '
    ' Utilizzare ClassCleanup per eseguire il codice dopo l'esecuzione di tutti i test della classe
    ' <ClassCleanup()> Public Shared Sub MyClassCleanup()
    ' End Sub
    '
    ' Utilizzare TestInitialize per eseguire il codice prima di eseguire ciascun test
    ' <TestInitialize()> Public Sub MyTestInitialize()
    ' End Sub
    '
    ' Utilizzare TestCleanup per eseguire il codice dopo l'esecuzione di ciascun test
    ' <TestCleanup()> Public Sub MyTestCleanup()
    ' End Sub
    '
#End Region

    <TestMethod()>
    Public Sub InserisciPratica()

        Using proxy As New ServicePratica.ServicePraticaClient

            Dim Req As New ServicePratica.PraticaInsertRequest
            Dim Res As New ServicePratica.PraticaInsertResponse

            Dim Pra As New Pratica
            ' Pra.ID = 1
            'Pra.Protocollo = "12"
            Pra.NumeroPraticaACI = "22"
            'Lista Centri Logistici Operativi *~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~
            Dim ListaClo As New List(Of CentroLogisticoOperativo)

            Dim CLO1 As New CentroLogisticoOperativo
            CLO1.IdClo = 853
            CLO1.DataChiamata = Now
            CLO1.Principale = True

            Dim CLO2 As New CentroLogisticoOperativo
            CLO2.IdClo = 854
            CLO2.DataChiamata = Now
            CLO2.Principale = False

            ListaClo.Add(CLO1)
            ListaClo.Add(CLO2)

            Pra.ListaCLO = ListaClo
            '*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*


            'Localizzazione *~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~
            Pra.IdComune = 1
            '*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*


            'Tipo strada *~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*
            '   Se Strada normale
            Pra.IdTipoStrada = 3
            Pra.Indirizzo = "Via di Prova"

            '   Se Autostrada
            '       Pra.NomeAutostrada = "A24"
            '       Pra.KmAutostrada = "54"
            '       Pra.DirezioneAutostrada = "L'aquila"

            '   Se il comune ha le circoscrizioni
            '       Pra.IdCircoscrizione = 1
            '*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*


            'Corpo chiamante *~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*

            Pra.IDTipoChiamante = 3
            Pra.DenominazioneChiamante = "Pippo Pluto"
            Pra.TelefonoChiamante = "023698754"
            Pra.TesseraACIChiamante = "212121"
            '*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*


            'Lista Veicoli *~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*
            '   Se la pratica prevede veicoli
            Dim ListaVeicoli As New List(Of Veicolo)
            Dim Veicolo1 As New Veicolo
            Veicolo1.IdModello = 1
            Veicolo1.Targa = "12345"
            Veicolo1.IdAssicurazione = 2
            Dim Veicolo2 As New Veicolo
            Veicolo2.IdModello = 2
            Veicolo2.Targa = "54321"
            Veicolo2.IdAssicurazione = 1
            ListaVeicoli.Add(Veicolo1)
            ListaVeicoli.Add(Veicolo2)

            Pra.ListaVeicoli = ListaVeicoli
            '*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*


            Req.Pratica = Pra

            Res = proxy.PraticaInsert(Req)

            Assert.IsNotNull(Res.Pratica)



        End Using



    End Sub

    <TestMethod()>
    Public Sub InserisciPraticaRemota()

        Using proxy As New ServicePraticaRemota.ServicePraticaClient

            Dim Req As New ServicePraticaRemota.PraticaInsertRequest
            Dim Res As New ServicePraticaRemota.PraticaInsertResponse

            Dim Pra As New ServicePraticaRemota.Pratica

            'Lista Centri Logistici Operativi *~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~
            Dim ListaClo As New List(Of ServicePraticaRemota.CentroLogisticoOperativo)

            Dim CLO1 As New ServicePraticaRemota.CentroLogisticoOperativo
            CLO1.IdClo = 1
            CLO1.DataChiamata = Now
            CLO1.Principale = True

            Dim CLO2 As New ServicePraticaRemota.CentroLogisticoOperativo
            CLO2.IdClo = 2
            CLO2.DataChiamata = Now
            CLO2.Principale = False

            ListaClo.Add(CLO1)
            ListaClo.Add(CLO2)

            Pra.ListaCLO = ListaClo
            '*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*


            'Localizzazione *~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~
            Pra.IdComune = 1
            '*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*


            'Tipo strada *~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*
            '   Se Strada normale
            Pra.IdTipoStrada = 3
            Pra.Indirizzo = "Via di Prova, 5"

            '   Se Autostrada
            '       Pra.NomeAutostrada = "A24"
            '       Pra.KmAutostrada = "54"
            '       Pra.DirezioneAutostrada = "L'aquila"

            '   Se il comune ha le circoscrizioni
            '       Pra.IdCircoscrizione = 1
            '*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*


            'Corpo chiamante *~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*
            Pra.IdCorpoChiamante = 1
            '*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*


            'Lista Veicoli *~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*
            '   Se la pratica prevede veicoli
            Dim ListaVeicoli As New List(Of ServicePraticaRemota.Veicolo)
            Dim Veicolo1 As New ServicePraticaRemota.Veicolo
            Veicolo1.IdModello = 1
            Veicolo1.Targa = "12345"
            Veicolo1.IdAssicurazione = 2
            Dim Veicolo2 As New ServicePraticaRemota.Veicolo
            Veicolo2.IdModello = 2
            Veicolo2.Targa = "54321"
            Veicolo2.IdAssicurazione = 1
            ListaVeicoli.Add(Veicolo1)
            ListaVeicoli.Add(Veicolo2)

            Pra.ListaVeicoli = ListaVeicoli
            '*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*~*


            Req.Pratica = Pra

            Res = proxy.PraticaInsert(Req)
            Dim _Pra As ServicePraticaRemota.Pratica = Res.Pratica
            Assert.IsNotNull(Res.Pratica)



        End Using



    End Sub
    <TestMethod()>
    Public Sub GetPratica()

        Using proxy As New ServicePratica.ServicePraticaClient

            Dim Req As New ServicePratica.PraticaGetRequest
            Dim Res As New ServicePratica.PraticaGetResponse
            Req.IDPratica = 6
            Dim Pra As Pratica

            Res = proxy.PraticaGet(Req)
            Pra = Res.Pratica
            Assert.IsNotNull(Pra)

            'Dim _str As String = proxy.Prova("Prova")
            'Assert.IsNull(_str)

        End Using



    End Sub

End Class
