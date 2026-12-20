Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.IO
Imports System.Text
Imports System.Drawing
Imports System.ComponentModel.Component

Namespace Componenti


    <ToolboxData("<{0}:GePanel runat=server></{0}:GePanel>"), _
    System.Drawing.ToolboxBitmap(GetType(System.Web.UI.WebControls.Panel))> _
    <ParseChildren(False)> _
    <PersistChildren(True)> _
    Public Class GePanel
        Inherits Panel
        Implements INamingContainer

    End Class
End Namespace
