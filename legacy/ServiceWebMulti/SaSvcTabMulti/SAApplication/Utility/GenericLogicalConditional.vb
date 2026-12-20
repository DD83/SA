Imports System.Collections
Imports SAApplication.Oggetti
Namespace Utility
    Public Class GenericLogicalConditional
        Public Shared Function Uguaglianza(ByVal _Oggetto As Object, ByVal Proprieta As String, ByVal Valore As String) As Boolean
            Dim result As Boolean = False
            Dim ValoreProp As Object = GestioneOgetti.LeggiProprieta(_Oggetto, Proprieta)
            If ValoreProp IsNot Nothing AndAlso ValoreProp.ToString = Valore Then
                result = True
            End If
            Return result
        End Function
        Public Shared Function Contiene(ByVal _Oggetto As Object, ByVal Proprieta As String, ByVal Valore As String) As Boolean
            Dim result As Boolean = False
            Dim ValoreProp As Object = GestioneOgetti.LeggiProprieta(_Oggetto, Proprieta)
            If ValoreProp IsNot Nothing Then
                result = (ValoreProp.ToString.ToLower.Contains(Valore.ToLower))
            End If
            Return result
        End Function
        Public Shared Function Nullo(ByVal _Oggetto As Object, ByVal Proprieta As String) As Boolean
            Dim result As Boolean = False
            Dim ValoreProp As Object = GestioneOgetti.LeggiProprieta(_Oggetto, Proprieta)

            result = GestioneOgetti.NothingOrMinValue(ValoreProp)

            Return result
        End Function
        Public Shared Function MaggioreUguale(ByVal _Oggetto As Object, ByVal Proprieta As String, ByVal Valore As Object, ByVal Uguale As Boolean) As Boolean
            Dim result As Boolean = False
            Dim ValoreProp As Object = GestioneOgetti.LeggiProprieta(_Oggetto, Proprieta)
            If ValoreProp IsNot Nothing Then
                Dim _tipoProp As Type = ValoreProp.GetType
                If _tipoProp.IsGenericType AndAlso _tipoProp.GetGenericTypeDefinition().Equals(GetType(Nullable(Of ))) Then
                    _tipoProp = Nullable.GetUnderlyingType(_tipoProp)
                End If

                Select Case True
                    Case _tipoProp Is GetType(Date), _tipoProp Is GetType(DateTime)
                        result = DateDiff(DateInterval.Day, CDate(Valore), CDate(ValoreProp)) > If(Uguale, -1, 0)
                    Case _tipoProp Is GetType(Int32), _tipoProp Is GetType(Decimal), _tipoProp Is GetType(Int64), _tipoProp Is GetType(Double), _tipoProp Is GetType(Int16)
                        result = ValoreProp > Valore
                        If Uguale Then
                            result = result Or (ValoreProp.Equals(Valore))
                        End If
                End Select
            End If
            Return result
        End Function
        Public Shared Function MinoreUguale(ByVal _Oggetto As Object, ByVal Proprieta As String, ByVal Valore As Object, ByVal Uguale As Boolean) As Boolean
            Dim result As Boolean = False
            Dim ValoreProp As Object = GestioneOgetti.LeggiProprieta(_Oggetto, Proprieta)
            If ValoreProp IsNot Nothing Then
                Dim _tipoProp As Type = ValoreProp.GetType
                If _tipoProp.IsGenericType AndAlso _tipoProp.GetGenericTypeDefinition().Equals(GetType(Nullable(Of ))) Then
                    _tipoProp = Nullable.GetUnderlyingType(_tipoProp)
                End If
                Select Case True
                    Case _tipoProp Is GetType(Date) Or _tipoProp Is GetType(DateTime)
                        result = DateDiff(DateInterval.Day, CDate(ValoreProp), CDate(Valore)) > If(Uguale, -1, 0)
                    Case _tipoProp Is GetType(Int32) Or _tipoProp Is GetType(Decimal) Or _
                    _tipoProp Is GetType(Int64) Or _tipoProp Is GetType(Double) Or _tipoProp Is GetType(Int16)
                        result = (ValoreProp < Valore)
                        If Uguale Then
                            result = result Or (ValoreProp.Equals(Valore))
                        End If
                End Select
            End If
            Return result
        End Function
        Public Shared Function ListaContiene(ByVal _Oggetto As Object, ByVal Proprieta As String, ByVal Valore As Object) As Boolean
            Dim result As Boolean = False
            Dim ValoreProp As Object = GestioneOgetti.LeggiProprieta(_Oggetto, Proprieta)
            If ValoreProp IsNot Nothing Then
                result = ListaContienePropUguale(ValoreProp, "ID", Valore)
            End If
            Return result
        End Function

        Public Shared Function ListaContieneProp(ByVal _Oggetto As Object, ByVal Proprieta As String, ByVal ProprietaLista As String, ByVal Valore As Object) As Boolean
            Dim result As Boolean = False
            Dim ValoreProp As Object = GestioneOgetti.LeggiProprieta(_Oggetto, Proprieta)
            If ValoreProp IsNot Nothing Then
                result = ListaContieneProp(ValoreProp, ProprietaLista, Valore)
            End If
            Return result
        End Function

        Private Shared Function ListaContieneProp(Of T)(ByVal Lista As List(Of T), ByVal Proprieta As String, ByVal Valore As String) As Boolean
            Dim result As Boolean = False
            Dim index As Integer = Lista.FindIndex(Function(f) GenericLogicalConditional.Contiene(f, Proprieta, Valore))
            If index > -1 Then
                result = True
            End If
            Return result
        End Function
        Private Shared Function ListaContienePropUguale(Of T)(ByVal Lista As List(Of T), ByVal Proprieta As String, ByVal Valore As String) As Boolean
            Dim result As Boolean = False
            Dim index As Integer = Lista.FindIndex(Function(f) GenericLogicalConditional.Uguaglianza(f, Proprieta, Valore))
            If index > -1 Then
                result = True
            End If
            Return result
        End Function
    End Class
End Namespace
