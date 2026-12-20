Namespace Utility
    Public Class FunzioniData

        Public Shared Function GiornoFestivo(ByVal data As DateTime) As Boolean
            Dim y As Integer = data.Year
            Dim m As Integer = data.Month
            Dim d As Integer = data.Day
            Return _
                data.DayOfWeek = DayOfWeek.Sunday Or _
                m = 1 And d = 1 Or _
                m = 1 And d = 6 Or _
                m = 4 And d = 25 Or _
                m = 5 And d = 1 Or _
                m = 6 And d = 2 Or _
                m = 8 And d = 15 Or _
                m = 11 And d = 1 Or _
                m = 12 And d = 8 Or _
                m = 12 And d = 25 Or _
                m = 12 And d = 26 Or _
                data.Equals(Pasqua(y)) Or _
                data.Equals(Pasqua(y).AddDays(1))
        End Function

        Private Shared Function Pasqua(ByVal y As Integer) As Date

            Dim a As Integer = y Mod 19
            Dim b As Integer = y \ 100
            Dim c As Integer = y Mod 100
            Dim d As Integer = b \ 4
            Dim e As Integer = b Mod 4
            Dim f As Integer = (b + 8) \ 25
            Dim g As Integer = (b - f + 1) \ 3
            Dim h As Integer = (19 * a + b - d - g + 15) Mod 30
            Dim i As Integer = c \ 4
            Dim k As Integer = c Mod 4
            Dim l As Integer = (32 + 2 * e + 2 * i - h - k) Mod 7
            Dim m As Integer = (a + 11 * h + 22 * l) \ 451
            Dim easterMonth As Integer = (h + l - 7 * m + 114) \ 31
            Dim p As Integer = (h + l - 7 * m + 114) Mod 31
            Dim easterDay As Integer = p + 1
            Dim est As New DateTime(y, easterMonth, easterDay)
            Return New DateTime(y, easterMonth, easterDay)

        End Function

    End Class
End Namespace
