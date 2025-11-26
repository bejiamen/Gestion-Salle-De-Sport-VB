Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim f As New Form2
        Form2.Show
        Form1.Hide

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim f As New Form3
        Form2.Show()
        Form1.Hide()

    End Sub
End Class
