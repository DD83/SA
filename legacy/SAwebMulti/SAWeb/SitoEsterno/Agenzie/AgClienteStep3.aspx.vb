Imports System
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports SAApplication.Utility
Imports SAApplication
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Controller
Imports SAControl.Controlli
Imports SAControl
Imports SAControl.Componenti
Imports SAApplication.Eccezioni
Imports SAApplication.Controller.Supporto 'ae
Imports System.Data.SqlClient

Public Class AgClienteStep3
    Inherits PaginaBase

    Private StringaDiConnessione As String = ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.Page.UnobtrusiveValidationMode = System.Web.UI.UnobtrusiveValidationMode.None

        lbErrore.Visible = False
        If Not IsPostBack Then
            Try
                hIdAgCliente.Value = SAApplication.Utility.Crypt.DecryptQueryString(Request.Params("idAgCli"))
                hIdAgVeicolo.Value = SAApplication.Utility.Crypt.DecryptQueryString(Request.Params("idAgVeic"))
            Catch ex As Exception
                hIdAgCliente.Value = Nothing
                hIdAgVeicolo.Value = Nothing
            End Try

            If hIdAgCliente.Value IsNot Nothing AndAlso hIdAgCliente.Value <> "" Then
                lbIdAgCliente.Text = hIdAgCliente.Value
                Binda()
            Else
                lbIdAgCliente.Text = "ERORRE: Identificativo cliente non valido"
            End If

        End If

    End Sub

    Public Overloads Sub Binda()
        Dim tRetValue As SqlParameter
        Dim tRetValue2 As SqlParameter
        Dim tRetValue3 As SqlParameter


        'generazione Record Fattura
        Using conn As New SqlConnection(StringaDiConnessione)
            Using cmd As New SqlCommand With {
                                            .Connection = conn,
                                            .CommandText = "pAgGeneraFattura",
                                            .CommandType = CommandType.StoredProcedure
                                            }
                cmd.Parameters.Add("@IdUtenteAgente", SqlDbType.BigInt).Value = SicurezzaUtente.IdentitaCorrente.ID
                cmd.Parameters.Add("@IdAgCliente", SqlDbType.BigInt).Value = hIdAgCliente.Value
                cmd.Parameters.Add("@IdAgVeicolo", SqlDbType.Int).Value = hIdAgVeicolo.Value

                tRetValue = New SqlParameter("@IdAgFattura", SqlDbType.Int)
                tRetValue.Direction = ParameterDirection.Output
                cmd.Parameters.Add(tRetValue)

                tRetValue2 = New SqlParameter("@AgNumFattura", SqlDbType.NVarChar, 50)
                tRetValue2.Direction = ParameterDirection.Output
                cmd.Parameters.Add(tRetValue2)

                tRetValue3 = New SqlParameter("@idRisorsaModulo", SqlDbType.Int)
                tRetValue3.Direction = ParameterDirection.Output
                cmd.Parameters.Add(tRetValue3)

                Try
                    hIdAgFattura.Value = ""
                    conn.Open()
                    cmd.ExecuteNonQuery()
                    hIdAgFattura.Value = tRetValue.Value    'identificativo univoco della fattura

                    'hIdAgFattura.Value = 3  ' per debug

                    If hIdAgFattura.Value <> "" Then
                        'lbFattura.Text = tRetValue2.Value   'numero della fattura
                        'lbFattura.Visible = True
                        hl_ApriFattura.Text = ""

                        Dim idRisorsa As Integer = GeneraPdfFattura(hIdAgFattura.Value)
                        hl_ApriFattura.NavigateUrl = String.Format("~/Handler/VisualizzaRisorsa.ashx?idRisorsa={0}",
                                                                 SAApplication.Utility.Crypt.EncryptQueryString(idRisorsa)
                                                                 )

                        hl_ApriFattura.Text = "Fattura " & tRetValue2.Value
                        hl_ApriFattura.Visible = True

                        hl_ApriModulo.NavigateUrl = String.Format("~/Handler/VisualizzaRisorsa.ashx?idRisorsa={0}",
                                         SAApplication.Utility.Crypt.EncryptQueryString(tRetValue3.Value)
                                         )

                        Dim Script As New StringBuilder
                        'Script.AppendLine("PopUp('" & hl_ApriFattura.NavigateUrl & "','Fattura_" & hl_ApriFattura.Text & "');")
                        'ScriptManager.RegisterClientScriptBlock(Page, Me.GetType(), "SCRIPT", Script.ToString, True)

                        Dim Path As String = Varie.RootApplicazione & String.Format("/Handler/VisualizzaRisorsa.ashx?idRisorsa={0}",
                                                                 SAApplication.Utility.Crypt.EncryptQueryString(idRisorsa)
                                                                 )
                        Script.AppendLine("window.open('" & Path & "','Fattura" & idRisorsa.ToString() & "');")

                        ScriptManager.RegisterClientScriptBlock(Page, Me.GetType(), "SCRIPT", Script.ToString, True)


                    End If
                Catch ex As Exception
                    lbErrore.Text = ex.ToString()
                    lbErrore.Visible = True
                    'Throw ex
                Finally
                    conn.Close()
                End Try

            End Using
        End Using

    End Sub

    Public Function GeneraPdfFattura(idAgFattura As Integer) As Integer
        Dim idRisorsaImmagine As Integer = 0

        Dim dm As New DataManager
        Try

            dm.BeginTrans()

            Dim Report As String
            Report = "FatturaAgenziaAssicurativa"
            Dim _DS As DataSet = dm.GetDataSet("select * from AgFatture where idAgFattura=" & idAgFattura)
            If _DS IsNot Nothing Then
                _DS.Tables(0).TableName = "Fattura"

                Dim _Stampa As New Stampa
                _Stampa.Risorsa.NomeFile = Report & "_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
                _Stampa.Risorsa.Chiave1 = idAgFattura 'SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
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

End Class