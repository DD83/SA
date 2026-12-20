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

Public Class AgCliente
    Inherits PaginaBase
    Private StringaDiConnessione As String = ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.Page.UnobtrusiveValidationMode = System.Web.UI.UnobtrusiveValidationMode.None
        If Not IsPostBack Then
            ddl_agTipoVeicTariffe.DataSource = Get_TipoVeicTariffe()
            ddl_agTipoVeicTariffe.DataBind()

            ddl_AgAssicurazioni.DataSource = Get_AgAssicurazioni()
            ddl_AgAssicurazioni.SelectedIndex = 1
            ddl_AgAssicurazioni.DataBind()

            Try
                hIdAgCliente.Value = SAApplication.Utility.Crypt.DecryptQueryString(Request.Params("idAgCli"))
                hIdAgVeicolo.Value = SAApplication.Utility.Crypt.DecryptQueryString(Request.Params("idAgVeic"))

            Catch ex As Exception
                'hIdAgCliente.Value = Nothing
                'hIdAgVeicolo.Value = Nothing
            End Try

            If Not String.IsNullOrWhiteSpace(hIdAgCliente.Value) Then
                lbIdAgCliente.Text = hIdAgCliente.Value
                Binda()
            Else
                lbIdAgCliente.Text = "N/A  (l'identificativo verrà assegnato al primo salvataggio)"
            End If

            'ddl_agTipoVeicTariffe.SelectedValue = ""
        End If
    End Sub


    Public Overloads Sub Salva()

        Dim tmpSP As String = If(hIdAgCliente.Value = "", "pAgInsertClienteVeicolo", "pAgUpdateClienteVeicolo")

        Using conn As New SqlConnection(ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString)
            Using cmd As New SqlCommand With {
                                            .Connection = conn,
                                            .CommandText = tmpSP,
                                            .CommandType = CommandType.StoredProcedure
                                            }
                cmd.Parameters.Add("@IdUtenteAgente", SqlDbType.BigInt).Value = SicurezzaUtente.IdentitaCorrente.ID
                cmd.Parameters.Add("@Cognome", SqlDbType.VarChar).Value = txt_cognome.Text
                cmd.Parameters.Add("@Nome", SqlDbType.VarChar).Value = txt_nome.Text
                cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = txt_email.Text
                cmd.Parameters.Add("@Password", SqlDbType.VarChar).Value = ""
                cmd.Parameters.Add("@TelefonoFisso", SqlDbType.VarChar).Value = txt_telefono.Text
                cmd.Parameters.Add("@Cellulare", SqlDbType.VarChar).Value = txt_Cellulare.Text
                cmd.Parameters.Add("@DataNascita", SqlDbType.VarChar).Value = txt_DataNascita.Text
                cmd.Parameters.Add("@LuogoNascita", SqlDbType.VarChar).Value = txt_LuogoNascita.Text
                cmd.Parameters.Add("@LuogoResidenza", SqlDbType.VarChar).Value = txt_LuogoResidenza.Text
                cmd.Parameters.Add("@IndirizzoResidenza", SqlDbType.VarChar).Value = txt_IndirizzoResidenza.Text
                cmd.Parameters.Add("@AppAbilitata", SqlDbType.VarChar).Value = 1
                cmd.Parameters.Add("@CodFiscale", SqlDbType.VarChar).Value = txt_CodFiscale.Text
                cmd.Parameters.Add("@idAgTipoVeicTariffe", SqlDbType.VarChar).Value = ddl_agTipoVeicTariffe.SelectedValue
                cmd.Parameters.Add("@Targa", SqlDbType.VarChar).Value = txt_Targa.Text
                cmd.Parameters.Add("@Marca", SqlDbType.VarChar).Value = txt_Marca.Text
                cmd.Parameters.Add("@Modello", SqlDbType.VarChar).Value = txt_Modello.Text
                cmd.Parameters.Add("@idAssicurazione", SqlDbType.Int).Value = ddl_AgAssicurazioni.SelectedValue
                cmd.Parameters.Add("@CAP", SqlDbType.VarChar).Value = txt_CAPResidenza.Text
                cmd.Parameters.Add("@Soccorritore", SqlDbType.VarChar).Value = txt_Soccorritore.Text
                cmd.Parameters.Add("@AltriServizi", SqlDbType.VarChar).Value = txt_AltriServizi.Text
                cmd.Parameters.Add("@IdAgCliente", SqlDbType.BigInt)
                cmd.Parameters.Add("@IdAgVeicolo", SqlDbType.Int)

                If hIdAgCliente.Value <> "" Then
                    cmd.Parameters("@IdAgCliente").Value = hIdAgCliente.Value
                    cmd.Parameters("@IdAgVeicolo").Value = hIdAgVeicolo.Value
                Else
                    cmd.Parameters("@IdAgCliente").Direction = ParameterDirection.Output
                    cmd.Parameters("@IdAgVeicolo").Direction = ParameterDirection.Output
                End If

                Try
                    conn.Open()
                    cmd.ExecuteNonQuery()
                Catch ex As Exception
                    Throw
                End Try

                If hIdAgCliente.Value = "" Then
                    lbIdAgCliente.Text = cmd.Parameters("@IdAgCliente").Value
                    hIdAgCliente.Value = cmd.Parameters("@IdAgCliente").Value
                    hIdAgVeicolo.Value = cmd.Parameters("@IdAgVeicolo").Value
                End If
            End Using
        End Using

      

    End Sub

    Private Function Get_TipoVeicTariffe() As DataTable
        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select idAgTipoVeicTariffe,TipoVeicTariffa from vAgTipoVeicTariffe order by idAgTipoVeicTariffe"
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using
        'dt.Rows.InsertAt(dt.NewRow, 0)
        Return dt
    End Function

    Private Function Get_AgAssicurazioni() As DataTable
        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select va.IDAssicurazione,va.Nominativo from VistaAssicurazioni va,CollegamentiFornitoriAssicurazioni cfa,Fornitori f,Utenti u where va.IDAssicurazione=cfa.idassicurazione and cfa.IDFornitore=f.IDFornitore and f.IDUtente=u.idutente and u.idutente=" & SicurezzaUtente.IdentitaCorrente.ID
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using

            If dt Is Nothing OrElse Not dt.Rows.Count > 0 Then
                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                    cmd.CommandText = "select va.IDAssicurazione,va.Nominativo from VistaAssicurazioni va where va.Nominativo not like '0 %' order by va.Nominativo"
                    Using a As New SqlClient.SqlDataAdapter(cmd)
                        a.Fill(dt)
                    End Using
                End Using
            End If

        End Using
        'dt.Rows.InsertAt(dt.NewRow, 0)
        Return dt
    End Function

    Private Sub BTN_Salva_Click(sender As Object, e As EventArgs) Handles BTN_Salva.Click
        Salva()
    End Sub


    Private Sub btnAventi_Click(sender As Object, e As EventArgs) Handles btnAventi.Click
        Salva()
        Response.Redirect(String.Format("~/SitoEsterno/Agenzie/AgClienteStep2.aspx?CodFun=StEstAgStep2&idAgCli={0}&idAgVeic={1}",
                                        SAApplication.Utility.Crypt.EncryptQueryString(hIdAgCliente.Value),
                                        SAApplication.Utility.Crypt.EncryptQueryString(hIdAgVeicolo.Value)
                                        )
                                    )
    End Sub


    Public Overloads Sub Binda()
        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select top 1 * from vAgClientiVeicoli where idAgCliente=@idAgCliente and idAgVeicolo=@idAgVeicolo"
                cmd.Parameters.AddWithValue("@idAgCliente", hIdAgCliente.Value)
                cmd.Parameters.AddWithValue("@idAgVeicolo", hIdAgVeicolo.Value)
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using

        If dt.Rows.Count > 0 Then

            Dim dr As DataRow = dt.Rows(0)

            'hIdAgVeicolo.Value = dr("IdAgVeicolo")
            txt_nome.Text = dr("nome")
            txt_cognome.Text = dr("cognome")
            txt_DataNascita.Text = dr("datanascita")
            txt_LuogoNascita.Text = dr("luogonascita")
            txt_LuogoResidenza.Text = dr("luogoresidenza")
            txt_IndirizzoResidenza.Text = dr("indirizzoresidenza")
            txt_CAPResidenza.Text = dr("CAP")
            txt_CodFiscale.Text = dr("codfiscale")
            txt_Cellulare.Text = dr("cellulare")
            txt_email.Text = dr("email")
            txt_telefono.Text = dr("telefonofisso")
            txt_Targa.Text = dr("targa")
            txt_Marca.Text = dr("marca")
            txt_Modello.Text = dr("modello")
            txt_Soccorritore.Text = dr("Soccorritore")
            txt_AltriServizi.Text = dr("AltriServizi")

            ddl_agTipoVeicTariffe.SelectedValue = dr("idAgTipoVeicTariffe")

        End If

    End Sub

End Class