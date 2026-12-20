Imports System.Reflection
Imports SAServices.Entity.Base
Imports System.ComponentModel
Imports System.Data.SqlClient

Namespace Utility
    Public Class GestioneOggetti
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
            If _Proprieta IsNot Nothing AndAlso _Valore IsNot Nothing Then _Valore = LeggiProprieta(_Valore, _Proprieta)
            Return _Valore
        End Function
        Public Shared Function ScriviProprieta(ByVal _Oggetto As EntityBase, ByVal _Proprieta As String, ByVal _Valore As Object) As EntityBase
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
                _ObjAppo = ScriviProprieta(_ObjAppo, _Proprieta, _Valore)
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
                    _PropInfo.SetValue(_Oggetto, ChangeType(_ObjAppo, _PropInfo.PropertyType), Nothing)
                End If
            Catch ex As Exception
            End Try
            Return _Oggetto
        End Function

        Public Shared Function EsisteCampoDB(ByVal _dr As SqlDataReader, ByVal NomeCampo As String) As Boolean
            Return _dr.GetSchemaTable().Columns.Contains(NomeCampo)
        End Function
        Public Shared Function EsisteCampoDB(ByVal _dr As DataRow, ByVal NomeCampo As String) As Boolean
            Return _dr.Table.Columns.Contains(NomeCampo)
        End Function
        Public Shared Function EsisteCampoDBNonDBNull(ByVal _dr As DataRow, ByVal NomeCampo As String) As Boolean
            Return EsisteCampoDB(_dr, NomeCampo) AndAlso _dr(NomeCampo) IsNot DBNull.Value
        End Function
        Public Shared Function PutCampoDBInProprieta(ByVal _Object As Object, ByVal _drd As SqlDataReader, ByVal NomeCampo As String, ByVal NomeProprieta As String) As Object
            Dim dt As New DataTable
            dt.Load(_drd)
            Dim _dr As DataRow = dt.Rows(0)
            Return PutCampoDBInProprieta(_Object, _dr, NomeCampo, NomeProprieta)
        End Function
        Public Shared Function PutCampoDBInProprieta(ByVal _Object As Object, ByVal _dr As DataRow, ByVal NomeCampo As String, ByVal NomeProprieta As String) As Object

            If _Object IsNot Nothing Then
                Dim _tipo As Type = _Object.GetType()
                Dim _PropertyInfo As PropertyInfo = _tipo.GetProperty(NomeProprieta, BindingFlags.IgnoreCase + BindingFlags.Public + BindingFlags.Instance)
                If EsisteCampoDB(_dr, NomeCampo) And _PropertyInfo IsNot Nothing Then
                    If _dr(NomeCampo) IsNot DBNull.Value Then
                        '    Dim _tipoProp As Type = _PropertyInfo.PropertyType
                        '    If _tipoProp.IsGenericType AndAlso _tipoProp.GetGenericTypeDefinition().Equals(GetType(Nullable(Of ))) Then
                        '        _tipoProp = Nullable.GetUnderlyingType(_tipoProp)
                        '    End If
                        '    If _tipoProp.IsEnum Then

                        '        _PropertyInfo.SetValue(_Object, [Enum].Parse(_tipoProp, _dr(NomeCampo)), Nothing)
                        '    Else
                        '        _PropertyInfo.SetValue(_Object, ChangeType(_dr(NomeCampo), _PropertyInfo.PropertyType), Nothing)
                        '    End If
                        _Object = ScriviProprieta(_Object, NomeProprieta, _dr(NomeCampo))
                    End If
                End If
            End If
            Return _Object
        End Function


        Public Shared Function PutProprietaInCampoDB(ByVal _Object As Object, ByVal _dr As DataRow, ByVal NomeCampo As String, ByVal NomeProprieta As String) As DataRow
            If _Object IsNot Nothing Then
                Dim _tipo As Type = _Object.GetType()
                Dim ObjectValue As Object = Nothing
                Dim _PropertyInfo As PropertyInfo = _tipo.GetProperty(If(NomeProprieta.IndexOf(".") < 1, NomeProprieta, NomeProprieta.Substring(0, NomeProprieta.IndexOf("."))), BindingFlags.IgnoreCase + BindingFlags.Public + BindingFlags.Instance)
                If EsisteCampoDB(_dr, NomeCampo) And _PropertyInfo IsNot Nothing Then
                    Dim _tipoProp As Type = _PropertyInfo.PropertyType
                    If _PropertyInfo.GetValue(_Object, Nothing) IsNot Nothing Then
                        'ObjectValue = _PropertyInfo.GetValue(_Object, Nothing)
                        'If _tipoProp.IsGenericType AndAlso _tipoProp.GetGenericTypeDefinition().Equals(GetType(Nullable(Of ))) Then
                        '    _tipoProp = Nullable.GetUnderlyingType(_tipoProp)
                        'End If
                        'If _tipoProp.GetField("MinValue") IsNot Nothing AndAlso ObjectValue.Equals(_tipoProp.GetField("MinValue").GetValue(_tipoProp)) Then
                        '    ObjectValue = DBNull.Value
                        'End If
                        _dr(NomeCampo) = LeggiProprieta(_Object, NomeProprieta)
                    End If
                End If
            End If
            Return _dr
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
    End Class
End Namespace