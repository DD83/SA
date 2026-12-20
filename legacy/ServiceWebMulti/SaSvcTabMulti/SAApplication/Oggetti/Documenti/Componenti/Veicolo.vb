Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Pratiche

Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class Veicolo
        Implements IOggetto, IDinamica, ICloneable


        Public Sub New()
            Me._Marca = New TipoGenerico(TipoGenerico.TipiGenerici.MarcaVeicolo)
            Me._Modello = New TipoGenerico(TipoGenerico.TipiGenerici.ModelloVeicolo)
            Me._Assicurazione = New Assicurazione
            Me._Divisione = New Assicurazione
            Me._CentroLiquidazione = New Fornitore()
            Me._Perito = New Fornitore()
            'Me._Liquidatore = New Fornitore()
            Me._Liquidatore = New Liquidatore()
            Me.TipoMezzo = New Tariffario(SAApplication.Oggetti.Documenti.Componenti.Tariffario.Tipologie.TipoMezzo)
            Me.TipoVeicolo = New TipoGenerico(TipoGenerico.TipiGenerici.TipoVeicolo)
            Me.SoccorsoVeicolo = New SoccorsoVeicolo()
        End Sub

#Region "Ereditati"
        Private _ListaTipologiaCampi As New List(Of Supporto.Campo)

        Public Sub GetOggetto(ByVal _dr As DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoPraticaVeicolo", "IDCollegamentoPraticaVeicolo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDModelloVeicolo", "IDModello")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDMarcaVeicolo", "IDMarca")
            DataUtility.PutCampoDBInProprieta(Me.Modello, _dr, "Modello", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.Modello, _dr, "IDModelloVeicolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Marca, _dr, "IDMarcaVeicolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Marca, _dr, "Marca", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDVeicolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Targa", "Targa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Telaio", "Telaio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAssicurazione", "IDAssicurazione")
            DataUtility.PutCampoDBInProprieta(Me.Assicurazione, _dr, "IDAssicurazione", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Divisione, _dr, "IDAssicurazioneDivisione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroPolizza", "NumeroPolizza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroSinistro", "NumeroSinistro")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPratica", "IDPratica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ResponsabileCivile", "ResponsabileCivile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "LetteraRicevuta", "LetteraRicevuta")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "LetteraScritta", "LetteraScritta")
            'DataUtility.PutCampoDBInProprieta(Me.Liquidatore, _dr, "IDFornitoreLiquidatore", "ID")
            'DataUtility.PutCampoDBInProprieta(Me.Perito, _dr, "IDFornitorePerito", "ID")
            DataUtility.PutCampoDBInProprieta(Me.CentroLiquidazione, _dr, "IDFornitoreCentroLiquidazione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFornitore", "IDFornitore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GPSAttivo", "GPSAttivo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroSerialeGPS", "NumeroSerialeGPS")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InParcheggio", "InParcheggio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Infragruppo", "Infragruppo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ConvenzionatoFAI", "ConvenzionatoFAI")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCheckFAI", "DataCheckFAI")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SIC", "SIC")
            DataUtility.PutCampoDBInProprieta(Me.TipoMezzo, _dr, "IDTipoMezzo", "IDTipoTariffario")
            DataUtility.PutCampoDBInProprieta(Me.TipoMezzo.TipoTariffario, _dr, "TipoMezzo", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MatricolaDotazione", "MatricolaDotazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CONSAP", "CONSAP")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "EscludiDaIter", "EscludiDaIter")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ResponsabilePresunto", "ResponsabilePresunto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PercentualeRC", "PercentualeRC")

            DataUtility.PutCampoDBInProprieta(Me.Liquidatore, _dr, "IDLiquidatore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MarcaTesto", "MarcaTesto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ModelloTesto", "ModelloTesto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AssicurazioneTesto", "AssicurazioneTesto")


            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataRicezioneLetteraControparte", "DataRicezioneLetteraControparte")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PercentualeResponsabilità", "PercentualeResponsabilità")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInvioLetteraRC", "DataInvioLetteraRC")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroSolleciti", "NumeroSolleciti")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataUltimoSollecito", "DataUltimoSollecito")


            DataUtility.PutCampoDBInProprieta(Me.TipoVeicolo, _dr, "IDTipoVeicolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoVeicolo, _dr, "TipoVeicolo", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "VeicoloInSosta", "InParcheggio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStatoIter", "IDStatoIter")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NoteEsclusioneDaIter", "NoteEsclusioneDaIter")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ForseCAI", "ForseCAI")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDBlackListTarga", "IDBlackListTarga")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "idAgCliente", "idAgCliente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CS_Sversamento", "CS_Sversamento")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CS_Trasparenza", "CS_Trasparenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CS_SoccorsoStradale", "CS_SoccorsoStradale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CS_Depannage", "CS_Depannage")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CS_Assistenza", "CS_Assistenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodCompagnia", "CodCompagnia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodCompagnia", "CodCompagnia")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceAgenzia", "CodiceAgenzia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AnnoEsercizio", "AnnoEsercizio")



        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDModelloVeicolo", "IDModello")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDMarcaVeicolo", "IDMarca")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Modello, _dr, "IDModelloVeicolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Marca, _dr, "IDMarcaVeicolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocPratica", "IDPratica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDVeicolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Targa", "Targa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Telaio", "Telaio")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Assicurazione, _dr, "IDAssicurazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Divisione, _dr, "IDAssicurazioneDivisione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAssicurazione", "IDAssicurazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroPolizza", "NumeroPolizza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroSinistro", "NumeroSinistro")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ResponsabileCivile", "ResponsabileCivile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "LetteraRicevuta", "LetteraRicevuta")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "LetteraScritta", "LetteraScritta")
            ' _dr = DataUtility.PutProprietaInCampoDB(Me.Liquidatore, _dr, "IDFornitoreLiquidatore", "ID")
            '_dr = DataUtility.PutProprietaInCampoDB(Me.Perito, _dr, "IDFornitorePerito", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.CentroLiquidazione, _dr, "IDFornitoreCentroLiquidazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFornitore", "IDFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GPSAttivo", "GPSAttivo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroSerialeGPS", "NumeroSerialeGPS")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InParcheggio", "InParcheggio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ConvenzionatoFAI", "ConvenzionatoFAI")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCheckFAI", "DataCheckFAI")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Infragruppo", "Infragruppo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SIC", "SIC")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoMezzo, _dr, "IDTipoMezzo", "IDTipoTariffario")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MatricolaDotazione", "MatricolaDotazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CONSAP", "CONSAP")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "EscludiDaIter", "EscludiDaIter")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ResponsabilePresunto", "ResponsabilePresunto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PercentualeRC", "PercentualeRC")

            _dr = DataUtility.PutProprietaInCampoDB(Me.Liquidatore, _dr, "IDLiquidatore", "ID")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataRicezioneLetteraControparte", "DataRicezioneLetteraControparte")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PercentualeResponsabilità", "PercentualeResponsabilità")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInvioLetteraRC", "DataInvioLetteraRC")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroSolleciti", "NumeroSolleciti")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataUltimoSollecito", "DataUltimoSollecito")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "VeicoloInSosta", "InParcheggio")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoVeicolo, _dr, "IDTipoVeicolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MarcaTesto", "MarcaTesto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ModelloTesto", "ModelloTesto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AssicurazioneTesto", "AssicurazioneTesto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStatoIter", "IDStatoIter")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NoteEsclusioneDaIter", "NoteEsclusioneDaIter")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ForseCAI", "ForseCAI")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "idAgCliente", "idAgCliente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CS_Sversamento", "CS_Sversamento")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CS_Trasparenza", "CS_Trasparenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CS_SoccorsoStradale", "CS_SoccorsoStradale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CS_Depannage", "CS_Depannage")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CS_Assistenza", "CS_Assistenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodCompagnia", "CodCompagnia")

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceAgenzia", "CodiceAgenzia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AnnoEsercizio", "AnnoEsercizio")


            Return _dr
        End Function

#End Region

#Region "Property"

        Private _Targa As String
        Private _Telaio As String
        Public Property SIC As Boolean?
        Public Property TipoMezzo As Tariffario
        Public Property MatricolaDotazione As String
        Public Property ConvenzionatoFAI() As Boolean?
        Public Property DataCheckFAI As Date?
        Public Property Infragruppo() As Boolean?
        Public Property InParcheggio() As Boolean?
        Public Property DataOperazione() As Date?
        Public Property NumeroSerialeGPS() As String
        Public Property GPSAttivo() As Boolean?
        Public Property IDFornitore() As Integer?
        Public Property Perito() As Fornitore
        '        Public Property Liquidatore() As Fornitore
        Public Property Liquidatore() As Liquidatore
        Public Property SoccorsoVeicolo As SoccorsoVeicolo
        Public Property CentroLiquidazione() As Fornitore
        Public Property ResponsabileCivile() As Boolean?
        Public Property LetteraRicevuta() As Boolean?
        Public Property LetteraScritta() As Boolean?
        Public Property NumeroSinistro() As String
        Public Property IDPratica() As Integer?
        Public Property IDMarca() As Integer?
        Public Property IDAssicurazione() As Integer?
        Public Property IDModello() As Integer?
        Public Property DataRicezioneLetteraControparte As Date?
        Public Property PercentualeResponsabilità As Decimal?
        Public Property DataInvioLetteraRC As Date?
        Public Property NumeroSolleciti As Integer?
        Public Property DataUltimoSollecito As Date?
        Public Property IDCollegamentoPraticaVeicolo As Integer
        Public Property CONSAP As Boolean?
        Public Property TipoVeicolo As TipoGenerico
        Public Property EscludiDaIter As Boolean?
        Public Property NoteEsclusioneDaIter As String
        Public Property ResponsabilePresunto As Boolean?
        Public Property PercentualeRC As Decimal?
        Public Property IDStatoIter As Integer?
        Public Property ForseCAI As Boolean?
        Public Property IDBlackListTarga As Integer?
        Public Property CodCompagnia As String

        Public Property MarcaTesto As String
        Public Property ModelloTesto As String
        Public Property AssicurazioneTesto As String

        Public Property Telaio() As String
            Get
                Return If(_Telaio IsNot Nothing, _Telaio.ToUpper.Trim.Replace(" ", ""), Nothing)
            End Get
            Set(ByVal Value As String)
                _Telaio = Value.ToUpper.Trim.Replace(" ", "")
            End Set
        End Property
        Public Property Targa() As String
            Get
                Return If(_Targa IsNot Nothing, _Targa.ToUpper.Replace(" ", ""), Nothing)
            End Get
            Set(ByVal Value As String)
                _Targa = Value.ToUpper.Trim.Replace(" ", "")
            End Set
        End Property
        Public Property NumeroPolizza() As String
        Public Property Assicurazione() As Assicurazione
        Public Property Divisione() As Assicurazione
        Public Property Marca() As TipoGenerico
        Public Property Modello() As TipoGenerico

        Public Property IdAgCliente As Long?
        Public Property CS_Sversamento As Boolean
        Public Property CS_Trasparenza As Boolean
        Public Property CS_SoccorsoStradale As Boolean
        Public Property CS_Depannage As Boolean
        Public Property CS_Assistenza As Boolean
        Public Property CodiceAgenzia As Integer?
        Public Property AnnoEsercizio As Integer?

        Public ReadOnly Property TargaConMezzo() As String
            Get
                Return Targa & " " & TipoMezzo.TipoTariffario.Nome
            End Get
        End Property
        Public ReadOnly Property MatricolaConMezzo() As String
            Get
                Return If(MatricolaDotazione Is Nothing, "", MatricolaDotazione) & " " & If(TipoMezzo.TipoTariffario.Nome Is Nothing, "", TipoMezzo.TipoTariffario.Nome)
            End Get
        End Property

        Public ReadOnly Property TargaConAssicurazione() As String
            Get

                Return Targa & " " & If(Me.Assicurazione IsNot Nothing AndAlso Me.Assicurazione.Persona IsNot Nothing, Me.Assicurazione.Persona.Denominazione, "")
            End Get
        End Property

        Public ReadOnly Property NumeroSinistroCompleto() As String
            Get

                Return Me.CodCompagnia & Me.CodiceAgenzia.ToString & Me.AnnoEsercizio.ToString & Me.NumeroSinistro
            End Get
        End Property

        Public ReadOnly Property NumeroSinistroCompletoConLabel() As String
            Get

                Return (Me.CodCompagnia & " " & Me.CodiceAgenzia.ToString & " " & Me.AnnoEsercizio.ToString & " " & Me.NumeroSinistro).ToString.Trim
            End Get
        End Property

        Public ReadOnly Property NominativoDivisione() As String
            Get

                Return If(Me.Divisione IsNot Nothing AndAlso Me.Divisione.Persona IsNot Nothing, Me.Divisione.Persona.Denominazione, "")
            End Get
        End Property

#End Region

        Public ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Me._ListaTipologiaCampi.Add(New Supporto.Campo("ID", "ID", "Intero", "SAControl.Controlli.GeTextBox", Nothing, False, False))
                Me._ListaTipologiaCampi.Add(New Supporto.Campo("Modello", "ModelloVeicolo", "Intero", "SAControl.Controlli.GeDropDownList", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Supporto.Campo("Marca", "IDMarcaVeicolo", "Intero", "SAControl.Controlli.GeDropDownList", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Supporto.Campo("Assicurazione", "IDAssicurazione", "Intero", "SAControl.Controlli.GeDropDownList", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Supporto.Campo("NumeroPolizza", "NumeroPolizza", "Nessuno", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Supporto.Campo("Targa", "Targa", "Nessuno", "SAControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Supporto.Campo("Telaio", "Telaio", "Nessuno", "SAControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Supporto.Campo("ConvenzionatoFAI", "ConvenzionatoFAI", "Nessuno", "SAControl.Controlli.GeCheckBox", Nothing, False, True))

                Return _ListaTipologiaCampi
            End Get
        End Property
        Public Property ID() As Integer? Implements IOggetto.ID
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
        Public Property IdUtente() As Integer? Implements IOggetto.IdUtente
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
        Public Property Sicurezza() As Supporto.Sicurezza Implements IOggetto.Sicurezza
        Public Property Stato() As String Implements IOggetto.Stato
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property

        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
        Public Property Descrizione() As String Implements IOggetto.Descrizione

        Public Function Clone() As Object Implements System.ICloneable.Clone
            Dim t As Type = Me.[GetType]()
            Dim newObject As Object = Activator.CreateInstance(t)
            DirectCast(newObject, Veicolo).Modello = Me.Modello
            DirectCast(newObject, Veicolo).Marca = Me.Marca
            DirectCast(newObject, Veicolo).Assicurazione = Me.Assicurazione
            DirectCast(newObject, Veicolo).Targa = Me.Targa
            Return newObject
        End Function
    End Class
End Namespace