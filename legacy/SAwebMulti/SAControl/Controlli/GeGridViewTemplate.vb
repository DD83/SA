Imports System.Web.UI.WebControls
Imports System.Web.UI
Namespace Controlli
    Public Class GeGridViewTemplate
        Implements ITemplate

        Private templateType As DataControlRowType
        Private columnName As String
        Private columnType As Type
        Private _LinkButton As GeLinkButton
        Sub New(ByVal type As DataControlRowType, ByVal colname As String)

            templateType = type
            columnName = colname

        End Sub
        Sub New(ByVal colname As String, ByVal coltype As Type)

            templateType = DataControlRowType.DataRow
            columnName = colname
            columnType = coltype

        End Sub
        Sub New(ByVal colname As String, ByVal _lb As GeLinkButton)
            templateType = DataControlRowType.DataRow
            columnName = colname
            _LinkButton = _lb
            columnType = _LinkButton.GetType

        End Sub
        Sub InstantiateIn(ByVal container As System.Web.UI.Control) _
          Implements ITemplate.InstantiateIn

            ' Create the content for the different row types.
            Select Case templateType

                Case DataControlRowType.Header
                    Dim lc As New Literal
                    lc.Text = "<b>" & columnName & "</b>"
                    container.Controls.Add(lc)

                Case DataControlRowType.DataRow
                    Dim _Control As Control
                    If columnType Is Nothing Then
                        _Control = New Label
                    Else
                        _Control = Activator.CreateInstance(columnType)
                    End If
                    AddHandler _Control.DataBinding, AddressOf Field_DataBinding
                    container.Controls.Add(_Control)

                Case Else

            End Select

        End Sub

        Private Sub Field_DataBinding(ByVal sender As Object, ByVal e As EventArgs)
            Dim l As Control = CType(sender, Control)
            Dim row As GridViewRow = CType(l.NamingContainer, GridViewRow)
            If TryCast(l, GeLinkButton) IsNot Nothing Then
                CType(l, GeLinkButton).PostBackUrl = _LinkButton.PostBackUrl.Replace("{0}", DataBinder.Eval(row.DataItem, columnName).ToString())
                CType(l, GeLinkButton).Text = DataBinder.Eval(row.DataItem, columnName).ToString()
            Else
                CType(l, IGeControllo).ValoreDB = DataBinder.Eval(row.DataItem, columnName).ToString()
            End If
        End Sub

        
    End Class
End Namespace
