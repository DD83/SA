Imports SAApplication.Oggetti
Imports System.Reflection
Imports System.ComponentModel
Imports System.Text.RegularExpressions
Namespace Utility
    Public Class GestioneOgetti
        Public Shared Function LeggiProprieta(ByVal _Oggetto As Object, ByVal _Proprieta As String) As Object
            Dim _Valore As Object = Nothing
            Dim _TipoOggetto As Type = _Oggetto.GetType()
            Dim _Campo As String = ""
            If _Proprieta.Contains(".") Then
                _Campo = _Proprieta.Substring(0, _Proprieta.IndexOf("."))
                _Proprieta = _Proprieta.Substring(_Proprieta.IndexOf(".") + 1)
            Else
                _Campo = _Proprieta
                _Proprieta = Nothing
            End If
            Dim _PropInfo As PropertyInfo = _TipoOggetto.GetProperty(_Campo, BindingFlags.IgnoreCase + BindingFlags.Public + BindingFlags.Instance)
            If _PropInfo IsNot Nothing Then _Valore = _PropInfo.GetValue(_Oggetto, Nothing)
            If _Proprieta IsNot Nothing AndAlso _Valore IsNot Nothing Then _Valore = GestioneOgetti.LeggiProprieta(_Valore, _Proprieta)
            Return _Valore
        End Function
        Public Shared Function ScriviProprieta(ByVal _Oggetto As IOggetto, ByVal _Proprieta As String, ByVal _Valore As Object) As IOggetto
            Dim _TipoOggetto As Type = _Oggetto.GetType()
            Dim _Campo As String = ""
            Dim _ObjAppo As Object = Nothing
            If _Proprieta.IndexOf(".") <> -1 Then
                _Campo = _Proprieta.Substring(0, _Proprieta.IndexOf("."))
                _Proprieta = _Proprieta.Substring(_Proprieta.IndexOf(".") + 1)
                Dim _PropInfo2 As PropertyInfo = _TipoOggetto.GetProperty(_Campo, BindingFlags.IgnoreCase + BindingFlags.Public + BindingFlags.Instance)
                _ObjAppo = _PropInfo2.GetValue(_Oggetto, Nothing)
                If _ObjAppo Is Nothing Then
                    _ObjAppo = Activator.CreateInstance(_PropInfo2.PropertyType)
                End If
                _ObjAppo = GestioneOgetti.ScriviProprieta(_ObjAppo, _Proprieta, _Valore)
            Else
                _Campo = _Proprieta
                _Proprieta = Nothing
                _ObjAppo = _Valore
            End If
            Dim _PropInfo As PropertyInfo = _TipoOggetto.GetProperty(_Campo, BindingFlags.IgnoreCase + BindingFlags.Public + BindingFlags.Instance)
            Try
                If _PropInfo.PropertyType.IsEnum Then
                    _PropInfo.SetValue(_Oggetto, [Enum].Parse(_PropInfo.PropertyType, _ObjAppo), Nothing)
                Else
                    _PropInfo.SetValue(_Oggetto, GestioneOgetti.ChangeType(_ObjAppo, _PropInfo.PropertyType), Nothing)
                End If
            Catch ex As Exception
            End Try
            Return _Oggetto
        End Function
        Public Shared Function ChangeType(ByVal value As Object, ByVal conversionType As Type) As Object
            If conversionType Is Nothing Then Throw New ArgumentNullException("conversionType")
            If value Is Nothing Then Return Nothing
            If conversionType.IsGenericType AndAlso conversionType.GetGenericTypeDefinition().Equals(GetType(Nullable(Of ))) Then
                If value.ToString = "" Then
                    Dim tipo As Type = Nullable.GetUnderlyingType(conversionType)
                    Return tipo.GetField("MinValue").GetValue(tipo)
                Else
                    Dim nullableConverter As New NullableConverter(conversionType)
                    conversionType = nullableConverter.UnderlyingType
                    Return Convert.ChangeType(value, conversionType)
                End If
            ElseIf conversionType.IsGenericType AndAlso conversionType.GetGenericTypeDefinition().Equals(GetType(List(Of ))) Then
                Return value
            Else
                Return Convert.ChangeType(value, conversionType)
            End If
        End Function
        Public Shared Function NothingOrMinValue(ByVal Value As Object) As Boolean

            If Value Is Nothing Then Return True
           
            Dim _tipoValue As Type = Value.GetType()
            If _tipoValue.IsGenericType AndAlso _tipoValue.GetGenericTypeDefinition().Equals(GetType(Nullable(Of ))) Then
                If Not CBool(_tipoValue.GetProperty("HasValue").GetValue(Value, Nothing)) Then Return True
                _tipoValue = Nullable.GetUnderlyingType(_tipoValue)
            End If
            Return (_tipoValue.GetField("MinValue") IsNot Nothing AndAlso Value.Equals(_tipoValue.GetField("MinValue").GetValue(_tipoValue)))
           
        End Function
        Public Shared Function ListToString(Of T)(ByVal Lista As List(Of T), ByVal Proprieta As String) As String
            Dim result As String = ""
            For Each _Elem As T In Lista
                For Each Prop In Proprieta.Split(" ")
                    result += If(LeggiProprieta(_Elem, Prop) Is Nothing, "", LeggiProprieta(_Elem, Prop).ToString)
                    result += " - "
                Next
                result = result.Substring(0, result.Length - 3)
                result &= vbCrLf
            Next
            Return result

        End Function

        Public Shared Function BindaTesto(ByVal _Testo As String, ByVal _Documento As Documento) As String
            Dim _TipoDocumento As Type = _Documento.GetType
            'Dim regexp As New Regex("\[\w*?\]", RegexOptions.Singleline + RegexOptions.IgnoreCase)
            Dim regexp As New Regex("\[.*?\]", RegexOptions.Singleline + RegexOptions.IgnoreCase)
            For Each objMatch As Match In regexp.Matches(_Testo)
                Dim _PropertyName As String = objMatch.Value.TrimStart("["c).TrimEnd("]"c)
                ' Dim _PropertyInfo As PropertyInfo = _Documento.GetType.GetProperty(_PropertyName, BindingFlags.IgnoreCase + BindingFlags.Public + BindingFlags.Instance)
                Dim _Valore As Object = LeggiProprieta(_Documento, _PropertyName)
                If _Valore IsNot Nothing Then
                    Dim _tipoProp As Type = _Valore.GetType
                    If _tipoProp.IsGenericType AndAlso _tipoProp.GetGenericTypeDefinition().Equals(GetType(Nullable(Of ))) Then
                        _tipoProp = Nullable.GetUnderlyingType(_tipoProp)
                    End If
                    Dim Valore As String = ""
                    If _tipoProp Is GetType(Date) Then
                        Valore = DirectCast(_Valore, Date).ToShortDateString
                    Else
                        Valore = _Valore
                    End If
                    _Testo = _Testo.Replace(objMatch.Value, Valore)
                End If
               
            Next

            Return _Testo
        End Function

    End Class
End Namespace
