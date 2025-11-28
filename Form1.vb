Public Class Form1


    ' Button1 → Gestion des Abonnés
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button30.Click
        Dim f As New Form2()
        f.Show()
        Me.Hide()
    End Sub

    ' Button2 → Gestion du Personnel
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        '  Dim f As New Form3()
        ' f.Show()
        'Me.Hide()
    End Sub

    ' Button3 → Activités Sportives
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'Dim f As New Form4()
        'f.Show()
        'Me.Hide()
    End Sub

    ' Button4 → Gestion des Plannings
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ' Dim f As New Form5()
        'f.Show()
        ' Me.Hide()
    End Sub

    ' Button5 → Abonnements & Paiements
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        '  Dim f As New Form6()
        ' f.Show()
        'Me.Hide()
    End Sub

    ' Button6 → Quitter
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs)
        Dim menu As New Form1
        menu.Show()
        Close()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
