Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica

    Public Class Convenzione
        Inherits OggettoAnagrafica

#Region "Ereditati"
        Private _ListaTipologiaCampi As New List(Of Campo)
        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Me._ListaTipologiaCampi.Add(New Campo("ID", "ID", "Intero", "GretaEasyControl.Controlli.GeTextBox", Nothing, False, False))
                Me._ListaTipologiaCampi.Add(New Campo("Numero Convenzione", "NumeroConvenzione", "Nessuno", "GretaEasyControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Descrizione", "Descrizione", "Nessuno", "GretaEasyControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Decorrenza", "DataDecorrenza", "DataBreve", "GretaEasyControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Scadenza", "DataScadenza", "DataBreve", "GretaEasyControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Disdetta", "DataDisdetta", "DataBreve", "GretaEasyControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Rinnovabile", "Rinnovabile", "Boolean", "GretaEasyControl.Controlli.GeCheckBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Mesi Rinnovo", "MesiRinnovo", "Intero", "GretaEasyControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Mesi Preavviso Scadenza Convenzione", "MesiPreavvisoScadenzaConvenzione", "Intero", "GretaEasyControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Aliquota Applicata", "AliquotaApplicata", "Decimal", "GretaEasyControl.Controlli.GeTextBox", Nothing, True, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Firma Convenzione", "DataFirmaConvenzione", "DataBreve", "GretaEasyControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Firma Delega", "DataFirmaDelega", "DataBreve", "GretaEasyControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Data Scadenza Delega", "DataScadenzaDelega", "DataBreve", "GretaEasyControl.Controlli.GeTextBox", Nothing, False, True))
                Me._ListaTipologiaCampi.Add(New Campo("Note", "Note", "Nessuno", "GretaEasyControl.Controlli.GeTextBox", Nothing, False, True))
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDConvenzione", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroConvenzione", "NumeroConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Descrizione", "DescrizioneConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataDecorrenza", "DataDecorrenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadenza", "DataScadenza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataDisdetta", "DataDisdetta")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Rinnovabile", "Rinnovabile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MesiRinnovo", "MesiRinnovo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MesiPreavvisoScadenzaConvenzione", "MesiPreavvisoScadenzaConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AliquotaApplicata", "AliquotaApplicata")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataFirmaConvenzione", "DataFirmaConvenzione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataFirmaDelega", "DataFirmaDelega")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataScadenzaDelega", "DataScadenzaDelega")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Note", "Note")
        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDConvenzione", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroConvenzione", "NumeroConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Descrizione", "DescrizioneConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataDecorrenza", "DataDecorrenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataScadenza", "DataScadenza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataDisdetta", "DataDisdetta")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Rinnovabile", "Rinnovabile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MesiRinnovo", "MesiRinnovo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MesiPreavvisoScadenzaConvenzione", "MesiPreavvisoScadenzaConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AliquotaApplicata", "AliquotaApplicata")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataFirmaConvenzione", "DataFirmaConvenzione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataFirmaDelega", "DataFirmaDelega")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataScadenzaDelega", "DataScadenzaDelega")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Note", "Note")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataCancellazione", "DataCancellazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cancellato", "Cancellato")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteCancellazione", "IDUtenteCancellazione")
            Return _dr
        End Function

#End Region


#Region "Property"

        Private _NumeroConvenzione As String        Private _DescrizioneConvenzione As String        Private _DataDecorrenza As Date        Private _DataScadenza As Date        Private _DataDisdetta As Date?        Private _Rinnovabile As Boolean        Private _MesiRinnovo As Integer?        Private _MesiPreavvisoScadenzaConvenzione As Integer?        Private _AliquotaApplicata As Decimal        Private _DataFirmaConvenzione As Date?        Private _DataFirmaDelega As Date?        Private _DataScadenzaDelega As Date?        Private _Note As String
        <UIHint("GretaEasyControl.AjaxControlli.GeAjaxTextBox")> _
<DisplayName("Numero Convenzione")> _
<DefaultValue("")> _
<Category("Nessuno")> _
Public Property NumeroConvenzione() As String
            Get
                Return _NumeroConvenzione
            End Get
            Set(ByVal Value As String)
                _NumeroConvenzione = Value
            End Set
        End Property

        <UIHint("GretaEasyControl.AjaxControlli.GeAjaxTextBox")> _
<DisplayName("Descrizione Convenzione")> _
<DefaultValue("")> _
<Category("Nessuno")> _
Public Property DescrizioneConvenzione() As String
            Get
                Return _DescrizioneConvenzione
            End Get
            Set(ByVal Value As String)
                _DescrizioneConvenzione = Value
            End Set
        End Property
 
        Public Property DataDecorrenza() As Date
            Get
                Return _DataDecorrenza
            End Get
            Set(ByVal Value As Date)
                _DataDecorrenza = Value
            End Set
        End Property

        <UIHint("GretaEasyControl.AjaxControlli.GeAjaxTextBox")> _
<DisplayName("Data Scadenza")> _
<DefaultValue("")> _
<Category("Nessuno")> _
Public Property DataScadenza() As Date
            Get
                Return _DataScadenza
            End Get
            Set(ByVal Value As Date)
                _DataScadenza = Value
            End Set
        End Property


        Public Property DataDisdetta() As Date?
            Get
                Return _DataDisdetta
            End Get
            Set(ByVal Value As Date?)
                _DataDisdetta = Value
            End Set
        End Property


        Public Property Rinnovabile() As Boolean
            Get
                Return _Rinnovabile
            End Get
            Set(ByVal Value As Boolean)
                _Rinnovabile = Value
            End Set
        End Property


        Public Property MesiRinnovo() As Integer?
            Get
                Return _MesiRinnovo
            End Get
            Set(ByVal Value As Integer?)
                _MesiRinnovo = Value
            End Set
        End Property


        Public Property MesiPreavvisoScadenzaConvenzione() As Integer?
            Get
                Return _MesiPreavvisoScadenzaConvenzione
            End Get
            Set(ByVal Value As Integer?)
                _MesiPreavvisoScadenzaConvenzione = Value
            End Set
        End Property


        Public Property AliquotaApplicata() As Decimal
            Get
                Return _AliquotaApplicata
            End Get
            Set(ByVal Value As Decimal)
                _AliquotaApplicata = Value
            End Set
        End Property


        Public Property DataFirmaConvenzione() As Date?
            Get
                Return _DataFirmaConvenzione
            End Get
            Set(ByVal Value As Date?)
                _DataFirmaConvenzione = Value
            End Set
        End Property


        Public Property DataFirmaDelega() As Date?
            Get
                Return _DataFirmaDelega
            End Get
            Set(ByVal Value As Date?)
                _DataFirmaDelega = Value
            End Set
        End Property


        Public Property DataScadenzaDelega() As Date?
            Get
                Return _DataScadenzaDelega
            End Get
            Set(ByVal Value As Date?)
                _DataScadenzaDelega = Value
            End Set
        End Property


        Public Property Note() As String
            Get
                Return _Note
            End Get
            Set(ByVal Value As String)
                _Note = Value
            End Set
        End Property





#End Region    End Class
End Namespace
