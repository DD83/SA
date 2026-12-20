Imports SAApplication.Oggetti.EntitaWorkFlow
Imports SAApplication.Eccezioni
Imports System.Collections.Generic
Namespace Collezioni
    <Serializable()> _
    Public Class CollezionePassi(Of T)
        Implements IList(Of Passo)

        Public Sub New()
            _ListaPassi = New List(Of Passo)
        End Sub
        Private _ListaPassi As List(Of Passo)
        Public Sub Add(ByVal item As Passo) Implements ICollection(Of Passo).Add
            _ListaPassi.Add(item)
        End Sub

        Public ReadOnly Property toList() As List(Of Passo)
            Get
                Return _ListaPassi
            End Get
        End Property


        Public Sub Add(ByVal item As Passo, ByVal idPadre As Integer, ByVal LatoInizio As String, ByVal LatoFine As String)
            If Not _ListaPassi.Contains(item) Then
                If Not item.PassiPadri.ContainsKey(idPadre) Then
                    item.PassiPadri.Add(idPadre, LatoFine)
                End If
                _ListaPassi.Add(item)
            End If
            Dim _PassiPadre As IEnumerable(Of Passo) = From _Passo In _ListaPassi Where _Passo.ID = idPadre
            If _PassiPadre.Count() > 0 Then
                If Not _PassiPadre(0).PassiFigli.ContainsKey(item.ID) Then
                    _PassiPadre(0).PassiFigli.Add(item.ID, LatoInizio)
                End If
            End If


        End Sub
        Public Sub AddRelations(ByVal _IDPassoProvenienza As Integer, ByVal _IDPassoDestinazione As Integer, ByVal LatoInizio As String, ByVal LatoFine As String)
            Dim _Passi As IEnumerable(Of Passo) = From _Passo In _ListaPassi Where _Passo.ID = _IDPassoProvenienza
            If _Passi.Count() > 0 Then
                If Not _Passi(0).PassiFigli.ContainsKey(_IDPassoDestinazione) Then
                    _Passi(0).PassiFigli.Add(_IDPassoDestinazione, LatoInizio)
                End If
            Else
                Throw New GretaEasyEccezione("Passo di Provenienza non ancora inserito nella lista", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If

            _Passi = From _Passo In _ListaPassi Where _Passo.ID = _IDPassoDestinazione
            If _Passi.Count() > 0 Then
                If Not _Passi(0).PassiPadri.ContainsKey(_IDPassoProvenienza) Then
                    _Passi(0).PassiPadri.Add(_IDPassoProvenienza, LatoFine)
                End If
            Else
                Throw New GretaEasyEccezione("Passo di Destinazione non ancora inserito nella lista", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If

        End Sub

        Public Function GetItem(ByVal id As Integer) As Passo
            Dim _Passi As IEnumerable(Of Passo) = From _Passo In _ListaPassi Where _Passo.ID = id
            If _Passi.Count > 0 Then
                Return _Passi(0)
            Else
                Throw New GretaEasyEccezione("Passo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
        End Function

        Public Function GetItem(ByVal nome As String) As Passo
            Dim _Passi As IEnumerable(Of Passo) = From _Passo In _ListaPassi Where _Passo.Nome = nome
            If _Passi.Count > 0 Then
                Return _Passi(0)
            Else
                Throw New GretaEasyEccezione("Passo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
        End Function

        Public Function GetFirst() As Passo
            Dim _Passi As IEnumerable(Of Passo) = From _Passo In _ListaPassi Where _Passo.Nome = "Inizio"
            If _Passi.Count > 0 Then
                _Passi = Me.GetChildren(_Passi(0))
                If _Passi.Count > 0 Then Return _Passi(0)
            Else
                Throw New GretaEasyEccezione("Passo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
            Return Nothing
        End Function


        Public Function GetLast() As IEnumerator(Of Passo)
            Dim _Passi As IEnumerable(Of Passo) = From _Passo In _ListaPassi Where _Passo.Nome = "Fine"
            If _Passi.Count > 0 Then
                Return Me.GetFathers(_Passi(0))
            Else
                Throw New GretaEasyEccezione("Passo non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            End If
        End Function


        Public Function GetChildren(ByVal item As Passo) As IEnumerable(Of Passo)
            Dim _Passi As IEnumerable(Of Passo) = From _Passo In _ListaPassi Where _Passo.ContienePadre(item.ID) = True
            Return _Passi
        End Function

        Public Function GetChildren(ByVal _ID As Integer) As IEnumerable(Of Passo)
            Dim _Passi As IEnumerable(Of Passo) = From _Passo In _ListaPassi Where _Passo.ContienePadre(_ID) = True
            Return _Passi
        End Function
        Public Function GetFathers(ByVal item As Passo) As IEnumerable(Of Passo)
            Dim _Passi As IEnumerable(Of Passo) = From _Passo In _ListaPassi Where _Passo.ContieneFiglio(item.ID) = True
            Return _Passi
        End Function

        Public Function GetFathers(ByVal _ID As Integer) As IEnumerable(Of Passo)
            Dim _Passi As IEnumerable(Of Passo) = From _Passo In _ListaPassi Where _Passo.ContieneFiglio(_ID) = True
            Return _Passi
        End Function

        Public Sub Clear() Implements ICollection(Of Passo).Clear
            _ListaPassi.Clear()
        End Sub

        Public Function Contains(ByVal item As Passo) As Boolean Implements ICollection(Of Passo).Contains
            Return _ListaPassi.Contains(item)
        End Function

        Public Sub CopyTo(ByVal array() As Passo, ByVal arrayIndex As Integer) Implements ICollection(Of Passo).CopyTo

        End Sub

        Public ReadOnly Property Count() As Integer Implements ICollection(Of Passo).Count
            Get
                Return _ListaPassi.Count
            End Get
        End Property

        Public ReadOnly Property IsReadOnly() As Boolean Implements ICollection(Of Passo).IsReadOnly
            Get
                Return False
            End Get
        End Property

        Public Function Remove(ByVal item As Passo) As Boolean Implements ICollection(Of Passo).Remove
            Return _ListaPassi.Remove(item)
        End Function

        Public Function GetEnumerator() As IEnumerator(Of Passo) Implements IEnumerable(Of Passo).GetEnumerator
            Return _ListaPassi.GetEnumerator()
        End Function

        Public Function IndexOf(ByVal item As Passo) As Integer Implements IList(Of Passo).IndexOf
            Return _ListaPassi.IndexOf(item)
        End Function

        Public Sub Insert(ByVal index As Integer, ByVal item As Passo) Implements IList(Of Passo).Insert
            _ListaPassi.Insert(index, item)
        End Sub

        Default Public Property Item(ByVal index As Integer) As Passo Implements IList(Of Passo).Item
            Get
                Return _ListaPassi.Item(index)
            End Get
            Set(ByVal value As Passo)
                _ListaPassi.Item(index) = value
            End Set
        End Property

        Public Sub RemoveAt(ByVal index As Integer) Implements IList(Of Passo).RemoveAt
            _ListaPassi.RemoveAt(index)
        End Sub


        Public Function GetEnumerator1() As System.Collections.IEnumerator Implements System.Collections.IEnumerable.GetEnumerator
            Return Nothing
        End Function
    End Class
End Namespace