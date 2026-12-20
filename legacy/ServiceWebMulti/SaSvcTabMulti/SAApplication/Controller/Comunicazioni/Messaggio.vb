Imports GretaEasyApplication.Oggetti.Supporto


Namespace Controller.Comunicazioni
    Public Class MessaggioController

        'Private iOggetto As String
        'Private iIDMessaggio As Integer
        'Private iSpedito As Boolean = False
        Private iNominativoMittente As String = ""
        Private _IDMittente As Integer = 0
        Private _IDCommittente As Integer = 0

        Private _IDDatiDocGenerante As Integer = 0
        Private _Spedizioni As New List(Of Spedizione)
        Public ReadOnly Property IDCommittente() As Integer
            Get
                Return _IDCommittente
            End Get
        End Property
        Public ReadOnly Property IDMittente() As Integer
            Get
                Return _IDMittente
            End Get
        End Property
        Public ReadOnly Property NominativoMittente() As String
            Get
                Return iNominativoMittente
            End Get
        End Property
        'Public ReadOnly Property Oggetto() As String
        '    Get
        '        Return iOggetto
        '    End Get
        'End Property
        'Public ReadOnly Property IDMessaggio() As Integer
        '    Get
        '        Return iIDMessaggio
        '    End Get
        'End Property
        'Public ReadOnly Property Spedito() As Boolean
        '    Get
        '        Return iSpedito
        '    End Get
        'End Property

        Public Property IDDatiDocGenerante() As Integer
            Get
                Return _IDDatiDocGenerante
            End Get
            Set(ByVal Value As Integer)
                _IDDatiDocGenerante = Value
            End Set
        End Property
        Public Property Spedizioni() As List(Of Spedizione)
            Get
                Return _Spedizioni
            End Get
            Set(ByVal Value As List(Of Spedizione))
                _Spedizioni = Value
            End Set
        End Property


        Public Sub New()
            Try
                _IDMittente = SicurezzaUtente.IdentitaCorrente.ID
                _IDCommittente = SicurezzaUtente.IdentitaCorrente.IdCommittente
            Catch
            End Try
        End Sub


        ''' <summary>
        ''' vengono inviate tutte le spedizioni del messaggio
        ''' </summary>
        ''' <param name="DM"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function invia(ByVal DM As DataManager) As Integer
            Return invia(Nothing, DM)
        End Function
        ''' <summary>
        ''' per l'idnastro passato vengono inviate tutte le spedizioni del messaggio
        ''' </summary>
        ''' <param name="IDnastro"></param>
        ''' <param name="DM"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function invia(ByVal IdNastro As Integer?, ByVal DM As DataManager) As Integer
            Dim IdMessaggio As Integer
            If IsNothing(IDDatiDocGenerante) Then IDDatiDocGenerante = CInt(DM.ExScalarSql("select iddatidocumento from nastro where idnastro= " & IdNastro))

            Dim Parametri As New Hashtable
            If IdNastro.HasValue Then
                Parametri.Add("@IDNastro", IdNastro)
            Else
                Parametri.Add("@IDNastro", DBNull.Value)
            End If
            Parametri.Add("@NominativoMittente", NominativoMittente)
            Parametri.Add("@IDMittente", IDMittente)
            Parametri.Add("@IDCommittente", IDCommittente)
            Parametri.Add("@IDDatiDocGenerante", IDDatiDocGenerante)

            IdMessaggio = CInt(DM.ExScalarByProcedure("up_ScriviMessaggio", Parametri))

            For Each s As Spedizione In Me.Spedizioni
                s.Invia(IdMessaggio, DM)
            Next

            Return IdMessaggio
        End Function

        Public Enum Formato
            Html = 0
            SoloTesto = 1
            Rtf = 2
            Pdf = 3
        End Enum



    End Class
End Namespace