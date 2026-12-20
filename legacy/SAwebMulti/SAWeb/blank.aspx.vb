
Partial Public Class blank
    Inherits PaginaBase

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim f As SAApplication.Oggetti.Supporto.Funzione
        Select Case IdentitaCorrente.Ruolo
            Case "Commerciale"
                'f = SAApplication.Controller.Supporto.FunzioneController.getOggetto("ListeRichVerb")
                'SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", f.IdFunzionePadre & "|" & f.ID)

                'Response.Redirect("~/SitoEsterno/ListeRichiesteVerbale.aspx?CodFun=ListeRichVerb")

                f = SAApplication.Controller.Supporto.FunzioneController.getOggetto("SitEstCom")
                SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", f.IdFunzionePadre & "|" & f.ID)

                Response.Redirect("~/SitoEsterno/RicercaCommerciali.aspx?CodFun=SitEstCom")

            Case "Ente Gestore"
                f = SAApplication.Controller.Supporto.FunzioneController.getOggetto("SitEstEnti")
                SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", f.IdFunzionePadre & "|" & f.ID)

                Response.Redirect("~/SitoEsterno/RicercaEntiGestori.aspx?CodFun=SitEstEnti")
            Case "Assicurazione"
                f = SAApplication.Controller.Supporto.FunzioneController.getOggetto("SitEstAssi")
                SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", f.IdFunzionePadre & "|" & f.ID)
                Response.Redirect("~/SitoEsterno/RicercaAssicurazioni.aspx?CodFun=SitEstAssi")

            Case "Corpo"
                f = SAApplication.Controller.Supporto.FunzioneController.getOggetto("SitEstCorp")
                SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", f.IdFunzionePadre & "|" & f.ID)
                Response.Redirect("~/SitoEsterno/RicercaCorpi.aspx?CodFun=SitEstCorp")

            Case "Visore trasparenza"
                f = SAApplication.Controller.Supporto.FunzioneController.getOggetto("SitEstAnia")
                SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", f.IdFunzionePadre & "|" & f.ID)
                Response.Redirect("~/SitoEsterno/RicercaAnia.aspx?CodFun=SitEstAnia")

            Case "Ente Convenzionato"
                f = SAApplication.Controller.Supporto.FunzioneController.getOggetto("SitEsEntiC")
                SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", f.IdFunzionePadre & "|" & f.ID)
                Response.Redirect("~/SitoEsterno/RicercaEntiConvenzionati.aspx?CodFun=SitEsEntiC")

            Case "ACI Global"
                f = SAApplication.Controller.Supporto.FunzioneController.getOggetto("SitEsACI")
                SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", f.IdFunzionePadre & "|" & f.ID)
                Response.Redirect("~/SitoEsterno/RicercaACI.aspx?CodFun=SitEsACI")

            Case "FAI"
                f = SAApplication.Controller.Supporto.FunzioneController.getOggetto("SitEsFAI")
                SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", f.IdFunzionePadre & "|" & f.ID)
                Response.Redirect("~/SitoEsterno/RicercaFAI.aspx?CodFun=SitEsFAI")

            Case "AssicurazioneSOFT"
                f = SAApplication.Controller.Supporto.FunzioneController.getOggetto("SoftDiscl")
                SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", f.IdFunzionePadre & "|" & f.ID)
                Response.Redirect("~/SitoEsterno/Soft/Disclaimer.aspx?CodFun=SoftDiscl")

                'Case "Centro Logistico Operativo"
                '    f = SAApplication.Controller.Supporto.FunzioneController.getOggetto("HomeCLO")
                '    SAApplication.Utility.Varie.ScriviCookie("CookieFunzioni", f.IdFunzionePadre & "|" & f.ID)
                '    Response.Redirect("~/SitoEsterno/CLO/ListePraticheCLO.aspx?CodFun=HomeCLO")

        End Select


    End Sub

End Class