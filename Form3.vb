Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button

Public Class Form3
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Labelper.Click
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub


    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If RadioButton4.Checked Or RadioButton5.Checked Or RadioButton6.Checked Or RadioButton7.Checked Or RadioButton8.Checked Then
            Dim lbl As New Label()
            lbl.Text = "Nom :"
            lbl.Location = New Point(20, 150)
            Me.Controls.Add(lbl)

            Dim txt As New TextBox()
            txt.Location = New Point(100, 150)
            txt.Width = 150
            Me.Controls.Add(txt)


            Dim lbl2 As New Label()
            lbl2.Text = "Prénom :"
            lbl2.Location = New Point(20, 200)
            Me.Controls.Add(lbl2)


            Dim txt2 As New TextBox()
            txt2.Location = New Point(100, 200)
            txt2.Width = 150
            Me.Controls.Add(txt2)

            Dim lbl3 As New Label()
            lbl3.Text = "Date Naissance :"
            lbl3.Location = New Point(20, 250)
            Me.Controls.Add(lbl3)


            Dim txt3 As New TextBox()
            txt3.Location = New Point(100, 250)
            txt3.Width = 150
            Me.Controls.Add(txt3)

            Dim lbl4 As New Label()
            lbl4.Text = "CIN :"
            lbl4.Location = New Point(20, 300)
            Me.Controls.Add(lbl4)


            Dim txt4 As New TextBox()
            txt4.Location = New Point(100, 300)
            txt4.Width = 150
            Me.Controls.Add(txt4)

            Dim lbl5 As New Label()
            lbl5.Text = "Mail:"
            lbl5.Location = New Point(20, 350)
            Me.Controls.Add(lbl5)


            Dim txt5 As New TextBox()
            txt5.Location = New Point(100, 350)
            txt5.Width = 150
            Me.Controls.Add(txt5)

            Dim lbl6 As New Label()
            lbl6.Text = "Autre :"
            lbl6.Location = New Point(20, 400)
            Me.Controls.Add(lbl6)


            Dim txt6 As New TextBox()
            txt6.Location = New Point(100, 400)
            txt6.Width = 150
            Me.Controls.Add(txt6)
        End If
    End Sub

    Private Sub RadioButton4_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton4.CheckedChanged

    End Sub
End Class

