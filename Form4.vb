Public Class Form_activité_sportif

    ' ✅ afin de realiser le planning horraire du salle de sport
    Private Sub Form_activité_sportif_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Nettoyer le DataGridView avant de recréer les colonnes/lignes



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
        ' Exemple de répartition simple :

        For i As Integer = 0 To 2
            For j As Integer = 0 To DataGridView1.ColumnCount - 1
                Dim cell = DataGridView1.Rows(i).Cells(j)
                DataGridView1.Rows(i).Cells(j).Value = "OPEN MAT"
                cell.Style.ForeColor = Color.Green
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
        ' --- Samedi entier = Fermer ---
        Dim samediIndex As Integer = DataGridView1.Columns("Samedi").Index
        For Each ligne As DataGridViewRow In DataGridView1.Rows
            ligne.Cells(samediIndex).Value = "Fermer"
            ligne.Cells(samediIndex).Style.BackColor = Color.LightGray
            ligne.Cells(samediIndex).Style.ForeColor = Color.Red
        Next

        ' --- Dimanche entier = Fermer ---
        Dim dimancheIndex As Integer = DataGridView1.Columns("Dimanche").Index
        For Each ligne As DataGridViewRow In DataGridView1.Rows
            ligne.Cells(dimancheIndex).Value = "Fermer"
            ligne.Cells(dimancheIndex).Style.BackColor = Color.LightGray
            ligne.Cells(dimancheIndex).Style.ForeColor = Color.Red
        Next
    End Sub

    ' ✅ Bouton Retour
    Private Sub BtnRetour_Click(sender As Object, e As EventArgs) Handles BtnRetour.Click
        Dim menu As New acceuil()
        menu.Show()
        Me.Hide()
    End Sub


End Class