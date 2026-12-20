Imports SAWeb.Componenti
Imports SAApplication.Utility
'Imports SAApplication.Oggetti.Supporto.Anagrafica
'Imports SAApplication.DataUtility.Serializzazione
'Imports SAApplication.Controller.Supporto.Anagrafica

Partial Class ElementoVerificaVerbaliNewGest
    Inherits PaginaBase

    Private StringaDiConnessione As String = ConfigurationManager.ConnectionStrings("ProduzioneDati").ConnectionString
    Private StringaDiConnessioneFiles As String = ConfigurationManager.ConnectionStrings("ProduzioneFiles").ConnectionString

    Private Property DtVeicoli As DataTable
        Get
            Return Byte2Object(Of DataTable)(ViewState("DtVeicoli"))
        End Get
        Set(value As DataTable)
            ViewState("DtVeicoli") = Object2Byte(value)
        End Set
    End Property
    Private Property DsCLO As DataSet
        Get
            Return Byte2Object(Of DataSet)(ViewState("DsCLO"))
        End Get
        Set(value As DataSet)
            ViewState("DsCLO") = Object2Byte(value)
        End Set
    End Property
    Private Property DsFE As DataSet
        Get
            Return Byte2Object(Of DataSet)(ViewState("DsFE"))
        End Get
        Set(value As DataSet)
            ViewState("DsFE") = Object2Byte(value)
        End Set
    End Property
    Private Property DtInformazioniAggiuntive As DataTable
        Get
            Return Byte2Object(Of DataTable)(ViewState("DtInformazioniAggiuntive"))
        End Get
        Set(value As DataTable)
            ViewState("DtInformazioniAggiuntive") = Object2Byte(value)
        End Set
    End Property
    Private Property DtFascicoloNote As DataTable
        Get
            Return Byte2Object(Of DataTable)(ViewState("DtFascicoloNote"))
        End Get
        Set(value As DataTable)
            ViewState("DtFascicoloNote") = Object2Byte(value)
        End Set
    End Property

    Private Property IdDatiDocPratica As Integer
        Get
            Return ViewState("IdDatiDocPratica")
        End Get
        Set(value As Integer)
            ViewState("IdDatiDocPratica") = value
        End Set
    End Property
    Private Property IdDatiDocTrasparenza As Integer?
        Get
            Return ViewState("IdDatiDocTrasparenza")
        End Get
        Set(value As Integer?)
            ViewState("IdDatiDocTrasparenza") = value
        End Set
    End Property
    Private Property IdDatiDocProforma As Integer?
        Get
            Return ViewState("IdDatiDocProforma")
        End Get
        Set(value As Integer?)
            ViewState("IdDatiDocProforma") = value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.Page.UnobtrusiveValidationMode = System.Web.UI.UnobtrusiveValidationMode.None


       

        If Not IsPostBack Then
            Me.IdDatiDocPratica = Convert.ToInt32(Request.QueryString("IdDatiDoc"))
            Me.IdDatiDocTrasparenza = getIdDatiDocTrasparenza()
            Me.IdDatiDocProforma = GetIdDatiDocProforma()

            'Popolamento liste/campi radio, etc---
            rbl_TipoIncidente.DataSource = GetTipiIncidenti()
            rbl_TipoIncidente.DataBind()
            ddl_StatoAmministrativo.DataSource = GetStatiAmministrativi()
            ddl_StatoAmministrativo.DataBind()
            ddl_DettaglioStatoAmministrativo.DataSource = GetDettagliStatiAmministrativi()
            ddl_DettaglioStatoAmministrativo.DataBind()
            ddl_TipoChiamante.DataSource = GetTipiChiamanti()
            ddl_TipoChiamante.DataBind()
            ddl_AssicurazioneChiamante.DataSource = GetAssicurazioni()
            ddl_AssicurazioneChiamante.DataBind()
            ddl_scatolanera.DataSource = GetScatoleNere()
            ddl_scatolanera.DataBind()
            ddl_EnteConvenzionato.DataSource = GetEntiConvenzionati()
            ddl_EnteConvenzionato.DataBind()


            'Bindaggi
            BindaDatiPratica()
            BindaDatiTrasparenza()
            BindaFornitori()
            BindaDatiProforma()
            BindaVeicoli()
            BindaCLO()
            BindaFe()
            BindaInformazioniAggiuntive()
            BindaChiamante()
            BindaCorpi()

            BindaFascicoli()
            BindaFascicoliNote()
        End If

    End Sub













    Private Function GetListaCLOFe(Codice As String) As DataSet
        Dim ds As New DataSet("ListaFornitori")
        Dim DtFornitori = New DataTable("Fornitori")
        Dim dtAccessori As New DataTable("Accessori")

        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                ' " isnull(v.MatricolaDotazione,'') + ISNULL(' ' + v.TipoMezzo,'') as Mezzo" & _
                '" left outer join VistaVeicoli v on cpf.IDMezzo=v.IDVeicolo" & _

                '" AND TF.Codice=@Codice" & _
                cmd.CommandText = "SELECT" & _
                                  " F.IDFornitore,F.IDUtente,F.NoteSalaOperativa," & _
                                  " CPF.IDCollegamentoPraticaFornitore,CPF.Principale,CPF.CompilatoreModulo,CPF.IDMezzo," & _
                                  " CPF.DataChiamata,CPF.DataArrivo,CPF.DataTermineLavori,CPF.DataArrivoOperatoriAggiuntivi,CPF.DataTermineLavoriOperatoriAggiuntivi," & _
                                  " CPF.CoordinataX,CPF.CoordinataY,CPF.LatitudineTermine,CPF.LongitudineTermine," & _
                                  " U.Cognome + ISNULL(' ' + U.Nome,'') as Nominativo," & _
                                  " p.Provincia,r.Regione," & _
                                  " D.Dotazione," & _
                                  " Tf.Codice" & _
                                  " FROM Fornitori F" & _
                                  " inner join TipiFornitori TF on f.IDTipoFornitore=TF.IDTipoFornitore" & _
                                  " INNER JOIN CollegamentiPraticheFornitori CPF ON F.IdFornitore=CPF.IdFornitore" & _
                                  " INNER JOIN Utenti U ON F.IdUtente=U.IdUtente" & _
                                  " Left outer join Province p on CPF.idprovincia=p.idprovincia" & _
                                  " Left outer join Regioni r on p.IDRegione=r.IDRegione" & _
                                  " LEFT OUTER JOIN CollegamentiPraticheDotazioniFornitori CPDF ON cpf.IDCollegamentoPraticaFornitore=CPDF.IDCollegamentoPraticaFornitore" & _
                                  " left outer join Dotazioni D on cpdf.IDDotazione=d.IDDotazione" & _
                                  " WHERE CPF.DataCancellazione Is null" & _
                                  " AND CPF.IDDatiDocPratica=@IdDatiDocPratica" & _
                                  " AND CPF.IDTipoIntervento is null" & _
                                  " AND TF.Codice=@Codice" & _
                                  " Order by Cognome,Nome"

                cmd.Parameters.AddWithValue("@IdDatiDocPratica", IdDatiDocPratica)
                cmd.Parameters.AddWithValue("@Codice", Codice)
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(DtFornitori)
                End Using
            End Using

            ds.Tables.Add(DtFornitori)


            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "Select" &
                    " CPDF.IDCollegamentoPraticaDettaglioFornitore,CPDF.IdFornitore,CPDF.Valore,TT.TipoTariffario,tt.Ordine" &
                    " from" &
                    " TipiTariffari TT" &
                    " LEFT OUTER JOIN CollegamentiPraticheDettagliFornitori CPDF" &
                    "       ON TT.IDTipoTariffario=CPDF.IDTipoTariffario and Cancellato=0" &
                    "       AND CPDF.IDDatiDocPratica=@IDDatiDocPratica" &
                    " left outer join Fornitori f on CPDF.IDFornitore=f.IDFornitore" &
                    " left outer join TipiFornitori TF on f.IDTipoFornitore=TF.IDTipoFornitore" &
                    " WHERE Fornitore=1 And Visibile=1" &
                    " and TT.Codice<>'StrFor'" &
                    " and TF.Codice=@Codice" &
                    " and 0<(" &
                    "       select count(*)" &
                    "       from DettagliTariffari DT" &
                    "       WHERE TT.IDTipoTariffario=DT.IDTipoTariffario and (DT.DataFine is null or DT.DataFine>=dbo.PT_getdate()) AND DT.DataInizio<=dbo.PT_getdate())" &
                    " order by tt.ordine"

                cmd.Parameters.AddWithValue("@IDDatiDocPratica", IdDatiDocPratica)
                cmd.Parameters.AddWithValue("@Codice", Codice)

                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dtAccessori)
                End Using

            End Using
            ds.Tables.Add(dtAccessori)

            If ds.Tables("Fornitori").Rows.Count > 0 Then
                ds.Relations.Add("IdFornitore", ds.Tables("Fornitori").Columns("IdFornitore"), ds.Tables("Accessori").Columns("IdFornitore"))
            End If

        End Using
        Return ds
    End Function
    Private Function GetTipiVeicoli() As DataTable
        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "SELECT IdTipoVeicolo,TipoVeicolo FROM TipiVeicoli"
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
                'dr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using
        End Using
        Return dt
    End Function
    Private Function GetMarcheVeicoli() As DataTable
        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "SELECT IdMarcaVeicolo,Marca FROM MarcheVeicoli ORDER BY Marca"
                'cmd.Parameters.AddWithValue("@IdModelloVeicolo", IdModelloVeicolo)
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function
    Private Function GetModelliVeicoli(IdModelloVeicolo As Integer?) As DataTable
        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "SELECT MV.IDModelloVeicolo,MV.Modello" &
                                " from ModelliVeicoli MV" &
                                " Where" &
                                " (MV.IDModelloVeicolo=@IdModelloVeicolo OR @IdModelloVeicolo is null)" &
                                " Order by MV.Modello"
                '" (MV.IDMarcaVeicolo=@IdMarca OR @IdMarca is null)" & _

                If IdModelloVeicolo.HasValue Then
                    cmd.Parameters.AddWithValue("@IdModelloVeicolo", IdModelloVeicolo)
                Else
                    cmd.Parameters.AddWithValue("@IdModelloVeicolo", DBNull.Value)
                End If

                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using

            End Using
        End Using
        Return dt
    End Function
    Private Function GetModelliVeicoliPerMarca(IdMarca As Integer) As DataTable
        Dim dt As New DataTable
        If IdMarca > 0 Then
            Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                conn.Open()
                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                    cmd.CommandText = "SELECT MV.IDModelloVeicolo,MV.Modello" &
                                    " from ModelliVeicoli MV" &
                                    " INNER JOIN MarcheVeicoli Mav on MV.IdmarcaVeicolo=Mav.IDMarcaVeicolo" &
                                    " Where" &
                                    " Mav.IDMarcaVeicolo=@IDMarcaVeicolo" &
                                    " Order by MV.Modello"

                    cmd.Parameters.AddWithValue("@IDMarcaVeicolo", IdMarca)

                    Using a As New SqlClient.SqlDataAdapter(cmd)
                        a.Fill(dt)
                    End Using

                End Using
            End Using
        End If
        Return dt
    End Function
    Private Function GetAccessori(IdFornitore As Integer) As DataTable
        'CodiceFornitore = 'Fe' or 'CLO'
        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "Select" &
                    " TT.TipoTariffario,CPDF.Valore,tt.Ordine" &
                    " from" &
                    " TipiTariffari TT" &
                    " LEFT OUTER JOIN CollegamentiPraticheDettagliFornitori CPDF" &
                    "       ON TT.IDTipoTariffario=CPDF.IDTipoTariffario and Cancellato=0" &
                    "       AND CPDF.IDDatiDocPratica=@IDDatiDocPratica" &
                    "       AND CPDF.IDFornitore=@IDFornitore" &
                    " WHERE Fornitore=1 And Visibile=1" &
                    " and tt.Codice<>'StrFor'" &
                    " and 0<(" &
                    "       select count(*)" &
                    "       from DettagliTariffari DT" &
                    "       WHERE TT.IDTipoTariffario=DT.IDTipoTariffario and (DT.DataFine is null or DT.DataFine>=dbo.PT_getdate()) AND DT.DataInizio<=dbo.PT_getdate())" &
                    " order by tt.ordine"

                cmd.Parameters.AddWithValue("@IDDatiDocPratica", IdDatiDocPratica)
                cmd.Parameters.AddWithValue("@IDFornitore", IdFornitore)

                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using

            End Using
        End Using
        Return dt

    End Function
    Private Function GetIdDatiDocProforma() As Integer?
        Dim IdDatiDocProforma As Integer? = Nothing

        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "SELECT MAX(PF.IDDatiDocumento)" &
                                    " FROM Proforme PF" &
                                    " INNER JOIN DatiDocumenti dd ON PF.IDDatiDocumento=dd.IDDatiDocumento" &
                                    " WHERE PF.IDDatiDocPratica=@IdDatiDocPratica AND dd.Cancellato=0"
                cmd.Parameters.AddWithValue("@IdDatiDocPratica", IdDatiDocPratica)
                Try
                    IdDatiDocProforma = cmd.ExecuteScalar
                Catch ex As Exception
                End Try
            End Using
        End Using
        Return IdDatiDocProforma
    End Function
    Private Function GetTipiIncidenti() As DataTable

        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select TT.IDTipoTariffario,tt.TipoTariffario" &
                    " from TipiTariffari TT" &
                    " left outer JOIN DettagliTariffari DT ON TT.IDTipoTariffario=DT.IDTipoTariffario and (DT.DataFine is null or DT.DataFine>=dbo.PT_getdate() AND DT.DataInizio<=dbo.PT_getdate())" &
                    " where TipoIncidente=1 and Visibile=1" &
                    " order by ordine"
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using
        Return dt

    End Function
    Private Function GetStatiAmministrativi() As DataTable

        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select * from StatiAmministrativi order by IDStatoAmministrativo"
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function
    Private Function GetDettagliStatiAmministrativi() As DataTable

        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select * from DettagliStatiAmministrativi order by IDDettaglioStatoAmministrativo"
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
                dt.Rows.InsertAt(dt.NewRow, 0)
            End Using
        End Using
        Return dt
    End Function
    Private Function GetTipiChiamanti() As DataTable

        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "Select IdTipoChiamante,TipoChiamante from TipiChiamanti"
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function
    Private Function GetTipiCorpiFiltratiPerTipoChiamante(IdComune As Integer) As DataTable
        Dim CodiciValidi As String = String.Empty
        Select Case ddl_TipoChiamante.SelectedItem.Text.ToLower
            Case "Forze dell'ordine".ToLower, "Centrale SA Forze dell'ordine".ToLower
                CodiciValidi = "'PC','PS','PP','PM','VVFF','CFS','GF','CC'"
            Case "Autoattivazione".ToLower, "Centrale SA Autoattivazione".ToLower
                CodiciValidi = "'CLO','Fe','Com','Ref'"
            Case "Ente Convenzionato".ToLower, "Centrale SA Ente Convenzionato".ToLower
                CodiciValidi = "'118','Enti','EntConv'"
        End Select

        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select qry.*" &
                    " from (" &
                    "   select distinct T.IDTipoFornitore,T.TipoFornitore from TipiFornitori T" &
                    "   INNER JOIN VistaFornitoriPerZona v ON T.IDTipoFornitore=v.IDTipoFornitore" &
                    "   Where v.IDComune=IdComune" &
                    "   AND Codice IN (" & CodiciValidi & ")" &
                    "   UNION" &
                    "   select distinct T.IDTipoFornitore,T.TipoFornitore from TipiFornitori T" &
                    "   where" &
                    "   Codice='EntConv') qry" &
                    " Order by TipoFornitore"
                cmd.Parameters.AddWithValue("@IdComune", IdComune)

                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using
        Return dt


    End Function
    Private Function GetTipiCorpi(IdComune As Integer) As DataTable

        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select qry.*" &
                    " from (" &
                    "   select distinct T.IDTipoFornitore,T.TipoFornitore from TipiFornitori T" &
                    "   INNER JOIN VistaFornitoriPerZona v ON T.IDTipoFornitore=v.IDTipoFornitore" &
                    "   Where v.IDComune=IdComune" &
                    "   UNION" &
                    "   select distinct T.IDTipoFornitore,T.TipoFornitore from TipiFornitori T" &
                    "   where" &
                    "   Codice='EntConv') qry" &
                    " Order by TipoFornitore"
                cmd.Parameters.AddWithValue("@IdComune", IdComune)

                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function
    Private Function GetCorpi(IdComune As Integer?, IdTipoFornitore As Integer?) As DataTable
        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select distinct" &
                    " f.IDFornitore, u.Cognome +  ISNULL(' ' + u.nome,'') as Denominazione" &
                    " from TipiFornitori T" &
                    " INNER JOIN Fornitori f ON T.IDTipoFornitore=f.IDTipoFornitore" &
                    " INNER JOIN UTENTI U ON f.IDUtente=U.IDUtente" &
                    " inner JOIN VistaFornitoriPerZona v ON f.IDFornitore=v.IDFornitore" &
                    " inner JOIN Comuni Co ON v.IDComune=Co.IDComune" &
                    " Where isnull(Abilitato, 0)=1" &
                    " AND (v.IDComune=@IdComune or @IdComune is null)" &
                    " AND (T.IDTipoFornitore=@IDTipoFornitore or @IDTipoFornitore is null)" &
                    " Order by 2"
                If IdComune.HasValue Then
                    cmd.Parameters.AddWithValue("@IdComune", IdComune.Value)
                Else
                    cmd.Parameters.AddWithValue("@IdComune", DBNull.Value)
                End If
                If IdTipoFornitore.HasValue Then
                    cmd.Parameters.AddWithValue("@IDTipoFornitore", IdTipoFornitore.Value)
                Else
                    cmd.Parameters.AddWithValue("@IDTipoFornitore", DBNull.Value)
                End If

                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function
    Private Function GetAssicurazioni() As DataTable

        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "Select" &
                    " a.IDAssicurazione,u.Cognome+isnull(' '+u.nome,'') as Nominativo" &
                    " from" &
                    " Assicurazioni a with(nolock)" &
                    " inner join Utenti u with(nolock) on a.IDUtente=u.IDUtente" &
                    " Order by 2"

                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using

        Return dt
    End Function
    Private Function GetNominativoGruppoAssicurazione(idAssicurazione As Integer) As String
        Dim NominativoGruppoAssicurazione As String = String.Empty
        If idAssicurazione > 0 Then
            Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                conn.Open()
                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                    cmd.CommandText = "select" &
                        " uGru.Cognome+isnull(' '+uGru.nome,'') as NominativoGruppo" &
                        " from" &
                        " Assicurazioni a with(nolock)" &
                        " left outer join Assicurazioni Gru with(nolock) on a.IDAssicurazionePadre=Gru.IDAssicurazione" &
                        " left outer join Utenti uGru with(nolock) on Gru.IDUtente=uGru.IDUtente" &
                        " where a.IDAssicurazionePadre Is Not null" &
                        " and a.IDAssicurazione=@IdAssicurazione"
                    cmd.Parameters.AddWithValue("@IdAssicurazione", idAssicurazione)
                    NominativoGruppoAssicurazione = If(cmd.ExecuteScalar, String.Empty)
                End Using
            End Using
        End If

        Return NominativoGruppoAssicurazione
    End Function
    Private Function GetIdAssicurazioneConsap() As Integer?
        Dim IdAssicurazioneConsap As Integer? = Nothing
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select idAssicurazione" &
                    " from CollegamentiAssicurazioniRegioni" &
                    " where IdRegione=@IdRegione" &
                    " and Cancellato=0" &
                    " and @dataCreazione between DataInizio and isnull(datafine,@DataCreazione)"
                cmd.Parameters.AddWithValue("@IdRegione", IIf(hf_IdRegione.Value = "", DBNull.Value, hf_IdRegione.Value))
                cmd.Parameters.AddWithValue("@dataCreazione", ltr_DataApertura.Text)
                IdAssicurazioneConsap = If(cmd.ExecuteScalar, Nothing)
            End Using
        End Using
        Return IdAssicurazioneConsap
    End Function
    Private Function GetEntiConvenzionati() As DataTable
        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select" &
                    " f.IDFornitore, (case" &
                    "               when f.Abilitato=0 then 'Disabilitato - ' + u.Cognome+isnull(' '+u.nome,'')" &
                    "               WHEN ISNULL(f.cancellato,0)=1 THEN 'Cancellato - ' + u.Cognome+isnull(' '+u.nome,'')" &
                    "               ELSE u.Cognome+isnull(' '+u.nome,'')" &
                    "              END) as Denominazione" &
                    " FROM" &
                    " Fornitori f" &
                    " inner join TipiFornitori tf on f.idTipoFornitore=tf.idTipoFornitore" &
                    " inner join Utenti u on f.idutente=u.idutente" &
                    " WHERE tf.Codice='EntConv'" &
                    " Order by u.Cognome,u.Nome"

                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using

        Return dt

    End Function
    Private Function GetMezzi(IdFornitore As Integer) As DataTable
        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select v.IDVeicolo,ltrim(isnull(v.MatricolaDotazione,'') + ISNULL(' ' + v.TipoMezzo,'')) as Mezzo" &
                                " from" &
                                " Fornitori f" &
                                " INNER join CollegamentiFornitoriVeicoli cfv on f.idfornitore=cfv.idfornitore" &
                                " INNER join VistaVeicoli v on cfv.IDVeicolo=v.IDVeicolo" &
                                " where f.idfornitore=@IdFornitore"
                cmd.Parameters.AddWithValue("@IdFornitore", IdFornitore)
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function
    Private Function GetScatoleNere() As DataTable
        Dim dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select f.idFornitore,ltrim(u.Cognome+isnull(' '+u.nome,'')) as Nominativo" &
                                    " FROM Fornitori f" &
                                    " inner join TipiFornitori tf on f.idTipoFornitore=tf.idTipoFornitore" &
                                    " inner join Utenti u on f.idutente=u.idutente" &
                                    " WHERE tf.Codice='SCNERA'" &
                                    " and isnull(f.cancellato, 0) = 0" &
                                    " ORDER BY Cognome,Nome"
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(dt)
                End Using
            End Using
        End Using
        Return dt

    End Function
    Private Function GetIdUtenteDaIdFornitore(IdFornitore As Integer) As Integer
        Dim IdUtente As Integer
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "SELECT IdUtente FROM Fornitori WHERE IdFornitore=@IdFornitore"
                cmd.Parameters.AddWithValue("@IdFornitore", IdFornitore)
                IdUtente = cmd.ExecuteScalar
            End Using
        End Using
        Return IdUtente
    End Function
    Private Function GetIdUtenteDaIdAssicurazione(IdAssicurazione As Integer) As Integer
        Dim IdUtente As Integer
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "SELECT IdUtente FROM Assicurazioni WHERE IdAssicurazione=@IdAssicurazione"
                cmd.Parameters.AddWithValue("@IdAssicurazione", IdAssicurazione)
                IdUtente = cmd.ExecuteScalar
            End Using
        End Using
        Return IdUtente
    End Function
    Private Function getIdDatiDocTrasparenza() As Integer?
        Dim IdDatiDocTrasparenza As Integer? = Nothing

        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select dd.IDDatiDocumento" &
                    " from CollegamentiDocumenti cd" &
                    " INNER JOIN TipoCollegamentoDocumenti TC on cd.IDTipoCollegamentoDocumenti=tc.IDTipoCollegamentoDocumenti" &
                    " INNER JOIN Datidocumenti DD on cd.IDDatiDocumentoCollegato=dd.IDDatiDocumento" &
                    " INNER JOIN Documenti d on dd.IDDocumento=d.IDDocumento" &
                    " where" &
                    " cd.IDDatiDocumento=@IdDatiDocPratica" &
                    " AND TC.Descrizione='Documento'" &
                    " AND d.Codice='Trasparenza'"
                cmd.Parameters.AddWithValue("@IdDatiDocPratica", IdDatiDocPratica)
                Try
                    IdDatiDocTrasparenza = cmd.ExecuteScalar
                Catch ex As Exception
                End Try
            End Using
        End Using
        Return IdDatiDocTrasparenza
    End Function


    Private Sub BindaDatiPratica()
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "SELECT " &
                    "p.IDDatiDocumento," &
                    "p.IndirizzoIncidente, p.Chilometro," &
                    "p.VeicoliNonPresentiFFOO,p.VeicoliIgnoti,p.SinistroNonRilevato," &
                    "p.DescrizioneIncidente,p.Note,p.NoteGestore," &
                    "r.Regione,r.IdRegione,pr.Provincia,c.Comune,ci.Circoscrizione," &
                    "p.IDTipoTariffarioTipoIncidente," &
                    "p.DataRichiestaVerbale,p.DataAcquisizioneVerbale,p.DataAcquisizioneFoto," &
                    "p.DataRichiestaVerbaleIntegrale,DataAcquisizioneVerbaleIntegrale," &
                    "isnull(p.VerbaleIntegraleLetto,0) as VerbaleIntegraleLetto," &
                    "p.IDStatoAmministrativo,p.IDDettaglioStatoAmministrativo," &
                    "p.TestoCorpoInLoco,p.TestoCorpoVerbale," &
                    "p.TestoComuneCorpoInLoco,p.TestoComuneCorpoVerbale," &
                    "p.IDEnteConvenzionato," &
                    "isnull(p.Costo,0) as Costo,isnull(p.CostoFE,0) as CostoFe," &
                    "p.IDUtenteOperatore,p.DataOperazione,p.IDUtenteChiusura,p.DataChiusura," &
                    "p.CoordinataX,p.CoordinataY," &
                    "ts.Codice," &
                    "s.NumeroStrada," &
                    "ts.TipoStrada + isnull(' '+Ut.Cognome,'') AS Tipostrada," &
                    "t.Direzione," &
                    "Ui.Cognome + ISNULL(' ' + Ui.Nome, '') AS UtenteInserimento," &
                    "Uo.Cognome + ISNULL(' ' + Uo.Nome, '') AS UtenteOperatore, " &
                    "Uc.Cognome + ISNULL(' ' + Uc.Nome, '') AS UtenteChiusura, " &
                    "dd.Numero,dd.Anno,dd.DataCreazione,ds.Stato" &
                    " FROM dbo.Pratiche AS p WITH (nolock)" &
                    " INNER JOIN dbo.DatiDocumenti AS dd WITH (nolock) ON p.IDDatiDocumento = dd.IDDatiDocumento" &
                    " LEFT OUTER JOIN DocumentiStati AS ds WITH (nolock) ON dd.IDStatoDocumento = ds.IDStatoDocumento" &
                    " LEFT OUTER JOIN Circoscrizioni AS ci WITH (nolock) ON p.IDCircoscrizione = ci.IDCircoscrizione" &
                    " LEFT OUTER JOIN Comuni AS c WITH (nolock) ON p.IDComune = c.IDComune" &
                    " LEFT OUTER JOIN Province AS pr WITH (nolock) ON c.IDProvincia = pr.IDProvincia" &
                    " LEFT OUTER JOIN Regioni AS r WITH (nolock) ON pr.IDRegione = r.IDRegione" &
                    " LEFT OUTER JOIN Tratte AS t WITH (nolock) ON p.IDTratta = t.IDTratta" &
                    " LEFT OUTER JOIN TipiStrade AS ts WITH (nolock) ON p.IDTipoStrada = ts.IDTipoStrada" &
                    " LEFT OUTER JOIN Strade AS s WITH (nolock) ON t.IDStrada = s.IDStrada" &
                    " left outer JOIN Fornitori f on t.IDFornitore=f.IDFornitore" &
                    " LEFT OUTER JOIN Utenti AS Ui WITH (nolock) ON dd.IDUtente = Ui.IDUtente" &
                    " LEFT OUTER JOIN Utenti AS Uo WITH (nolock) ON p.IDUtenteOperatore = Uo.IDUtente" &
                    " LEFT OUTER JOIN Utenti AS Uc WITH (nolock) ON p.IDUtenteChiusura = Uc.IDUtente" &
                    " LEFT OUTER JOIN Utenti AS Ut WITH (nolock) ON f.IDUtente = Ut.IDUtente" &
                    " WHERE p.IdDatiDocumento=@IdDatiDoc"

                cmd.Parameters.AddWithValue("@IdDatiDoc", IdDatiDocPratica)
                Using dr As SqlClient.SqlDataReader = cmd.ExecuteReader(System.Data.CommandBehavior.SingleRow)
                    If dr.Read Then

                        'ltr_NumeroPratica.Text = dr("Numero")
                        hl_NumeroPratica.Text = dr("Numero")
                        hl_NumeroPratica.NavigateUrl = "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & IdDatiDocPratica

                        ltr_AnnoPratica.Text = dr("Anno")
                        ltr_StatoPratica.Text = dr("Stato")

                        ltr_DataApertura.Text = String.Format("{0:dd/MM/yyyy HH:mm:ss}", dr("DataCreazione"))
                        ltr_DataOperazione.Text = String.Format("{0:dd/MM/yyyy HH:mm:ss}", dr("DataOperazione"))
                        ltr_DataChiusura.Text = String.Format("{0:dd/MM/yyyy HH:mm:ss}", dr("DataChiusura"))
                        ltr_UtenteInserimento.Text = dr("UtenteInserimento").ToString
                        ltr_UtenteOperatore.Text = dr("UtenteOperatore").ToString
                        ltr_UtenteChiusura.Text = dr("UtenteChiusura").ToString

                        'TipoIncidente
                        If Not IsDBNull(dr("IDTipoTariffarioTipoIncidente")) Then rbl_TipoIncidente.SelectedValue = dr("IDTipoTariffarioTipoIncidente")


                        ltr_Costo.Text = String.Format("{0:c2}", Convert.ToDecimal(dr("Costo")))
                        ltr_CostoFE.Text = String.Format("{0:c2}", Convert.ToDecimal(dr("CostoFE")))

                        'localizzazione
                        chk_Autostradale.Checked = dr("Codice") = "A"
                        pnl_AutostradaleSi.Visible = chk_Autostradale.Checked
                        ltr_Regione.Text = dr("Regione")
                        hf_IdRegione.Value = dr("IdRegione").ToString
                        ltr_Provincia.Text = dr("Provincia")
                        ltr_Comune.Text = dr("Comune")
                        ltr_Circoscrizione.Text = dr("Circoscrizione").ToString
                        ltr_TipoStrada.Text = dr("TipoStrada")
                        ltr_Indirizzo.Text = dr("IndirizzoIncidente")


                        pnl_AutostradaleNo.Visible = Not pnl_AutostradaleSi.Visible
                        ltr_NumeroStrada.Text = dr("NumeroStrada").ToString
                        ltr_Chilometro.Text = String.Format("{0:n3}", dr("Chilometro"))
                        ltr_Direzione.Text = dr("Direzione").ToString

                        If Not IsDBNull(dr("CoordinataX")) AndAlso Not IsDBNull(dr("CoordinataY")) Then
                            hl_Mappa.NavigateUrl = String.Format("~/Mappa.aspx?Lat={0}&Lon={1}", dr("CoordinataX"), dr("CoordinataY"))
                            hl_Mappa.Visible = True
                        End If


                        'Veicoli
                        chk_VeicoliDaRichiedereFFOO.Checked = dr("VeicoliNonPresentiFFOO")
                        chk_VeicoliIgnoti.Checked = dr("VeicoliIgnoti")

                        'InformazioniAggiuntive
                        txt_InformazioniAggiuntive_Descrizione.Text = dr("DescrizioneIncidente")
                        txt_InformazioniAggiuntive_Note.Text = dr("Note")
                        txt_InformazioniAggiuntive_NoteGestore.Text = dr("NoteGestore")

                        'Verbale
                        If Not IsDBNull(dr("DataRichiestaVerbale")) Then txt_DataRichiestaVerbale.Text = String.Format("{0:dd/MM/yyyy HH:mm:ss}", dr("DataRichiestaVerbale"))
                        If Not IsDBNull(dr("DataAcquisizioneVerbale")) Then txt_DataAcquisizioneVerbale.Text = String.Format("{0:dd/MM/yyyy HH:mm:ss}", dr("DataAcquisizioneVerbale"))
                        If Not IsDBNull(dr("DataAcquisizioneFoto")) Then txt_DataAcquisizioneFoto.Text = String.Format("{0:dd/MM/yyyy HH:mm:ss}", dr("DataAcquisizioneFoto"))
                        If Not IsDBNull(dr("DataRichiestaVerbaleIntegrale")) Then txt_DataRichiestaVerbaleIntegrale.Text = String.Format("{0:dd/MM/yyyy HH:mm:ss}", dr("DataRichiestaVerbaleIntegrale"))
                        If Not IsDBNull(dr("DataAcquisizioneVerbaleIntegrale")) Then txt_DataAcquisizioneVerbaleIntegrale.Text = String.Format("{0:dd/MM/yyyy HH:mm:ss}", dr("DataAcquisizioneVerbaleIntegrale"))
                        chk_VerbaleIntegraleLetto.Checked = dr("VerbaleIntegraleLetto")


                        'Stato amministrativo
                        If Not IsDBNull(dr("IDStatoAmministrativo")) Then ddl_StatoAmministrativo.SelectedValue = dr("IDStatoAmministrativo")
                        If Not IsDBNull(dr("IdDettaglioStatoAmministrativo")) Then ddl_DettaglioStatoAmministrativo.SelectedValue = dr("idDettaglioStatoAmministrativo")

                        'Corpi
                        chk_SinistroNonRilevato.Checked = dr("SinistroNonRilevato")
                        ltr_CorpoPresenzaSulPosto.Text = String.Format("{0} {1}", dr("TestoCorpoInLoco").ToString, dr("TestoComuneCorpoInLoco").ToString).Trim
                        ltr_CorpoVerbaleIntegrale.Text = String.Format("{0} {1}", dr("TestoCorpoVerbale").ToString, dr("TestoComuneCorpoVerbale").ToString).Trim

                        'Ente Convenzionato
                        If Not IsDBNull(dr("idEnteConvenzionato")) Then ddl_EnteConvenzionato.SelectedValue = dr("idEnteConvenzionato")

                    End If
                End Using
            End Using
        End Using
    End Sub
    Private Sub BindaDatiTrasparenza()
        If Not Me.IdDatiDocTrasparenza.HasValue Then Return

        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "SELECT" &
                    " numero,Oggetto FROM DatiDocumenti dd WITH (nolock)" &
                    " WHERE IdDatiDocumento=@IdDatiDoc"

                cmd.Parameters.AddWithValue("@IdDatiDoc", IdDatiDocTrasparenza)
                Using dr As SqlClient.SqlDataReader = cmd.ExecuteReader(System.Data.CommandBehavior.SingleRow)
                    If dr.Read Then

                        hl_NumeroTrasparenza.Text = dr("Numero")
                        hl_NumeroTrasparenza.NavigateUrl = "~/WorkFlow/Turing.aspx?CodFun=Turing&IdDatiDoc=" & IdDatiDocTrasparenza

                        'InformazioniAggiuntive
                        ltr_OggettoTrasparenzaCollegata.Text = dr("Oggetto")
                    End If
                End Using
            End Using
        End Using
    End Sub
    Private Sub BindaFornitori()
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select distinct" &
                                 " tf.TipoFornitore,tf.Codice as CodiceTipoFornitore," &
                                 " u.Cognome + ISNULL(' ' + u.nome,'') as Denominazione,u.IDUtente," &
                                 " isnull(f.NoteSalaOperativa,'') as NoteSalaOperativa,f.DataScadConvenzione" &
                                 " FROM" &
                                 " CollegamentiPraticheFornitori pf" &
                                 " inner join Pratiche p on pf.IDDatiDocPratica=p.IDDatiDocumento" &
                                 " inner join Fornitori f on pf.idfornitore=f.idfornitore" &
                                 " inner join TipiFornitori tf on f.idTipoFornitore=tf.idTipoFornitore" &
                                 " inner join Utenti u on f.idutente=u.idutente" &
                                 " WHERE pf.IDDatiDocPratica = @IDDatiDocPratica And isnull(pf.Cancellato,0)=0" &
                                 " and pf.idtipointervento is null" &
                                 " and f.abilitato=1" &
                                 " AND tf.Codice in('Com','Sup','Enti')"
                cmd.Parameters.AddWithValue("@IdDatiDocPratica", IdDatiDocPratica)

                rp_Fornitori.DataSource = cmd.ExecuteReader()
                rp_Fornitori.DataBind()
            End Using
        End Using
    End Sub
    Private Sub BindaDatiProforma()


        If Not IdDatiDocProforma.HasValue Then Return


        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.Parameters.AddWithValue("@IDDatiDocProforma", IdDatiDocProforma)
                cmd.CommandText = "Select isnull(SUM(Valore), 0)" &
                    " from TipiTariffari tt" &
                    " left outer join ImportiProforme ip on tt.idtipotariffario=ip.idtipotariffario and IDDatiDocProforma=@IDDatiDocProforma" &
                    " WHERE ProForma = 1 AND Visibile=1"
                Try
                    ltr_ImportoProforma.Text = String.Format("{0:c2}", Convert.ToDecimal(cmd.ExecuteScalar))
                    'ltr_ImportoProforma.Text = cmd.ExecuteScalar.ToString
                Catch ex As Exception
                    ltr_ImportoProforma.Text = "err"
                End Try

                cmd.CommandText = "Select isnull(sum(distinct Il.ImportoLiquidato),0)" &
                    " from Proforme p" &
                    " inner join ImportiLiquidati il on p.IDDatiDocumento=il.IDDatiDocProforma " &
                    " inner join Veicoli V on il.IDVeicolo=v.IDVeicolo" &
                    " where p.IDDatiDocumento=@IDDatiDocProforma and il.cancellato=0 AND il.DataLiquidazione is not null"
                Try
                    ltr_ImportoProformaLiquidato.Text = String.Format("{0:c2}", Convert.ToDecimal(cmd.ExecuteScalar))
                Catch ex As Exception
                    ltr_ImportoProformaLiquidato.Text = "err"
                End Try
            End Using
        End Using

    End Sub
    Private Sub BindaVeicoli()
        Dim Dt As DataTable = Me.DtVeicoli
        If Dt Is Nothing Then
            Dt = New DataTable
            Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                conn.Open()
                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                    cmd.CommandText = "SELECT IDCollegamentoPraticaVeicolo,IdVeicolo,IDTipoVeicolo,IdModelloVeicolo,IdMarcaVeicolo,Targa,Telaio," &
                        " IdAssicurazione,NumeroPolizza,NumeroSinistro,NominativoGruppo," &
                        " isnull(InParcheggio,0) as InParcheggio,isnull(SIC,0) as SIC,isnull(CONSAP,0) AS CONSAP" &
                        " FROM VistaVeicoliPratiche" &
                        " WHERE IdDatiDocPratica=@IdDatiDocPratica and DataCancellazione is null"
                    cmd.Parameters.AddWithValue("@IdDatiDocPratica", IdDatiDocPratica)
                    Using a As New SqlClient.SqlDataAdapter(cmd)
                        a.Fill(Dt)
                    End Using
                End Using
            End Using
            Dt.Columns("IDCollegamentoPraticaVeicolo").AutoIncrement = True
            Dt.PrimaryKey = New DataColumn() {Dt.Columns("IDCollegamentoPraticaVeicolo")}
            Me.DtVeicoli = Dt
        End If

        rp_Veicoli.DataSource = Dt
        rp_Veicoli.DataBind()

    End Sub
    Private Sub BindaCLO()
        Dim Ds As DataSet = Me.DsCLO
        If Ds Is Nothing Then
            Ds = GetListaCLOFe("CLO")
            'Dt.Columns("IDCollegamentoPraticaVeicolo").AutoIncrement = True
            Ds.Tables("Fornitori").PrimaryKey = New DataColumn() {Ds.Tables("Fornitori").Columns("IDCollegamentoPraticaFornitore")}
            Ds.Tables("Accessori").PrimaryKey = New DataColumn() {Ds.Tables("Accessori").Columns("IDCollegamentoPraticaDettaglioFornitore")}

            'Dt.PrimaryKey = New DataColumn() {Dt.Columns("IDCollegamentoPraticaFornitore")}
            Me.DsCLO = Ds
        End If

        rp_CLO.DataSource = Ds.Tables("Fornitori")
        rp_CLO.DataBind()

    End Sub
    Private Sub BindaFe()

        Dim Ds As DataSet = Me.DsFE
        If Ds Is Nothing Then
            Ds = GetListaCLOFe("Fe")
            '    'Dt.Columns("IDCollegamentoPraticaVeicolo").AutoIncrement = True
            Ds.Tables("Fornitori").PrimaryKey = New DataColumn() {Ds.Tables("Fornitori").Columns("IDCollegamentoPraticaFornitore")}
            Ds.Tables("Accessori").PrimaryKey = New DataColumn() {Ds.Tables("Accessori").Columns("IDCollegamentoPraticaDettaglioFornitore")}

            '    'Dt.PrimaryKey = New DataColumn() {Dt.Columns("IDCollegamentoPraticaVeicolo")}

            Me.DsFE = Ds
        End If

        rp_Fe.DataSource = Ds.Tables("Fornitori")
        rp_Fe.DataBind()

    End Sub
    Private Sub BindaInformazioniAggiuntive()
        Dim dt As DataTable = Me.DtInformazioniAggiuntive
        If dt Is Nothing Then
            dt = New DataTable

            Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                conn.Open()
                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                    cmd.CommandText = "select distinct TT.IDTipoTariffario,TT.TipoTariffario,tt.Ordine,DP.Valore,DP.IDDettaglioPratica" &
                        " from" &
                        " TipiTariffari TT" &
                        " LEFT OUTER JOIN DettaglioPratica DP ON TT.IDTipoTariffario=DP.IDTipoTariffario AND DP.IDDatiDocPratica=@IDDatiDocPratica" &
                        " left outer JOIN DettagliTariffari DT ON TT.IDTipoTariffario=DT.IDTipoTariffario and (DT.DataFine is null or DT.DataFine>=dbo.PT_getdate() AND DT.DataInizio<=dbo.PT_getdate())" &
                        " where" &
                        " Pratica=1 and Visibile=1" &
                        " order by ordine"
                    cmd.Parameters.AddWithValue("@IDDatiDocPratica", IdDatiDocPratica)

                    Using a As New SqlClient.SqlDataAdapter(cmd)
                        a.Fill(dt)
                    End Using

                End Using
            End Using
            dt.PrimaryKey = New DataColumn() {dt.Columns("IDDettaglioPratica")}
            Me.DtInformazioniAggiuntive = dt
        End If

        rp_InformazioniAggiuntive.DataSource = dt
        rp_InformazioniAggiuntive.DataBind()

    End Sub
    Private Sub BindaChiamante()
        Dim IDTipoChiamante As Integer? = Nothing
        'Dim IdAssicurazione As Integer? = Nothing
        'Dim idScatolaNera As Integer? = Nothing
        Dim IDTipoCorpoChiamante As Integer? = Nothing
        Dim IdCorpoChiamante As Integer? = Nothing

        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "Select" &
                    " ccd.IDTipoChiamante,ccd.IDPersona,isnull(ccd.Cognome,'') as Cognome,isnull(ccd.Telefono,'') as Telefono," &
                    " c.IDComune,c.Comune," &
                    " a.IdAssicurazione," &
                    " f.IDTipoFornitore,f.IDFornitore," &
                    " f_scnera.IdFornitore as IdScatolaNera" &
                    " from CollegamentiChiamantiDocumenti ccd" &
                    " left outer join Comuni c on ccd.idcomune=c.idcomune" &
                    " left outer join Fornitori f on ccd.IDPersona=f.IDUtente" &
                    " left outer join Fornitori f_scnera on ccd.IDPersona=f_scnera.IDUtente" &
                    " left outer join Assicurazioni a on ccd.IDPersona=a.IDUtente" &
                    " Where" &
                    " IDDatiDocumento=@IDDatiDocPratica" &
                    " and ccd.DataCancellazione is null"
                cmd.Parameters.AddWithValue("@IDDatiDocPratica", IdDatiDocPratica)


                Using dr As SqlClient.SqlDataReader = cmd.ExecuteReader(CommandBehavior.SingleResult)

                    If dr.Read Then
                        IDTipoChiamante = dr("IDTipoChiamante")
                        If Not IsDBNull(dr("IDTipoFornitore")) Then IDTipoCorpoChiamante = dr("IDTipoFornitore")
                        If Not IsDBNull(dr("IDFornitore")) Then IdCorpoChiamante = dr("IDFornitore")

                        txt_ComuneChiamante.Text = dr("Comune")
                        hf_ComuneChiamante.Value = dr("IDComune")

                        txt_telefono.Text = dr("Telefono").ToString
                        txt_Cognome.Text = dr("Cognome").ToString

                        txt_ScatolaNera.Text = dr("Cognome").ToString

                        If Not IsDBNull(dr("IdScatolaNera")) Then ddl_scatolanera.SelectedValue = dr("IdScatolaNera")
                        If Not IsDBNull(dr("IdAssicurazione")) Then ddl_AssicurazioneChiamante.SelectedValue = dr("IdAssicurazione")
                    End If
                End Using

            End Using
        End Using

        If IDTipoChiamante.HasValue Then ddl_TipoChiamante.SelectedValue = IDTipoChiamante
        ddl_TipoChiamante_SelectedIndexChanged(IDTipoCorpoChiamante, Nothing)
        If IdCorpoChiamante.HasValue Then ddl_CorpoChiamante.SelectedValue = IdCorpoChiamante
        ddl_CorpoChiamante_SelectedIndexChanged(Nothing, Nothing)


    End Sub
    Private Sub BindaFascicoli()

        Dim Dt As New DataTable
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select (convert(varchar(50),VRI.IDRisorsaImmagine) +'|1') as Valore,isnull(CD.Evidenza,0) as Evidenza,cd.DataInserimento" &
                    " from" &
                    " DatiDocumenti DD with(nolock)" &
                    " INNER JOIN CollegamentiDocumenti CD with(nolock) ON DD.IDDatiDocumento=CD.IDDatiDocumento" &
                    " INNER JOIN VistaRisorseImmagini VRI ON VRI.Chiave1='-1' and VRI.chiave2='CollegamentiDocumenti' and VRI.Chiave3='Allegato' and VRI.Chiave4=CONVERT(varchar(50),cd.IDCollegamentoDocumenti)" &
                    " where" &
                    " CD.DataCancellazione is null" &
                    " and ISNULL(CD.Chiave,'')<>'Verbale'" &
                    " and dd.IDDatiDocumento=@IdDatiDocPratica" &
                    " UNION ALL" &
                    " select" &
                    " (convert(varchar(50),VRI.IDRisorsaImmagine) +'|0') as Valore," &
                    " isnull(CD.Evidenza,0) as Evidenza,cd.DataInserimento" &
                    " from DatiDocumenti DD with(nolock)" &
                    " INNER JOIN CollegamentiDocumenti CD with(nolock) ON DD.IDDatiDocumento=CD.IDDatiDocumento" &
                    " INNER JOIN VistaRisorseImmagini VRI ON VRI.Chiave1='-1' and VRI.chiave2='CollegamentiDocumenti' and VRI.Chiave3='Allegato' and VRI.Chiave4=CONVERT(varchar(50),cd.IDCollegamentoDocumenti)" &
                    " left outer join" &
                    " (" &
                    " select  VRI1.NomeFile,VRI1.DataInserimento" &
                    " from CollegamentiDocumenti CD1 with(nolock)" &
                    " INNER JOIN VistaRisorseImmagini VRI1 ON VRI1.Chiave1='-1' and VRI1.chiave2='CollegamentiDocumenti' and VRI1.Chiave3='Allegato'  and VRI1.Chiave4=CONVERT(varchar(50),cd1.IDCollegamentoDocumenti)" &
                    " where CD1.DataCancellazione is null and ISNULL(CD1.Chiave,'')<>'Verbale' and cd1.IDDatiDocumento=@IdDatiDocPratica" &
                    " ) q on VRI.NomeFile=q.NomeFile and VRI.DataInserimento=q.DataInserimento" &
                    " where" &
                    " CD.DataCancellazione is null" &
                    " and ISNULL(CD.Chiave,'')<>'Verbale'" &
                    " and dd.IDDatiDocumento=@IdDatiDocTrasparenza" &
                    " and q.NomeFile is null" &
                    " and cd.Chiave <> 'Stampa Trasparenza'"


                cmd.Parameters.AddWithValue("@IdDatiDocPratica", IdDatiDocPratica)
                cmd.Parameters.AddWithValue("@IdDatiDocTrasparenza", DBNull.Value)
                If IdDatiDocTrasparenza.HasValue Then cmd.Parameters("@IdDatiDocTrasparenza").Value = IdDatiDocTrasparenza.Value
                Using a As New SqlClient.SqlDataAdapter(cmd)
                    a.Fill(Dt)
                End Using
            End Using
        End Using


        rp_Fascicoli.DataSource = Dt
        rp_Fascicoli.DataBind()

    End Sub
    Private Sub BindaFascicoliNote()

        Dim Dt As DataTable = Me.DtFascicoloNote
        If Dt Is Nothing Then
            Dt = New DataTable
            Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                conn.Open()
                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                    cmd.CommandText = "select IDCollegamentoDocumenti,Descrizione,DataInserimento,1 as IsPratica" &
                    " from CollegamentiDocumenti with(nolock)" &
                    " where" &
                    " DataCancellazione is null" &
                    " and IDDatiDocumento=@IdDatiDocPratica AND IDTipoCollegamentoDocumenti=4" &
                    " UNION" &
                    " select IDCollegamentoDocumenti,Descrizione,DataInserimento,0 as IsPratica" &
                    " from CollegamentiDocumenti with(nolock)" &
                    " where" &
                    " DataCancellazione is null" &
                    " and IDDatiDocumento=@IdDatiDocTrasparenza AND IDTipoCollegamentoDocumenti=4" &
                    " Order by DataInserimento desc"
                    cmd.Parameters.AddWithValue("@IdDatiDocPratica", IdDatiDocPratica)
                    cmd.Parameters.AddWithValue("@IdDatiDocTrasparenza", DBNull.Value)
                    If IdDatiDocTrasparenza.HasValue Then cmd.Parameters("@IdDatiDocTrasparenza").Value = IdDatiDocTrasparenza.Value
                    Using a As New SqlClient.SqlDataAdapter(cmd)
                        a.Fill(Dt)
                    End Using
                End Using
            End Using
            Dt.Columns("IDCollegamentoDocumenti").AutoIncrement = True
            Dt.PrimaryKey = New DataColumn() {Dt.Columns("IDCollegamentoDocumenti")}
            Me.DtFascicoloNote = Dt
        End If

        rp_Note.DataSource = Dt
        rp_Note.DataBind()

    End Sub
    Private Sub BindaCorpi()

        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "select distinct" &
                    " pc.IDCollegamentoPraticaFornitore, " &
                    " ti.IDTipoIntervento,ti.Codice," &
                    " f.IDFornitore,f.IDTipoFornitore,f.NoteSalaOperativa," &
                    " VE.IDVeicolo,VE.Targa," &
                    " pc.idcomune," &
                    " c.Comune" &
                    " from TipiInterventi ti" &
                    " inner join pratiche p on p.iddatidocumento= @IDDatiDocPratica" &
                    " left outer join CollegamentiPraticheFornitori pc on ti.IDTipoIntervento=pc.IDTipoIntervento and IDDatiDocPratica=@IDDatiDocPratica" &
                    " left outer join Comuni c on pc.idComune=c.IdComune" &
                    " left outer join Fornitori f on pc.idfornitore=f.idfornitore" &
                    " left outer join Veicoli VE on pc.IDVeicolo=VE.IDVeicolo" &
                    " Where (pc.Cancellato=0 OR pc.Cancellato is null) and ti.Codice<>'Chia'"
                cmd.Parameters.AddWithValue("@IDDatiDocPratica", IdDatiDocPratica)


                Using dr As SqlClient.SqlDataReader = cmd.ExecuteReader()

                    While dr.Read
                        Select Case dr("Codice").ToString.ToLower
                            Case "Verb".ToLower
                                If Not IsDBNull(dr("IDCollegamentoPraticaFornitore")) Then hf_IDCollegamentoPraticaFornitoreCorpoVerbaleIntegrale.Value = dr("IDCollegamentoPraticaFornitore")
                                If Not IsDBNull(dr("IdComune")) Then hf_ComuneCorpoVerbaleIntegrale.Value = dr("IdComune")
                                If Not IsDBNull(dr("Comune")) Then
                                    txt_ComuneCorpoVerbaleIntegrale.Text = dr("Comune").ToString
                                    txt_ComuneCorpoVerbaleIntegrale_TextChanged(Nothing, Nothing)
                                End If
                                If Not IsDBNull(dr("IDTipoFornitore")) Then
                                    ddl_TipoCorpoVerbaleIntegrale.SelectedValue = dr("IDTipoFornitore").ToString

                                End If
                                ddl_TipoCorpoVerbaleIntegrale_SelectedIndexChanged(Nothing, Nothing)

                                ddl_CorpoVerbaleIntegrale.SelectedValue = dr("IdFornitore").ToString
                                img_CorpoVerbaleIntegrale.Visible = ddl_CorpoVerbaleIntegrale.SelectedValue <> ""
                                img_NoteSalaOperativaCorpoVerbaleIntegrale.Visible = dr("NoteSalaOperativa").ToString <> ""
                                hme_ContattiCorpoVerbaleIntegrale.DynamicContextKey = dr("IdFornitore").ToString

                            Case "ModSA".ToLower
                                If Not IsDBNull(dr("IDCollegamentoPraticaFornitore")) Then hf_IDCollegamentoPraticaFornitoreCorpoPresenzaSulPosto.Value = dr("IDCollegamentoPraticaFornitore")
                                If Not IsDBNull(dr("IdComune")) Then hf_ComuneCorpoPresenzaSulPosto.Value = dr("IdComune")
                                If Not IsDBNull(dr("Comune")) Then
                                    txt_ComuneCorpoPresenzaSulPosto.Text = dr("Comune").ToString
                                    txt_ComuneCorpoPresenzaSulPosto_TextChanged(Nothing, Nothing)
                                End If
                                If Not IsDBNull(dr("IDTipoFornitore")) Then
                                    ddl_TipoCorpoPresenzaSulPosto.SelectedValue = dr("IDTipoFornitore").ToString
                                End If
                                ddl_TipoCorpoPresenzaSulPosto_SelectedIndexChanged(Nothing, Nothing)

                                ddl_CorpoPresenzaSulPosto.SelectedValue = dr("IdFornitore").ToString
                                img_CorpoPresenzaSulPosto.Visible = ddl_CorpoPresenzaSulPosto.SelectedValue <> ""
                                img_NoteSalaOperativaCorpoPresenzaSulPosto.Visible = dr("NoteSalaOperativa").ToString <> ""
                                hme_ContattiCorpoPresenzaSulPosto.DynamicContextKey = dr("IdFornitore").ToString
                        End Select
                    End While
                End Using

            End Using
        End Using


    End Sub


#Region "       Veicoli"

    Private Sub rp_Veicoli_ItemCommand(source As Object, e As RepeaterCommandEventArgs) Handles rp_Veicoli.ItemCommand
        Dim dt As DataTable = Me.DtVeicoli

        Select Case e.CommandName
            Case "Elimina"
                dt.Select("IDCollegamentoPraticaVeicolo=" & e.CommandArgument).First.Delete()
            Case "Aggiungi"
                Dim dr As DataRow = dt.NewRow
                dt.Rows.Add(dr)
        End Select
        Me.DtVeicoli = dt
        BindaVeicoli()
    End Sub
    Private Sub rp_Veicoli_ItemCreated(sender As Object, e As RepeaterItemEventArgs) Handles rp_Veicoli.ItemCreated
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim rbl_TipoVeicolo As RadioButtonList = e.Item.FindControl("rbl_TipoVeicolo")
                rbl_TipoVeicolo.DataSource = GetTipiVeicoli()
                'rbl_TipoVeicolo.DataBind()

                'Dim ddl_Modello As DropDownList = e.Item.FindControl("ddl_Modello")
                'ddl_Modello.DataSource = GetModelliVeicoli(Nothing, Nothing)
                'ddl_Modello.DataTextField = "Modello"
                'ddl_Modello.DataValueField = "IdModelloVeicolo"
                'ddl_Modello.DataBind()

                Dim ddl_Marca As DropDownList = e.Item.FindControl("ddl_Marca")
                ddl_Marca.DataSource = GetMarcheVeicoli()
                'ddl_Marca.DataBind()
                'AddHandler ddl_Marca.SelectedIndexChanged, AddressOf AggiornaVeicolo


                Dim ddl_Assicurazione As DropDownList = e.Item.FindControl("ddl_Assicurazione")
                ddl_Assicurazione.DataSource = GetAssicurazioni()
                'AddHandler ddl_Assicurazione.SelectedIndexChanged, AddressOf ddl_Assicurazione_SelectedIndexChanged
                'ddl_Assicurazione.DataBind()

        End Select
    End Sub
    Private Sub rp_Veicoli_ItemDataBound(sender As Object, e As RepeaterItemEventArgs) Handles rp_Veicoli.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim dr As DataRowView = e.Item.DataItem


                Dim ddl_Marca As DropDownList = e.Item.FindControl("ddl_Marca")
                ddl_Marca.Items.Insert(0, New ListItem(String.Empty, String.Empty))
                ddl_Marca.SelectedIndex = 0
                If Not IsDBNull(dr("IdMarcaVeicolo")) Then ddl_Marca.SelectedValue = dr("IdMarcaVeicolo")

                Dim ddl_Assicurazione As DropDownList = e.Item.FindControl("ddl_Assicurazione")
                ddl_Assicurazione.Items.Insert(0, New ListItem(String.Empty, String.Empty))

                If IsDBNull(dr("IdAssicurazione")) Then
                    ddl_Assicurazione.SelectedIndex = 0
                Else
                    ddl_Assicurazione.Items.FindByValue(dr("IdAssicurazione")).Selected = True
                End If


                Dim rbl_TipoVeicolo As RadioButtonList = e.Item.FindControl("rbl_TipoVeicolo")
                If Not IsDBNull(dr("IdTipoVeicolo")) Then rbl_TipoVeicolo.SelectedValue = dr("IdTipoVeicolo")

                Dim ddl_Modello As DropDownList = e.Item.FindControl("ddl_Modello")
                ddl_Modello.DataSource = If(String.IsNullOrWhiteSpace(ddl_Marca.SelectedValue), Nothing, GetModelliVeicoliPerMarca(ddl_Marca.SelectedValue))
                ddl_Modello.DataBind()
                ddl_Modello.Items.Insert(0, New ListItem(String.Empty, String.Empty))
                ddl_Modello.SelectedIndex = 0
                If Not IsDBNull(dr("IdModelloVeicolo")) Then ddl_Modello.SelectedValue = dr("IdModelloVeicolo")

        End Select

    End Sub

    Protected Sub AggiornaVeicolo(sender As Object, e As EventArgs)
        Dim ctrl As Control = DirectCast(sender, Control)

        Dim RepItem As RepeaterItem = ctrl.NamingContainer
        Dim IDCollegamentoPraticaVeicolo As Integer = DirectCast(RepItem.FindControl("cmd_RimuoviVeicolo"), LinkButton).CommandArgument
        Dim dt As DataTable = Me.DtVeicoli
        Dim dr As DataRow = dt.Rows.Find(IDCollegamentoPraticaVeicolo)
        Select Case ctrl.ID
            Case "ddl_Marca"
                Dim ddl_Marca As DropDownList = DirectCast(ctrl, DropDownList)
                dr("idMarcaVeicolo") = IIf(String.IsNullOrWhiteSpace(ddl_Marca.SelectedValue), DBNull.Value, ddl_Marca.SelectedValue)
            Case "ddl_Assicurazione"
                Dim ddl_Assicurazione As DropDownList = DirectCast(ctrl, DropDownList)
                dr("idAssicurazione") = IIf(String.IsNullOrWhiteSpace(ddl_Assicurazione.SelectedValue), DBNull.Value, ddl_Assicurazione.SelectedValue)
                dr("NominativoGruppo") = If(String.IsNullOrWhiteSpace(ddl_Assicurazione.SelectedValue), String.Empty, GetNominativoGruppoAssicurazione(ddl_Assicurazione.SelectedValue))
            Case "rbl_TipoVeicolo"
                Dim rbl_TipoVeicolo As RadioButtonList = DirectCast(ctrl, RadioButtonList)
                dr("IDTipoVeicolo") = IIf(String.IsNullOrWhiteSpace(rbl_TipoVeicolo.SelectedValue), DBNull.Value, rbl_TipoVeicolo.SelectedValue)
            Case "ddl_Modello"
                Dim ddl_Modello As DropDownList = DirectCast(ctrl, DropDownList)
                dr("IdModelloVeicolo") = IIf(String.IsNullOrWhiteSpace(ddl_Modello.SelectedValue), DBNull.Value, ddl_Modello.SelectedValue)
            Case "txt_targa"
                dr("Targa") = DirectCast(ctrl, TextBox).Text
            Case "txt_telaio"
                dr("Telaio") = DirectCast(ctrl, TextBox).Text
            Case "txt_NumeroPolizza"
                dr("NumeroPolizza") = DirectCast(ctrl, TextBox).Text
            Case "txt_NumeroSinistro"
                dr("NumeroSinistro") = DirectCast(ctrl, TextBox).Text
            Case "chk_InSosta"
                dr("InParcheggio") = DirectCast(ctrl, CheckBox).Checked
            Case "chk_Sic"
                dr("SIC") = DirectCast(ctrl, CheckBox).Checked
            Case "chk_CONSAP"
                Dim chk_CONSAP As CheckBox = DirectCast(ctrl, CheckBox)
                dr("CONSAP") = chk_CONSAP.Checked

                If chk_CONSAP.Checked Then
                    Dim ddl_Assicurazione As DropDownList = DirectCast(RepItem.FindControl("ddl_Assicurazione"), DropDownList)
                    Dim IdAssicurazioneConsap As Integer = If(GetIdAssicurazioneConsap(), 219)
                    dr("idAssicurazione") = IdAssicurazioneConsap
                    dr("NominativoGruppo") = GetNominativoGruppoAssicurazione(IdAssicurazioneConsap)
                End If
        End Select
        Me.DtVeicoli = dt

        BindaVeicoli()


    End Sub

#End Region

#Region "       CLO FE"
    Private Sub rp_CLO_ItemDataBound(sender As Object, e As RepeaterItemEventArgs) Handles rp_CLO.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim dr As DataRowView = e.Item.DataItem
                Dim rp_AccessoriCLO As Repeater = e.Item.FindControl("rp_AccessoriCLO")

                'rp_AccessoriCLO.DataSource = GetAccess
                rp_AccessoriCLO.DataSource = dr.CreateChildView("IdFornitore")
                rp_AccessoriCLO.DataBind()

                Dim ddl_Mezzo As DropDownList = e.Item.FindControl("ddl_Mezzo")
                ddl_Mezzo.DataSource = GetMezzi(dr("idFornitore"))
                ddl_Mezzo.DataBind()
                ddl_Mezzo.Items.Insert(0, New ListItem(String.Empty, String.Empty))
                ddl_Mezzo.SelectedIndex = 0
                If Not IsDBNull(dr("IdMezzo")) Then ddl_Mezzo.SelectedValue = dr("IdMezzo")

                'Dim txt_DataChiamata As SAControl.Controlli.GeTextBox = e.Item.FindControl("txt_DataChiamata")
                'Dim cmd_DataChiamata As HyperLink = e.Item.FindControl("cmd_DataChiamata")
                'cmd_DataChiamata.NavigateUrl = "javascript:SetNow('" & txt_DataChiamata.ClientID & "')"

                'Dim txt_DataArrivo As SAControl.Controlli.GeTextBox = e.Item.FindControl("txt_DataArrivo")
                'Dim cmd_DataArrivo As HyperLink = e.Item.FindControl("cmd_DataArrivo")
                'cmd_DataArrivo.NavigateUrl = "javascript:SetNow('" & txt_DataArrivo.ClientID & "')"

                'Dim txt_DataTermine As SAControl.Controlli.GeTextBox = e.Item.FindControl("txt_DataTermine")
                'Dim cmd_DataTermine As HyperLink = e.Item.FindControl("cmd_DataTermine")
                'cmd_DataTermine.NavigateUrl = "javascript:SetNow('" & txt_DataTermine.ClientID & "')"

        End Select
    End Sub
    Private Sub rp_Fe_ItemDataBound(sender As Object, e As RepeaterItemEventArgs) Handles rp_Fe.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim dr As DataRowView = e.Item.DataItem
                Dim rp_AccessoriFe As Repeater = e.Item.FindControl("rp_AccessoriFe")

                'rp_AccessoriFe.DataSource = GetAccessori(dr("idFornitore"))
                rp_AccessoriFe.DataSource = dr.CreateChildView("IdFornitore")
                rp_AccessoriFe.DataBind()

                Dim ddl_Mezzo As DropDownList = e.Item.FindControl("ddl_Mezzo")
                ddl_Mezzo.DataSource = GetMezzi(dr("idFornitore"))
                ddl_Mezzo.DataBind()
                ddl_Mezzo.Items.Insert(0, New ListItem(String.Empty, String.Empty))
                ddl_Mezzo.SelectedIndex = 0
                If Not IsDBNull(dr("IdMezzo")) Then ddl_Mezzo.SelectedValue = dr("IdMezzo")

                'Dim txt_DataChiamata As SAControl.Controlli.GeTextBox = e.Item.FindControl("txt_DataChiamata")
                'Dim cmd_DataChiamata As HyperLink = e.Item.FindControl("cmd_DataChiamata")
                'cmd_DataChiamata.NavigateUrl = "javascript:SetNow('" & txt_DataChiamata.ClientID & "')"

                'Dim txt_DataArrivo As SAControl.Controlli.GeTextBox = e.Item.FindControl("txt_DataArrivo")
                'Dim cmd_DataArrivo As HyperLink = e.Item.FindControl("cmd_DataArrivo")
                'cmd_DataArrivo.NavigateUrl = "javascript:SetNow('" & txt_DataArrivo.ClientID & "')"

                'Dim txt_DataTermine As SAControl.Controlli.GeTextBox = e.Item.FindControl("txt_DataTermine")
                'Dim cmd_DataTermine As HyperLink = e.Item.FindControl("cmd_DataTermine")
                'cmd_DataTermine.NavigateUrl = "javascript:SetNow('" & txt_DataTermine.ClientID & "')"

        End Select
    End Sub

    Protected Sub AggiornaCLO(sender As Object, e As EventArgs)
        Dim ctrl As Control = DirectCast(sender, Control)

        Dim RepItem As RepeaterItem = ctrl.NamingContainer
        Dim IDCollegamentoPraticaFornitore As Integer = DirectCast(RepItem.FindControl("hf_IDCollegamentoPraticaFornitore"), HiddenField).Value
        Dim ds As DataSet = Me.DsCLO
        Dim dr As DataRow = ds.Tables("Fornitori").Rows.Find(IDCollegamentoPraticaFornitore)
        Select Case ctrl.ID
            Case "txt_DataChiamata" : dr("DataChiamata") = DirectCast(ctrl, SAControl.Controlli.GeTextBox).Text
            Case "txt_DataArrivo" : dr("DataArrivo") = DirectCast(ctrl, SAControl.Controlli.GeTextBox).Text
            Case "txt_DataTermine" : dr("DataTermineLavori") = DirectCast(ctrl, SAControl.Controlli.GeTextBox).Text
            Case "ddl_Mezzo"
                Using ddl As DropDownList = DirectCast(ctrl, DropDownList)
                    dr("IdMezzo") = IIf(ddl.SelectedValue = "", DBNull.Value, ddl.SelectedValue)
                End Using
        End Select

        'ctrl.Focus()
        Me.DsCLO = ds

        'BindaCLO()

    End Sub
    Protected Sub AggiornaAccessoriCLO(sender As Object, e As EventArgs)
        Dim ctrl As Control = DirectCast(sender, Control)

        Dim RepItem As RepeaterItem = ctrl.NamingContainer
        Dim IDCollegamentoPraticaDettaglioFornitore As Integer = DirectCast(RepItem.FindControl("hf_IDCollegamentoPraticaDettaglioFornitore"), HiddenField).Value
        Dim ds As DataSet = Me.DsCLO
        Dim dr As DataRow = ds.Tables("Accessori").Rows.Find(IDCollegamentoPraticaDettaglioFornitore)
        Select Case ctrl.ID
            Case "txt_ValoreCLO"
                Using txt As SAControl.Controlli.GeTextBox = DirectCast(ctrl, SAControl.Controlli.GeTextBox)
                    dr("Valore") = If(Decimal.TryParse(txt.Text, Nothing), Convert.ToDecimal(txt.Text), 0)
                End Using
        End Select

        'ctrl.Focus()
        Me.DsCLO = ds

        'BindaCLO()

    End Sub

    Protected Sub AggiornaFE(sender As Object, e As EventArgs)
        Dim ctrl As Control = DirectCast(sender, Control)

        Dim RepItem As RepeaterItem = ctrl.NamingContainer
        Dim IDCollegamentoPraticaFornitore As Integer = DirectCast(RepItem.FindControl("hf_IDCollegamentoPraticaFornitore"), HiddenField).Value
        Dim ds As DataSet = Me.DsFE
        Dim dr As DataRow = ds.Tables("Fornitore").Rows.Find(IDCollegamentoPraticaFornitore)
        Select Case ctrl.ID
            Case "txt_DataChiamata" : dr("DataChiamata") = DirectCast(ctrl, SAControl.Controlli.GeTextBox).Text
            Case "txt_DataArrivo" : dr("DataArrivo") = DirectCast(ctrl, SAControl.Controlli.GeTextBox).Text
            Case "txt_DataTermine" : dr("DataTermineLavori") = DirectCast(ctrl, SAControl.Controlli.GeTextBox).Text
            Case "ddl_Mezzo"
                Using ddl As DropDownList = DirectCast(ctrl, DropDownList)
                    dr("IdMezzo") = IIf(ddl.SelectedValue = "", DBNull.Value, Convert.ToInt32(ddl.SelectedValue))
                End Using
        End Select

        'ctrl.Focus()
        Me.DsFE = ds

        'BindaFe()

    End Sub
    Protected Sub AggiornaAccessoriFe(sender As Object, e As EventArgs)
        Dim ctrl As Control = DirectCast(sender, Control)

        Dim RepItem As RepeaterItem = ctrl.NamingContainer
        Dim IDCollegamentoPraticaDettaglioFornitore As Integer = DirectCast(RepItem.FindControl("hf_IDCollegamentoPraticaDettaglioFornitore"), HiddenField).Value
        Dim ds As DataSet = Me.DsFE
        Dim dr As DataRow = ds.Tables("Accessori").Rows.Find(IDCollegamentoPraticaDettaglioFornitore)
        Select Case ctrl.ID
            Case "txt_ValoreFe"
                Using txt As SAControl.Controlli.GeTextBox = DirectCast(ctrl, SAControl.Controlli.GeTextBox)
                    dr("Valore") = If(Decimal.TryParse(txt.Text, Nothing), Convert.ToDecimal(txt.Text), 0)
                End Using
        End Select

        'ctrl.Focus()
        Me.DsFE = ds

        'BindaCLO()

    End Sub
#End Region

#Region "       Chiamante"

    Private Sub ddl_TipoChiamante_SelectedIndexChanged(IDTipoCorpoChiamante As Object, e As EventArgs) Handles ddl_TipoChiamante.SelectedIndexChanged

        pnl_CorpoChiamante.Visible = False
        pnl_AssicurazioneChiamante.Visible = False
        pnl_CittadinoChiamante.Visible = False
        pnl_ScatolaChiamante.Visible = False

        Select Case ddl_TipoChiamante.SelectedValue
            Case 1, 5, 7, 8, 9, 10 '"Forze dell'ordine","Autoattivazione","Ente Convenzionato","Centrale SA Forze dell'ordine","Centrale SA Autoattivazione","Centrale SA Ente Convenzionato"
                pnl_CorpoChiamante.Visible = True
                txt_ComuneChiamante_TextChanged(IDTipoCorpoChiamante, Nothing)

                txt_Cognome.Text = ""
                txt_telefono.Text = ""
                txt_ScatolaNera.Text = ""
            Case 3, 11 '"Cittadino", "Centrale SA Cittadino"
                pnl_CittadinoChiamante.Visible = True
            Case 4 'Assicurazione
                pnl_AssicurazioneChiamante.Visible = True
            Case 2 'Scatola Nera
                pnl_ScatolaChiamante.Visible = True

        End Select
    End Sub

    Private Sub txt_ComuneChiamante_TextChanged(IDTipoCorpoChiamante As Object, e As EventArgs) Handles txt_ComuneChiamante.TextChanged

        If hf_ComuneChiamante.Value <> "" Then
            ddl_TipoCorpoChiamante.DataSource = GetTipiCorpiFiltratiPerTipoChiamante(hf_ComuneChiamante.Value)
            ddl_TipoCorpoChiamante.DataBind()
            ddl_TipoCorpoChiamante.Items.Insert(0, New ListItem(String.Empty, String.Empty))
            If IDTipoCorpoChiamante IsNot Nothing AndAlso IsNumeric(IDTipoCorpoChiamante) Then ddl_TipoCorpoChiamante.SelectedValue = IDTipoCorpoChiamante.ToString
        End If
        ddl_TipoCorpoChiamante_SelectedIndexChanged(Nothing, Nothing)

    End Sub
    Private Sub ddl_TipoCorpoChiamante_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_TipoCorpoChiamante.SelectedIndexChanged

        Dim idComune As Integer?
        Dim IdTipoFornitore As Integer?
        If hf_ComuneChiamante.Value <> "" Then idComune = hf_ComuneChiamante.Value
        If ddl_TipoCorpoChiamante.SelectedValue <> "" Then IdTipoFornitore = ddl_TipoCorpoChiamante.SelectedValue

        ddl_CorpoChiamante.DataSource = GetCorpi(idComune, IdTipoFornitore)
        ddl_CorpoChiamante.DataBind()
        ddl_CorpoChiamante.Items.Insert(0, New ListItem(String.Empty, String.Empty))
        ddl_CorpoChiamante.SelectedIndex = 0

        img_NoteSalaOperativaChiamante.Visible = False
        img_contattiChiamante.Visible = False
    End Sub
    Private Sub ddl_CorpoChiamante_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_CorpoChiamante.SelectedIndexChanged
        Dim NoteSalaOperativaChiamante As String = String.Empty
        If ddl_CorpoChiamante.SelectedIndex > 0 Then
            Dim IDFornitore As Integer = ddl_CorpoChiamante.SelectedValue
            hm_contattiChiamante.DynamicContextKey = IDFornitore
            Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                conn.Open()
                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                    cmd.CommandText = "select isnull(NoteSalaOperativa,'') from Fornitori WHERE IdFornitore=@IdFornitore"
                    cmd.Parameters.AddWithValue("@IdFornitore", IDFornitore)
                    NoteSalaOperativaChiamante = cmd.ExecuteScalar
                End Using
            End Using
        End If

        ltr_NoteSalaOperativaChiamante.Text = String.Format("<b>Note sala operativa</b><hr />{0}", NoteSalaOperativaChiamante)
        img_NoteSalaOperativaChiamante.Visible = Not String.IsNullOrEmpty(NoteSalaOperativaChiamante)

        img_contattiChiamante.Visible = ddl_CorpoChiamante.SelectedIndex > 0

    End Sub

#End Region

#Region "       Corpi intervenuti"
    Private Sub txt_ComuneCorpoPresenzaSulPosto_TextChanged(sender As Object, e As EventArgs) Handles txt_ComuneCorpoPresenzaSulPosto.TextChanged
        If hf_ComuneCorpoPresenzaSulPosto.Value <> "" Then
            Dim IdComune As Integer = hf_ComuneCorpoPresenzaSulPosto.Value

            ddl_TipoCorpoPresenzaSulPosto.DataSource = GetTipiCorpi(IdComune)
            ddl_TipoCorpoPresenzaSulPosto.DataBind()
            ddl_TipoCorpoPresenzaSulPosto.Items.Insert(0, New ListItem(String.Empty, String.Empty))
            ddl_TipoCorpoPresenzaSulPosto.SelectedIndex = 0
        End If
        ddl_TipoCorpoPresenzaSulPosto_SelectedIndexChanged(txt_ComuneCorpoPresenzaSulPosto, Nothing)

    End Sub
    Private Sub txt_ComuneCorpoVerbaleIntegrale_TextChanged(sender As Object, e As EventArgs) Handles txt_ComuneCorpoVerbaleIntegrale.TextChanged
        If hf_ComuneCorpoVerbaleIntegrale.Value <> "" Then
            Dim IdComune As Integer = hf_ComuneCorpoVerbaleIntegrale.Value

            ddl_TipoCorpoVerbaleIntegrale.DataSource = GetTipiCorpi(IdComune)
            ddl_TipoCorpoVerbaleIntegrale.DataBind()
            ddl_TipoCorpoVerbaleIntegrale.Items.Insert(0, New ListItem(String.Empty, String.Empty))
            ddl_TipoCorpoVerbaleIntegrale.SelectedIndex = 0
        End If
        ddl_TipoCorpoVerbaleIntegrale_SelectedIndexChanged(txt_ComuneCorpoVerbaleIntegrale, Nothing)


    End Sub

    Private Sub ddl_TipoCorpoPresenzaSulPosto_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_TipoCorpoPresenzaSulPosto.SelectedIndexChanged
        Dim idComune As Integer?
        Dim IdTipoFornitore As Integer?
        If hf_ComuneCorpoPresenzaSulPosto.Value <> "" Then idComune = hf_ComuneCorpoPresenzaSulPosto.Value
        If ddl_TipoCorpoPresenzaSulPosto.SelectedValue <> "" Then IdTipoFornitore = ddl_TipoCorpoPresenzaSulPosto.SelectedValue

        ddl_CorpoPresenzaSulPosto.DataSource = GetCorpi(idComune, IdTipoFornitore)
        ddl_CorpoPresenzaSulPosto.DataBind()
        ddl_CorpoPresenzaSulPosto.Items.Insert(0, New ListItem(String.Empty, String.Empty))
        ddl_CorpoPresenzaSulPosto.SelectedIndex = 0

        ''ddl_CorpoChiamante_SelectedIndexChanged(ddl_SottoTipoChiamante, Nothing)
        img_NoteSalaOperativaCorpoPresenzaSulPosto.Visible = False
        img_CorpoPresenzaSulPosto.Visible = False

    End Sub
    Private Sub ddl_TipoCorpoVerbaleIntegrale_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_TipoCorpoVerbaleIntegrale.SelectedIndexChanged
        Dim idComune As Integer?
        Dim IdTipoFornitore As Integer?
        If hf_ComuneCorpoVerbaleIntegrale.Value <> "" Then idComune = hf_ComuneCorpoVerbaleIntegrale.Value
        If ddl_TipoCorpoVerbaleIntegrale.SelectedValue <> "" Then IdTipoFornitore = ddl_TipoCorpoVerbaleIntegrale.SelectedValue

        ddl_CorpoVerbaleIntegrale.DataSource = GetCorpi(idComune, IdTipoFornitore)
        ddl_CorpoVerbaleIntegrale.DataBind()
        ddl_CorpoVerbaleIntegrale.Items.Insert(0, New ListItem(String.Empty, String.Empty))
        ddl_CorpoVerbaleIntegrale.SelectedIndex = 0

        'ddl_CorpoChiamante_SelectedIndexChanged(ddl_SottoTipoChiamante, Nothing)
        img_NoteSalaOperativaCorpoVerbaleIntegrale.Visible = False
        img_CorpoVerbaleIntegrale.Visible = False

    End Sub

    Private Sub ddl_CorpoPresenzaSulPosto_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_CorpoPresenzaSulPosto.SelectedIndexChanged
        Dim NoteSalaOperativa As String = String.Empty
        If ddl_CorpoPresenzaSulPosto.SelectedIndex > 0 Then
            Dim IDFornitore As Integer = ddl_CorpoPresenzaSulPosto.SelectedValue
            hme_ContattiCorpoPresenzaSulPosto.DynamicContextKey = IDFornitore
            Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                conn.Open()
                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                    cmd.CommandText = "select isnull(NoteSalaOperativa,'') from Fornitori WHERE IdFornitore=@IdFornitore"
                    cmd.Parameters.AddWithValue("@IdFornitore", IDFornitore)
                    NoteSalaOperativa = cmd.ExecuteScalar
                End Using
            End Using
        End If
        ltr_NoteSalaOperativaCorpoPresenzaSulPosto.Text = String.Format("<b>Note sala operativa</b><hr />{0}", NoteSalaOperativa)
        img_NoteSalaOperativaCorpoPresenzaSulPosto.Visible = Not String.IsNullOrEmpty(NoteSalaOperativa)
        img_CorpoPresenzaSulPosto.Visible = ddl_CorpoPresenzaSulPosto.SelectedIndex > 0
    End Sub
    Private Sub ddl_CorpoVerbaleIntegrale_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_CorpoVerbaleIntegrale.SelectedIndexChanged
        Dim NoteSalaOperativa As String = String.Empty
        If ddl_CorpoVerbaleIntegrale.SelectedIndex > 0 Then
            Dim IDFornitore As Integer = ddl_CorpoVerbaleIntegrale.SelectedValue
            hme_ContattiCorpoVerbaleIntegrale.DynamicContextKey = IDFornitore
            Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                conn.Open()
                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                    cmd.CommandText = "select isnull(NoteSalaOperativa,'') from Fornitori WHERE IdFornitore=@IdFornitore"
                    cmd.Parameters.AddWithValue("@IdFornitore", IDFornitore)
                    NoteSalaOperativa = cmd.ExecuteScalar
                End Using
            End Using
        End If
        ltr_NoteSalaOperativaCorpoVerbaleIntegrale.Text = String.Format("<b>Note sala operativa</b><hr />{0}", NoteSalaOperativa)
        img_NoteSalaOperativaCorpoVerbaleIntegrale.Visible = Not String.IsNullOrEmpty(NoteSalaOperativa)
        img_CorpoVerbaleIntegrale.Visible = ddl_CorpoVerbaleIntegrale.SelectedIndex > 0
    End Sub
#End Region

#Region "       Informazioni aggiuntive"
    Protected Sub AggiornaInformazioniAggiuntive(sender As Object, e As EventArgs)
        Dim ctrl As Control = DirectCast(sender, Control)

        Dim RepItem As RepeaterItem = ctrl.NamingContainer
        Dim IDDettaglioPratica As Integer = DirectCast(RepItem.FindControl("hf_IDDettaglioPratica"), HiddenField).Value
        Dim dt As DataTable = Me.DtInformazioniAggiuntive
        Dim dr As DataRow = dt.Rows.Find(IDDettaglioPratica)
        dr("Valore") = Decimal.TryParse(DirectCast(ctrl, SAControl.Controlli.GeTextBox).Text.Replace(",", "."), 0)
        'Decimal.Parse()
        Me.DtInformazioniAggiuntive = dt

    End Sub
#End Region

#Region "       Fascicoli"
    Private Sub rp_Fascicoli_ItemDataBound(sender As Object, e As RepeaterItemEventArgs) Handles rp_Fascicoli.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim dv As DataRowView = e.Item.DataItem

                Dim chk_IDRisorsaEvidenza As CheckBox = e.Item.FindControl("chk_IDRisorsaEvidenza")
                chk_IDRisorsaEvidenza.InputAttributes.Add("Value", dv("Valore"))
                Dim chk_IDRisorsaCancellare As CheckBox = e.Item.FindControl("chk_IDRisorsaCancellare")
                chk_IDRisorsaCancellare.InputAttributes.Add("Value", dv("Valore"))
        End Select
    End Sub
#End Region

#Region "       Note"
    Private Sub rp_Note_ItemCommand(source As Object, e As RepeaterCommandEventArgs) Handles rp_Note.ItemCommand
        Dim dt As DataTable = Me.DtFascicoloNote

        Select Case e.CommandName
            Case "Elimina"
                dt.Select("IDCollegamentoDocumenti=" & e.CommandArgument).First.Delete()
            Case "Aggiungi"
                Dim txt_NuovaNota As TextBox = e.Item.FindControl("txt_NuovaNota")
                Dim dr As DataRow = dt.NewRow
                dr("Descrizione") = txt_NuovaNota.Text
                dr("isPratica") = True
                dt.Rows.Add(dr)
                txt_NuovaNota.Text = "Testo nuova nota"
        End Select
        Me.DtFascicoloNote = dt
        BindaFascicoliNote()

    End Sub

#End Region


#Region "Salvataggio"

    Private Sub SalvaChiamante()

        Dim IdPersona As Integer? = Nothing
        Dim Cognome As String = String.Empty
        Dim Telefono As String = String.Empty

        Select Case ddl_TipoChiamante.SelectedValue
            Case 1, 5, 7, 8, 9, 10 '"Forze dell'ordine","Autoattivazione","Ente Convenzionato","Centrale SA Forze dell'ordine","Centrale SA Autoattivazione","Centrale SA Ente Convenzionato"
                If ddl_CorpoChiamante.SelectedValue <> "" Then IdPersona = GetIdUtenteDaIdFornitore(ddl_CorpoChiamante.SelectedValue)

            Case 3, 11 '"Cittadino", "Centrale SA Cittadino"
                Cognome = txt_Cognome.Text
                Telefono = txt_telefono.Text
            Case 4 'Assicurazione
                If ddl_AssicurazioneChiamante.SelectedValue <> "" Then IdPersona = GetIdUtenteDaIdAssicurazione(ddl_AssicurazioneChiamante.SelectedValue)
            Case 2 'Scatola Nera
                If ddl_scatolanera.SelectedValue <> "" Then
                    IdPersona = GetIdUtenteDaIdFornitore(ddl_scatolanera.SelectedValue)
                    Cognome = txt_ScatolaNera.Text
                End If
        End Select



        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}

                cmd.CommandText = "UPDATE CollegamentiChiamantiDocumenti" &
                                    " SET IDTipoChiamante=@IDTipoChiamante,IDComune=@IDComune,IdPersona=@IdPersona,Cognome=@Cognome,Telefono=@Telefono" &
                                    " WHERE IDDatiDocumento=@IDDatiDocumento"
                cmd.Parameters.AddWithValue("@IDDatiDocumento", IdDatiDocPratica)
                cmd.Parameters.AddWithValue("@IDTipoChiamante", ddl_TipoChiamante.SelectedValue)
                cmd.Parameters.AddWithValue("@IDComune", IIf(hf_ComuneChiamante.Value = "", DBNull.Value, hf_ComuneChiamante.Value))
                cmd.Parameters.AddWithValue("@IdPersona", DBNull.Value)
                cmd.Parameters.AddWithValue("@Cognome", IIf(Cognome = "", DBNull.Value, Cognome))
                cmd.Parameters.AddWithValue("@Telefono", IIf(Telefono = "", DBNull.Value, Telefono))
                If IdPersona.HasValue Then cmd.Parameters("@IdPersona").Value = IdPersona.Value
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub
    Private Sub SalvaCorpiIntervenuti()

        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}

                cmd.CommandText = "MERGE CollegamentiPraticheFornitori as T" &
                                    " USING (VALUES(@IDCollegamentoPraticaFornitore,@IdFornitore,@IdComune,@IdUtente,@IdTipoIntervento)) AS S (IDCollegamentoPraticaFornitore,IdFornitore,IdComune,IdUtente,IdTipoIntervento)" &
                                    " ON T.IDCollegamentoPraticaFornitore = S.IDCollegamentoPraticaFornitore" &
                                    " WHEN MATCHED THEN" &
                                    " UPDATE SET IdFornitore=S.IdFornitore,IdComune=S.IdComune,IdUtenteOperatore=S.IdUtente,DataOperazione=dbo.PT_getdate()" &
                                    " WHEN NOT MATCHED THEN" &
                                    " INSERT(IdDatiDocPratica,IdFornitore,Principale,idUtenteInserimento,DataInserimento,IdUtenteoperatore,DataOperazione,IdTipoIntervento,idComune)" &
                                    " VALUES(@IdDatiDocPratica,S.IdFornitore,1,S.IdUtente,dbo.PT_getdate(),S.IdUtente,dbo.PT_getdate(),S.IdTipoIntervento,S.IdComune);"

                cmd.Parameters.AddWithValue("@IdUtente", IdentitaCorrente.ID)
                cmd.Parameters.AddWithValue("@IdDatiDocPratica", IdDatiDocPratica)
                cmd.Parameters.Add("@IDCollegamentoPraticaFornitore", SqlDbType.Int)
                cmd.Parameters.Add("@IdFornitore", SqlDbType.Int)
                cmd.Parameters.Add("@IDComune", SqlDbType.Int)
                cmd.Parameters.Add("@IdTipoIntervento", SqlDbType.Int)

                'CorpoPresenzaSulPosto
                cmd.Parameters("@IDCollegamentoPraticaFornitore").Value = IIf(hf_IDCollegamentoPraticaFornitoreCorpoPresenzaSulPosto.Value = "", DBNull.Value, hf_IDCollegamentoPraticaFornitoreCorpoPresenzaSulPosto.Value)
                cmd.Parameters("@IdFornitore").Value = ddl_CorpoPresenzaSulPosto.SelectedValue
                cmd.Parameters("@IDComune").Value = IIf(hf_ComuneCorpoPresenzaSulPosto.Value = "", DBNull.Value, hf_ComuneCorpoPresenzaSulPosto.Value)
                cmd.Parameters("@IdTipoIntervento").Value = 3
                cmd.ExecuteNonQuery()
                'CorpoVerbaleIntegrale
                cmd.Parameters("@IDCollegamentoPraticaFornitore").Value = IIf(hf_IDCollegamentoPraticaFornitoreCorpoVerbaleIntegrale.Value = "", DBNull.Value, hf_IDCollegamentoPraticaFornitoreCorpoVerbaleIntegrale.Value)
                cmd.Parameters("@IdFornitore").Value = ddl_CorpoVerbaleIntegrale.SelectedValue
                cmd.Parameters("@IDComune").Value = IIf(hf_ComuneCorpoVerbaleIntegrale.Value = "", DBNull.Value, hf_ComuneCorpoVerbaleIntegrale.Value)
                cmd.Parameters("@IdTipoIntervento").Value = 2
                cmd.ExecuteNonQuery()
            End Using
        End Using

    End Sub
    Private Sub SalvaCLOFe(Codice As String)
        Dim ds As DataSet
        Select Case Codice
            Case "CLO" : ds = Me.DsCLO
            Case "Fe" : ds = Me.DsFE
            Case Else : Throw New Exception("Codice sballato")
        End Select

        If ds.HasChanges Then

            If ds.Tables("Fornitori") IsNot Nothing Then
                For Each dr As DataRow In ds.Tables("Fornitori").Rows
                    Console.Write(dr.RowState)
                    Select Case dr.RowState
                        Case DataRowState.Modified
                            Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                                conn.Open()
                                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                                    cmd.CommandText = "UPDATE CollegamentiPraticheFornitori" &
                                        " SET DataChiamata=@DataChiamata,DataArrivo=@DataArrivo,DataTermineLavori=@DataTermineLavori," &
                                        " IdMezzo=@IdMezzo" &
                                        " WHERE IDCollegamentoPraticaFornitore=@IDCollegamentoPraticaFornitore"
                                    cmd.Parameters.AddWithValue("@IDCollegamentoPraticaFornitore", dr("IDCollegamentoPraticaFornitore"))
                                    cmd.Parameters.AddWithValue("@DataChiamata", dr("DataChiamata"))
                                    cmd.Parameters.AddWithValue("@DataArrivo", dr("DataArrivo"))
                                    cmd.Parameters.AddWithValue("@DataTermineLavori", dr("DataTermineLavori"))
                                    cmd.Parameters.AddWithValue("@IdMezzo", dr("IdMezzo"))
                                    cmd.ExecuteNonQuery()
                                    'in caso di aggiunte righe ricordare di mettere anche IDDatiDocPratica nella where
                                End Using
                            End Using
                    End Select
                Next
            End If

            If ds.Tables("Accessori") IsNot Nothing Then
                For Each dr As DataRow In ds.Tables("Accessori").Rows
                    Console.Write(dr.RowState)
                    Select Case dr.RowState
                        Case DataRowState.Modified
                            Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                                conn.Open()
                                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                                    cmd.CommandText = "UPDATE CollegamentiPraticheDettagliFornitori" &
                                        " SET Valore=@Valore" &
                                        " WHERE IDCollegamentoPraticaDettaglioFornitore=@IDCollegamentoPraticaDettaglioFornitore"
                                    cmd.Parameters.AddWithValue("@IDCollegamentoPraticaDettaglioFornitore", dr("IDCollegamentoPraticaDettaglioFornitore"))
                                    cmd.Parameters.AddWithValue("@Valore", dr("Valore"))

                                    cmd.ExecuteNonQuery()
                                    'in caso di aggiunte righe ricordare di mettere anche IDDatiDocPratica nella where
                                End Using
                            End Using
                    End Select
                Next
            End If
        End If
    End Sub
    Private Sub SalvaVeicoli()
        Dim dt As DataTable = Me.DtVeicoli

        For Each dr As DataRow In dt.Rows
            Console.Write(dr.RowState)
            Select Case dr.RowState
                Case DataRowState.Deleted
                    Try
                        Using ts As New Transactions.TransactionScope
                            Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                                conn.Open()
                                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                                    cmd.CommandText = "Update CollegamentiPraticheVeicoli" &
                                        " SET DataCancellazione=dbo.PT_getdate(),IDUtenteCancellazione=@IDUtenteCancellazione,Cancellato=1" &
                                        " WHERE IDCollegamentoPraticaVeicolo=@IDCollegamentoPraticaVeicolo and IDDatiDocPratica=@IDDatiDocPratica"
                                    cmd.Parameters.AddWithValue("@IDCollegamentoPraticaVeicolo", dr("IDCollegamentoPraticaVeicolo", DataRowVersion.Original))
                                    cmd.Parameters.AddWithValue("@IDDatiDocPratica", IdDatiDocPratica) 'Questo per evitare che un'altro utente abbia già aggiunto lo stesso IDCollegamentoPraticaVeicolo
                                    cmd.Parameters.AddWithValue("@IDUtenteCancellazione", IdentitaCorrente.ID)
                                    cmd.ExecuteNonQuery()
                                End Using
                            End Using
                            ts.Complete()
                        End Using
                    Catch ex As Exception
                        Throw
                    End Try
                Case DataRowState.Modified
                    Using ts As New Transactions.TransactionScope
                        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                            conn.Open()
                            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                                cmd.CommandText = "UPDATE Veicoli" &
                                    " SET IdModelloVeicolo=@IdModelloVeicolo,Targa=@Targa,Telaio=@Telaio,IDTipoVeicolo=@IDTipoVeicolo" &
                                    " WHERE IdVeicolo=@IdVeicolo"
                                cmd.Parameters.AddWithValue("@IdVeicolo", dr("IdVeicolo"))
                                cmd.Parameters.AddWithValue("@IdModelloVeicolo", dr("IdModelloVeicolo"))
                                cmd.Parameters.AddWithValue("@Targa", dr("Targa"))
                                cmd.Parameters.AddWithValue("@Telaio", dr("Telaio"))
                                cmd.Parameters.AddWithValue("@IDTipoVeicolo", dr("IDTipoVeicolo"))
                                cmd.ExecuteNonQuery()
                            End Using
                            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                                cmd.CommandText = "UPDATE CollegamentiPraticheVeicoli" &
                                    " SET idAssicurazione=@idAssicurazione,NumeroPolizza=@NumeroPolizza,NumeroSinistro=@NumeroSinistro,InParcheggio=@InParcheggio,SIC=@SIC,CONSAP=@CONSAP,DataOperazione=dbo.PT_getdate(),IDUtenteOperatore=@IDUtente" &
                                    " WHERE IDCollegamentoPraticaVeicolo=@IDCollegamentoPraticaVeicolo and IDDatiDocPratica=@IDDatiDocPratica"
                                cmd.Parameters.AddWithValue("@IDCollegamentoPraticaVeicolo", dr("IDCollegamentoPraticaVeicolo"))
                                'cmd.Parameters.AddWithValue("@IdVeicolo", dr("IdVeicolo"))
                                cmd.Parameters.AddWithValue("@IDDatiDocPratica", IdDatiDocPratica) 'Questo per evitare che un'altro utente abbia già aggiunto lo stesso IDCollegamentoPraticaVeicolo
                                cmd.Parameters.AddWithValue("@idAssicurazione", dr("idAssicurazione"))
                                cmd.Parameters.AddWithValue("@NumeroPolizza", dr("NumeroPolizza"))
                                cmd.Parameters.AddWithValue("@NumeroSinistro", dr("NumeroSinistro"))
                                cmd.Parameters.AddWithValue("@InParcheggio", dr("InParcheggio"))
                                cmd.Parameters.AddWithValue("@SIC", dr("SIC"))
                                cmd.Parameters.AddWithValue("@CONSAP", dr("CONSAP"))
                                cmd.Parameters.AddWithValue("@IDUtente", IdentitaCorrente.ID)
                                cmd.ExecuteNonQuery()
                            End Using
                        End Using
                        ts.Complete()
                    End Using
                Case DataRowState.Added
                    Using ts As New Transactions.TransactionScope
                        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                            conn.Open()
                            Dim IdVeicolo As Integer
                            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                                cmd.CommandText = "INSERT INTO Veicoli (IdModelloVeicolo,Targa,Telaio,IDTipoVeicolo)" &
                                    " OUTPUT Inserted.IDVeicolo" &
                                    " VALUES(@IdModelloVeicolo,@Targa,@Telaio,@IDTipoVeicolo)"
                                cmd.Parameters.AddWithValue("@IdModelloVeicolo", dr("IdModelloVeicolo"))
                                cmd.Parameters.AddWithValue("@Targa", dr("Targa"))
                                cmd.Parameters.AddWithValue("@Telaio", dr("Telaio"))
                                cmd.Parameters.AddWithValue("@IDTipoVeicolo", dr("IDTipoVeicolo"))
                                IdVeicolo = cmd.ExecuteScalar
                            End Using
                            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                                cmd.CommandText = "INSERT INTO CollegamentiPraticheVeicoli (IDDatiDocPratica,IdVeicolo,idAssicurazione,NumeroPolizza,NumeroSinistro,InParcheggio,SIC,CONSAP,IDUtenteInserimento,DataInserimento,DataOperazione,IDUtenteOperatore)" &
                                    " VALUES(@IDDatiDocPratica,@IdVeicolo,@idAssicurazione,@NumeroPolizza,@NumeroSinistro,@InParcheggio,@SIC,@CONSAP,@IDUtente,dbo.PT_getdate(),dbo.PT_getdate(),@IDUtente)"
                                cmd.Parameters.AddWithValue("@IDDatiDocPratica", IdDatiDocPratica)
                                cmd.Parameters.AddWithValue("@IdVeicolo", IdVeicolo)
                                cmd.Parameters.AddWithValue("@idAssicurazione", dr("idAssicurazione"))
                                cmd.Parameters.AddWithValue("@NumeroPolizza", dr("NumeroPolizza"))
                                cmd.Parameters.AddWithValue("@NumeroSinistro", dr("NumeroSinistro"))
                                cmd.Parameters.AddWithValue("@InParcheggio", dr("InParcheggio"))
                                cmd.Parameters.AddWithValue("@SIC", dr("SIC"))
                                cmd.Parameters.AddWithValue("@CONSAP", dr("CONSAP"))
                                cmd.Parameters.AddWithValue("@IDUtente", IdentitaCorrente.ID)
                                cmd.ExecuteNonQuery()
                            End Using
                        End Using
                        ts.Complete()
                    End Using
            End Select
        Next

    End Sub
    Private Sub SalvaInformazioniAggiuntive()
        Dim dt As DataTable = Me.DtInformazioniAggiuntive
        For Each dr As DataRow In dt.Rows
            Console.Write(dr.RowState)
            Select Case dr.RowState
                Case DataRowState.Modified
                    Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                        conn.Open()
                        Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                            cmd.CommandText = "UPDATE DettaglioPratica" &
                                " SET Valore=@Valore" &
                                " WHERE IDDettaglioPratica=@IDDettaglioPratica"
                            cmd.Parameters.AddWithValue("@IDDettaglioPratica", dr("IDDettaglioPratica"))
                            cmd.Parameters.AddWithValue("@Valore", dr("Valore"))
                            Console.WriteLine("IdDettaglioPratica={0} Valore={1}", dr("IdDettaglioPratica"), dr("Valore"))
                            cmd.ExecuteNonQuery()
                            'in caso di aggiunte righe ricordare di mettere anche IDDatiDocPratica nella where
                        End Using
                    End Using
            End Select
        Next
    End Sub
    Private Sub SalvaPratica()
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                Dim IDCollegamentoPraticaVeicolo As Integer = DataRowVersion.Original
                cmd.CommandText = "Update Pratiche" &
                    " SET" &
                    " VeicoliNonPresentiFFOO=@VeicoliNonPresentiFFOO,VeicoliIgnoti=@VeicoliIgnoti," &
                    " DescrizioneIncidente=@DescrizioneIncidente,Note=@Note,NoteGestore=@NoteGestore," &
                    " IDTipoTariffarioTipoIncidente=@IDTipoTariffarioTipoIncidente," &
                    " DataRichiestaVerbale=@DataRichiestaVerbale,DataAcquisizioneVerbale=@DataAcquisizioneVerbale,DataAcquisizioneFoto=@DataAcquisizioneFoto," &
                    " FotoNonPermesse=@FotoNonPermesse,DataRichiestaVerbaleIntegrale=@DataRichiestaVerbaleIntegrale,DataAcquisizioneVerbaleIntegrale=@DataAcquisizioneVerbaleIntegrale," &
                    " VerbaleIntegraleLetto=@VerbaleIntegraleLetto," &
                    " SinistroNonRilevato=@SinistroNonRilevato," &
                    " IDStatoAmministrativo=@IDStatoAmministrativo,IDDettaglioStatoAmministrativo=@IDDettaglioStatoAmministrativo," &
                    " IDUtenteOperatore=@IDUtenteOperatore,DataOperazione=dbo.PT_getdate()" &
                    " WHERE IDDatiDocumento=@IDDatiDocPratica"

                cmd.Parameters.AddWithValue("@IDDatiDocPratica", IdDatiDocPratica)
                cmd.Parameters.AddWithValue("@IDUtenteOperatore", IdentitaCorrente.ID)

                'Veicoli
                cmd.Parameters.AddWithValue("@VeicoliNonPresentiFFOO", chk_VeicoliDaRichiedereFFOO.Checked)
                cmd.Parameters.AddWithValue("@VeicoliIgnoti", chk_VeicoliIgnoti.Checked)

                'Informazioni aggiuntive
                cmd.Parameters.AddWithValue("@DescrizioneIncidente", txt_InformazioniAggiuntive_Descrizione.Text)
                cmd.Parameters.AddWithValue("@Note", txt_InformazioniAggiuntive_Note.Text)
                cmd.Parameters.AddWithValue("@NoteGestore", txt_InformazioniAggiuntive_NoteGestore.Text)

                'TipoIncidente
                cmd.Parameters.AddWithValue("@IDTipoTariffarioTipoIncidente", rbl_TipoIncidente.SelectedValue)

                'Verbale
                cmd.Parameters.AddWithValue("@DataRichiestaVerbale", IIf(txt_DataRichiestaVerbale.Text = "", DBNull.Value, txt_DataRichiestaVerbale.Text))
                cmd.Parameters.AddWithValue("@DataAcquisizioneVerbale", IIf(txt_DataAcquisizioneVerbale.Text = "", DBNull.Value, txt_DataAcquisizioneVerbale.Text))
                cmd.Parameters.AddWithValue("@DataAcquisizioneFoto", IIf(txt_DataAcquisizioneFoto.Text = "", DBNull.Value, txt_DataAcquisizioneFoto.Text))
                cmd.Parameters.Add("@FotoNonPermesse", SqlDbType.Bit).Value = chk_FotoNonPermesse.Checked
                cmd.Parameters.AddWithValue("@DataRichiestaVerbaleIntegrale", IIf(txt_DataRichiestaVerbaleIntegrale.Text = "", DBNull.Value, txt_DataRichiestaVerbaleIntegrale.Text))
                cmd.Parameters.AddWithValue("@DataAcquisizioneVerbaleIntegrale", IIf(txt_DataAcquisizioneVerbaleIntegrale.Text = "", DBNull.Value, txt_DataAcquisizioneVerbaleIntegrale.Text))
                cmd.Parameters.Add("@VerbaleIntegraleLetto", SqlDbType.Bit).Value = chk_VerbaleIntegraleLetto.Checked

                'Stato amministrativo
                cmd.Parameters.AddWithValue("@IDStatoAmministrativo", ddl_StatoAmministrativo.SelectedValue)
                cmd.Parameters.AddWithValue("@IDDettaglioStatoAmministrativo", IIf(ddl_DettaglioStatoAmministrativo.SelectedValue = "", DBNull.Value, ddl_DettaglioStatoAmministrativo.SelectedValue))

                'Corpi
                cmd.Parameters.AddWithValue("@SinistroNonRilevato", chk_SinistroNonRilevato.Checked)

                cmd.ExecuteNonQuery()
            End Using



        End Using
    End Sub
    Private Sub SalvaModulo()

        Dim _P As New SAApplication.Oggetti.Documenti.Pratica With {
                                                                    .ID = IdDatiDocPratica,
                                                                    .ModelloDocumento = New SAApplication.Oggetti.Supporto.ModelloDocumento With {
                                                                    .Committente = New SAApplication.Oggetti.Committente With {.ID = 1}}
                                                                    }

        Using dm As New SAApplication.DataManager
            Dim _Stampa As New SAApplication.Oggetti.Supporto.Stampa
            _Stampa.FileStampa = "StampaSversamento.rdlc"
            _Stampa.Risorsa.NomeFile = "Modulo Sversamento_" & _P.ID
            _Stampa = SAApplication.Controller.Documenti.PraticaController.Stampa(dm, _P, _Stampa)

            Dim ef As SAApplication.Oggetti.Supporto.ElementoFascicolo
            Try
                ef = SAApplication.Controller.Supporto.ElementoFascicoloController.getOggetto(dm, _P.ID, "Verbale")
                If Not IsNothing(ef.Risorsa) Then SAApplication.Controller.Supporto.RisorsaController.Elimina(ef.Risorsa.ID)
            Catch ex1 As SAApplication.Eccezioni.GretaEasyEccezione
                If ex1.Type = SAApplication.Eccezioni.GretaEasyEccezione.TipiErrore.NOT_FOUND Then
                    ef = New SAApplication.Oggetti.Supporto.ElementoFascicolo With {
                        .IDDatiDocumento = _P.ID,
                        .IdUtenteCreazione = IdentitaCorrente.ID,
                        .Descrizione = "Modulo Sversamento",
                        .TipoCollegamentoDocumenti = SAApplication.Oggetti.Supporto.ElementoFascicolo.TipiCollegamentoDocumenti.Allegato,
                        .Chiave = "Verbale",
                        .Evidenza = True
                    }
                Else
                    Throw ex1
                End If
            Catch ex As Exception
                Throw ex
            End Try
            ef.Evidenza = True
            ef.Risorsa = _Stampa.Risorsa

            SAApplication.Controller.Supporto.ElementoFascicoloController.Aggiorna(dm, ef)
        End Using
    End Sub
    Private Sub SalvaFascicoloSVE()
        For Each i As RepeaterItem In rp_Fascicoli.Items

            Dim chk_IDRisorsaCancellare As CheckBox = i.FindControl("chk_IDRisorsaCancellare")

            If chk_IDRisorsaCancellare IsNot Nothing AndAlso chk_IDRisorsaCancellare.Checked Then
                Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                    conn.Open()
                    Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                        cmd.CommandText = "Update CD" &
                                " SET CD.DataCancellazione=dbo.PT_getdate(),Cancellato=1,IdUtenteCancellazione=@IDUtenteCancellazione" &
                                " FROM CollegamentiDocumenti CD" &
                                " INNER JOIN VistaRisorseImmagini r on r.Chiave4=CONVERT(varchar(50),cd.IDCollegamentoDocumenti)" &
                                " WHERE r.IdRisorsaImmagine=@IdRisorsaImmagine"
                        cmd.Parameters.AddWithValue("@IdRisorsaImmagine", chk_IDRisorsaCancellare.InputAttributes("Value").Split("|")(0))
                        cmd.Parameters.AddWithValue("@IDUtenteCancellazione", IdentitaCorrente.ID)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

            Else

                Dim chk_IDRisorsaEvidenza As CheckBox = i.FindControl("chk_IDRisorsaEvidenza")
                If chk_IDRisorsaEvidenza IsNot Nothing Then
                    Dim isSversamento As Boolean = chk_IDRisorsaEvidenza.InputAttributes("Value").Split("|")(1) = "1" 'test è una risorsa di sversamento?
                    Dim IdRisorsaImmagine As Integer = chk_IDRisorsaEvidenza.InputAttributes("Value").Split("|")(0)

                    If isSversamento Then
                        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                            conn.Open()
                            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                                cmd.CommandText = "Update CD" &
                                        " SET CD.Evidenza=@Evidenza" &
                                        " FROM CollegamentiDocumenti CD" &
                                        " INNER JOIN VistaRisorseImmagini r on r.Chiave4=CONVERT(varchar(50),cd.IDCollegamentoDocumenti)" &
                                        " WHERE r.IdRisorsaImmagine=@IdRisorsaImmagine AND isnull(cd.Evidenza,0)<>@Evidenza"
                                cmd.Parameters.AddWithValue("@IdDatiDocSversamento", IdDatiDocPratica)
                                cmd.Parameters.AddWithValue("@IdRisorsaImmagine", IdRisorsaImmagine)
                                cmd.Parameters.AddWithValue("@Evidenza", chk_IDRisorsaEvidenza.Checked)
                                cmd.ExecuteNonQuery()
                            End Using
                        End Using
                    ElseIf chk_IDRisorsaEvidenza.Checked Then

                        Using t As New Transactions.TransactionScope
                            Dim IdCollegamentoDocumenti As Integer = 0
                            'inserisco il nuovo collegamento
                            Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                                conn.Open()
                                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                                    cmd.CommandText = "INSERT into CollegamentiDocumenti(IdDatiDocumento,IDUtenteInserimento,DataInserimento,Descrizione,IDTipoCollegamentoDocumenti,NomeAllegato,Chiave,Evidenza)" &
                                        " OUTPUT INSERTED.IDCollegamentoDocumenti" &
                                        " select @IdDatiDocSversamento,@IDUtenteInserimento,dbo.PT_getdate(),CD.Descrizione,CD.IDTipoCollegamentoDocumenti,CD.NomeAllegato,CD.Chiave,1" &
                                        " from CollegamentiDocumenti CD" &
                                        " INNER JOIN VistaRisorseImmagini r on r.Chiave4=CONVERT(varchar(50),CD.IDCollegamentoDocumenti)" &
                                        " WHERE" &
                                        " r.IdRisorsaImmagine=@IdRisorsaImmagine" &
                                        " AND CD.IdDatiDocumento=@IdDatiDocTrasparenza"


                                    cmd.Parameters.AddWithValue("@IdDatiDocSversamento", IdDatiDocPratica)
                                    cmd.Parameters.AddWithValue("@IdDatiDocTrasparenza", IdDatiDocTrasparenza)
                                    cmd.Parameters.AddWithValue("@IdRisorsaImmagine", IdRisorsaImmagine)
                                    cmd.Parameters.AddWithValue("@IDUtenteInserimento", IdentitaCorrente.ID)
                                    IdCollegamentoDocumenti = cmd.ExecuteScalar
                                End Using
                            End Using

                            'copio la risorsa dalla Trasparenza verso lo sversamento mettendogli in Chiave4 il nuovo IDCollegamentoDocumenti 
                            Using conn As New SqlClient.SqlConnection(StringaDiConnessioneFiles)
                                conn.Open()
                                Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                                    cmd.CommandText = "insert into RisorseImmagini(Chiave1,Chiave2,Chiave3,Chiave4,FileData,NomeFile,Versione,DataInserimento,FileDataAnteprima,Compressa,Anteprima)" &
                                        " select Chiave1,Chiave2,Chiave3,@IDCollegamentoDocumenti,FileData,NomeFile,Versione,DataInserimento,FileDataAnteprima,Compressa,Anteprima" &
                                        " from RisorseImmagini" &
                                        " WHERE IdRisorsaImmagine=@IdRisorsaImmagine"

                                    cmd.Parameters.AddWithValue("@IDCollegamentoDocumenti", IdCollegamentoDocumenti)
                                    cmd.Parameters.AddWithValue("@IdRisorsaImmagine", IdRisorsaImmagine)
                                    cmd.ExecuteNonQuery()
                                End Using
                            End Using

                            t.Complete()
                        End Using
                    End If

                End If
            End If

        Next

    End Sub
    Private Sub SalvaFascicoloNoteSVE()
        Dim dt As DataTable = Me.DtFascicoloNote

        For Each dr As DataRow In dt.Rows
            Console.Write(dr.RowState)
            Select Case dr.RowState
                Case DataRowState.Deleted
                    Try
                        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                            conn.Open()
                            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                                cmd.CommandText = "Update CollegamentiDocumenti" &
                                    " SET DataCancellazione=dbo.PT_getdate(),Cancellato=1,IDUtenteCancellazione=@IDUtenteCancellazione" &
                                    " WHERE IDCollegamentoDocumenti=@IDCollegamentoDocumenti"
                                cmd.Parameters.AddWithValue("@IDCollegamentoDocumenti", dr("IDCollegamentoDocumenti", DataRowVersion.Original))
                                cmd.Parameters.AddWithValue("@IDUtenteCancellazione", IdentitaCorrente.ID)
                                cmd.ExecuteNonQuery()
                            End Using
                        End Using
                    Catch ex As Exception
                        Throw
                    End Try

                Case DataRowState.Added

                    Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
                        conn.Open()
                        Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                            cmd.CommandText = "INSERT INTO CollegamentiDocumenti (IDDatiDocumento,IDUtenteInserimento,DataInserimento,Descrizione,IDTipoCollegamentoDocumenti)" &
                                " VALUES(@IDDatiDocPratica,@IDUtente,dbo.PT_getdate(),@Descrizione,4)"
                            cmd.Parameters.AddWithValue("@IDDatiDocPratica", IdDatiDocPratica)
                            cmd.Parameters.AddWithValue("@IDUtente", IdentitaCorrente.ID)
                            cmd.Parameters.AddWithValue("@Descrizione", dr("Descrizione"))
                            cmd.ExecuteNonQuery()
                        End Using
                    End Using
            End Select
        Next
    End Sub
    Private Sub SalvaNuovoCostoClo()

        'Calcolo costo CLO

        Dim Costo As Decimal = 0
        Using conn As New SqlClient.SqlConnection(StringaDiConnessione)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandType = CommandType.StoredProcedure
                cmd.CommandText = "up_GetCompensiCLO"
                cmd.Parameters.AddWithValue("@DallaData", DBNull.Value)
                cmd.Parameters.AddWithValue("@AllaData", DBNull.Value)
                cmd.Parameters.AddWithValue("@IdDatiDocPratica", IdDatiDocPratica)
                Costo = cmd.ExecuteScalar
            End Using
            ltr_Costo.Text = String.Format("{0:c2}", Costo)
            Using cmd As New SqlClient.SqlCommand With {.Connection = conn}
                cmd.CommandText = "UPDATE Pratiche SET Costo=@Costo WHERE IDDatiDocumento=@IDDatiDocPratica"
                cmd.Parameters.AddWithValue("@IdDatiDocPratica", IdDatiDocPratica)
                cmd.Parameters.AddWithValue("@Costo", Costo)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub
#End Region


#Region "Utility"
    Private Shared Function Object2Byte(o As Object) As Byte()
        Dim zipb As Byte() = Nothing

        If o IsNot Nothing Then
            o.RemotingFormat = SerializationFormat.Binary
            Dim b As Byte() = Nothing

            Using ms As New IO.MemoryStream
                Dim formattatore As New Runtime.Serialization.Formatters.Binary.BinaryFormatter
                formattatore.Serialize(ms, o)
                b = ms.ToArray
            End Using

            Using ms As New IO.MemoryStream
                Using zip As New IO.Compression.GZipStream(ms, IO.Compression.CompressionMode.Compress)
                    zip.Write(b, 0, b.Length)
                End Using
                zipb = ms.ToArray
            End Using
        End If

        Return zipb
    End Function
    Private Shared Function Byte2Object(Of T)(b() As Byte) As T
        Dim Appo As T = Nothing

        If b IsNot Nothing Then

            Dim bUnZip As Byte()
            Using outputStream As New IO.MemoryStream
                Using inputStream As New IO.MemoryStream(b)
                    Using zip As New IO.Compression.GZipStream(inputStream, IO.Compression.CompressionMode.Decompress)
                        zip.CopyTo(outputStream)
                    End Using
                End Using
                bUnZip = outputStream.ToArray()
            End Using

            Using ms As New IO.MemoryStream(bUnZip)
                Dim formattatore As New Runtime.Serialization.Formatters.Binary.BinaryFormatter
                Appo = formattatore.Deserialize(ms)
            End Using
        End If

        Return Appo


    End Function
#End Region

    Private Sub cmd_salva_Click(sender As Object, e As EventArgs) Handles cmd_salva.Click
        Dim sbErrori As New StringBuilder

        Try
            SalvaPratica()
        Catch ex As Exception
            sbErrori.AppendLine(ex.Message)
        End Try

        Try
            SalvaChiamante()
        Catch ex As Exception
            sbErrori.AppendLine(ex.Message)
        End Try

        Try
            SalvaCorpiIntervenuti()
        Catch ex As Exception
            sbErrori.AppendLine(ex.Message)
        End Try

        Try
            SalvaVeicoli()
            Me.DtVeicoli = Nothing
            BindaVeicoli()
        Catch ex As Exception
            sbErrori.AppendLine(ex.Message)
        End Try

        Try
            SalvaCLOFe("CLO")
            Me.DsCLO = Nothing
            BindaCLO()
        Catch ex As Exception
            sbErrori.AppendLine(ex.Message)
        End Try

        Try
            SalvaCLOFe("Fe")
            Me.DsFE = Nothing
            BindaFe()
        Catch ex As Exception
            sbErrori.AppendLine(ex.Message)
        End Try

        Try
            SalvaInformazioniAggiuntive()
        Catch ex As Exception
            sbErrori.AppendLine(ex.Message)
        End Try

        Try
            SalvaModulo()
        Catch ex As Exception
            sbErrori.AppendLine(ex.Message)
        End Try

        Try
            SalvaFascicoloSVE()
            BindaFascicoli()
        Catch ex As Exception
            sbErrori.AppendLine(ex.Message)
        End Try

        Try
            SalvaFascicoloNoteSVE()
            BindaFascicoliNote()
        Catch ex As Exception
            sbErrori.AppendLine(ex.Message)
        End Try

        Try
            SalvaNuovoCostoClo()
        Catch ex As Exception
            sbErrori.AppendLine(ex.Message)
        End Try


        Dim Esito As String
        If sbErrori.Length = 0 Then
            Esito = "Salvataggio avvenuto correttamente"
        Else
            Esito = "Errore nel salvataggio<br/>Si sono verificati i seguenti errori:<br/>" & sbErrori.Replace(vbCrLf, "<br/>").ToString
        End If

        'http://localhost/SaWeb/Funzioni/VerificaVerbaliNewGest.aspx?codfun=NewVerbG1&IdDatidoc=513941
        Me.PopUp.Redirect = Request.RawUrl
        Me.PopUp.TipoFinestra = Componenti.GePopUp.Tipo.Messaggio
        Me.PopUp.Messaggio = Esito
        Me.PopUp.Mostra()


        'ScriptManager.RegisterStartupScript(up_Comandi, up_Comandi.GetType(), "Esito", "showDialog('" & Esito & "');", True)

    End Sub





End Class