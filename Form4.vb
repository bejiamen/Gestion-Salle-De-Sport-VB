Imports System.IO

Public Class Form_activité_sportif
    Private Sub SauverPlanning()
        Dim filePath As String = "planning.txt"

        ' Always overwrite the file instead of appending
        Using writer As New StreamWriter(filePath, False)
            For Each row As DataGridViewRow In DataGridView1.Rows
                ' Only take cell values (ignore row header)
                Dim infos = row.Cells.Cast(Of DataGridViewCell) _
                .Select(Function(c) If(c.Value?.ToString(), ""))
                writer.WriteLine(String.Join(";", infos))
            Next
        End Using
    End Sub

    Private Sub Form_activité_sportif_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        SauverPlanning()
    End Sub




    ' ✅ afin de realiser le planning horraire du salle de sport
    Private Sub Form_activité_sportif_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        ' Exemple : élargir la première colonne à 120 pixels
        DataGridView1.Columns(0).Width = 120

        ' --- Samedi entier = Fermer ---
        For i As Integer = 0 To DataGridView1.Rows.Count - 1
            If (i < 3) Then
                DataGridView1.Rows(i).Cells("Samedi").Value = "OPEN MAT"
                DataGridView1.Rows(i).Cells("Samedi").Style.ForeColor = Color.Green
                DataGridView1.Rows(i).Cells("Samedi").Style.BackColor = Color.LightGreen
            ElseIf (i >= 5) Then
                DataGridView1.Rows(i).Cells("Samedi").Value = "Fermer"
                DataGridView1.Rows(i).Cells("Samedi").Style.BackColor = Color.LightPink
                DataGridView1.Rows(i).Cells("Samedi").Style.ForeColor = Color.Red
            End If
        Next

        ' --- Dimanche entier = Fermer ---
        Dim dimancheIndex As Integer = DataGridView1.Columns("Dimanche").Index
        For Each ligne As DataGridViewRow In DataGridView1.Rows
            ligne.Cells(dimancheIndex).Value = "Fermer"
            ligne.Cells(dimancheIndex).Style.BackColor = Color.LightPink
            ligne.Cells(dimancheIndex).Style.ForeColor = Color.Red
        Next

        For i As Integer = 0 To 2
            For j As Integer = 0 To DataGridView1.ColumnCount - 3

                DataGridView1.Rows(i).Cells(j).Value = "OPEN MAT"
                DataGridView1.Rows(i).Cells(j).Style.ForeColor = Color.Green
                DataGridView1.Rows(i).Cells(j).Style.BackColor = Color.LightGreen
            Next

            ' Remplir les cases vides uniquement le matin
            For row = 0 To DataGridView1.RowCount - 1
                Dim heureTexte As String = DataGridView1.Rows(row).HeaderCell.Value.ToString()
                For col = 0 To DataGridView1.ColumnCount - 1
                    Dim cell = DataGridView1.Rows(row).Cells(col)
                    If (cell.Value Is Nothing OrElse cell.Value.ToString() = "") AndAlso
                   (heureTexte = "10:00" Or heureTexte = "12:00" Or heureTexte = "14:00") Then
                        cell.Value = "La salle est ouverte à tous"
                        cell.Style.ForeColor = Color.DarkGreen
                    End If
                Next
            Next

        Next
        ' Ligne 14:30
        DataGridView1.Rows(3).Cells(0).Value = "Cour Cardio"
        DataGridView1.Rows(3).Cells(1).Value = "Cour Renforcement"
        DataGridView1.Rows(3).Cells(2).Value = "Cour Cardio"
        DataGridView1.Rows(3).Cells(3).Value = "Cour Yoga"
        DataGridView1.Rows(3).Cells(4).Value = "Cour MMA"
        DataGridView1.Rows(3).Cells(5).Value = "Cour Cardio"


        ' Ligne 18:00
        DataGridView1.Rows(4).Cells(0).Value = "Cour Collectif"
        DataGridView1.Rows(4).Cells(1).Value = "Cour Stretching"
        DataGridView1.Rows(4).Cells(2).Value = "Cour MMA"
        DataGridView1.Rows(4).Cells(3).Value = "Cour Collectif"
        DataGridView1.Rows(4).Cells(4).Value = "Cour Yoga"
        DataGridView1.Rows(4).Cells(5).Value = "Cour Dance (femme unique)"

        ' Ligne 19:30
        DataGridView1.Rows(5).Cells(0).Value = "Cour Yoga"
        DataGridView1.Rows(5).Cells(1).Value = "Cour MMA"
        DataGridView1.Rows(5).Cells(2).Value = "Cour Dance (femme unique)"
        DataGridView1.Rows(5).Cells(3).Value = "Cour Cross fit"
        DataGridView1.Rows(5).Cells(4).Value = "La salle est ouverte à tous"


        ' Ligne 21:00
        DataGridView1.Rows(6).Cells(0).Value = "Cour Renforcement"
        DataGridView1.Rows(6).Cells(1).Value = "Cour Dance (femme unique)"
        DataGridView1.Rows(6).Cells(2).Value = "Cour Collectif"
        DataGridView1.Rows(6).Cells(3).Value = "Cour Renforcement"
        DataGridView1.Rows(6).Cells(4).Value = "La salle est ouverte à tous"


        ' Ligne 22:00
        DataGridView1.Rows(7).Cells(0).Value = "Cour Cross fit"
        DataGridView1.Rows(7).Cells(1).Value = "Cour Cross fit"
        DataGridView1.Rows(7).Cells(2).Value = "Cour Stretching"
        DataGridView1.Rows(7).Cells(3).Value = "Cour Stretching"
        DataGridView1.Rows(7).Cells(4).Value = "La salle est ouverte à tous"


    End Sub
    ' ✅les  Boutons des cours
    'fonction que verif si une cellule est jaune et la remet en blanc car si je veux clicker sur mma 
    'et il y a deja une cellule jaune ca va  faire un conflit pour l'utilisateur
    Private Sub ResetYellowCells()
        For i As Integer = 0 To DataGridView1.RowCount - 1
            For j As Integer = 0 To DataGridView1.ColumnCount - 1
                Dim cell = DataGridView1.Rows(i).Cells(j)

                ' Check if the cell background is yellow
                If cell.Style.BackColor = Color.Yellow Then
                    cell.Style.BackColor = Color.White
                    cell.Style.ForeColor = Color.Black
                End If
            Next
        Next
    End Sub

    ' ✅ Bouton MMA
    Private Sub BtnMMA_Click(sender As Object, e As EventArgs) Handles BtnMMA.Click
        ResetYellowCells()
        For i As Integer = 0 To DataGridView1.RowCount - 1
            For j As Integer = 0 To DataGridView1.ColumnCount - 1
                Dim cell = DataGridView1.Rows(i).Cells(j)

                ' Vérifier si la cellule contient "Cour MMA"
                If cell.Value IsNot Nothing AndAlso cell.Value.ToString() = "Cour MMA" Then
                    cell.Style.BackColor = Color.Yellow
                    cell.Style.ForeColor = Color.Black
                End If
            Next
        Next
    End Sub
    ' ✅ Bouton Cross fit
    Private Sub Btncrossfit_Click(sender As Object, e As EventArgs) Handles Btncrossfit.Click
        ResetYellowCells()
        For i As Integer = 0 To DataGridView1.RowCount - 1
            For j As Integer = 0 To DataGridView1.ColumnCount - 1
                Dim cell = DataGridView1.Rows(i).Cells(j)

                ' Vérifier si la cellule contient "Cour MMA"
                If cell.Value IsNot Nothing AndAlso cell.Value.ToString() = "Cour Cross fit" Then
                    cell.Style.BackColor = Color.Yellow
                    cell.Style.ForeColor = Color.Black
                End If
            Next
        Next
    End Sub
    ' ✅ Bouton Cour Collectif
    Private Sub Btnccollectifs_Click(sender As Object, e As EventArgs) Handles Btnccollectifs.Click
        ResetYellowCells()
        For i As Integer = 0 To DataGridView1.RowCount - 1
            For j As Integer = 0 To DataGridView1.ColumnCount - 1
                Dim cell = DataGridView1.Rows(i).Cells(j)

                ' Vérifier si la cellule contient "Cour MMA"
                If cell.Value IsNot Nothing AndAlso cell.Value.ToString() = "Cour Collectif" Then
                    cell.Style.BackColor = Color.Yellow
                    cell.Style.ForeColor = Color.Black
                End If
            Next
        Next
    End Sub

    ' ✅ Bouton Cour Stretching
    Private Sub Btnstretching_Click(sender As Object, e As EventArgs) Handles Btnstretching.Click
        ResetYellowCells()
        For i As Integer = 0 To DataGridView1.RowCount - 1
            For j As Integer = 0 To DataGridView1.ColumnCount - 1
                Dim cell = DataGridView1.Rows(i).Cells(j)

                ' Vérifier si la cellule contient "Cour MMA"
                If cell.Value IsNot Nothing AndAlso cell.Value.ToString() = "Cour Stretching" Then
                    cell.Style.BackColor = Color.Yellow
                    cell.Style.ForeColor = Color.Black
                End If
            Next
        Next
    End Sub

    ' ✅ Bouton Cour Stretching
    Private Sub Btnyoga_Click(sender As Object, e As EventArgs) Handles Btnyoga.Click
        ResetYellowCells()
        For i As Integer = 0 To DataGridView1.RowCount - 1
            For j As Integer = 0 To DataGridView1.ColumnCount - 1
                Dim cell = DataGridView1.Rows(i).Cells(j)

                ' Vérifier si la cellule contient "Cour MMA"
                If cell.Value IsNot Nothing AndAlso cell.Value.ToString() = "Cour Yoga" Then
                    cell.Style.BackColor = Color.Yellow
                    cell.Style.ForeColor = Color.Black
                End If
            Next
        Next
    End Sub
    ' ✅ Bouton Cour Renforcement
    Private Sub Btnrenforcement_Click(sender As Object, e As EventArgs) Handles Btnrenforcement.Click
        ResetYellowCells()
        For i As Integer = 0 To DataGridView1.RowCount - 1
            For j As Integer = 0 To DataGridView1.ColumnCount - 1
                Dim cell = DataGridView1.Rows(i).Cells(j)

                ' Vérifier si la cellule contient "Cour MMA"
                If cell.Value IsNot Nothing AndAlso cell.Value.ToString() = "Cour Renforcement" Then
                    cell.Style.BackColor = Color.Yellow
                    cell.Style.ForeColor = Color.Black
                End If
            Next
        Next
    End Sub
    ' ✅ Bouton Cour Danse(femme unique)
    Private Sub Btncfemme_Click(sender As Object, e As EventArgs) Handles Btncfemme.Click
        ResetYellowCells()
        For i As Integer = 0 To DataGridView1.RowCount - 1
            For j As Integer = 0 To DataGridView1.ColumnCount - 1
                Dim cell = DataGridView1.Rows(i).Cells(j)

                ' Vérifier si la cellule contient "Cour MMA"
                If cell.Value IsNot Nothing AndAlso cell.Value.ToString() = "Cour Dance (femme unique)" Then
                    cell.Style.BackColor = Color.Yellow
                    cell.Style.ForeColor = Color.Black
                End If
            Next
        Next
    End Sub
    ' ✅ Bouton Cour Cardio
    Private Sub Btncardio_Click(sender As Object, e As EventArgs) Handles Btncardio.Click
        ResetYellowCells()
        For i As Integer = 0 To DataGridView1.RowCount - 1
            For j As Integer = 0 To DataGridView1.ColumnCount - 1
                Dim cell = DataGridView1.Rows(i).Cells(j)

                ' Vérifier si la cellule contient "Cour MMA"
                If cell.Value IsNot Nothing AndAlso cell.Value.ToString() = "Cour Cardio" Then
                    cell.Style.BackColor = Color.Yellow
                    cell.Style.ForeColor = Color.Black
                End If
            Next
        Next
    End Sub



    ' ✅ Bouton Retour
    Private Sub BtnRetour_Click(sender As Object, e As EventArgs) Handles BtnRetour.Click
        Dim menu As New acceuil
        menu.Show()
        Hide()
    End Sub

End Class