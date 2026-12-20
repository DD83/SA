Namespace Oggetti.Supporto.Anagrafica
    <Serializable()> _
    Public Class TipoRifiuto
        Inherits OggettoAnagrafica

        Public Property Codice() As String
        Public Property Pericoloso() As Boolean?
        Public Property Ordine As Integer?
        Public Property VisibileDaCLO() As Boolean?



        Public Overrides Sub GetOggetto(ByVal _dr As System.Data.DataRow)
            DataUtility.PutCampoDBInProprieta(Me, _dr, "IDTipoRifiuto", "ID")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "CodiceRifiuto", "Codice")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "DescrizioneRifiuto", "Descrizione")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Pericoloso", "Pericoloso")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "Ordine", "Ordine")
            DataUtility.PutCampoDBInProprieta(Me, _dr, "VisibileDaCLO", "VisibileDaCLO")

        End Sub

        Public Overrides Function PutOggetto(ByVal _dr As DataRow) As DataRow
            MyBase.PutOggetto(_dr)
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "IDTipoRifiuto", "ID")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "CodiceRifiuto", "Codice")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "DescrizioneRifiuto", "Descrizione")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Pericoloso", "Pericoloso")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "Ordine", "Ordine")
            _dr = DataUtility.PutProprietaInCampoDB(Me, _dr, "VisibileDaCLO", "VisibileDaCLO")


            Return _dr
        End Function
    End Class
End Namespace
