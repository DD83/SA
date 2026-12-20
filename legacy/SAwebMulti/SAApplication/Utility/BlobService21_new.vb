Imports System.IO
Imports Azure.Storage.Blobs
Imports Azure.Storage.Blobs.Models

Public Class BlobService


    Private blobStorage As BlobServiceClient


    Public Sub New(accountName As String, sharedKey As String)
        If String.IsNullOrEmpty(accountName) Or String.IsNullOrEmpty(sharedKey) Then
            Throw New ArgumentNullException()
        End If

        blobStorage = New BlobServiceClient(String.Format("DefaultEndpointsProtocol=https;AccountName={0};AccountKey={1};EndpointSuffix=core.windows.net", accountName, sharedKey))

    End Sub



    Public Sub UploadBlobByByteArray(ContainerName As String, BlobName As String, ByteRisorsa As Byte())
        Try
            Dim container As BlobContainerClient = blobStorage.GetBlobContainerClient(ContainerName)

            Dim blobRef As BlobClient = container.GetBlobClient(BlobName)

            Try

                Dim memStream As MemoryStream
                memStream = New MemoryStream()
                memStream.Write(ByteRisorsa, 0, ByteRisorsa.Length - 1)
                memStream.Position = 0

                blobRef.Upload(memStream, True)

            Catch ex As Exception
                'RaiseEvent UploadBlobError(Me, New BlobServiceEventArgs(blobRef))
                Throw ex
            End Try

        Catch ex As Exception
            Throw ex
        End Try
    End Sub


    Public Sub UploadBlobs(ContainerName As String, BlobList As List(Of String))
        UploadBlobs(ContainerName, BlobList.ToArray)
    End Sub

    Public Sub UploadBlobs(ContainerName As String, BlobList As String())
        Try
            Dim container As BlobContainerClient = blobStorage.GetBlobContainerClient(ContainerName)

            Dim UltimaModifica As DateTimeOffset
            Dim UltimaModificaAZ As DateTimeOffset
            For Each Blob As String In BlobList
                Dim blobRef As BlobClient = container.GetBlobClient(Blob)
                Try
                    Dim prop As BlobProperties = blobRef.GetProperties()
                    UltimaModificaAZ = prop.LastModified
                Catch ex As Exception
                    UltimaModificaAZ = CDate("1900/01/01")
                End Try

                If (UltimaModifica > UltimaModificaAZ) Then
                    Try
                        blobRef.Upload(Blob, True)
                    Catch ex As Exception
                        Throw ex
                    End Try
                End If

            Next
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UploadBlob(ContainerName As String, BlobName As String, ByRef tStream As System.IO.Stream)
        Try
            Dim container As BlobContainerClient = blobStorage.GetBlobContainerClient(ContainerName)
            Dim blobRef As BlobClient = container.GetBlobClient(BlobName)
            tStream.Position = 0
            blobRef.Upload(tStream, True)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub UploadBlobDaDisco(ContainerName As String, BlobName As String, ByRef tStream As System.IO.Stream)
        Dim UltimaModifica As DateTimeOffset = Now
        Dim UltimaModificaAZ As DateTimeOffset
        Dim fi As FileInfo

        Try
            fi = New FileInfo(BlobName)
            UltimaModifica = fi.LastWriteTimeUtc
            If UltimaModifica < CDate("1900/01/01") Then UltimaModifica = Now

            Dim container As BlobContainerClient = blobStorage.GetBlobContainerClient(ContainerName)
            Dim blobRef As BlobClient = container.GetBlobClient(BlobName)

            Try
                Dim prop As BlobProperties = blobRef.GetProperties()
                UltimaModificaAZ = prop.LastModified
            Catch ex As Exception
                UltimaModificaAZ = CDate("1900/01/01")
            End Try

            If (UltimaModifica > UltimaModificaAZ) Then
                blobRef.Upload(tStream, True)
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub DownloadBlob(containerName As String,
                            BlobName As String,
                            ByRef fs As IO.FileStream
                            )
        Dim container As BlobContainerClient = blobStorage.GetBlobContainerClient(containerName)

        Dim blockBlob As BlobClient = container.GetBlobClient(BlobName)

        blockBlob.DownloadTo(fs)
    End Sub

    Public Sub DownloadBlob(containerName As String,
                            BlobName As String,
                            ByRef ms As MemoryStream
                            )
        Dim container As BlobContainerClient = blobStorage.GetBlobContainerClient(containerName)

        Dim blockBlob As BlobClient = container.GetBlobClient(BlobName)

        blockBlob.DownloadTo(ms)
    End Sub

    Public Function GetRisorsaAZURE(idRisorsa As String) As Byte()
        Dim bytelength As Long = 1000000

        Dim azurecfg As Controller.Supporto.RisorsaController.AzureConfig
        azurecfg = Controller.Supporto.RisorsaController.get_azureConfig("SaApplication")

        Dim container As BlobContainerClient = blobStorage.GetBlobContainerClient(azurecfg.Container)
        Dim blockBlob As BlobClient = container.GetBlobClient(idRisorsa)
        Dim memStream As MemoryStream = New MemoryStream()

        blockBlob.DownloadTo(memStream)

        Return memStream.ToArray()
    End Function

    Public Shared Function GetRisorsaAZUREbyNome(Nome As String) As Byte()
        Dim azurecfg As Controller.Supporto.RisorsaController.AzureConfig
        azurecfg = Controller.Supporto.RisorsaController.get_azureConfig("SaApplication")
        Dim bs As New BlobService(azurecfg.AccountName, azurecfg.AccountKey)
        Dim byterisorsa As Byte() = bs.GetRisorsaAZURE(Nome)

        Return byterisorsa
    End Function

    Private Shared Function getMimeType(fileName As String) As String
        Dim mimeType As String = "application/unknown"
        Dim fileExtension = System.IO.Path.GetExtension(fileName).ToLower()
        Dim registryKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(fileExtension)
        If registryKey IsNot Nothing And registryKey.GetValue("Content Type") IsNot Nothing Then
            mimeType = registryKey.GetValue("Content Type").ToString
        End If
        Return mimeType
    End Function

    Public Sub UpdateBlob(ContainerName As String, BlobName As String, ByRef tStream As System.IO.Stream)

        Try
            Dim container As BlobContainerClient = blobStorage.GetBlobContainerClient(ContainerName)
            Dim blobRef As BlobClient = container.GetBlobClient(BlobName)

            blobRef.Upload(tStream, True)

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Public Sub DeleteBlob(ContainerName As String, BlobName As String)
        Try
            Dim container As BlobContainerClient = blobStorage.GetBlobContainerClient(ContainerName)
            Dim blobRef As BlobClient = container.GetBlobClient(BlobName)

            blobRef.Delete()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Function BlobExists(containerName As String, idRisorsa As String) As Boolean
        Dim container As BlobContainerClient = blobStorage.GetBlobContainerClient(containerName)    
        Dim blockBlob As BlobClient = container.GetBlobClient(idRisorsa)

        Return blockBlob.Exists()

    End Function
End Class
