Imports System.Reflection
Imports System.Collections
Imports System.ComponentModel
Namespace Oggetti.Supporto
    <Serializable()> _
    Public Class Indirizzo
        Implements ICloneable, IOggetto


#Region "Proprietà"
        Private _Indirizzo As String
        Private _Civico As String
        Private _Cap As String
        Private _Comune As String
        Private _CapComune As String
        Private _Provincia As String
        Private _SiglaProvincia As String
        Private _IDComune As Integer?
        Private _IDProvincia As Integer?
        Private _CodiceBelfiore As String
        Private _IDRegione As Integer?
        Private _Regione As String

        Public Property Regione() As String
        	Get
        		Return _Regione
        	End Get
        	Set(ByVal Value As String)
        		_Regione = Value
        	End Set
        End Property

        Public Property IDRegione() As Integer?
        	Get
        		Return _IDRegione
        	End Get
        	Set(ByVal Value As Integer?)
        		_IDRegione = Value
        	End Set
        End Property


        Public Property Indirizzo() As String
            Get
                Return (Me._Indirizzo)
            End Get
            Set(ByVal Value As String)
                Me._Indirizzo = Value
            End Set
        End Property

        Public Property Civico() As String
            Get
                Return (Me._Civico)
            End Get
            Set(ByVal Value As String)
                Me._Civico = Value
            End Set
        End Property

        Public Property Cap() As String
            Get
                Return (Me._Cap)
            End Get
            Set(ByVal Value As String)
                Me._Cap = Value
            End Set
        End Property

        Public Property Comune() As String
            Get
                Return (Me._Comune)
            End Get
            Set(ByVal Value As String)
                Me._Comune = Value
            End Set
        End Property

        Public Property CapComune() As String
            Get
                Return (Me._CapComune)
            End Get
            Set(ByVal Value As String)
                Me._CapComune = Value
            End Set
        End Property

        Public Property Provincia() As String
            Get
                Return (Me._Provincia)
            End Get
            Set(ByVal Value As String)
                Me._Provincia = Value
            End Set
        End Property
        Public Property SiglaProvincia() As String
            Get
                Return (Me._SiglaProvincia)
            End Get
            Set(ByVal Value As String)
                Me._SiglaProvincia = Value
            End Set
        End Property

        Public Property IDComune() As Integer?
            Get
                Return (Me._IDComune)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDComune = Value
            End Set
        End Property

        Public Property IDProvincia() As Integer?
            Get
                Return (Me._IDProvincia)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDProvincia = Value
            End Set
        End Property

        Public Property CodiceBelfiore() As String
            Get
                Return (Me._CodiceBelfiore)
            End Get
            Set(ByVal Value As String)
                Me._CodiceBelfiore = Value
            End Set
        End Property

        Public ReadOnly Property TestualePostaleHTML() As String
            Get
                Return Testuale(TipoRappresentazione.Postale, True)
            End Get
        End Property

        'Public ReadOnly Property Testuale() As String
        '    Get
        '        Dim risultato As New System.Text.StringBuilder
        '        With risultato
        '            .Append(Me.Indirizzo)
        '            If Not String.IsNullOrEmpty(Me.Civico) Then .Append(", " & Me.Civico)
        '            .Append(vbCrLf)
        '            .Append(Me.Cap & " ")
        '            .Append(Me.Comune)
        '            If Not String.IsNullOrEmpty(Me.SiglaProvincia) Then .Append(" (" & Me.SiglaProvincia & ")")
        '        End With
        '        Return risultato.ToString

        '    End Get
        'End Property

        Public ReadOnly Property Testuale(ByVal _Tipo As TipoRappresentazione, ByVal Html As Boolean) As String
            Get
                Dim Risultato As New System.Text.StringBuilder
                Dim PrimaRiga As New System.Text.StringBuilder
                Dim SecondaRiga As New System.Text.StringBuilder

                PrimaRiga.AppendLine(Me.Indirizzo)
                If Not String.IsNullOrEmpty(Me.Civico) Then PrimaRiga.Append(", " & Me.Civico)

                SecondaRiga.Append(Me.Cap & " " & Me.Comune)
                If Not String.IsNullOrEmpty(Me.SiglaProvincia) Then SecondaRiga.Append(" (" & Me.SiglaProvincia & ")")


                Select Case _Tipo
                    Case TipoRappresentazione.InLinea
                        Risultato.Append(PrimaRiga)
                        Risultato.Append(Space(1))
                        Risultato.Append(SecondaRiga)
                    Case TipoRappresentazione.Postale
                        Risultato.Append(PrimaRiga)
                        Risultato.Append(vbCrLf)
                        Risultato.Append(SecondaRiga)
                End Select

                If Html Then
                    Return System.Web.HttpUtility.HtmlEncode(Risultato.ToString)
                Else
                    Return Risultato.ToString
                End If
            End Get
        End Property

        Public ReadOnly Property Testuale() As String
            Get
                Return Testuale(TipoRappresentazione.InLinea, False)
            End Get
        End Property

#End Region
        Public Enum TipoRappresentazione
            Postale
            'PostaleHtml
            InLinea
            'InLineaHtml
        End Enum

#Region "Interfaccia IOggetto"
        Private _ID As Integer?
        Private _IDStato As Integer?
        Private _Stato As String
        Private _Sicurezza As Sicurezza
        Private _DataCreazione As Date?
        Private _DataCancellazione As Date?
        Private _IDUtenteCancellazione As Integer?
        Private _Descrizione As String
        Private _DM As DataManager
        Private _IDUtente As Integer?
        Private _IdUtenteCreazione As Integer?
        Public Property Latitudine As Double?
        Public Property Longitudine As Double?
        Public Property IDUtente() As Integer? Implements IOggetto.IdUtente
            Get
                Return (Me._IDUtente)
            End Get
            Set(ByVal Value As Integer?)
                Me._IDUtente = Value
            End Set
        End Property
        Public Property IdUtenteCreazione() As Integer? Implements IOggetto.IdUtenteCreazione
            Get
                Return Me._IdUtenteCreazione
            End Get
            Set(ByVal value As Integer?)
                Me._IdUtenteCreazione = value
            End Set
        End Property
        Public Property Sicurezza() As Sicurezza Implements IOggetto.Sicurezza
            Get
                Return (Me._Sicurezza)
            End Get
            Set(ByVal Value As Sicurezza)
                Me._Sicurezza = Value
            End Set
        End Property

        Public Sub GetOggetto(ByVal _dr As System.Data.DataRow) Implements IOggetto.GetOggetto
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Indirizzo", "Indirizzo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDIndirizzo", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Civico", "Civico")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Cap", "Cap")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdProvincia", "IdProvincia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdRegione", "IdRegione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Regione", "Regione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdComune", "idComune")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Comune", "Comune")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SiglaProvincia", "SiglaProvincia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Provincia", "Provincia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeProvincia", "Provincia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceBelfiore", "CodiceBelfiore")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Latitudine", "Latitudine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Longitudine", "Longitudine")
        End Sub

        Public Function PutOggetto(ByVal _dr As DataRow) As DataRow Implements IOggetto.PutOggetto
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Indirizzo", "Indirizzo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDIndirizzo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Civico", "Civico")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cap", "Cap")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdComune", "idComune")
            Return _dr
        End Function
        Public ReadOnly Property Cancellato() As Boolean? Implements IOggetto.Cancellato
            Get
                Return IsDate(Me._DataCancellazione) AndAlso Me._DataCancellazione.HasValue AndAlso Me._DataCancellazione <> Date.MinValue
            End Get
        End Property
        Public Property DataCancellazione() As Date? Implements IOggetto.DataCancellazione
            Get
                Return _DataCancellazione
            End Get
            Set(ByVal value As Date?)
                _DataCancellazione = value
            End Set
        End Property
        Public Property DataCreazione() As Date? Implements IOggetto.DataCreazione
            Get
                Return _DataCreazione
            End Get
            Set(ByVal value As Date?)
                _DataCreazione = value
            End Set
        End Property
        Public Property Descrizione() As String Implements IOggetto.Descrizione
            Get
                Return _Descrizione
            End Get
            Set(ByVal value As String)
                _Descrizione = value
            End Set
        End Property
        Public Property ID() As Integer? Implements IOggetto.ID
            Get
                Return _ID
            End Get
            Set(ByVal value As Integer?)
                _ID = value
            End Set
        End Property
        Public Property IdStato() As Integer? Implements IOggetto.IdStato
            Get
                Return Nothing
            End Get
            Set(ByVal value As Integer?)

            End Set
        End Property
        Public Property IdUtenteCancellazione() As Integer? Implements IOggetto.IdUtenteCancellazione
            Get
                Return _IDUtenteCancellazione
            End Get
            Set(ByVal value As Integer?)
                _IDUtenteCancellazione = value
            End Set
        End Property
        Public Property Stato() As String Implements IOggetto.Stato
            Get
                Return Nothing
            End Get
            Set(ByVal value As String)

            End Set
        End Property

#End Region

#Region "Interfaccia ICloneable"
        Public Function Clone() As Object Implements System.ICloneable.Clone
            Dim t As Type = Me.[GetType]()
            Dim newObject As Indirizzo = DirectCast(Activator.CreateInstance(t), Indirizzo)
            newObject.Cap = Me.Cap
            newObject.CapComune = Me.CapComune
            newObject.Civico = Me.Civico
            newObject.CodiceBelfiore = Me.CodiceBelfiore
            newObject.Comune = Me.Comune
            newObject.IDComune = Me.IDComune
            newObject.IDProvincia = Me.IDProvincia
            newObject.Indirizzo = Me.Indirizzo
            newObject.Provincia = Me.Provincia
            Return newObject
        End Function
#End Region

    End Class

End Namespace