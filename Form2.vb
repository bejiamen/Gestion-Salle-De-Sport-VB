Public Class FormAbonnés

    ' Charger les abonnés depuis le fichier vers le DataGridView
    Private Sub ChargerAbonnes()
        DgvAbonnes.Rows.Clear()

        If System.IO.File.Exists("abonnes.txt") Then
            Dim lignes = System.IO.File.ReadAllLines("abonnes.txt")
            For Each ligne In lignes
                Dim infos = ligne.Split(";"c)
                If infos.Length = 7 Then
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
        DgvAbonnes.Columns.Add("Adresse", "Email")
        DgvAbonnes.Columns.Add("Tel", "Téléphone")
        DgvAbonnes.Columns.Add("Sex", "Sex")

        DgvAbonnes.ReadOnly = True
        DgvAbonnes.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        ChargerAbonnes()
    End Sub

    ' ✅ Validation des champs
    Private Function ValiderChamps(Optional isModification As Boolean = False, Optional currentCin As String = "", Optional currentEmail As String = "", Optional currentTel As String = "") As Boolean
        ' Réinitialiser les bordures
        TxtNom.BackColor = Color.White
        TxtPrenom.BackColor = Color.White
        TxtDateNaissance.BackColor = Color.White
        TxtCin.BackColor = Color.White
        TxtAdresse.BackColor = Color.White
        TxtTel.BackColor = Color.White
        Txtsex.BackColor = Color.White

        Dim erreurs As New List(Of String)

        ' Vérification des champs obligatoires  

        ' verification du champ sexe    
        If Txtsex.Text.Trim() = "" Then  'fonction Trim() pour supprimer les espaces avant et après la saisie   
            erreurs.Add("tu n'as pas ecrit ton sex ! ")
            Txtsex.BackColor = Color.LightPink
        Else
            Dim val As String = Txtsex.Text.ToLower().Trim()

            If val = "femme" Then
                ResultatLabel.Text = "Sexe détecté : femme"
                ResultatLabel.ForeColor = Color.Green

            ElseIf val = "homme" Then
                ResultatLabel.Text = "Sexe détecté : homme"
                ResultatLabel.ForeColor = Color.Green

            ElseIf (val.StartsWith("f") Or val.StartsWith("fe") Or val.StartsWith("fa") Or val.StartsWith("pha")) Then
                erreurs.Add("Tu voulais dire femme ?")
                Txtsex.BackColor = Color.LightPink

            ElseIf (val.StartsWith("ho") Or val.StartsWith("o")) Then
                erreurs.Add("Tu voulais dire homme ?")
                Txtsex.BackColor = Color.LightPink

            Else
                erreurs.Add("Sexe non reconnu")
                Txtsex.BackColor = Color.LightPink
            End If

        End If




        'verification des autres champs 
        If TxtNom.Text.Trim() = "" Then
            erreurs.Add("Nom manquant.")
            TxtNom.BackColor = Color.LightPink
        End If

        If TxtPrenom.Text.Trim() = "" Then
            erreurs.Add("Prénom manquant.")
            TxtPrenom.BackColor = Color.LightPink
        End If

        Dim dateValide As Date
        If Not Date.TryParse(TxtDateNaissance.Text.Trim(), dateValide) Then  'tryparse pour verifier si la date est valide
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

        ' 🔎 Vérification des doublons (CIN, Tel, Email déjà existants)
        If System.IO.File.Exists("abonnes.txt") Then
            Dim lignes = System.IO.File.ReadAllLines("abonnes.txt")
            For Each ligne In lignes
                Dim infos = ligne.Split(";"c)
                If infos.Length = 7 Then
                    Dim cin = infos(3)
                    Dim email = infos(4)
                    Dim tel = infos(5)

                    ' ⚠️ En mode modification, on ignore la ligne actuelle
                    If isModification AndAlso cin = currentCin AndAlso email = currentEmail AndAlso tel = currentTel Then
                        Continue For
                    End If

                    If cin = TxtCin.Text.Trim() Then
                        erreurs.Add("Un abonné avec ce CIN existe déjà.")
                        TxtCin.BackColor = Color.LightPink
                    End If
                    If tel = TxtTel.Text.Trim() Then
                        erreurs.Add("Un abonné avec ce téléphone existe déjà.")
                        TxtTel.BackColor = Color.LightPink
                    End If
                    If email = TxtAdresse.Text.Trim() Then
                        erreurs.Add("Un abonné avec cet email existe déjà.")
                        TxtAdresse.BackColor = Color.LightPink
                    End If
                End If
            Next
        End If

        ' Afficher erreurs si besoin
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
        Txtsex.Clear()
    End Sub

    ' ✅ Bouton Ajouter
    Private Sub BtnAjouter_Click(sender As Object, e As EventArgs) Handles BtnAjouter.Click
        If Not ValiderChamps() Then Exit Sub

        DgvAbonnes.Rows.Add(TxtNom.Text, TxtPrenom.Text, TxtDateNaissance.Text, TxtCin.Text, TxtAdresse.Text, TxtTel.Text, Txtsex.Text)

        Dim ligne = String.Join(";", {TxtNom.Text, TxtPrenom.Text, TxtDateNaissance.Text, TxtCin.Text, TxtAdresse.Text, TxtTel.Text, Txtsex.Text})
        IO.File.AppendAllText("abonnes.txt", ligne & Environment.NewLine)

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

        Dim currentCin = DgvAbonnes.SelectedRows(0).Cells("Cin").Value.ToString()
        Dim currentEmail = DgvAbonnes.SelectedRows(0).Cells("adresse").Value.ToString()
        Dim currentTel = DgvAbonnes.SelectedRows(0).Cells("Tel").Value.ToString()

        If Not ValiderChamps(True, currentCin, currentEmail, currentTel) Then Exit Sub

        Dim index = DgvAbonnes.SelectedRows(0).Index
        DgvAbonnes.Rows(index).SetValues(TxtNom.Text, TxtPrenom.Text, TxtDateNaissance.Text, TxtCin.Text, TxtAdresse.Text, TxtTel.Text, Txtsex.Text)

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
            TxtAdresse.Text = If(row.Cells("adresse").Value, "")
            TxtTel.Text = If(row.Cells("Tel").Value, "")
            Txtsex.Text = If(row.Cells("Sex").Value, "")

        End If
    End Sub
    ' ✅ Bouton Rechercher
    Private Sub BtnRecherche_Click(sender As Object, e As EventArgs) Handles BtnRechercher.Click
        Dim lignes = System.IO.File.ReadAllLines("abonnes.txt")
        Dim resultats As New List(Of String)

        ' 🔎 Si CIN ou Email est saisi → recherche directe
        If TxtCin.Text.Trim() <> "" Or TxtAdresse.Text.Trim() <> "" Then
            For Each ligne In lignes
                Dim infos = ligne.Split(";"c)
                If infos.Length = 7 Then
                    Dim cin = infos(3)
                    Dim email = infos(4)
                    If cin = TxtCin.Text.Trim() Or email = TxtAdresse.Text.Trim() Then 'Trim pour supprimer les espaces avant et après la saisie
                        resultats.Add(ligne)
                    End If
                End If
            Next

            If resultats.Count > 0 Then
                ResultatLabel.Text = " Abonné trouvé : " & resultats(0)
                ResultatLabel.ForeColor = Color.Green
            Else
                ResultatLabel.Text = " Cet abonné n'existe pas. Voulez-vous l'ajouter ?"
                ResultatLabel.ForeColor = Color.Red
            End If

            ' 🔎 Sinon, recherche par Nom ou Prénom
        ElseIf TxtNom.Text.Trim() <> "" Or TxtPrenom.Text.Trim() <> "" Then
            For Each ligne In lignes
                Dim infos = ligne.Split(";"c)
                If infos.Length = 7 Then
                    Dim nom = infos(0)
                    Dim prenom = infos(1)
                    If nom = TxtNom.Text.Trim() Or prenom = TxtPrenom.Text.Trim() Then
                        resultats.Add(ligne)
                    End If
                End If
            Next

            If resultats.Count = 0 Then
                ResultatLabel.Text = " Cet abonné n'existe pas. Voulez-vous l'ajouter ?"
                ResultatLabel.ForeColor = Color.Red
            ElseIf resultats.Count = 1 Then
                '  Un seul trouvé → on l’accepte directement
                Dim infos = resultats(0).Split(";"c)
                If infos.Length = 7 Then
                    ResultatLabel.Text =
                        " Abonné trouvé :" & Environment.NewLine &
                        "Nom : " & infos(0) & Environment.NewLine &
                        "Prénom : " & infos(1) & Environment.NewLine &
                        "Date de naissance : " & infos(2) & Environment.NewLine &
                        "CIN : " & infos(3) & Environment.NewLine &
                        "Email : " & infos(4) & Environment.NewLine &
                        "Téléphone : " & infos(5) & Environment.NewLine &
                        "Sex : " & infos(6)
                    ResultatLabel.ForeColor = Color.Green
                End If
                ResultatLabel.ForeColor = Color.Green
            Else
                '  Plusieurs trouvés → demander CIN ou Email
                ResultatLabel.Text = " Plusieurs abonnés portent ce nom. Veuillez préciser le CIN ou l'Email."
                ResultatLabel.ForeColor = Color.Red
            End If

        Else
            ResultatLabel.Text = "Veuillez entrer au moins un Nom, Prénom, CIN ou Email."
            ResultatLabel.ForeColor = Color.Red
        End If
    End Sub

    '  Bouton Retour
    Private Sub BtnRetour_Click(sender As Object, e As EventArgs) Handles BtnRetour.Click
        Dim menu As New acceuil()
        menu.Show()
        Me.Hide()
    End Sub


End Class
