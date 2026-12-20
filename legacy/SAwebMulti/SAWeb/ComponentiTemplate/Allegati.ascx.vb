'Imports FileUpload = GretaAjaxWidgets.WebWidgets.CommunityExtensions.FileUpload
Imports SAApplication.Oggetti.Supporto
Partial Public Class Allegati
    Inherits System.Web.UI.UserControl
    Private _ElementoFascicolo As ElementoFascicolo

    Public Property ElementoFascicolo() As ElementoFascicolo
        Get
            If _ElementoFascicolo Is Nothing Then _ElementoFascicolo = New ElementoFascicolo
            Return _ElementoFascicolo
        End Get
    	Set(ByVal Value As ElementoFascicolo)
    		_ElementoFascicolo = Value
    	End Set
    End Property

    Public Event FinishedUpload()
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
       
    End Sub
    Protected Sub uploadImageButton_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        '    With Me.ElementoFascicolo
        '        .Nota = txt_Nota.Text
        '        .NomeAllegato = System.IO.Path.GetFileName(e.PostedFile.FileName)
        '        .ByteAllegato = SAApplication.Utility.FileSystem.ConverteStreamInByteArray(e.PostedFile.InputStream)
        '        .DataCreazione = Now.Subtract(TimeSpan.FromHours(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings("Fuso"))))
        '        .IdUtenteCreazione = SicurezzaUtente.IdentitaCorrente.ID
        '    End With
        '    RaiseEvent FinishedUpload()

        'End Sub
        'Protected Sub fileUpload_OnUploadFinished(ByVal sender As Object, ByVal e As EventArgs)
        '    winFileUpload.Visible = False

        'End Sub
        'Protected Sub uploadImageButton_Click(ByVal sender As Object, ByVal e As EventArgs)
        '    winFileUpload.Visible = True
        'End Sub

        'Protected Sub winFileUpload_Closing(ByVal sender As Object, ByVal e As GretaAjaxWidgets.WebWidgets.Extensions.Window.WindowClosingEventArgs) Handles winFileUpload.Closing
        '    winFileUpload.Visible = False

    End Sub
End Class