Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Namespace Oggetti.Supporto.Anagrafica


    <Serializable()> _
    Public Class Persona
        Inherits OggettoAnagrafica
#Region "Costruttori"
        Public Sub New()
            Me.IndirizzoRecapito = New Indirizzo
            Me.IndirizzoResidenza = New Indirizzo
            Me._Titolo = New TipoGenerico(TipoGenerico.TipiGenerici.TitoloPersona)
            Me.TipoPersona = Tipo.Fisica
            Me.SpecificaIndirizzoRecapito = False
            Me.Risorsa = New Risorsa
            Me.Contatti = New List(Of Contatto)
        End Sub
#End Region

#Region "Proprietà"

        Public Property ProvinciaNascitaSigla() As String
        Public Property Risorsa() As Risorsa
        Public Property IDRappresentanteLegale() As Integer?
       
        Public Property ComuneNascita() As String
        Public Property Cognome() As String
        Public Property Nome() As String
        Public Property Sesso() As String
        Public Property DataNascita() As Date?
        Public Property IdComuneNascita() As Integer?
        Public Property IdProvinciaNascita() As Integer?
        Public Property ProvinciaNascita() As String
        Public Property TipoPersona() As Tipo
        Public Property RappresentanteLegale() As Persona
        Public Property Titolo() As TipoGenerico
        Public Property Contatti() As List(Of Contatto)
        Public Property IndirizzoRecapito() As Indirizzo
        Public Property SpecificaIndirizzoRecapito() As Boolean?
        Public Property IndirizzoResidenza() As Indirizzo
        Public Property CodiceFiscale() As String
        Public Property PartitaIva() As String
        Public Property IDDominio() As Integer?
           
        'Public ReadOnly Property ByteFoto() As Byte()
        '    Get
        '        Dim r As Utility.Risorse.Risorsa = Utility.Risorse.GetRisorsa(Me.IDUtente, "FotografiaUtente", "", "")
        '        Return r.ByteData
        '    End Get
        'End Property
        'Public ReadOnly Property Foto() As System.Drawing.Image

        '    Get
        '        Dim risultato As System.Drawing.Image = Nothing
        '        Try
        '            risultato = Utility.Immagini.ConverteArrayDiByteInImmagine(Me.ByteFoto)
        '        Catch ex As Exception
        '            risultato = System.Drawing.Image.FromFile(Utility.Varie.GetPathFisicoApplicazione())
        '        End Try
        '        Return risultato
        '    End Get
        'End Property


        Public ReadOnly Property FaxPredefinito() As String
            Get
                Return GetListaPerTipoContatto("Fax", True)
            End Get
        End Property
        Public ReadOnly Property CellularePredefinito() As String
            Get
                Return GetListaPerTipoContatto("Cel", True)
            End Get
        End Property
        Public ReadOnly Property PecPredefinita() As String
            Get
                Return GetListaPerTipoContatto("PEC", True)
            End Get
        End Property
        Public ReadOnly Property TelefonoPredefinito() As String
            Get
                Return GetListaPerTipoContatto("Tel", True)
            End Get
        End Property
        Public ReadOnly Property EmailPredefinita() As String
            Get
                Return GetListaPerTipoContatto("Email", True)
            End Get
        End Property
        Public ReadOnly Property WebPredefinito() As String
            Get
                Return GetListaPerTipoContatto("Web", True)
            End Get
        End Property
        Public ReadOnly Property ListaTelefoni() As String
            Get
                Return GetListaPerTipoContatto("Tel", False)
            End Get
        End Property
        Public ReadOnly Property ListaEmail() As String
            Get
                Return GetListaPerTipoContatto("Email", False)
            End Get
        End Property
        Public ReadOnly Property ListaCellulari() As String
            Get
                Return GetListaPerTipoContatto("Cel", False)
            End Get
        End Property
        Public ReadOnly Property ListaFax() As String
            Get
                Return GetListaPerTipoContatto("Fax", False)
            End Get
        End Property
        Public ReadOnly Property Denominazione() As String
            Get
                If Me._Nome <> "" Then
                    Return Me._Cognome & " " & Me.Nome
                Else
                    Return Me._Cognome
                End If
            End Get
        End Property
        Public ReadOnly Property DenominazioneConTitolo() As String
            Get
                If String.IsNullOrEmpty(Me.Titolo.DescrizioneTipo) Then
                    Return Me.Denominazione
                Else
                    Return Me.Titolo.DescrizioneTipo & vbCrLf & Denominazione
                End If
            End Get
        End Property
        Public ReadOnly Property DenominazioneConTitoloHTML() As String
            Get
                Return DenominazioneConTitolo.Replace(vbCrLf, "<br />")
            End Get
        End Property

#End Region
#Region "Ereditati"


        Private _ListaTipologiaCampi As New List(Of Campo)
        Public Overrides ReadOnly Property ListaTipologiaCampi() As System.Collections.Generic.List(Of Campo)
            Get
                Me._ListaTipologiaCampi = MyBase.ListaTipologiaCampi
                Return _ListaTipologiaCampi
            End Get
        End Property

        Public Overrides Sub GetOggetto(ByVal _dr As DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtente", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDDominio", "IDDominio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteRappresentante", "IDRappresentanteLegale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceFiscale", "CodiceFiscale")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "PartitaIva", "PartitaIva")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Cognome", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CognomeUtente", "Cognome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ComuneNascita", "ComuneNascita")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Nome", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NomeUtente", "Nome")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Sesso", "Sesso")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataNascita", "DataNascita")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiciAteco", "CodiciAteco")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "NumeroIscrizioneAlbo", "NumeroIscrizioneAlbo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdComuneNascita", "IdComuneNascita")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ProvinciaNascita", "ProvinciaNascita")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "ProvinciaNascitaSigla", "ProvinciaNascitaSigla")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdProvinciaNascita", "IdProvinciaNascita")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IdTipoPersona", "TipoPersona")
            '        DataUtility.PutCampoDBInProprieta(Me, _dr, "TipoPersona", "TipoPersona")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SpecificaIndirizzoRecapito", "SpecificaIndirizzoRecapito")
            DataUtility.PutCampoDBInProprieta(Me.Titolo, _dr, "IDTitolo", "ID")
            DataUtility.PutCampoDBInProprieta(Me.Titolo, _dr, "Titolo", "DescrizioneTipo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteOperatore", "IDUtente")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataInserimento", "DataCreazione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DataOperazione", "DataOperazione")
            DataUtility.PutCampoDBInProprieta(Me.IndirizzoResidenza, _dr, "IdIndirizzoResidenza", "ID")
            DataUtility.PutCampoDBInProprieta(Me.IndirizzoRecapito, _dr, "IdIndirizzoRecapito", "ID")

        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtente", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDDominio", "IDDominio")
            _dr = DataUtility.PutProprietaInCampoDB(Me.RappresentanteLegale, _dr, "IDUtenteRappresentante", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceFiscale", "CodiceFiscale")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PartitaIva", "PartitaIva")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Cognome", "Cognome")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ComuneNascita", "ComuneNascita")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Nome", "Nome")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Sesso", "Sesso")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataNascita", "DataNascita")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiciAteco", "CodiciAteco")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "NumeroIscrizioneAlbo", "NumeroIscrizioneAlbo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdComuneNascita", "IdComuneNascita")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "ProvinciaNascita", "ProvinciaNascita")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdProvinciaNascita", "IdProvinciaNascita")
            _dr = DataUtility.PutProprietaInCampoDB(Me.IndirizzoResidenza, _dr, "IdIndirizzoResidenza", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me.IndirizzoRecapito, _dr, "IdIndirizzoRecapito", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdProvinciaNascita", "IdProvinciaNascita")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IdTipoPersona", "TipoPersona")
            '_dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TipoPersona", "TipoPersona")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SpecificaIndirizzoRecapito", "SpecificaIndirizzoRecapito")
            _dr = DataUtility.PutProprietaInCampoDB(Me.Titolo, _dr, "IDTitolo", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteOperatore", "IDUtente")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDUtenteInserimento", "IdUtenteCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataInserimento", "DataCreazione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DataOperazione", "DataOperazione")
            Return _dr
        End Function
#End Region

        Private Function GetListaPerTipoContatto(ByVal CodiceTipoContatto As String, ByVal SoloPredefinito As Boolean) As String
            Dim Risultato As String = String.Empty
            If Me.Contatti.Count > 0 Then
                If SoloPredefinito Then
                    Dim _c As Contatto = Me.Contatti.Find(Function(c) Not c.Cancellato And c.Predefinito And c.TipoContatto.Codice = CodiceTipoContatto)
                    If _c IsNot Nothing Then Risultato = _c.Valore
                Else
                    Dim _Lista As List(Of Contatto) = (From c In Me.Contatti Where Not c.Cancellato And c.TipoContatto.Codice = CodiceTipoContatto Order By c.Predefinito Descending).ToList
                    If _Lista IsNot Nothing AndAlso _Lista.Count > 0 Then
                        Risultato = String.Join(";", _Lista.ConvertAll(Function(c) c.Valore).ToArray())
                    End If
                End If

            End If
          
            Return Risultato.Trim
        End Function

        Public Enum Tipo
            Fisica = 1
            Giuridica = 2
        End Enum

    End Class
End Namespace