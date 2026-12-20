Imports SAApplication.Eccezioni
Imports SAApplication.Oggetti.Supporto
Imports SAApplication.Oggetti
Imports SAApplication.Utility
Imports System.Text
Imports System.Reflection
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports CarlosAg.ExcelXmlWriter
Namespace Utility

    Public Class Excel
        Public Shared Sub EsportaRicercaInExcel(Of T)(ByVal Lista As List(Of T), ByVal Campi As List(Of Campo), ByVal io As System.IO.Stream)

            Dim book As New Workbook()
            AggiungiStili(book)
            Dim sheet As Worksheet = book.Worksheets.Add("Export")
            Dim row As WorksheetRow = sheet.Table.Rows.Add()

            For Each _Campo As Campo In Campi
                row.Cells.Add(New WorksheetCell(_Campo.Label, "Testata"))
            Next

            Dim Indice As Integer = 0
            For Each _Elem As T In Lista
                Indice += 1
                row = sheet.Table.Rows.Add()
                For Each _Campo As Campo In Campi
                    Dim Props() As String = _Campo.Nome.Split(".")
                    Dim isList As Boolean = False
                    Dim obj As Object = _Elem
                    For Each Prop As String In Props
                        obj = GestioneOgetti.LeggiProprieta(obj, Prop)
                        If obj Is Nothing Then
                            obj = ""
                            Exit For
                        Else
                            isList = GetType(IList).IsAssignableFrom(obj.GetType)
                            If isList Then
                                obj = GestioneOgetti.ListToString(obj, _Campo.Nome.Substring(_Campo.Nome.IndexOf(Prop) + Prop.Length + 1))
                                Exit For
                            End If
                        End If
                    Next
                    Dim cell As WorksheetCell = row.Cells.Add()

                    Indice += 1
                    row = sheet.Table.Rows.Add()
                    Dim Stile As String = "Dati"
                    If Indice Mod 2 = 0 Then Stile = "Alternato"

                    cell.Data.Text = obj.ToString
                Next
            Next
            book.Save(io)

        End Sub


        Public Shared Sub EsportaInExcel(ByVal Titolo As String, ByVal Ds As DataSet, ByRef io As System.IO.Stream, ByVal RowMax As Boolean)
            Dim Book = New Workbook()
            AggiungiStili(Book)
            For Each dt As DataTable In Ds.Tables
                EsportaInExcel(Titolo, dt, io, Book, RowMax)
            Next
            Book.Save(io)
        End Sub

        Public Shared Sub EsportaInExcel(ByVal Titolo As String, ByVal Ds As DataSet, ByRef io As System.IO.Stream)
            Dim Book = New Workbook()
            AggiungiStili(Book)
            For Each dt As DataTable In Ds.Tables
                EsportaInExcel(Titolo, dt, io, Book)
            Next
            Book.Save(io)
        End Sub


        Public Shared Sub EsportaInExcel(ByVal Titolo As String, ByVal Dt As DataTable, ByRef io As System.IO.Stream)
            Dim Book = New Workbook()
            AggiungiStili(Book)
            EsportaInExcel(Titolo, Dt, io, Book)
            Book.Save(io)
        End Sub


        Private Shared Sub EsportaInExcel(ByVal Titolo As String, ByVal Dt As DataTable, ByRef io As System.IO.Stream, ByVal Book As Workbook)

            'Dim book As New Workbook()
            'AggiungiStili(book)

            Dim sheet As Worksheet = book.Worksheets.Add(Dt.TableName)
            Dim row As WorksheetRow = sheet.Table.Rows.Add()

            Dim Cella As New WorksheetCell(Titolo, "Titolo")
            Cella.MergeAcross = Dt.Columns.Count - 1
            row.Cells.Add(Cella)

            If Dt.Rows.Count > 55000 Then
                Cella = New WorksheetCell("Attenzione! verranno mostrati solo 55000 dei " & Dt.Rows.Count & " record estratti", "Titolo")
                Cella.MergeAcross = Dt.Columns.Count - 1
                row = sheet.Table.Rows.Add()
                row.Cells.Add(Cella)
            End If

            row = sheet.Table.Rows.Add()
            For Each _Colonna As DataColumn In Dt.Columns
                row.Cells.Add(New WorksheetCell(_Colonna.ColumnName, "Testata"))
            Next

            Dim Indice As Integer = 0
            For Each _Riga As DataRow In Dt.Rows
                Indice += 1
                row = sheet.Table.Rows.Add()
                Dim Stile As String = "Dati"
                If Indice Mod 2 = 0 Then Stile = "Alternato"
                For Each _Colonna As DataColumn In Dt.Columns
                    Dim cell As WorksheetCell = row.Cells.Add()
                    cell.StyleID = Stile
                    If Not _Riga(_Colonna.ColumnName) Is DBNull.Value Then cell.Data.Text = _Riga(_Colonna.ColumnName)

                Next
                If Indice = 55000 Then Exit For
            Next
            'book.Save(io)
        End Sub
        Private Shared Sub EsportaInExcel(ByVal Titolo As String, ByVal Dt As DataTable, ByRef io As System.IO.Stream, ByVal Book As Workbook, ByVal RowMax As Boolean)

            'Dim book As New Workbook()
            'AggiungiStili(book)

            Dim sheet As Worksheet = Book.Worksheets.Add(Dt.TableName)
            Dim row As WorksheetRow = sheet.Table.Rows.Add()

            Dim Cella As New WorksheetCell(Titolo, "Titolo")
            Cella.MergeAcross = Dt.Columns.Count - 1
            row.Cells.Add(Cella)

            If RowMax = False Then
                Cella = New WorksheetCell("Attenzione! verranno mostrati solo 55000 dei " & Dt.Rows.Count & " record estratti", "Titolo")
                Cella.MergeAcross = Dt.Columns.Count - 1
                row = sheet.Table.Rows.Add()
                row.Cells.Add(Cella)
            End If

            row = sheet.Table.Rows.Add()
            For Each _Colonna As DataColumn In Dt.Columns
                row.Cells.Add(New WorksheetCell(_Colonna.ColumnName, "Testata"))
            Next

            Dim Indice As Integer = 0
            For Each _Riga As DataRow In Dt.Rows
                Indice += 1
                row = sheet.Table.Rows.Add()
                Dim Stile As String = "Dati"
                If Indice Mod 2 = 0 Then Stile = "Alternato"
                For Each _Colonna As DataColumn In Dt.Columns
                    Dim cell As WorksheetCell = row.Cells.Add()
                    cell.StyleID = Stile
                    If Not _Riga(_Colonna.ColumnName) Is DBNull.Value Then cell.Data.Text = _Riga(_Colonna.ColumnName)

                Next
            Next
            'book.Save(io)
        End Sub
        Private Shared Sub AggiungiStili(ByVal Book As Workbook)
            Dim style As WorksheetStyle

            style = Book.Styles.Add("Titolo")
            style.Font.Bold = True
            style.Font.FontName = "Calibri"
            style.Font.Color = "#808080"
            style.Font.Size = 12
            style.Interior.Pattern = StyleInteriorPattern.Solid
            SetExcelBorder(style.Borders)

            style = Book.Styles.Add("Testata")
            style.Font.Bold = True
            style.Font.FontName = "Calibri"
            style.Font.Color = "#ffffff"
            style.Interior.Color = "#f79646"
            style.Interior.Pattern = StyleInteriorPattern.Solid
            SetExcelBorder(style.Borders)

            style = Book.Styles.Add("Dati")
            style.Font.Bold = False
            style.Font.FontName = "Calibri"
            style.Interior.Pattern = StyleInteriorPattern.Solid
            style.Interior.Color = "#fde9d9"
            SetExcelBorder(style.Borders, "#f79646")


            style = Book.Styles.Add("Alternato")
            style.Font.Bold = False
            style.Font.FontName = "Calibri"
            style.Interior.Pattern = StyleInteriorPattern.Solid
            SetExcelBorder(style.Borders, "#f79646")

        End Sub
        Private Shared Sub SetExcelBorder(ByVal Borders As WorksheetStyleBorderCollection, Optional ByVal Colore As String = "#cccccc")
            Dim BorderStyle As WorksheetStyleBorder

            BorderStyle = Borders.Add()
            BorderStyle.Position = StylePosition.Bottom
            BorderStyle.LineStyle = LineStyleOption.Continuous
            BorderStyle.Weight = 1
            BorderStyle.Color = Colore


            BorderStyle = Borders.Add()
            BorderStyle.Position = StylePosition.Top
            BorderStyle.LineStyle = LineStyleOption.Continuous
            BorderStyle.Weight = 1
            BorderStyle.Color = Colore

            BorderStyle = Borders.Add()
            BorderStyle.Position = StylePosition.Left
            BorderStyle.LineStyle = LineStyleOption.Continuous
            BorderStyle.Weight = 1
            BorderStyle.Color = Colore

            BorderStyle = Borders.Add()
            BorderStyle.Position = StylePosition.Right
            BorderStyle.LineStyle = LineStyleOption.Continuous
            BorderStyle.Weight = 1
            BorderStyle.Color = Colore

        End Sub

    End Class
End Namespace
