Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports System.Linq
Imports SAApplication.Oggetti.Documenti.Componenti

Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class Assicurazione
        Inherits OggettoAnagrafica

        Private _ListaTipologiaCampi As New List(Of Campo)



        Public Sub New()
            Me.Persona = New Persona
            Me.TipoAssicurazione = New TipoGenerico(TipoGenerico.TipiGenerici.Assicurazione)
            Me.CentriLiquidazioni = New List(Of Fornitore)
            Me.Liquidatori = New List(Of Fornitore)
            Me.ZoneConsap = New List(Of ZonaConsap)
            Me.UtentiSoft = New List(Of UtenteSoft)
            Me.Allegati = New List(Of Risorsa)
            Me.SediAssicurazioni = New List(Of SedeAssicurazione)

            'Me.Tariffari = New List(Of Tariffario)
        End Sub

#Region "Ereditati"

        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Me._ListaTipologiaCampi.Add(New Campo("ID", "ID", "Intero", "GretaEasyControl.Controlli.GeTextBox", Nothing, False, False))
                Me._ListaTipologiaCampi.Add(New Campo("Utente", "IDUtente", "Intero", "GretaEasyControl.Controlli.GeDropDownList", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Note", "Note", "Nessuno", "GretaEasyControl.Controlli.GeTextBox", Nothing, True, True))
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)

            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDAssicurazione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InvioMailTrasparenza", "InvioMailTrasparenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "EmailTrasparenza", "EmailTrasparenza")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "IDUtente", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Persona, _dr, "Assicurazione", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me.TipoAssicurazione, _dr, "IDTipoAssicurazione", "ID")
            DataUtility.PutCampoDBInProprieta(Me.TipoAssicurazione, _dr, "TipoAssicurazione", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me.TipoAssicurazione, _dr, "codice", "codice")

            DataUtility.PutCampoDBInProprieta(Me, _dr, "Note", "Note")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataCancellazione", "DataCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Email", "Email")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Telefono", "Telefono")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fax", "Fax")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Cellulare", "Cellulare")
            DataUtility.PutCampoDBInProprieta(Me.GruppoAssicurativo, _dr, "IDAssicurazionePadre", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTariffario", "IDTariffario")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "EmailResocontiTrasparenza", "EmailResocontiTrasparenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GestioneSoft", "GestioneSoft")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceAnia", "CodiceAnia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInizioSoft", "DataInizioSoft")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "GestioneSoftInTest", "GestioneSoftInTest")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodCompagnie", "CodCompagnie")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteIter", "IDUtenteIter")




        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDAssicurazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InvioMailTrasparenza", "InvioMailTrasparenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "EmailTrasparenza", "EmailTrasparenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Persona, _dr, "IDUtente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.TipoAssicurazione, _dr, "IDTipoAssicurazione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.GruppoAssicurativo, _dr, "IDAssicurazionePadre", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Note", "Note")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Email", "Email")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Telefono", "Telefono")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fax", "Fax")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cellulare", "Cellulare")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTariffario", "IDTariffario")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "EmailResocontiTrasparenza", "EmailResocontiTrasparenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GestioneSoft", "GestioneSoft")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceAnia", "CodiceAnia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInizioSoft", "DataInizioSoft")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "GestioneSoftInTest", "GestioneSoftInTest")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodCompagnie", "CodCompagnie")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteIter", "IDUtenteIter")

            Return _dr
        End Function
#End Region

#Region "Property"

        Public Property InvioMailTrasparenza As Boolean?
        Public Property EmailTrasparenza As String
        Public Property EmailResocontiTrasparenza As String
        Public Property IDTariffario As Integer?
        Public Property Tariffari As New List(Of Tariffario)
        Public Property SediAssicurazioni As New List(Of SedeAssicurazione)
        Public Property CodiceAnia As Integer?
        Public Property DataInizioSoft As Date?
        Public Property GestioneSoftInTest As Boolean?
        Public Property Allegati As List(Of Risorsa)
        Public Property Liquidatori As List(Of Fornitore)
        Public Property ZoneConsap As List(Of ZonaConsap)
        Public Property GestioneSoft As Boolean?
        Public Property UtentiSoft As List(Of UtenteSoft)
        Public Property CentriLiquidazioni As List(Of Fornitore)
        Public Property GruppoAssicurativo As Assicurazione
        Public Property TipoAssicurazione As TipoGenerico
        Public Property Email As String
        Public Property Telefono As String
        Public Property Fax As String
        Public Property Cellulare As String
        Public Property Persona As Persona
        Public Property Note As String
        Public Property CodCompagnie As String
        Public Property IDUtenteIter As Integer?


        Public ReadOnly Property ListaCodCompagnie As List(Of String)
            Get
                Dim l As New List(Of String) From {String.Empty}
                
                If Me.CodCompagnie IsNot Nothing Then
                    For Each s As String In Me.CodCompagnie.ToString.Split(";c")
                        l.Add(s.PadLeft(3, "0"))
                    Next
                End If
                Return l
            End Get
        End Property
#End Region


    End Class
End Namespace
