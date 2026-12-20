Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Controller.Supporto
Imports System.Web
Imports SAControl.Controlli
Imports SAControl.Componenti
Imports SAApplication.Controller
Imports SAApplication.Eccezioni

Partial Public Class IntestazioneDocumento
    Inherits System.Web.UI.UserControl
    Private _Documento As Documento


    Public Property Documento() As Documento
        Get
            Return _Documento
        End Get
        Set(ByVal Value As Documento)
            _Documento = Value
        End Set
    End Property

    Public Sub Carica()
        With Me._Documento

            If .ID.HasValue Then ltr_IDDatiDocumento.Text = .ID
            If .Anno.HasValue Then txt_anno.Text = .Anno
            If .DataDocumento.HasValue Then txt_data.Text = FormatDateTime(.DataDocumento, 2)
            If Not String.IsNullOrEmpty(.Numero) Then txt_Numero.Text = .Numero

            ltr_Descrizione.Text = .ModelloDocumento.Descrizione
            ltr_NomeDocumento.Text = .ModelloDocumento.Nome
            If Not String.IsNullOrEmpty(.Descrizione) Then ltr_OggettoDocumento.Text = "Oggetto documento: " & .Descrizione

            StrumentiControllo.RiempiListe(ddl_Stato.Items, ModelloDocumentoController.getStati(.ModelloDocumento.ID), True)
            If Not String.IsNullOrEmpty(.Stato) AndAlso ddl_Stato.Items.FindByText(.Stato) IsNot Nothing Then ddl_Stato.Items.FindByText(.Stato).Selected = True

            If .ModelloDocumento.StatoAutomatico Then
                ddl_Stato.SolaLettura = True
            Else
                ddl_Stato.Obbligatorio = True
            End If

            txt_Numero.SolaLettura = .ModelloDocumento.NumeroAutomatico
            txt_anno.SolaLettura = .ModelloDocumento.DataAutomatica
            txt_data.SolaLettura = .ModelloDocumento.DataAutomatica

            txt_Numero.Obbligatorio = Not .ModelloDocumento.NumeroAutomatico
            txt_anno.Obbligatorio = Not .ModelloDocumento.DataAutomatica
            txt_data.Obbligatorio = Not .ModelloDocumento.DataAutomatica

        End With
    End Sub
    Public Sub Salva()


        Try
            With Me._Documento
                If Not .ModelloDocumento.NumeroAutomatico Then
                    If String.IsNullOrEmpty(txt_Numero.Text) Then
                        Throw New Exception("Numero obbligatorio")
                    Else
                        .Numero = txt_Numero.Text
                    End If
                End If

                If Not .ModelloDocumento.DataAutomatica Then
                    If IsNumeric(txt_anno.Text) Then .Anno = Convert.ToInt16(txt_anno.Text)

                    If IsDate(txt_data.Text) Then
                        .DataDocumento = Convert.ToDateTime(txt_data.Text)
                    Else
                        Throw New Exception("Data obbligatoria")
                    End If
                End If

                If IsNumeric(ddl_Stato.SelectedValue) Then _
                    .IDStato = ddl_Stato.SelectedValue
                .Stato = ddl_Stato.SelectedItem.Text
            End With

        Catch ex As Exception
            Throw ex
        End Try



    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

End Class