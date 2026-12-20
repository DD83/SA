Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class TipoTariffario
        Inherits OggettoAnagrafica
        Private _Codice As String

        Public Property Codice() As String
            Get
                Return _Codice
            End Get
            Set(ByVal Value As String)
                _Codice = Value
            End Set
        End Property

        Private _Nome As String
        '        <UIHint("GretaEasyControl.AjaxControlli.GeAjaxTextBox")> _
        '<DisplayName("Tipo Tariffario")> _
        '<DefaultValue("")> _
        '<Category("Nessuno")> _
        Public Property Nome() As String
            Get
                Return _Nome
            End Get
            Set(ByVal Value As String)
                _Nome = Value
            End Set
        End Property

        Private _Numerico As Boolean?

        Public Property Numerico() As Boolean?
            Get
                Return _Numerico
            End Get
            Set(ByVal Value As Boolean?)
                _Numerico = Value
            End Set
        End Property

        Private _Percentuale As Boolean?

        Public Property Percentuale() As Boolean?
            Get
                Return _Percentuale
            End Get
            Set(ByVal Value As Boolean?)
                _Percentuale = Value
            End Set
        End Property

        Private _Pratica As Boolean?

        Public Property Pratica() As Boolean?
            Get
                Return _Pratica
            End Get
            Set(ByVal Value As Boolean?)
                _Pratica = Value
            End Set
        End Property

        Private _Proforma As Boolean?

        Public Property Proforma() As Boolean?
            Get
                Return _Proforma
            End Get
            Set(ByVal Value As Boolean?)
                _Proforma = Value
            End Set
        End Property

        Private _TipoIncidente As Boolean?

        Public Property TipoIncidente() As Boolean?
            Get
                Return _TipoIncidente
            End Get
            Set(ByVal Value As Boolean?)
                _TipoIncidente = Value
            End Set
        End Property

        Private _Fornitore As Boolean?

        Public Property Fornitore() As Boolean?
            Get
                Return _Fornitore
            End Get
            Set(ByVal Value As Boolean?)
                _Fornitore = Value
            End Set
        End Property

        Private _Visibile As Boolean?

        Public Property Visibile() As Boolean?
            Get
                Return _Visibile
            End Get
            Set(ByVal Value As Boolean?)
                _Visibile = Value
            End Set
        End Property

        Private _Ordine As Integer?

        Public Property Ordine() As Integer?
            Get
                Return _Ordine
            End Get
            Set(ByVal Value As Integer?)
                _Ordine = Value
            End Set
        End Property

        Private _IDTipoTariffaOraria As Integer?

        Public Property IDTipoTariffaOraria() As Integer?
            Get
                Return _IDTipoTariffaOraria
            End Get
            Set(ByVal Value As Integer?)
                _IDTipoTariffaOraria = Value
            End Set
        End Property


        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoTariffario", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Codice", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoTariffario", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Numerico", "Numerico")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Percentuale", "Percentuale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Pratica", "Pratica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Proforma", "Proforma")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoIncidente", "TipoIncidente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fornitore", "Fornitore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Visibile", "Visibile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Ordine", "Ordine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoTariffaOraria", "IDTipoTariffaOraria")
        End Sub


    End Class
End Namespace
