Public Class FormAbonnés

    ' Charger les abonnés depuis le fichier vers le DataGridView
    Private Sub ChargerAbonnes()
        DgvAbonnes.Rows.Clear()

        If System.IO.File.Exists("abonnes.txt") Then
            Dim lignes = System.IO.File.ReadAllLines("abonnes.txt")
            For Each ligne In lignes
                Dim infos = ligne.Split(";"c)
                If infos.Length = 6 Then
                    DgvAbonnes.Rows.Add(infos)
                End If
            Next
        End If
    End Sub

    ' Initialisation du formulaire
    Private Sub FormAbonnes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not System.IO.File.Exists("abonnes.txt") Then
            System.IO.File.Create("abonnes.txt").Close()
        End If

        DgvAbonnes.Columns.Add("Nom", "Nom")
        DgvAbonnes.Columns.Add("Prenom", "Prénom")
        DgvAbonnes.Columns.Add("DateNaissance", "Date Naiss")
        DgvAbonnes.Columns.Add("Cin", "CIN")
        DgvAbonnes.Columns.Add("Adresse", "Adresse")
        DgvAbonnes.Columns.Add("Tel", "Téléphone")

        DgvAbonnes.ReadOnly = True
        DgvAbonnes.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        ChargerAbonnes()
    End Sub

    ' ✅ Validation des champs
    Private Function ValiderChamps() As Boolean
        ' Réinitialiser les bordures
        TxtNom.BackColor = Color.White
        TxtPrenom.BackColor = Color.White
        TxtDateNaissance.BackColor = Color.White
        TxtCin.BackColor = Color.White
        TxtAdresse.BackColor = Color.White
        TxtTel.BackColor = Color.White

        Dim erreurs As New List(Of String)

        If TxtNom.Text.Trim() = "" Then
            erreurs.Add("Nom manquant.")
            TxtNom.BackColor = Color.LightPink
        End If

        If TxtPrenom.Text.Trim() = "" Then
            erreurs.Add("Prénom manquant.")
            TxtPrenom.BackColor = Color.LightPink
        End If

        Dim dateValide As Date
        If Not Date.TryParse(TxtDateNaissance.Text.Trim(), dateValide) Then
            erreurs.Add("Date de naissance invalide.")
            TxtDateNaissance.BackColor = Color.LightPink
        End If

        If Not System.Text.RegularExpressions.Regex.IsMatch(TxtCin.Text.Trim(), "^\d{8}$") Then
            erreurs.Add("CIN doit contenir exactement 8 chiffres.")
            TxtCin.BackColor = Color.LightPink
        End If

        If Not System.Text.RegularExpressions.Regex.IsMatch(TxtTel.Text.Trim(), "^\d{8}$") Then
            erreurs.Add("Téléphone doit contenir exactement 8 chiffres.")
            TxtTel.BackColor = Color.LightPink
        End If

        If Not System.Text.RegularExpressions.Regex.IsMatch(TxtAdresse.Text.Trim(), "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then
            erreurs.Add("Adresse email invalide.")
            TxtAdresse.BackColor = Color.LightPink
        End If

        If erreurs.Count > 0 Then
            ResultatLabel.Text = String.Join(Environment.NewLine, erreurs)
            ResultatLabel.ForeColor = Color.Red
            Return False
        End If

        Return True
    End Function

    ' ✅ Nettoyage des champs
    Private Sub NettoyerChamps()
        TxtNom.Clear()
        TxtPrenom.Clear()
        TxtDateNaissance.Clear()
        TxtCin.Clear()
        TxtAdresse.Clear()
        TxtTel.Clear()
    End Sub

    ' ✅ Bouton Ajouter
    Private Sub BtnAjouter_Click(sender As Object, e As EventArgs) Handles BtnAjouter.Click
        If Not ValiderChamps() Then Exit Sub

        DgvAbonnes.Rows.Add(TxtNom.Text, TxtPrenom.Text, TxtDateNaissance.Text, TxtCin.Text, TxtAdresse.Text, TxtTel.Text)

        Dim ligne = String.Join(";", {TxtNom.Text, TxtPrenom.Text, TxtDateNaissance.Text, TxtCin.Text, TxtAdresse.Text, TxtTel.Text})
        System.IO.File.AppendAllText("abonnes.txt", ligne & Environment.NewLine)

        ResultatLabel.Text = "Abonné ajouté avec succès."
        ResultatLabel.ForeColor = Color.Green

        NettoyerChamps()
    End Sub

    ' ✅ Bouton Supprimer
    Private Sub BtnSupprimer_Click(sender As Object, e As EventArgs) Handles BtnSupprimer.Click
        If DgvAbonnes.SelectedRows.Count = 0 Then
            ResultatLabel.Text = "Sélectionnez un abonné à supprimer."
            ResultatLabel.ForeColor = Color.Red
            Exit Sub
        End If

        Dim index = DgvAbonnes.SelectedRows(0).Index
        DgvAbonnes.Rows.RemoveAt(index)

        Dim lignes As New List(Of String)
        For Each row As DataGridViewRow In DgvAbonnes.Rows
            If Not row.IsNewRow Then
                lignes.Add(String.Join(";", row.Cells.Cast(Of DataGridViewCell).Select(Function(c) c.Value?.ToString())))
            End If
        Next
        System.IO.File.WriteAllLines("abonnes.txt", lignes)

        ResultatLabel.Text = "Abonné supprimé avec succès."
        ResultatLabel.ForeColor = Color.Green
    End Sub

    ' ✅ Bouton Modifier
    Private Sub BtnModifier_Click(sender As Object, e As EventArgs) Handles BtnModifier.Click
        If DgvAbonnes.SelectedRows.Count = 0 Then
            ResultatLabel.Text = "Sélectionnez un abonné à modifier."
            ResultatLabel.ForeColor = Color.Red
            Exit Sub
        End If

        If Not ValiderChamps() Then Exit Sub

        Dim index = DgvAbonnes.SelectedRows(0).Index
        DgvAbonnes.Rows(index).SetValues(TxtNom.Text, TxtPrenom.Text, TxtDateNaissance.Text, TxtCin.Text, TxtAdresse.Text, TxtTel.Text)

        Dim lignes As New List(Of String)
        For Each row As DataGridViewRow In DgvAbonnes.Rows
            If Not row.IsNewRow Then
                lignes.Add(String.Join(";", row.Cells.Cast(Of DataGridViewCell).Select(Function(c) c.Value?.ToString())))
            End If
        Next
        System.IO.File.WriteAllLines("abonnes.txt", lignes)

        ResultatLabel.Text = "Abonné modifié avec succès."
        ResultatLabel.ForeColor = Color.Green

        NettoyerChamps()
    End Sub

    ' ✅ CellClick sécurisé
    Private Sub DgvAbonnes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvAbonnes.CellClick
        If e.RowIndex >= 0 Then
            Dim row = DgvAbonnes.Rows(e.RowIndex)

            TxtNom.Text = If(row.Cells("Nom").Value, "")
            TxtPrenom.Text = If(row.Cells("Prenom").Value, "")
            TxtDateNaissance.Text = If(row.Cells("DateNaissance").Value, "")
            TxtCin.Text = If(row.Cells("Cin").Value, "")
            TxtAdresse.Text = If(row.Cells("Adresse").Value, "")
            TxtTel.Text = If(row.Cells("Tel").Value, "")
        End If
    End Sub

    ' ✅ Bouton Retour
    Private Sub BtnRetour_Click(sender As Object, e As EventArgs) Handles BtnRetour.Click
        Dim menu As New acceuil()
        menu.Show()
        Me.Hide()
    End Sub

End Class
