Imports obj = SAApplication.Oggetti.Documenti
Imports ctrlObj = SAApplication.Controller.Documenti
Imports Doc = SAApplication.Oggetti.Documenti
Imports SAApplication
Imports ctrlDoc = SAApplication.Controller.Documenti
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Controller.Supporto.Anagrafica
Imports SAApplication.Controller.Documenti.Componenti
Imports SAApplication.Controller.Supporto
Imports SAApplication.Oggetti.Supporto

Public Class DettaglioSitoEsterno2
    Inherits System.Web.UI.Page
    Private Property IdDatiDocumento As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Autorizzato As Boolean = RicercaSitoEsterno2.CheckAutorizzazione(Request.QueryString("U"), _
                                                                Request.QueryString("T"), _
                                                                Request.QueryString("D"), _
                                                                Request.QueryString("S"))
        If Autorizzato Then
            IdDatiDocumento = Utility.Crypt.DecryptQueryString(Request("Id"))
            Leggi()
        End If
    End Sub

    Private Sub Leggi()
        Dim dm As New DataManager

        Dim _Trasparenza As Doc.Trasparenza = New Doc.Trasparenza
        _Trasparenza.ID = IdDatiDocumento

        ctrlDoc.TrasparenzaController.GetOggetto(dm, -1, _Trasparenza)

        If _Trasparenza.DataIncidente.HasValue Then ltr_DataIncidente.Text = _Trasparenza.DataIncidente.Value.ToString
        If _Trasparenza.PertinenzeDanneggiate.HasValue Then chk_PertDanneggiate.Checked = _Trasparenza.PertinenzeDanneggiate
        If _Trasparenza.PresenzaFeriti.HasValue Then chk_PresenzaFeriti.ValoreDB = _Trasparenza.PresenzaFeriti
        If _Trasparenza.PresenzaTestimoni.HasValue Then chk_PresenzaTestimoni.ValoreDB = _Trasparenza.PresenzaTestimoni
        If _Trasparenza.NumeroFeriti.HasValue Then txt_NumeroFeriti.ValoreDB = _Trasparenza.NumeroFeriti
        If _Trasparenza.NumeroTestimoni.HasValue Then txt_NumeroTestimoni.ValoreDB = _Trasparenza.NumeroTestimoni
        If _Trasparenza.NumeroTestimoniRiferiti.HasValue Then chk_NumTestimoniRif.ValoreDB = _Trasparenza.NumeroTestimoniRiferiti
        If _Trasparenza.NumeroTestimoniVerificato.HasValue Then chk_NumTestimoniVer.ValoreDB = _Trasparenza.NumeroTestimoniVerificato
        '  If Not String.IsNullOrEmpty(_Trasparenza.DescrizionePertinenzeDanneggiate) Then ltr_PertDanneggiate.Text = _Trasparenza.DescrizionePertinenzeDanneggiate

        If _Trasparenza.Tratta.IdTratta.HasValue OrElse _Trasparenza.Tratta.IdProvincia.HasValue Then
            GeTrattaEvento1.ValoreDB = _Trasparenza.Tratta
        End If

        If _Trasparenza.Chiamante.TipoChiamante.ID.HasValue Then
            Chiamante1.ValoreDB = _Trasparenza.Chiamante
        End If

        lis_Veicoli.ValoreDB = _Trasparenza.Veicoli


        If _Trasparenza.IDProvinciaOperatore.HasValue Then ltr_Provincia.Text = _Trasparenza.ProvinciaOperatore
        If _Trasparenza.Operatore.ID.HasValue Then
            ltr_Operatore.Text = _Trasparenza.Operatore.Fornitore.Persona.Denominazione
            If _Trasparenza.Operatore.Mezzo.ID.HasValue Then
                Dim v As obj.Componenti.Veicolo = VeicoloController.GetOggetto(_Trasparenza.Operatore.Mezzo.ID)
                ltr_mezzo.Text = v.TargaConMezzo
            End If

            If _Trasparenza.Operatore.DataArrivo.HasValue Then ltr_DataArrivo.Text = _Trasparenza.Operatore.DataArrivo
        End If


        Try
            Dim elemfasc As List(Of ElementoFascicolo) = FascicoloController.GetElementi(dm, -1, IdDatiDocumento).FindAll(Function(Ele) Ele.Chiave = "Allegati Trasparenza")
            rp_allegati.DataSource = elemfasc
            rp_allegati.DataBind()

        Catch ex As Exception
            '        Throw ex
        End Try

        dm.Dispose()


    End Sub

    Private Sub rp_allegati_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rp_allegati.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.AlternatingItem, ListItemType.Item
                Dim el As ElementoFascicolo = DirectCast(e.Item.DataItem, ElementoFascicolo)
                Dim link As HyperLink = e.Item.FindControl("hl_Risorsa")
                link.Text = el.Risorsa.NomeFileSenzaEstensione
                link.NavigateUrl = el.Risorsa.GetUrl
        End Select
    End Sub
End Class