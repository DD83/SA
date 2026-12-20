Imports System.Drawing
Imports System.Drawing.Drawing2D
Namespace Utility


    Public Class Grafica
        Public Shared Sub CreaRettangoloArrotondato(ByVal g As Graphics, ByVal Penna As Pen, ByVal Rettangolo As Rectangle, ByVal Radio As Single)


            Dim Dimensioni As Single = Radio * 2.0F
            Dim gp As New GraphicsPath()

            gp.AddArc(Rettangolo.X, Rettangolo.Y, Dimensioni, Dimensioni, 180, 90)
            gp.AddArc(Rettangolo.X + Rettangolo.Width - Dimensioni, Rettangolo.Y, Dimensioni, Dimensioni, 270, 90)
            gp.AddArc(Rettangolo.X + Rettangolo.Width - Dimensioni, Rettangolo.Y + Rettangolo.Height - Dimensioni, Dimensioni, Dimensioni, 0, 90)
            gp.AddArc(Rettangolo.X, Rettangolo.Y + Rettangolo.Height - Dimensioni, Dimensioni, Dimensioni, 90, 90)
            gp.CloseFigure()
            g.DrawPath(Penna, gp)
            gp.Dispose()


        End Sub


    End Class
End Namespace