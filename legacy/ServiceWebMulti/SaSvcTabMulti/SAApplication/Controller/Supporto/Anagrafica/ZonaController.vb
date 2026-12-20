Imports System.Text
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti.Supporto.Anagrafica
Imports SAApplication.Eccezioni
Imports SAApplication.Utility
Namespace Controller.Supporto.Anagrafica
    Public Class ZonaController
#Region "Eraditati"
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Zona As Zona) As Zona
            If _Zona.IDStrada.HasValue Then
                If DM Is Nothing Then
                    Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
                Else
                    Dim _StrSql As New StringBuilder()
                    If _Zona.CodiceTipoStrada <> "A" Then
                        _StrSql.Append("SELECT * FROM Strade Where IDStrada=" & _Zona.IDStrada)
                        Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                        If DT.Rows.Count > 0 Then
                            Dim DR As DataRow = DT.Rows(0)
                            DR = _Zona.PutOggetto(DR)
                            DM.UpdateDataTable(DT, _StrSql.ToString)
                        End If
                        _StrSql = New StringBuilder()
                        _StrSql.Append("SELECT * FROM Tratte Where IDTratta=" & _Zona.IdTratta)
                        DT = DM.GetDataTable(_StrSql.ToString)

                        If DT.Rows.Count > 0 Then
                            Dim DR As DataRow = DT.Rows(0)
                            DR = _Zona.PutOggetto(DR)
                            If _Zona.Fornitori IsNot Nothing AndAlso _Zona.Fornitori.Count > 0 Then
                                DR("IDFornitore") = _Zona.Fornitori(0).ID
                            Else
                                DR("IDFornitore") = DBNull.Value
                            End If
                            DM.UpdateDataTable(DT, _StrSql.ToString)
                        End If
                        _StrSql = New StringBuilder()
                        _StrSql.Append(" select CFZ.* from")
                        _StrSql.Append(" CollegamentiFornitoriZone CFZ")
                        _StrSql.Append(" INNER JOIN Fornitori F ON CFZ.IDFornitore=F.IDFornitore ")
                        _StrSql.Append(" INNER JOIN TipiFornitori TF ON F.IDTipoFornitore=TF.IDTipoFornitore")
                        _StrSql.Append(" Where")
                        _StrSql.Append(" Codice='Enti'")
                        _StrSql.Append(" AND IDTratta=" & _Zona.IdTratta)
                        DT = DM.GetDataTable(_StrSql.ToString)
                        If DT.Rows.Count > 0 Then
                            Dim DR As DataRow = DT.Rows(0)
                            If _Zona.Fornitori IsNot Nothing AndAlso _Zona.Fornitori.Count > 0 Then
                                DR = _Zona.PutOggetto(DR)
                                DR("IDFornitore") = _Zona.Fornitori(0).ID
                            Else
                                DR.Delete()
                            End If
                            DM.UpdateDataTable(DT, "SELECT * FROM CollegamentiFornitoriZone where IDTratta=" & _Zona.IdTratta)
                        Else
                            If _Zona.Fornitori IsNot Nothing AndAlso _Zona.Fornitori.Count > 0 Then
                                Dim DR As DataRow = DT.NewRow
                                DR = _Zona.PutOggetto(DR)
                                DR("IDFornitore") = _Zona.Fornitori(0).ID
                                DT.Rows.Add(DR)
                                DM.UpdateDataTable(DT, "SELECT * FROM CollegamentiFornitoriZone where 1=2")
                            End If
                        End If
                    Else
                        '################
                        '
                        'Eseguo l'update della strada
                        '
                        '################
                        _StrSql.Append("SELECT * FROM Strade Where IDStrada=" & _Zona.IDStrada)
                        Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                        If DT.Rows.Count > 0 Then
                            Dim DR As DataRow = DT.Rows(0)
                            DR = _Zona.PutOggetto(DR)
                            DM.UpdateDataTable(DT, _StrSql.ToString)
                        End If

                        '################
                        '
                        'Eseguo l'update delle Tratte della strada
                        '
                        '################

                        _StrSql = New StringBuilder()
                        _StrSql.Append("SELECT * FROM Tratte Where IDStrada=" & _Zona.IDStrada)
                        DT = DM.GetDataTable(_StrSql.ToString)
                        For Each dr As DataRow In DT.Rows
                            Dim IDTRatta As Integer? = dr("IDTratta")
                            Dim index As Integer = _Zona.ZoneFiglie.FindIndex(Function(Zon) Zon.IdTratta = IDTRatta)
                            If index > -1 Then
                                dr = _Zona.ZoneFiglie(index).PutOggetto(dr)

                                '################
                                '
                                'Eseguo l'update dei fornitori della
                                'tratta figlia x tutti quelli che non sono CLO
                                '
                                '################

                                Dim _StrSql2 = New StringBuilder()
                                _StrSql2.Append(" select CFZ.* from")
                                _StrSql2.Append(" CollegamentiFornitoriZone CFZ")
                                _StrSql2.Append(" INNER JOIN Fornitori F ON CFZ.IDFornitore=F.IDFornitore ")
                                _StrSql2.Append(" INNER JOIN TipiFornitori TF ON F.IDTipoFornitore=TF.IDTipoFornitore")
                                _StrSql2.Append(" Where")
                                _StrSql2.Append(" Codice in ('Enti','Sup','Ref','Com')")
                                _StrSql2.Append(" AND IDTratta=" & dr("IDtratta").ToString)
                                Dim DT2 As DataTable = DM.GetDataTable(_StrSql2.ToString)
                                For Each DR2 As DataRow In DT2.Rows
                                    Dim IDFornitore As Integer = DR2("IDFornitore")
                                    Dim indexForn As Integer = _Zona.ZoneFiglie(index).Fornitori.FindIndex(Function(Forn) Forn.ID = IDFornitore)
                                    If indexForn < 0 Then
                                        DR2.Delete()
                                    End If
                                Next
                                Dim ListaForn As IEnumerable(Of Fornitore) = From Fornito In _Zona.ZoneFiglie(index).Fornitori Where Fornito.TipoFornitore.Codice <> "CLO"
                                For Each forn As Fornitore In ListaForn
                                    Dim DRArr() As DataRow = DT2.Select("IDFornitore=" & forn.ID)
                                    If DRArr.Length = 0 Then
                                        Dim DR2 As DataRow = DT2.NewRow
                                        DR2("IDFornitore") = forn.ID
                                        DR2("IDTratta") = _Zona.ZoneFiglie(index).IdTratta
                                        DT2.Rows.Add(DR2)
                                    End If
                                Next
                                DM.UpdateDataTable(DT2, "select * from CollegamentiFornitoriZone where IDTratta=" & dr("IDtratta").ToString)

                                '################
                                '
                                'Eseguo l'update dei fornitori della
                                'tratta figlia x tutti quelli che  sono CLO
                                '
                                '################

                                _StrSql2 = New StringBuilder()
                                _StrSql2.Append(" select CFZ.* from")
                                _StrSql2.Append(" CollegamentiFornitoriZone CFZ")
                                _StrSql2.Append(" INNER JOIN Fornitori F ON CFZ.IDFornitore=F.IDFornitore ")
                                _StrSql2.Append(" INNER JOIN TipiFornitori TF ON F.IDTipoFornitore=TF.IDTipoFornitore")
                                _StrSql2.Append(" Where")
                                _StrSql2.Append(" Codice in ('CLO') ")
                                _StrSql2.Append(" AND IDTratta=" & dr("IDtratta").ToString)
                                DT2 = DM.GetDataTable(_StrSql2.ToString)
                                For Each DR2 As DataRow In DT2.Rows
                                    Dim IDFornitore As Integer = DR2("IDFornitore")
                                    'Dim indexForn As Integer = _Zona.ZoneFiglie(index).Fornitori.FindIndex(Function(Forn) Forn.ID = IDFornitore)
                                    'If indexForn < 0 Then
                                    '    If DR2("Ordine") IsNot DBNull.Value AndAlso DR2("Ordine") = 1 Then
                                    '        DR2("Ordine") = DBNull.Value
                                    '    End If
                                    'End If
                                Next
                                ListaForn = From Fornito In _Zona.ZoneFiglie(index).Fornitori Where Fornito.TipoFornitore.Codice = "CLO"
                                For Each forn As Fornitore In ListaForn
                                    Dim DRArr() As DataRow = DT2.Select("IDFornitore=" & forn.ID)
                                    If DRArr.Length = 0 Then
                                        Dim DR2 As DataRow = DT2.NewRow
                                        DR2("IDFornitore") = forn.ID
                                        DR2("IDTratta") = _Zona.ZoneFiglie(index).IdTratta
                                        'DR2("Ordine") = 1
                                        DT2.Rows.Add(DR2)
                                    Else
                                        'DRArr(0)("Ordine") = 1
                                    End If
                                Next
                                DM.UpdateDataTable(DT2, "select * from CollegamentiFornitoriZone where IDTratta=" & dr("IDtratta").ToString)
                            Else




                                '################
                                '
                                'Non ho trovato la tratta del datatable all'interno
                                'della lista delle tratte della strada che sto salvando
                                'quindi prima cancello tutti i suoi fornitori e poi cancello lei
                                '
                                '################
                                Dim DT2 As DataTable = DM.GetDataTable("select * from CollegamentiFornitoriZone where IDTratta=" & dr("IDtratta").ToString)
                                For Each DR2 As DataRow In DT2.Rows
                                    DR2.Delete()
                                Next
                                DM.UpdateDataTable(DT2, "select * from CollegamentiFornitoriZone where IDTratta=" & dr("IDtratta").ToString)
                                dr.Delete()
                            End If
                        Next
                        DM.UpdateDataTable(DT, _StrSql.ToString)
                        Dim Tratte As IEnumerable(Of Zona) = From Tratta In _Zona.ZoneFiglie Where Not Tratta.ID.HasValue
                        For Each Tratta As Zona In Tratte
                            _StrSql = New StringBuilder()
                            _StrSql.Append("SELECT * FROM Tratte Where IDStrada=" & _Zona.IDStrada)
                            DT = DM.GetDataTable(_StrSql.ToString)
                            Dim DR As DataRow = DT.NewRow
                            DR = Tratta.PutOggetto(DR)
                            DT.Rows.Add(DR)
                            DM.UpdateDataTable(DT, _StrSql.ToString)
                            Tratta.IdTratta = CInt(DM.ExScalarSql("select @@identity"))
                            Dim DT2 As DataTable = DM.GetDataTable("select * from CollegamentiFornitoriZone where 1=2")
                            If Tratta.Fornitori IsNot Nothing Then
                                For Each Forn In Tratta.Fornitori
                                    Dim DR2 As DataRow = DT2.NewRow
                                    DR2("IDTratta") = Tratta.IdTratta
                                    DR2("IDFornitore") = Forn.ID
                                    DT2.Rows.Add(DR2)
                                Next
                                DM.UpdateDataTable(DT2, "select * from CollegamentiFornitoriZone where 1=2")
                            End If
                        Next

                    End If
                End If
            Else
                _Zona = Inserisci(DM, _Zona)
            End If
            Return _Zona
        End Function
        Public Shared Function Elimina(ByVal DM As DataManager, ByVal _Zona As Zona) As Boolean
            Return True
        End Function

        Public Shared Function Inserisci(ByVal DM As DataManager, ByVal _Zona As Zona) As Zona
            Dim _StrSql As New StringBuilder()
            If _Zona.CodiceTipoStrada <> "A" Then
                _StrSql.Append("SELECT * FROM Strade Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Zona.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Zona.IDStrada = CInt(DM.ExScalarSql("select @@identity"))
                _StrSql = New StringBuilder()
                _StrSql.Append("SELECT * FROM Tratte Where 1=2")
                DT = DM.GetDataTable(_StrSql.ToString)
                DR = DT.NewRow
                DR = _Zona.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                'sostituito perchè il trigger restituisce l'ultimo id della tabella CollegamentiFornitoriZone
                ' e non quello delle tratte
                '_Zona.IdTratta = CInt(DM.ExScalarSql("select @@identity"))
                _Zona.IdTratta = CInt(DM.ExScalarSql("SELECT IDENT_CURRENT('tratte')"))


                If _Zona.Fornitori IsNot Nothing Then
                    DT = DM.GetDataTable("select * from CollegamentiFornitoriZone where 1=2")
                    For Each Fornitore In _Zona.Fornitori
                        Dim DR2 As DataRow = DT.NewRow
                        DR2("IDTratta") = _Zona.IdTratta
                        DR2("IDFornitore") = Fornitore.ID
                        DT.Rows.Add(DR2)
                    Next
                    DM.UpdateDataTable(DT, "select * from CollegamentiFornitoriZone where 1=2")
                End If
            Else
                _StrSql.Append("SELECT * FROM Strade Where 1=2")
                Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                Dim DR As DataRow = DT.NewRow
                DR = _Zona.PutOggetto(DR)
                DT.Rows.Add(DR)
                DM.UpdateDataTable(DT, _StrSql.ToString)
                _Zona.IDStrada = CInt(DM.ExScalarSql("select @@identity"))
                For Each Tratta As Zona In _Zona.ZoneFiglie
                    Tratta.IDStrada = _Zona.IDStrada
                    _StrSql = New StringBuilder()
                    _StrSql.Append("SELECT * FROM Tratte Where IDStrada=" & _Zona.IDStrada)
                    DT = DM.GetDataTable(_StrSql.ToString)
                    DR = DT.NewRow
                    DR = Tratta.PutOggetto(DR)
                    DT.Rows.Add(DR)
                    DM.UpdateDataTable(DT, _StrSql.ToString)
                    Tratta.IdTratta = CInt(DM.ExScalarSql("select @@identity"))
                    Dim DT2 As DataTable = DM.GetDataTable("select * from CollegamentiFornitoriZone where 1=2")
                    If Tratta.Fornitori IsNot Nothing Then
                        For Each Forn In Tratta.Fornitori
                            Dim DR2 As DataRow = DT2.NewRow
                            DR2("IDTratta") = Tratta.IdTratta
                            DR2("IDFornitore") = Forn.ID
                            If Forn.TipoFornitore.Codice = "CLO" Then
                                DR2("Ordine") = 1
                            End If
                            DT2.Rows.Add(DR2)
                        Next
                        DM.UpdateDataTable(DT2, "select * from CollegamentiFornitoriZone where 1=2")
                    End If
                Next
            End If

            Return _Zona
        End Function

        'Aggiornamento Tratte dall'anagrafica dei CLO
        Public Shared Function Aggiorna(ByVal DM As DataManager, ByVal _Zona As Zona, ByVal IDCollegamentoFornitoreZona As Integer?, ByVal IDFornitore As Integer?) As Zona
            Dim _StrSql = New StringBuilder()
            If DM Is Nothing Then
                Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Else

                If Not IDCollegamentoFornitoreZona.HasValue Then IDCollegamentoFornitoreZona = DM.ExScalarSql("select IDCollegamentoFornitoreZona from CollegamentiFornitoriZone CFZ where IDFornitore=" & IDFornitore & " and idtratta=" & _Zona.IdTratta)

                If IDCollegamentoFornitoreZona.HasValue Then
                    _StrSql = New StringBuilder()
                    _StrSql.Append(" select CFZ.* from")
                    _StrSql.Append(" CollegamentiFornitoriZone CFZ")
                    _StrSql.Append(" Where IDCollegamentoFornitoreZona = " & IDCollegamentoFornitoreZona)
                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)
                    If DT.Rows.Count > 0 Then
                        Dim DR As DataRow = DT.Rows(0)
                        DR = _Zona.PutOggetto(DR)
                    End If
                    DM.UpdateDataTable(DT, "SELECT * FROM CollegamentiFornitoriZone where IDTratta=" & _Zona.IdTratta)
                Else
                    _StrSql = New StringBuilder()
                    '_StrSql.Append(" select * from CollegamentiFornitoriZone CFZ where 1=2")
                    _StrSql.Append(" select * from CollegamentiFornitoriZone CFZ where IDFornitore=" & IDFornitore)

                    Dim DT As DataTable = DM.GetDataTable(_StrSql.ToString)

                    Dim DR As DataRow = DT.NewRow

                    DR = _Zona.PutOggetto(DR)
                    DR("IDFornitore") = IDFornitore
                    DT.Rows.Add(DR)
                    DM.UpdateDataTable(DT, "SELECT * FROM CollegamentiFornitoriZone where 1=2")
                End If

            End If

            Return _Zona

        End Function

#End Region
#Region "Shared"
        Public Shared Function GetRegioni(ByVal _Regione As String) As List(Of Zona)
            Return ZonaController.GetRegioni(_Regione, Nothing)
        End Function
        Public Shared Function GetRegioni(ByVal _Regione As String, ByVal _count As Integer?) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select ")
            If _count.HasValue Then _StrSql.Append(" top " & _count.ToString)
            _StrSql.Append(" IDRegione,Regione from Regioni where Regione like '" & _Regione & "%' Order by Regione")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetProvincia(ByVal IdProvincia As Integer) As Zona
            Dim _StrSql As New StringBuilder("select * from Province P" & _
            " INNER JOIN Regioni R on P.IDRegione=R.IDRegione where IdProvincia=" & IdProvincia)
            Return ZonaController.GetLista(_StrSql.ToString)(0)
        End Function
        Public Shared Function GetProvince(ByVal _IDRegione As Integer?, ByVal _Provincia As String, ByVal _top As Integer?) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select ")
            If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
            _StrSql.Append(" IDProvincia,Provincia from Province")
            _StrSql.Append(" where 1=1")
            If _IDRegione.HasValue Then _StrSql.Append(" AND IDRegione=" & _IDRegione)
            If _Provincia IsNot Nothing AndAlso _Provincia.Trim.Length > 0 Then _StrSql.Append(" AND Provincia like '" & _Provincia.Replace("'", "''") & "%'")
            _StrSql.Append("  Order by Provincia")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetComuni(ByVal _IDProvincia As Integer?, ByVal _Comune As String, ByVal _top As Integer?) As List(Of Zona)

            Dim _StrSql As New StringBuilder
            _StrSql.Append("select ")
            If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
            _StrSql.Append(" IDComune,Comune from Comuni")
            _StrSql.Append(" where 1=1")
            If _IDProvincia.HasValue Then _StrSql.Append("  AND IDProvincia=" & _IDProvincia.ToString)
            If _Comune IsNot Nothing AndAlso _Comune.Trim.Length > 0 Then _StrSql.Append(" AND Comune like '" & _Comune.Replace("'", "''") & "%'")
            _StrSql.Append(" Order by Comune")
            Return ZonaController.GetLista(_StrSql.ToString)

        End Function
        Public Shared Function GetProvinciaCommerciale(ByVal _IDUtente As Integer) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" Select distinct")
            _StrSql.Append(" p.IdProvincia")
            _StrSql.Append(" ,p.Provincia")
            _StrSql.Append(" from VistaPratiche p")
            _StrSql.Append(" inner join VistaFornitoriPratiche vfp on p.iddatidocumento=vfp.IDDatiDocPratica and IDutente=" & _IDUtente)
            _StrSql.Append(" Order by p.Provincia")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetRegioneCommerciale(ByVal _IDUtente As Integer) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" Select distinct")
            _StrSql.Append(" p.IdRegione")
            _StrSql.Append(" ,p.Regione")
            _StrSql.Append(" from VistaPratiche p")
            _StrSql.Append(" inner join VistaFornitoriPratiche vfp on p.iddatidocumento=vfp.IDDatiDocPratica and IDutente=" & _IDUtente)
            '_StrSql.Append(" where p.codicestato=2") 'ae: prendo solo le CHIUSE
            _StrSql.Append(" Order by p.Regione")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetComuneCommerciale(ByVal _IDUtente As Integer, ByVal _IDProvincia As Integer?) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" Select distinct")
            _StrSql.Append(" p.IDComune")
            _StrSql.Append(" ,p.Comune")
            _StrSql.Append(" from VistaPratiche p")
            _StrSql.Append(" inner join VistaFornitoriPratiche vfp on p.iddatidocumento=vfp.IDDatiDocPratica and IDutente=" & _IDUtente)
            _StrSql.Append(" where 1=1")
            If _IDProvincia.HasValue Then _StrSql.Append(" and p.IDProvincia=" & _IDProvincia)
            _StrSql.Append(" Order by p.Comune")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetCircoscrizioneCommerciale(ByVal _IDUtente As Integer, ByVal _IDProvincia As Integer?, ByVal _IDComune As Integer?) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append(" Select distinct")
            _StrSql.Append(" p.IDCircoscrizione")
            _StrSql.Append(" ,p.Circoscrizione")
            _StrSql.Append(" from VistaPratiche p")
            _StrSql.Append(" inner join VistaFornitoriPratiche vfp on p.iddatidocumento=vfp.IDDatiDocPratica and IDutente=" & _IDUtente)
            _StrSql.Append(" where p.IDCircoscrizione is not null")
            If _IDProvincia.HasValue Then _StrSql.Append(" and p.IDProvincia=" & _IDProvincia)
            If _IDComune.HasValue Then _StrSql.Append(" and p.IDComune=" & _IDComune)

            _StrSql.Append(" Order by p.Circoscrizione")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function

        Public Shared Function GetTipiStrade(ByVal _IDRegione As Integer?, ByVal _IDProvincia As Integer?, ByVal _IDComune As Integer?, ByVal _IDCircoscrizione As Integer?, ByVal IncludiAutostrade As Boolean) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct ts.IDTipoStrada,ts.TipoStrada+isnull(' '+u.Cognome,'') Tipostrada")
            _StrSql.Append(" from Tratte T")
            _StrSql.Append(" INNER JOIN Strade s on T.IDStrada=S.IDStrada")
            _StrSql.Append(" INNER JOIN TipiStrade ts on s.IDTipoStrada=ts.IDTipoStrada")
            _StrSql.Append(" INNER JOIN Comuni c on T.IDComune=c.IDComune")
            _StrSql.Append(" INNER JOIN Province p on c.IDProvincia=p.IDProvincia")
            _StrSql.Append(" left outer JOIN Fornitori f on t.IDFornitore=f.IDFornitore")
            _StrSql.Append(" left outer JOIN Utenti u on f.IDUtente=u.IDUtente")
            _StrSql.Append(" where 1=1")
            If Not IncludiAutostrade Then _StrSql.Append(" and ts.Codice<>'A'")
            If Not GestioneOgetti.NothingOrMinValue(_IDRegione) Then _StrSql.Append(" AND IDRegione=" & _IDRegione)
            If Not GestioneOgetti.NothingOrMinValue(_IDProvincia) Then _StrSql.Append(" AND P.IDProvincia=" & _IDProvincia)
            If Not GestioneOgetti.NothingOrMinValue(_IDComune) Then _StrSql.Append(" AND C.IDComune=" & _IDComune)
            If Not GestioneOgetti.NothingOrMinValue(_IDCircoscrizione) Then _StrSql.Append(" AND IDCircoscrizione=" & _IDCircoscrizione)
            _StrSql.Append(" Order by TipoStrada")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function

        Public Shared Function GetTipoStrada(ByVal _CodiceTipoStrada As String) As Zona
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * ")
            _StrSql.Append(" from ")
            _StrSql.Append(" TipiStrade")
            _StrSql.Append(" where Codice='" & _CodiceTipoStrada & "'")
            Dim tipi As List(Of Zona) = ZonaController.GetLista(_StrSql.ToString)
            If tipi Is Nothing OrElse tipi.Count < 1 Then
                Return Nothing
            Else
                Return tipi(0)
            End If
        End Function
        Public Shared Function GetTipoStrada(ByVal _IDTipoStrada As Integer) As Zona
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * ")
            _StrSql.Append(" from ")
            _StrSql.Append(" TipiStrade")
            _StrSql.Append(" where IDTipoStrada=" & _IDTipoStrada)
            Dim tipi As List(Of Zona) = ZonaController.GetLista(_StrSql.ToString)
            If tipi Is Nothing OrElse tipi.Count < 1 Then
                Return Nothing
            Else
                Return tipi(0)
            End If
        End Function

        Public Shared Function GetTipiStrade() As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * ")
            _StrSql.Append(" from ")
            _StrSql.Append(" TipiStrade")
            _StrSql.Append(" where Codice<>'A'")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetCircoscrizione(IdCircoscrizione As Integer) As String
            Dim Circoscrizione As String = String.Empty
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct c.IDCircoscrizione,Circoscrizione from Circoscrizioni c")
            Dim l As List(Of Zona) = ZonaController.GetLista(_StrSql.ToString)
            If l.Count = 1 Then Circoscrizione = l.First.Circoscrizione
            Return Circoscrizione
        End Function

        Public Shared Function GetCircoscizioni(ByVal _IDComune As Integer?) As List(Of Zona)

            Return ZonaController.GetCircoscizioni(_IDComune, True)
        End Function
        Public Shared Function GetCircoscizioni(ByVal _IDComune As Integer?, ByVal Esistenti As Boolean?) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            If Not Esistenti.HasValue OrElse Esistenti Then
                _StrSql.Append("select distinct c.IDCircoscrizione,Circoscrizione from Circoscrizioni c" & _
                               " INNER JOIN Tratte t on c.IDCircoscrizione=t.IDCircoscrizione")
                _StrSql.Append(" where c.IDComune=" & _IDComune)
                _StrSql.Append(" Order by Circoscrizione")
            Else
                _StrSql.Append("select distinct c.IDCircoscrizione,Circoscrizione from Circoscrizioni c")
                _StrSql.Append(" where c.IDComune=" & _IDComune)
                _StrSql.Append(" Order by Circoscrizione")
            End If
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetNumeroStrade(ByVal _IDComune As Integer?, ByVal _IDCircoscrizione As Integer?, ByVal _IDTipoStrada As Integer?, ByVal _NumeroStrada As String, ByVal _top As Integer?) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct ")
            If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
            _StrSql.Append(" IDStrada,NumeroStrada from VistaGeografia")

            _StrSql.Append(" where isnull(NumeroStrada,'')<>''")
            If Not String.IsNullOrEmpty(_NumeroStrada) Then _StrSql.Append(" AND NumeroStrada like '%" & _NumeroStrada & "%'")
            If Not GestioneOgetti.NothingOrMinValue(_IDTipoStrada) Then _StrSql.Append(" AND IDTipoStrada=" & _IDTipoStrada)
            'If _IDCircoscrizione.HasValue Then _StrSql.Append(" AND IDCircoscrizione=" & _IDCircoscrizione)
            If Not GestioneOgetti.NothingOrMinValue(_IDComune) Then _StrSql.Append(" AND IDComune=" & _IDComune)
            _StrSql.Append(" Order by NumeroStrada")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetNomeStrade(ByVal _IDComune As Integer?, ByVal _IDCircoscrizione As Integer?, _
                                             ByVal _IDTipoStrada As Integer?, ByVal _NomeStrada As String, ByVal _top As Integer?) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct")
            If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
            _StrSql.Append(" IDStrada,NomeStrada from VistaGeografia")
            _StrSql.Append(" where (NomeStrada is not null and NomeStrada<>'')")
            If _NomeStrada IsNot Nothing Then _StrSql.Append(" AND NomeStrada like '%" & _NomeStrada & "%'")
            If _IDTipoStrada.HasValue Then _StrSql.Append(" AND IDTipoStrada=" & _IDTipoStrada)
            ' If _IDCircoscrizione.HasValue Then _StrSql.Append(" AND IDCircoscrizione=" & _IDCircoscrizione)
            If _IDComune.HasValue Then _StrSql.Append(" AND IDComune=" & _IDComune)
            _StrSql.Append(" Order by NomeStrada")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetTratte(ByVal _IDComune As Integer?, ByVal _IDCircoscrizione As Integer?, ByVal _IDTipoStrada As Integer?, _
                                         ByVal _IDStrada As Integer?, ByVal _Direzione As String, ByVal _Chilometro As Decimal?, ByVal _Tratta As String, ByVal _top As Integer?) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct ")
            If _top.HasValue Then _StrSql.Append(" top " & _top.ToString)
            _StrSql.Append(" IDTratta,DenominazioneTratta,IDStrada,IDTipoStrada,NomeStrada,IDCircoscrizione,Circoscrizione,IDComune,Comune,IDRegione,Regione,IDProvincia,Provincia" & _
                           ",DirezioneTratta,DalKm,AlKm,InizioTratta from VistaGeografia")
            _StrSql.Append(" where isnull(DenominazioneTratta,'')<>''")
            If Not String.IsNullOrEmpty(_Tratta) Then _StrSql.Append(" AND DenominazioneTratta like '%" & _Tratta & "%'")
            If Not GestioneOgetti.NothingOrMinValue(_IDTipoStrada) Then _StrSql.Append(" AND IDTipoStrada=" & _IDTipoStrada)
            If Not GestioneOgetti.NothingOrMinValue(_IDStrada) Then _StrSql.Append(" AND IDStrada=" & _IDStrada)
            If Not GestioneOgetti.NothingOrMinValue(_IDCircoscrizione) Then _StrSql.Append(" AND IDCircoscrizione=" & _IDCircoscrizione)
            If Not String.IsNullOrEmpty(_Direzione) Then _StrSql.Append(" AND DirezioneTratta ='" & _Direzione & "'")
            If Not GestioneOgetti.NothingOrMinValue(_IDComune) Then _StrSql.Append(" AND IDComune=" & _IDComune)
            If Not GestioneOgetti.NothingOrMinValue(_Chilometro) Then _StrSql.Append(" AND " & (_Chilometro * 1000).ToString().Replace(",", ".") & " between dalKm and alKm")
            _StrSql.Append("  Order by DalKm,DenominazioneTratta")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetTratte(ByVal IDFornitore As Integer?, ByVal TipoFornitore As TipoGenerico) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            Dim CodiceTipoFornitore As String = TipoFornitore.Codice.ToLower

            'Porcata per gestire il Commerciale Di Benedetto Ermanno che ha la provincia di Roma ma non Roma e quindi deve essere gestito per Comune
            ' e per il commerciale Di somma Giovanni che gestisce la provincia di Napoli ma non il comune di Napoli
            ' aggiunto in data 09/10/2013 anche il commerciale FANTOZZI FERRUCCIO che sostituisce Di Benedetto Ermanno
            'aggiunto in data 05/03/2014 anche per il commerciale Barbara Santangelo
            If IDFornitore = 1363 OrElse IDFornitore = 1710 OrElse IDFornitore = 10297 OrElse IDFornitore = 11463 Then CodiceTipoFornitore = "Speciali"

            Select Case CodiceTipoFornitore.ToLower
                Case "CLO".ToLower
                    _StrSql.Append("select *")
                    _StrSql.Append(" from")
                    _StrSql.Append(" VistaGeografia VG")
                    _StrSql.Append(" INNER JOIN VistaFornitoriPerZona CFZ on VG.IDTratta=CFZ.IDTratta")
                    _StrSql.Append(" WHERE")
                    _StrSql.Append(" isnull(DenominazioneTratta,'')<>'' AND IDFornitore=" & IDFornitore.ToString)
                    _StrSql.Append(" Order by DenominazioneTratta")
                Case "Com".ToLower, "Fe".ToLower, "Ref".ToLower
                    _StrSql.Append("select distinct IDRegione,Regione,IDProvincia,Provincia")
                    _StrSql.Append(" from")
                    _StrSql.Append(" VistaGeografia VG")
                    _StrSql.Append(" INNER JOIN CollegamentiFornitoriZone CFZ on VG.IDTratta=CFZ.IDTratta")
                    _StrSql.Append(" WHERE")
                    _StrSql.Append(" IDFornitore=" & IDFornitore.ToString)
                    _StrSql.Append(" Order by Provincia")
                Case "EntConv".ToLower, "CC".ToLower, "GF".ToLower, "CFS".ToLower, "PolFerr".ToLower, "VVFF".ToLower, "PM".ToLower, "PP".ToLower, "PS".ToLower, "PC".ToLower, "Altro".ToLower, "118".ToLower, "ATAC".ToLower, "AMIA".ToLower, "FFSS Cal".ToLower, "TPL".ToLower, "TE.AM.".ToLower, "VAI".ToLower, "Speciali".ToLower
                    _StrSql.Append("select distinct IDComune,Comune")
                    _StrSql.Append(" from")
                    _StrSql.Append(" VistaGeografia VG")
                    _StrSql.Append(" INNER JOIN CollegamentiFornitoriZone CFZ on VG.IDTratta=CFZ.IDTratta")
                    _StrSql.Append(" WHERE")
                    _StrSql.Append(" IDFornitore=" & IDFornitore.ToString)
                    _StrSql.Append(" Order by Comune")
                Case Else
                    _StrSql.Append("select distinct IDRegione,Regione")
                    _StrSql.Append(" from")
                    _StrSql.Append(" VistaGeografia VG")
                    _StrSql.Append(" INNER JOIN CollegamentiFornitoriZone CFZ on VG.IDTratta=CFZ.IDTratta")
                    _StrSql.Append(" WHERE")
                    _StrSql.Append(" IDFornitore=" & IDFornitore.ToString)
                    _StrSql.Append(" Order by Regione")

            End Select

            Return ZonaController.GetLista(_StrSql.ToString)
        End Function
        Public Shared Function GetDirezioni(ByVal _IDStrada As Integer?) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct top 10 DirezioneTratta,DirezioneTratta from VistaGeografia")
            _StrSql.Append(" where isnull(DirezioneTratta,'')<>''")
            _StrSql.Append(" AND IDStrada=" & _IDStrada)
            _StrSql.Append(" Order by 1")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function

        Public Shared Function GetStrada(ByVal _IDStrada As Integer) As Zona
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct IDStrada,IDTipoStrada,TipoStrada,Codice,NumeroStrada,NomeStrada")
            _StrSql.Append(" ,IDRegione,Regione,IDProvincia,Provincia,IDComune,Comune,IDCircoscrizione,Circoscrizione")
            _StrSql.Append("  from VistaGeografia")
            _StrSql.Append(" where")
            _StrSql.Append(" TipoStrada<>'A'")
            _StrSql.Append(" And IDStrada=" & _IDStrada)
            _StrSql.Append(" union")
            _StrSql.Append(" select distinct IDStrada,ts.IDTipoStrada,TipoStrada,Codice,NumeroStrada,NomeStrada")
            _StrSql.Append(" ,null,null,null,null,null,null,null,null")
            _StrSql.Append(" from  Strade s")
            _StrSql.Append(" INNER JOIN TipiStrade ts on s.IDTipoStrada=ts.IDTipoStrada")
            _StrSql.Append(" where")
            _StrSql.Append(" ts.TipoStrada='A'")
            _StrSql.Append(" And IDStrada=" & _IDStrada)
            Dim Strade As List(Of Zona) = ZonaController.GetLista(_StrSql.ToString)
            If Strade Is Nothing OrElse Strade.Count < 1 Then
                Return Nothing
            Else
                Return Strade(0)

            End If

        End Function

        Public Shared Function GetComune(ByVal _IDComune As Integer) As Zona
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select ")
            _StrSql.Append(" * from Comuni c")
            _StrSql.Append(" inner join Province p on c.idprovincia=p.idprovincia")
            _StrSql.Append(" inner join Regioni r on p.idregione=r.idregione")
            _StrSql.Append(" where IDComune=" & _IDComune)

            Dim z As List(Of Zona) = ZonaController.GetLista(_StrSql.ToString)
            If z.Count > 0 Then
                Return z(0)
            Else
                Return New Zona
            End If

        End Function

        Public Shared Function GetTratta(ByVal _IDTratta As Integer) As Zona
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * ")
            _StrSql.Append(" from VistaGeografia")
            _StrSql.Append(" where IDTratta=" & _IDTratta)
            Dim z As List(Of Zona) = ZonaController.GetLista(_StrSql.ToString)
            If z.Count > 0 Then
                Return z(0)
            Else
                Return New Zona
            End If


        End Function
        Public Shared Function GetTratta(ByVal _IDTratta As Integer, ByVal _IDFornitore As Integer?) As Zona
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select * ")
            _StrSql.Append(" from VistaGeografia g")
            If _IDFornitore.HasValue Then _StrSql.Append(" left outer join VistaFornitoriPerZona f on g.idtratta=f.idtratta and f.IDFornitore=" & _IDFornitore)
            _StrSql.Append(" where g.IDTratta=" & _IDTratta)

            Dim z As List(Of Zona) = ZonaController.GetLista(_StrSql.ToString)
            If z.Count > 0 Then
                Return z(0)
            Else
                Return New Zona
            End If


        End Function

        Public Shared Function GeListaStrade(ByVal AutoStrada As Boolean) As List(Of Zona)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct S.*,TS.*")
            _StrSql.Append(" from Strade s")
            _StrSql.Append(" INNER JOIN Tratte t on T.IDStrada=s.IDStrada")
            _StrSql.Append(" INNER JOIN TipiStrade ts on Ts.IDTipoStrada=s.IDTipoStrada")
            _StrSql.Append(" where Codice" & If(AutoStrada, "=", "<>") & "'A'")
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function
        'Public getStrade As IEnumerable(Of Zona) = From ass In GeListaStrade(False)
        'Public getAutoStrade As IEnumerable(Of Zona) = From ass In GeListaStrade(True)

        Public Shared Function RicercaStrade(ByVal DM As DataManager, ByVal _IDCommittente As Integer?, ByVal _IDUtente As Integer?, ByVal _HashTable As Hashtable, ByVal TopRighe As Integer?) As List(Of Zona)
            If IsNothing(DM) Then Throw New GretaEasyEccezione("DataManager non trovato", GretaEasyEccezione.TipiErrore.NOT_FOUND)
            Dim _StrSql As New StringBuilder
            _StrSql.Append("select distinct S.*,TS.*")
            _StrSql.Append(" from Strade s")
            _StrSql.Append(" INNER JOIN Tratte t on T.IDStrada=s.IDStrada")
            _StrSql.Append(" INNER JOIN TipiStrade ts on Ts.IDTipoStrada=s.IDTipoStrada")
            _StrSql.Append(" where 1=1")
            For Each Prop As String In _HashTable.Keys
                Select Case Prop.ToLower
                    Case "Autostrada".ToLower
                        _StrSql.Append(" and Codice" & If(_HashTable(Prop).ToString = "True", "=", "<>") & "'A'")
                    Case "Strada".ToLower
                        _StrSql.Append(" AND nomestrada like '%" & _HashTable(Prop).ToString.Replace("'", "''") & "%'")
                End Select
            Next
            Return ZonaController.GetLista(_StrSql.ToString)
        End Function

        Private Shared Function GetLista(ByVal _StrSql As String) As List(Of Zona)
            Dim _Zone As New List(Of Zona)
            Dim DM As New DataManager()
            Try
                Dim DT As DataTable = DM.GetDataTable(_StrSql)
                For Each DR As DataRow In DT.Rows
                    Dim _Zona As New Zona
                    _Zona.GetOggetto(DR)
                    _Zone.Add(_Zona)
                Next
            Catch ex As Exception
            Finally
                DM.Dispose()
            End Try
            Return _Zone
        End Function

#End Region
    End Class
End Namespace