Imports System.Web.UI.WebControls
Imports System.Web.UI
Imports SAControl.Controlli
Imports System.Reflection
Namespace Componenti
    Public Class DynamicItemTemplate
        Implements ITemplate

        Private templateType As DataControlRowType
        Private columnName As String
        Private TipoCampo As Type
        Private CampoDB As String
        Private FormatValue As String
        Private ImageUrl As String
        Private Url As String
        Private Target As String
        Public Sub New(ByVal type As DataControlRowType, _
             ByVal colname As String, ByVal _TipoCampo As Type, ByVal _CampoDB As String)
            templateType = type
            columnName = colname
            TipoCampo = _TipoCampo
            CampoDB = _CampoDB
        End Sub
        Public Sub New(ByVal type As DataControlRowType, _
           ByVal colname As String, ByVal _TipoCampo As Type, ByVal _CampoDB As String, ByVal _ImageUrl As String)
            templateType = type
            columnName = colname
            TipoCampo = _TipoCampo
            CampoDB = _CampoDB
            ImageUrl = _ImageUrl
        End Sub
        Public Sub New(ByVal type As DataControlRowType, _
                     ByVal colname As String, ByVal _TipoCampo As Type, ByVal _CampoDB As String, _
                     ByVal _FormatValue As String, ByVal _ImageUrl As String)
            templateType = type
            columnName = colname
            TipoCampo = _TipoCampo
            CampoDB = _CampoDB
            FormatValue = _FormatValue
            ImageUrl = _ImageUrl
        End Sub
        Public Sub New(ByVal type As DataControlRowType, _
                     ByVal colname As String, ByVal _TipoCampo As Type, ByVal _CampoDB As String, _
                     ByVal _Url As String, ByVal _ImageUrl As String, ByVal _Target As String)
            templateType = type
            columnName = colname
            TipoCampo = _TipoCampo
            CampoDB = _CampoDB
            Url = _Url
            ImageUrl = _ImageUrl
            Target = _Target
        End Sub
        Public Sub InstantiateIn(ByVal container As System.Web.UI.Control) Implements System.Web.UI.ITemplate.InstantiateIn

            Select Case templateType

                Case DataControlRowType.Header
                    Dim lc As New Literal()
                    lc.Text = "<b>" + columnName + "</b>"
                    container.Controls.Add(lc)
                Case DataControlRowType.DataRow
                    Dim hl As IGeControllo = Activator.CreateInstance(TipoCampo)
                    DirectCast(hl, Control).ID = columnName
                    AddHandler DirectCast(hl, Control).DataBinding, New EventHandler(AddressOf hl_DataBinding)
                    Select Case True
                        Case GetType(GeHyperLink).IsAssignableFrom(TipoCampo)
                            DirectCast(hl, GeHyperLink).ImageUrl = ImageUrl
                        Case (GetType(GeLinkButton).IsAssignableFrom(TipoCampo))
                            DirectCast(hl, GeLinkButton).ImageUrl = ImageUrl

                        Case GetType(GeCheckBox).IsAssignableFrom(TipoCampo)
                            hl.SolaLettura = True
                    End Select

                    container.Controls.Add(hl)
            End Select
        End Sub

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
        Private Sub hl_DataBinding(ByVal sender As Object, ByVal e As EventArgs)
            Dim hl As IGeControllo = DirectCast(sender, IGeControllo)
            Dim row As GridViewRow = DirectCast(DirectCast(hl, Control).NamingContainer, GridViewRow)
            If TryCast(hl, GeLinkButton) IsNot Nothing Then
                Dim btn As LinkButton = DirectCast(hl, LinkButton)
                btn.CausesValidation = False
                btn.CommandArgument = LeggiProprieta(row.DataItem, CampoDB)
                AddHandler btn.Command, New CommandEventHandler(AddressOf ClickButton)
            ElseIf TryCast(hl, GeHyperLink) IsNot Nothing Then
                Dim Ghl As GeHyperLink = DirectCast(hl, GeHyperLink)
                Ghl.NavigateUrl = String.Format(Me.Url, LeggiProprieta(row.DataItem, CampoDB))
                Ghl.Target = Me.Target
            Else
                Dim valore As String = ""
                If Not String.IsNullOrEmpty(FormatValue) Then
                    valore = FormatValue.Replace("{0}", DataBinder.Eval(row.DataItem, CampoDB))
                Else
                    valore = LeggiProprieta(row.DataItem, CampoDB)
                End If
                hl.ValoreDB = valore
            End If

        End Sub
        Public Delegate Sub SelezioneHandler(ByVal sender As Object, ByVal ID As Object)
        Public Event Selezione As SelezioneHandler
        Protected Sub ClickButton(ByVal sender As Object, ByVal e As CommandEventArgs)
            RaiseEvent Selezione(sender, e.CommandArgument)
        End Sub


    End Class
End Namespace