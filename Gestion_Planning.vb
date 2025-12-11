

Imports System.IO
Imports System.Text

Public Class Gestion_Planning


    ' ✅ afin de realiser le planning horraire du salle de sport
    Private Sub Form_activité_sportif_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not System.IO.File.Exists("planning.txt") Then
            System.IO.File.Create("planning.txt").Close()
        End If

        ' Colonnes = jours de la semaine
        Dim jours() As String = {"Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi", "Dimanche"}
        For Each jour As String In jours
            DataGridView1.Columns.Add(jour, jour)
        Next

        ' Lignes = créneaux horaires (10h → 22h)
        Dim creneaux() As String = {"10:00", "11:30", "13:00", "14:30", "18:00", "19:30", "21:00", "22:00"}
        For Each heure As String In creneaux
            Dim rowIndex As Integer = DataGridView1.Rows.Add()
            DataGridView1.Rows(rowIndex).HeaderCell.Value = heure
        Next
        ChargerPlanning()
    End Sub
    Private Sub ChargerPlanning()
        Dim filePath As String = Application.StartupPath & "planning.txt"
        Dim lines() As String = File.ReadAllLines(filePath, Encoding.UTF8)

        ' Loop through each line (each time slot)
        For rowIndex As Integer = 0 To lines.Length - 1
            Dim values() As String = lines(rowIndex).Split(";"c)

            ' Copy only the first 6 values (ignore "Fermer")
            For colIndex As Integer = 0 To 6
                If rowIndex < DataGridView1.Rows.Count AndAlso colIndex < DataGridView1.Columns.Count Then
                    DataGridView1.Rows(rowIndex).Cells(colIndex).Value = values(colIndex).Trim()
                End If
            Next
        Next
    End Sub
    ' ✅ Bouton Retour
    Private Sub BtnRetour_Click(sender As Object, e As EventArgs) Handles BtnRetour.Click
        Dim menu As New acceuil()
        menu.Show()
        Me.Hide()
    End Sub

    Private Sub BtnModifier_Click(sender As Object, e As EventArgs) Handles BtnModifier.Click


        Dim currentCin = DataGridView1.SelectedRows(0).Cells("Cin").Value.ToString()
        Dim currentEmail = DataGridView1.SelectedRows(0).Cells("adresse").Value.ToString()
        Dim currentTel = DataGridView1.SelectedRows(0).Cells("Tel").Value.ToString()



        Dim index = DataGridView1.SelectedRows(0).Index
        DataGridView1.Rows(index).SetValues(TxtNom.Text, TxtPrenom.Text, TxtDateNaissance.Text, TxtCin.Text, TxtAdresse.Text, TxtTel.Text, Txtsex.Text)

        Dim lignes As New List(Of String)
        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                lignes.Add(String.Join(";", row.Cells.Cast(Of DataGridViewCell).Select(Function(c) c.Value?.ToString())))
            End If
        Next
        System.IO.File.WriteAllLines("planning.txt", lignes)

        ResultatLabel.Text = "Cour modifié avec succès."
        ResultatLabel.ForeColor = Color.Green


    End Sub

End Class
