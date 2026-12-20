Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Eccezioni
Imports SAApplication.Collezioni
Imports System.Text
Imports System.Reflection
Namespace Oggetti.EntitaWorkFlow.Passi
    <Serializable()> _
    Public Class Azione
        Inherits Passo
        Dim _StrSql As StringBuilder

#Region "Costruttori"

        Public Sub New()
            MyBase.New()
            Me.Stampe = New List(Of Stampa)
        End Sub
#End Region
#Region "Proprietà"


        Public Overrides ReadOnly Property IdTipoStep() As Passo.TipiPasso
            Get
                Return TipiPasso.Azione
            End Get
        End Property

        Private _IDPassoSorgenteDestinatario As Integer?
        Private _StepRuoliOrganizzativi As New List(Of Integer?)
        Private _CampoRuoloOrg As String
        Private _StepNecessario As Boolean?
        Private _StepsPrecedentiNecessari As Boolean?
        Private _AvvisoPerEmail As Boolean?
        Private _AvvisoPerPosta As Boolean?
        Private _AvvisoPerSms As Boolean?
        Private _AvvisoPerCtesibio As Boolean?
        Private _AvvisoPerPagina As Boolean?
        Private _MessaggiDestinatariMultipli As Boolean?
        Private _testoOggetto As String = ""
        Private _testoEmail As String
        Private _inviaDocInAllegato As Boolean?
        Private _RigeneraStampa As Boolean?
        Private _StampaVisibile As Boolean?
        Private _Annullabile As Boolean?
        Private _MultiIngresso As Boolean?
        Private _InizioProtocollazioneSi As Boolean?
        Private _IniziaNumerazioneSi As Boolean?
        Private _IDStatoDocumentoSi As Integer?
        Private _MessaggiDocumentoInCopia As Boolean?
        Private _SegnalaCambioStato As Boolean?
        Private _PuoGenerareStampa As Boolean?
        Private _InvioVisibile As Boolean?
        Private _testoSms As String
        Private _TestoEditabile As Boolean?
        'Private _MetodoProcedura As String
        Private _Fasc_MostraPulsanti As Boolean?
        Private _Fasc_VisualizzaNoteInterne As Boolean?
        Private _Fasc_ProteggiVecchi As Boolean?
        Private _Fasc_Modifica As Boolean?
        Private _InvioMassivo As Boolean?
        Private _RaggruppaAttivita As Boolean?
        Private _Fasc_Visualizza As Boolean?
        Private _Fasc_AggiuntaObbligatoria As Boolean?
        Private _Fasc_SoloGenerati As Boolean?
        Private _RimandaInVerifica As Boolean?
        Private _DestinatarioAperto As Boolean?
        Private _Stampe As List(Of Stampa)
        Private _CampoDestinatario As String
        Private _Automatico As Boolean?
      

        Private _Sezioni As List(Of Sezione)

        Public Property Sezioni() As List(Of Sezione)
            Get
                Return _Sezioni
            End Get
            Set(ByVal Value As List(Of Sezione))
                _Sezioni = Value
            End Set
        End Property


        Public Property Automatico() As Boolean?
        	Get
        		Return _Automatico
        	End Get
        	Set(ByVal Value As Boolean?)
        		_Automatico = Value
        	End Set
        End Property


        Public Property CampoDestinatario() As String
        	Get
        		Return _CampoDestinatario
        	End Get
        	Set(ByVal Value As String)
        		_CampoDestinatario = Value
        	End Set
        End Property


        Public Property Stampe() As List(Of Stampa)
            Get
                Return _Stampe
            End Get
            Set(ByVal Value As List(Of Stampa))
                _Stampe = Value
            End Set
        End Property


        Public Property IDPassoSorgenteDestinatario() As Integer?
            Get
                Return _IDPassoSorgenteDestinatario
            End Get
            Set(ByVal value As Integer?)
                _IDPassoSorgenteDestinatario = value
            End Set
        End Property
        Public Property StepRuoliOrganizzativi() As List(Of Integer?)
            Get
                Return _StepRuoliOrganizzativi
            End Get
            Set(ByVal value As List(Of Integer?))
                _StepRuoliOrganizzativi = value
            End Set
        End Property
        Public Property CampoRuoloOrg() As String
            Get
                Return _CampoRuoloOrg
            End Get
            Set(ByVal Value As String)
                _CampoRuoloOrg = Value
            End Set
        End Property
        Public Property StepNecessario() As Boolean?
            Get
                Return _StepNecessario
            End Get
            Set(ByVal Value As Boolean?)
                _StepNecessario = Value
            End Set
        End Property
        Public Property StepsPrecedentiNecessari() As Boolean?
            Get
                Return _StepsPrecedentiNecessari
            End Get
            Set(ByVal Value As Boolean?)
                _StepsPrecedentiNecessari = Value
            End Set
        End Property
        Public Property AvvisoPerEmail() As Boolean?
            Get
                Return _AvvisoPerEmail
            End Get
            Set(ByVal Value As Boolean?)
                _AvvisoPerEmail = Value
            End Set
        End Property
        Public Property AvvisoPerPosta() As Boolean?
            Get
                Return _AvvisoPerPosta
            End Get
            Set(ByVal Value As Boolean?)
                _AvvisoPerPosta = Value
            End Set
        End Property
        Public Property AvvisoPerSms() As Boolean?
            Get
                Return _AvvisoPerSms
            End Get
            Set(ByVal Value As Boolean?)
                _AvvisoPerSms = Value
            End Set
        End Property
        Public Property AvvisoPerCtesibio() As Boolean?
            Get
                Return _AvvisoPerCtesibio
            End Get
            Set(ByVal Value As Boolean?)
                _AvvisoPerCtesibio = Value
            End Set
        End Property
        Public Property AvvisoPerPagina() As Boolean?
            Get
                Return _AvvisoPerPagina
            End Get
            Set(ByVal Value As Boolean?)
                _AvvisoPerPagina = Value
            End Set
        End Property
        Public Property MessaggiDestinatariMultipli() As Boolean?
            Get
                Return _MessaggiDestinatariMultipli
            End Get
            Set(ByVal Value As Boolean?)
                _MessaggiDestinatariMultipli = Value
            End Set
        End Property
        Public Property MessaggiDocumentoInCopia() As Boolean?
            Get
                Return _MessaggiDocumentoInCopia
            End Get
            Set(ByVal Value As Boolean?)
                _MessaggiDocumentoInCopia = Value
            End Set
        End Property

        Public Property SegnalaCambioStato() As Boolean?
            Get
                Return _SegnalaCambioStato
            End Get
            Set(ByVal Value As Boolean?)
                _SegnalaCambioStato = Value
            End Set
        End Property
        Public Property IDStatoDocumentoSi() As Integer?
            Get
                Return _IDStatoDocumentoSi
            End Get
            Set(ByVal Value As Integer?)
                _IDStatoDocumentoSi = Value
            End Set
        End Property
        Public Property IniziaNumerazioneSi() As Boolean?
            Get
                Return _IniziaNumerazioneSi
            End Get
            Set(ByVal Value As Boolean?)
                _IniziaNumerazioneSi = Value
            End Set
        End Property
        Public Property InizioProtocollazioneSi() As Boolean?
            Get
                Return _InizioProtocollazioneSi
            End Get
            Set(ByVal Value As Boolean?)
                _InizioProtocollazioneSi = Value
            End Set
        End Property
        Public Property MultiIngresso() As Boolean?
            Get
                Return _MultiIngresso
            End Get
            Set(ByVal Value As Boolean?)
                _MultiIngresso = Value
            End Set
        End Property
        Public Property Annullabile() As Boolean?
            Get
                Return _Annullabile
            End Get
            Set(ByVal Value As Boolean?)
                _Annullabile = Value
            End Set
        End Property
        'Public Property PuoGenerareStampa() As Boolean?
        '    Get
        '        Return _PuoGenerareStampa
        '    End Get
        '    Set(ByVal Value As Boolean?)
        '        _PuoGenerareStampa = Value
        '    End Set
        'End Property
        'Public Property StampaVisibile() As Boolean?
        '    Get
        '        Return _StampaVisibile
        '    End Get
        '    Set(ByVal Value As Boolean?)
        '        _StampaVisibile = Value
        '    End Set
        'End Property
        'Public Property RigeneraStampa() As Boolean?
        '    Get
        '        Return _RigeneraStampa
        '    End Get
        '    Set(ByVal Value As Boolean?)
        '        _RigeneraStampa = Value
        '    End Set
        'End Property
        Public Property inviaDocInAllegato() As Boolean?
            Get
                Return _inviaDocInAllegato
            End Get
            Set(ByVal Value As Boolean?)
                _inviaDocInAllegato = Value
            End Set
        End Property
        Public Property testoEmail() As String
            Get
                Return _testoEmail
            End Get
            Set(ByVal Value As String)
                _testoEmail = Value
            End Set
        End Property
        Public Property testoOggetto() As String
            Get
                'If _testoOggetto IsNot Nothing Then
                Return _testoOggetto
                'Else
                'End If


            End Get
            Set(ByVal Value As String)
                _testoOggetto = Value
            End Set
        End Property
        Public Property testoSms() As String
            Get
                Return _testoSms
            End Get
            Set(ByVal Value As String)
                _testoSms = Value
            End Set
        End Property
        Public Property TestoEditabile() As Boolean?
            Get
                Return _TestoEditabile
            End Get
            Set(ByVal Value As Boolean?)
                _TestoEditabile = Value
            End Set
        End Property
        Public Property InvioVisibile() As Boolean?
            Get
                Return _InvioVisibile
            End Get
            Set(ByVal Value As Boolean?)
                _InvioVisibile = Value
            End Set
        End Property
        'Public Property MetodoProcedura() As String
        '    Get
        '        Return _MetodoProcedura
        '    End Get
        '    Set(ByVal Value As String)
        '        _MetodoProcedura = Value
        '    End Set
        'End Property
        Public Property RaggruppaAttivita() As Boolean?
            Get
                Return _RaggruppaAttivita
            End Get
            Set(ByVal Value As Boolean?)
                _RaggruppaAttivita = Value
            End Set
        End Property
        Public Property InvioMassivo() As Boolean?
            Get
                Return _InvioMassivo
            End Get
            Set(ByVal Value As Boolean?)
                _InvioMassivo = Value
            End Set
        End Property
        Public Property Fasc_Visualizza() As Boolean?
            Get
                Return _Fasc_Visualizza
            End Get
            Set(ByVal Value As Boolean?)
                _Fasc_Visualizza = Value
            End Set
        End Property
        Public Property Fasc_Modifica() As Boolean?
            Get
                Return _Fasc_Modifica
            End Get
            Set(ByVal Value As Boolean?)
                _Fasc_Modifica = Value
            End Set
        End Property
        Public Property Fasc_ProteggiVecchi() As Boolean?
            Get
                Return _Fasc_ProteggiVecchi
            End Get
            Set(ByVal Value As Boolean?)
                _Fasc_ProteggiVecchi = Value
            End Set
        End Property
        Public Property Fasc_AggiuntaObbligatoria() As Boolean?
            Get
                Return _Fasc_AggiuntaObbligatoria
            End Get
            Set(ByVal Value As Boolean?)
                _Fasc_AggiuntaObbligatoria = Value
            End Set
        End Property
        Public Property Fasc_VisualizzaNoteInterne() As Boolean?
            Get
                Return _Fasc_VisualizzaNoteInterne
            End Get
            Set(ByVal Value As Boolean?)
                _Fasc_VisualizzaNoteInterne = Value
            End Set
        End Property
        Public Property Fasc_SoloGenerati() As Boolean?
            Get
                Return _Fasc_SoloGenerati
            End Get
            Set(ByVal Value As Boolean?)
                _Fasc_SoloGenerati = Value
            End Set
        End Property
        Public Property Fasc_MostraPulsanti() As Boolean?
            Get
                Return _Fasc_MostraPulsanti
            End Get
            Set(ByVal Value As Boolean?)
                _Fasc_MostraPulsanti = Value
            End Set
        End Property
        Public Property RimandaInVerifica() As Boolean?
            Get
                Return _RimandaInVerifica
            End Get
            Set(ByVal Value As Boolean?)
                _RimandaInVerifica = Value
            End Set
        End Property
        Public Property DestinatarioAperto() As Boolean?
            Get
                Return _DestinatarioAperto
            End Get
            Set(ByVal Value As Boolean?)
                _DestinatarioAperto = Value
            End Set
        End Property
#End Region
#Region "Metodi Ereditati"
        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            MyBase.GetOggetto(_dr)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CampoRuoloOrg", "CampoRuoloOrg")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CampoDestinatario", "CampoDestinatario")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "StepNecessario", "StepNecessario")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "StepsPrecedentiNecessari", "StepsPrecedentiNecessari")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDPassoSorgenteDestinatario", "IDPassoSorgenteDestinatario")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AvvisoPerEmail", "AvvisoPerEmail")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AvvisoPerPosta", "AvvisoPerPosta")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AvvisoPerSms", "AvvisoPerSms")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AvvisoPerCtesibio", "AvvisoPerCtesibio")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "AvvisoPerPagina", "AvvisoPerPagina")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MessaggiDestinatariMultipli", "MessaggiDestinatariMultipli")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "testoOggetto", "testoOggetto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "testoEmail", "testoEmail")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "inviaDocInAllegato", "inviaDocInAllegato")
            'DataUtility.PutCampoDBInProprieta(Me, _dr, "RigeneraStampa", "RigeneraStampa")
            'DataUtility.PutCampoDBInProprieta(Me, _dr, "StampaVisibile", "StampaVisibile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Annullamento", "Annullabile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MultiIngresso", "MultiIngresso")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InizioProtocollazioneSi", "InizioProtocollazioneSi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IniziaNumerazioneSi", "IniziaNumerazioneSi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDStatoDocumentoSi", "IDStatoDocumentoSi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MessaggiDocumentoInCopia", "MessaggiDocumentoInCopia")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "SegnalaCambioStato", "SegnalaCambioStato")
            'DataUtility.PutCampoDBInProprieta(Me, _dr, "PuoGenerareStampa", "PuoGenerareStampa")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InvioVisibile", "InvioVisibile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "testoSms", "testoSms")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "TestoEditabile", "TestoEditabile")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "MetodoProcedura", "MetodoProcedura")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_MostraPulsanti", "Fasc_MostraPulsanti")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_VisualizzaNoteInterne", "Fasc_VisualizzaNoteInterne")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_ProteggiVecchi", "Fasc_ProteggiVecchi")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_Modifica", "Fasc_Modifica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "InvioMassivo", "InvioMassivo")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RaggruppaAttivita", "RaggruppaAttivita")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_Visualizza", "Fasc_Visualizza")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_AggiuntaObbligatoria", "Fasc_AggiuntaObbligatoria")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Fasc_SoloGenerati", "Fasc_SoloGenerati")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "RimandaInVerifica", "RimandaInVerifica")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DestinatarioAperto", "DestinatarioAperto")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Automatico", "Automatico")
        End Sub
        Public Overrides Function PutOggetto(ByVal _dr As System.Data.DataRow) As System.Data.DataRow
            _dr = MyBase.PutOggetto(_dr)

            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CampoRuoloOrg", "CampoRuoloOrg")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CampoDestinatario", "CampoDestinatario")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "StepNecessario", "StepNecessario")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "StepsPrecedentiNecessari", "StepsPrecedentiNecessari")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDPassoSorgenteDestinatario", "IDPassoSorgenteDestinatario")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AvvisoPerEmail", "AvvisoPerEmail")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AvvisoPerPosta", "AvvisoPerPosta")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AvvisoPerSms", "AvvisoPerSms")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AvvisoPerCtesibio", "AvvisoPerCtesibio")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "AvvisoPerPagina", "AvvisoPerPagina")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MessaggiDestinatariMultipli", "MessaggiDestinatariMultipli")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "testoOggetto", "testoOggetto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "testoEmail", "testoEmail")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "inviaDocInAllegato", "inviaDocInAllegato")
            '_dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RigeneraStampa", "RigeneraStampa")
            '_dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "StampaVisibile", "StampaVisibile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Annullamento", "Annullabile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MultiIngresso", "MultiIngresso")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InizioProtocollazioneSi", "InizioProtocollazioneSi")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IniziaNumerazioneSi", "IniziaNumerazioneSi")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDStatoDocumentoSi", "IDStatoDocumentoSi")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MessaggiDocumentoInCopia", "MessaggiDocumentoInCopia")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "SegnalaCambioStato", "SegnalaCambioStato")
            '_dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "PuoGenerareStampa", "PuoGenerareStampa")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InvioVisibile", "InvioVisibile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "testoSms", "testoSms")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "TestoEditabile", "TestoEditabile")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "MetodoProcedura", "MetodoProcedura")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_MostraPulsanti", "Fasc_MostraPulsanti")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_VisualizzaNoteInterne", "Fasc_VisualizzaNoteInterne")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_ProteggiVecchi", "Fasc_ProteggiVecchi")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_Modifica", "Fasc_Modifica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "InvioMassivo", "InvioMassivo")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RaggruppaAttivita", "RaggruppaAttivita")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_Visualizza", "Fasc_Visualizza")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_AggiuntaObbligatoria", "Fasc_AggiuntaObbligatoria")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_AggiuntaObbligatoriaProto", "Fasc_AggiuntaObbligatoriaProto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Fasc_SoloGenerati", "Fasc_SoloGenerati")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "RimandaInVerifica", "RimandaInVerifica")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DestinatarioAperto", "DestinatarioAperto")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Automatico", "Automatico")
            Return _dr
        End Function
#End Region
#Region "Metodi Oggetto"

#End Region
    End Class
End Namespace
