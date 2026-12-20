Imports Microsoft.WindowsAzure.Storage

Public Class BlobServiceEventArgs
    Inherits EventArgs

    Public ReadOnly Property BlobUri As String

    Public ReadOnly Property Blob As Blob.ICloudBlob

    Public Sub New( blob As Blob.ICloudBlob)
        Me.BlobUri = blob.Uri.ToString
        'asd
        Me.Blob = blob
    End Sub
End Class