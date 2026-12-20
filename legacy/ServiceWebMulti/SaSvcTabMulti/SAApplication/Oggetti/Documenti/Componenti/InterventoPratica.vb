Imports SAApplication.Oggetti.Supporto.Anagrafica
Namespace Oggetti.Documenti.Componenti
    <Serializable()> _
    Public Class InterventoPratica
        Implements IOggetto, IDinamica, ICloneable


        Public Sub New()
            MyBase.New()
            Me.Zona = New Zona
            Me.Dotazione = New Dotazione
            Me.Fornitore = New Fornitore
            Me.Principale = False
            Me.Penna = New PennaFornitore
            Me.RifiutiNonPericolosi = New List(Of Rifiuto)
            Me.RifiutiPericolosi = New List(Of Rifiuto)
            Me.Materiali = New List(Of Materiale)
            Me.Mezzo = New Veicolo
            Me.DotazioniUsate = New List(Of Dotazione)
            Me.TipoTariffarioCS = New TipoTariffario

        End Sub
     
        Public Property Penna As PennaFornitore
        Public Property Mezzo As Veicolo
        Public Property IDDatiDocInfrazione As Integer?

        Public Property Longitudine() As Double?
        Public Property Latitudine() As Double?
        Public Property LongitudineTermine() As Double?
        Public Property LatitudineTermine() As Double?
        Public Property RifiutiNonPericolosi() As List(Of Rifiuto)
        Public Property RifiutiPericolosi() As List(Of Rifiuto)
        Public Property Materiali() As List(Of Materiale)
        Public Property Principale() As Boolean?
        Public Property DataTermineLavoriOperatoriAggiuntivi() As Date?
        Public Property DataArrivoOperatoriAggiuntivi() As Date?
        Public Property DataOperazione() As Date?
        Public Property Tariffari() As List(Of Tariffario)
        Public Property DataChiamata() As Date?
        Public Property DataTermineLavori() As Date?
        Public Property DataArrivo() As Date?
        Public Property DotazioniUsate() As List(Of Dotazione)
        Public Property Dotazione() As Dotazione
        Public Property Zona() As Zona
        Public Property IDPratica() As Integer?
        Public Property IDFornitore() As Integer?
        Public Property Fornitore() As Fornitore
        Public Property CompilatoreModulo As String
        Public Property TipoTariffarioCS As TipoTariffario

     
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property

        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
        Public Property Descrizione() As String Implements IOggetto.Descrizione
        Public Property ID() As Integer? Implements IOggetto.ID
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
        Public Property IdUtente() As Integer? Implements IOggetto.IdUtente
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
        Public Property Sicurezza() As Supporto.Sicurezza Implements IOggetto.Sicurezza
        Public Property Stato() As String Implements IOggetto.Stato


        Public ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Supporto.Campo) Implements IDinamica.ListaTipologiaCampi
            Get
                Return Nothing
            End Get
        End Property

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDCollegamentoPraticaFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Principale", "Principale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDFornitore", "IDFornitore")
            DataUtility.PutCampoDBInProprieta(Me.Fornitore, _dr, "IDFornitore", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocPratica", "IDPratica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataChiamata", "DataChiamata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataArrivo", "DataArrivo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataTermineLavori", "DataTermineLavori")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataArrivoOperatoriAggiuntivi", "DataArrivoOperatoriAggiuntivi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataTermineLavoriOperatoriAggiuntivi", "DataTermineLavoriOperatoriAggiuntivi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "IDProvincia", "IDProvincia")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "Provincia", "Provincia")
            DataUtility.PutCampoDBInProprieta(Me.Zona, _dr, "IDRegione", "IDRegione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CoordinataX", "Latitudine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CoordinataY", "Longitudine")
            DataUtility.PutCampoDBInProprieta(Me.Penna, _dr, "IDPenna", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Mezzo, _dr, "IDMezzo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDatiDocInfrazione", "IDDatiDocInfrazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "LongitudineTermine", "LongitudineTermine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "LatitudineTermine", "LatitudineTermine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CompilatoreModulo", "CompilatoreModulo")
            DataUtility.PutCampoDBInProprieta(Me.TipoTariffarioCS, _dr, "IDTipoTariffarioCS", "ID")

        End Sub

       

        Public Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDCollegamentoPraticaFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Fornitore, _dr, "IDFornitore", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDFornitore", "IDFornitore")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDatiDocPratica", "IDPratica")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Zona, _dr, "IDProvincia", "IDProvincia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataChiamata", "DataChiamata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataArrivo", "DataArrivo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataTermineLavori", "DataTermineLavori")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataArrivoOperatoriAggiuntivi", "DataArrivoOperatoriAggiuntivi")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataTermineLavoriOperatoriAggiuntivi", "DataTermineLavoriOperatoriAggiuntivi")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Principale", "Principale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CoordinataX", "Latitudine")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CoordinataY", "Longitudine")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Penna, _dr, "IDPenna", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Mezzo, _dr, "IDMezzo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "LongitudineTermine", "LongitudineTermine")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "LatitudineTermine", "LatitudineTermine")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CompilatoreModulo", "CompilatoreModulo")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoTariffarioCS, _dr, "IDTipoTariffarioCS", "ID")

            Return _dr
        End Function

        
        Public Function Clone() As Object Implements System.ICloneable.Clone
            Dim t As Type = Me.[GetType]()
            Dim newObject As Object = Activator.CreateInstance(t)
            DirectCast(newObject, InterventoPratica).Fornitore = Me.Fornitore
            DirectCast(newObject, InterventoPratica).Zona = Me.Zona
            DirectCast(newObject, InterventoPratica).DataArrivo = Me.DataArrivo
            DirectCast(newObject, InterventoPratica).DataChiamata = Me.DataChiamata
            DirectCast(newObject, InterventoPratica).DataTermineLavori = Me.DataTermineLavori
            DirectCast(newObject, InterventoPratica).Mezzo = Me.Mezzo
            Return newObject
        End Function
    End Class
End Namespace
