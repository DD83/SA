Namespace Controller
    Public Class CartaServiziController


        Public Shared Function GeneraPdfFattura(idAgFattura As Integer, _IsCartaOmaggio As Boolean, idIdentitaCorrente As String) As Integer
            Dim idRisorsaImmagine As Integer = 0

            Dim dm As New DataManager
            Try

                dm.BeginTrans()

                Dim Report As String

                If _IsCartaOmaggio Then
                    Report = "AgModuloAdesione"
                Else
                    Report = "FatturaAgenziaAssicurativa"
                End If

                Dim _DS As DataSet = dm.GetDataSet("select *, '' as NumNotaDiCredito , '' as DataNotaDiCredito from AgFatture where idAgFattura=" & idAgFattura)
                If _DS IsNot Nothing Then
                    _DS.Tables(0).TableName = "Fattura"

                    Dim _Stampa As New SAApplication.Oggetti.Supporto.Stampa
                    _Stampa.Risorsa.NomeFile = Report & "_" & idIdentitaCorrente & ".pdf"
                    _Stampa.Risorsa.Chiave1 = idAgFattura 'SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                    _Stampa.Risorsa.Chiave2 = idIdentitaCorrente
                    _Stampa.Risorsa.Chiave3 = Report
                    _Stampa.Risorsa.Chiave4 = "pdf"
                    Dim d As New Controller.DocumentoController
                    _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, Report & ".rdlc", _DS, True)

                    idRisorsaImmagine = _Stampa.Risorsa.ID
                    dm.ExSql("update agFatture set idRisorsaImmagine=" & idRisorsaImmagine & " where idAgFattura=" & idAgFattura)

                    'Dim Script As New StringBuilder
                    'Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
                    'Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

                    'System.Web.UI.ScriptManager.RegisterClientScriptBlock(GePannello1, Me.GetType(), "SCRIPT", Script.ToString, True)
                End If
                dm.CommitTrans()

            Catch ex As Exception
                dm.RollbackTrans()
            Finally
                dm.Dispose()
            End Try


            Return idRisorsaImmagine

        End Function


        Public Shared Function GeneraPdfCartaServizi(idAgFattura As Integer, idIdentitaCorrente As String) As Integer
            Dim idRisorsaImmagine As Integer = 0

            Dim dm As New DataManager
            Try

                dm.BeginTrans()

                Dim Report As String
                Report = "CartaServizi"
                Dim _par As New SqlClient.SqlParameter("@IdAgFattura", idAgFattura)
                Dim _DS As DataSet = dm.GetDataSetByProcedure("dbo.pAgGetFatturaByID", _par)

                If _DS IsNot Nothing Then
                    _DS.Tables(0).TableName = "CartaServizi"

                    Dim _Stampa As New SAApplication.Oggetti.Supporto.Stampa
                    _Stampa.Risorsa.NomeFile = Report & "_" & idIdentitaCorrente & ".pdf"
                    _Stampa.Risorsa.Chiave1 = idAgFattura 'SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                    _Stampa.Risorsa.Chiave2 = idIdentitaCorrente
                    _Stampa.Risorsa.Chiave3 = Report
                    _Stampa.Risorsa.Chiave4 = "pdf"
                    Dim d As New Controller.DocumentoController
                    _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, Report & ".rdlc", _DS, True)

                    idRisorsaImmagine = _Stampa.Risorsa.ID
                    dm.ExSql("update agFatture set idRisorsaCS=" & idRisorsaImmagine & " where idAgFattura=" & idAgFattura)
                End If
                dm.CommitTrans()

            Catch ex As Exception
                dm.RollbackTrans()
            Finally
                dm.Dispose()
            End Try


            Return idRisorsaImmagine

        End Function

    End Class
End Namespace