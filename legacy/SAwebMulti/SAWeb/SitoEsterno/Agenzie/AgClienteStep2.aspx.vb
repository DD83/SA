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

Public Class AgClienteStep2
    Inherits PaginaBase

    Private StringaDiConnessione As String = ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.Page.UnobtrusiveValidationMode = System.Web.UI.UnobtrusiveValidationMode.None

        BTN_Fattura.Enabled = True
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

        btnIndietro.NavigateUrl = "~/SitoEsterno/Agenzie/AgCliente.aspx?CodFun=SitEstAgNewCli" & _
                    "&idAgCli=" & SAApplication.Utility.Crypt.EncryptQueryString(hIdAgCliente.Value) & _
                    "&idAgVeic=" & SAApplication.Utility.Crypt.EncryptQueryString(hIdAgVeicolo.Value)

        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select top 1 * from vAgClientiVeicoli where idAgCliente=@idAgCliente"
                cmd.Parameters.AddWithValue("@idAgCliente", hIdAgCliente.Value)
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using

        If dt.Rows.Count > 0 Then

            Dim dr As DataRow = dt.Rows(0)

            hIdAgVeicolo.Value = dr("IdAgVeicolo")
            txt_nome.Text = dr("nome")
            txt_cognome.Text = dr("cognome")
            txt_DTNascita.Text = dr("datanascita")
            txt_LuogoNascita.Text = dr("luogonascita")
            txt_LuogoResidenza.Text = dr("luogoresidenza")
            txt_IndirizzoResidenza.Text = dr("indirizzoresidenza")
            txt_CAPResidenza.Text = dr("CAP")
            txt_CodFiscale.Text = dr("codfiscale")
            txt_Cellulare.Text = dr("cellulare")
            txt_email.Text = dr("email")
            txt_telefono.Text = dr("telefonofisso")
            txt_DTInizioCopertura.Text = dr("dataregistrazione")
            txt_Targa.Text = dr("targa")
            txt_Marca.Text = dr("marca")
            txt_Modello.Text = dr("modello")
            txt_assicurazione.Text = dr("Nominativo")
            txt_Soccorritore.Text = dr("Soccorritore")
            txt_AltriServizi.Text = dr("AltriServizi")
            txt_agTipoVeicTariffe.Text = dr("TipoVeicTariffa")
            txt_TotFattura.Text = dr("TotFattura")
            hIdRisorsaImmagineModulo.Value = dr("IdRisorsaModulo")

            Dim idRisorsa As Integer = GeneraPdfModulo(hIdAgCliente.Value, hIdRisorsaImmagineModulo.Value)
            hIdRisorsaImmagineModulo.Value = idRisorsa
            hl_ApriModulo.NavigateUrl = String.Format("~/Handler/VisualizzaRisorsa.ashx?idRisorsa={0}",
                                                     SAApplication.Utility.Crypt.EncryptQueryString(idRisorsa)
                                                     )

        End If

    End Sub


    Public Function GeneraPdfModulo(idAgCliente As Integer, idRisorsa As Integer) As Integer
        Dim idRisorsaImmagine As Integer = 0

        Dim dm As New DataManager
        Try

            dm.BeginTrans()

            If idRisorsa > 0 Then
                'cancelllo il modulo se già esistente
                dm.ExSql("delete VistaRisorse where idRisorsaImmagine=" & idRisorsa)
            End If
            Dim Report As String
            Report = "AgModuloAdesione"
            Dim _DS As DataSet = dm.GetDataSet("select top 1 * from vAgClientiVeicoli where idAgCliente=" & idAgCliente)
            If _DS IsNot Nothing Then
                _DS.Tables(0).TableName = "Fattura"

                Dim _Stampa As New Stampa
                _Stampa.Risorsa.NomeFile = Report & "_" & SicurezzaUtente.IdentitaCorrente.ID.ToString & ".pdf"
                _Stampa.Risorsa.Chiave1 = idAgCliente 'SicurezzaUtente.IdentitaCorrente.IdCommittente.ToString
                _Stampa.Risorsa.Chiave2 = SicurezzaUtente.IdentitaCorrente.ID.ToString
                _Stampa.Risorsa.Chiave3 = Report
                _Stampa.Risorsa.Chiave4 = "pdf"
                Dim d As New Controller.DocumentoController
                _Stampa.Risorsa = d.Stampa(_Stampa.Risorsa, Report & ".rdlc", _DS, True)

                idRisorsaImmagine = _Stampa.Risorsa.ID
                dm.ExSql("update agClienti set idRisorsaModulo=" & idRisorsaImmagine & " where idAgCliente=" & idAgCliente)

                'Dim Script As New StringBuilder
                'Dim Path As String = Varie.RootApplicazione & _Stampa.Risorsa.GetUrl(True)
                'Script.AppendLine("PopUp('" & Path & "','" & _Stampa.Risorsa.NomeFileSenzaEstensione & "');")

                'System.Web.UI.ScriptManager.RegisterClientScriptBlock(GePannello1, Me.GetType(), "SCRIPT", Script.ToString, True)
            End If
            dm.CommitTrans()

        Catch ex As Exception
            dm.RollbackTrans()
            BTN_Fattura.Enabled = False
            lbErrore.Text = ex.ToString()
            lbErrore.Visible = True
            idRisorsaImmagine = 0
        Finally
            dm.Dispose()
        End Try


        Return idRisorsaImmagine

    End Function


    Private Sub BTN_Fattura_Click(sender As Object, e As EventArgs) Handles BTN_Fattura.Click

        If Not chk_Contratto.Checked Or Not chk_InfoPrivacy.Checked Or Not chk_ModuloAdesione.Checked Then
            lbErrore.Text = "E' obbligatorio confermate di aver stampato e firmato tutti i documenti."
            lbErrore.Visible = True
        Else
            Response.Redirect("~/SitoEsterno/Agenzie/AgClienteStep3.aspx?CodFun=StEstAgStep3&idAgCli=" & _
                SAApplication.Utility.Crypt.EncryptQueryString(hIdAgCliente.Value) & _
                "&idAgVeic=" & SAApplication.Utility.Crypt.EncryptQueryString(hIdAgVeicolo.Value))
        End If
    End Sub

End Class

