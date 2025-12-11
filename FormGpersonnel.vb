
Imports System.IO
Imports System.Text.RegularExpressions

Public Class GestionMembres

    ' Classe représentant un membre
    Public Class Membre
        Public Property Nom As String
        Public Property Prenom As String
        Public Property DateNaissance As Date
        Public Property CIN As String
        Public Property Email As String
        Public Property Role As String
    End Class

    Dim membres As New List(Of Membre)
    Dim cheminFichier As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "personnel.txt")



    ' Chargement initial
    Private Sub GestionMembres_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not System.IO.File.Exists("personnel.txt") Then
            System.IO.File.Create("personnel.txt").Close()
        End If
        ' Charger les rôles dans ComboBox
        ComboBoxRole.Items.AddRange(New String() {"Manager", "Coach", "Nutritionniste", "Réceptionniste", "Technicien"})

        GroupBoxAjout.Visible = False
        ' Charger les données depuis le fichier
        ChargerFichier()
        RafraichirListe()
    End Sub

    ' Ajouter un membre
    Private Sub BtnAjouter_Click(sender As Object, e As EventArgs) Handles BtnAjouter.Click
        If Not ChampsValides() Then Exit Sub

        Dim nouveau As New Membre With {
            .Nom = TxtNom.Text,
            .Prenom = TxtPrenom.Text,
            .DateNaissance = DateTimePicker1.Value,
            .CIN = TxtCIN.Text,
            .Email = TxtEmail.Text,
            .Role = ComboBoxRole.SelectedItem.ToString()
        }

        membres.Add(nouveau)
        SauvegarderFichier()
        RafraichirListe()
        EffacerChamps()
    End Sub
    ' Modifier un membre
    Private Sub BtnModifier_Click(sender As Object, e As EventArgs) Handles BtnModifier.Click
        If DataGridView1.CurrentRow IsNot Nothing Then
            Dim index = DataGridView1.CurrentRow.Index
            If Not ChampsValides(True, index) Then Exit Sub

            membres(index).Nom = TxtNom.Text
            membres(index).Prenom = TxtPrenom.Text
            membres(index).DateNaissance = DateTimePicker1.Value
            membres(index).CIN = TxtCIN.Text
            membres(index).Email = TxtEmail.Text
            membres(index).Role = ComboBoxRole.SelectedItem.ToString

            SauvegarderFichier
            RafraichirListe
        End If
    End Sub

    ' Supprimer un membre
    Private Sub BtnSupprimer_Click(sender As Object, e As EventArgs) Handles BtnSupprimer.Click
        If DataGridView1.CurrentRow IsNot Nothing Then
            Dim index As Integer = DataGridView1.CurrentRow.Index
            membres.RemoveAt(index)
            SauvegarderFichier()
            RafraichirListe()
            EffacerChamps()
        End If
    End Sub

    ' Recherche par Nom et Prénom
    Private Sub BtnRechercher_Click(sender As Object, e As EventArgs) Handles BtnRechercher.Click
        Dim nomRecherche As String = TxtRechercheNom.Text.Trim()
        Dim prenomRecherche As String = TxtRecherchePrenom.Text.Trim()
        Dim trouve As Boolean = False

        For i = 0 To membres.Count - 1
            If membres(i).Nom.Equals(nomRecherche, StringComparison.OrdinalIgnoreCase) _
               AndAlso membres(i).Prenom.Equals(prenomRecherche, StringComparison.OrdinalIgnoreCase) Then

                DataGridView1.ClearSelection()
                DataGridView1.Rows(i).Selected = True
                DataGridView1.CurrentCell = DataGridView1.Rows(i).Cells(0)

                TxtNom.Text = membres(i).Nom
                TxtPrenom.Text = membres(i).Prenom
                DateTimePicker1.Value = membres(i).DateNaissance
                TxtCIN.Text = membres(i).CIN
                TxtEmail.Text = membres(i).Email
                ComboBoxRole.SelectedItem = membres(i).Role

                trouve = True
                Exit For
            End If
        Next

        If Not trouve Then
            MsgBox("Aucun membre trouvé avec ce Nom et Prénom", vbInformation, "Recherche")
        End If
    End Sub

    ' Vérification des champs
    Private Function ChampsValides(Optional isUpdate As Boolean = False, Optional indexUpdate As Integer = -1) As Boolean
        If TxtNom.Text = "" Or TxtPrenom.Text = "" Or TxtCIN.Text = "" Or TxtEmail.Text = "" Or ComboBoxRole.SelectedIndex = -1 Then
            MsgBox("Tous les champs doivent être remplis", vbCritical, "Erreur")
            Return False
        End If

        If Not Regex.IsMatch(TxtCIN.Text, "^[0-9]{8}$") Then
            MsgBox("Le CIN doit contenir exactement 8 chiffres", vbCritical, "Erreur")
            Return False
        End If

        For i = 0 To membres.Count - 1
            If membres(i).CIN = TxtCIN.Text AndAlso (Not isUpdate OrElse i <> indexUpdate) Then
                MsgBox("Ce CIN existe déjà", vbCritical, "Erreur")
                Return False
            End If
        Next

        If Not TxtEmail.Text.Contains("@") Then
            MsgBox("Email invalide", vbCritical, "Erreur")
            Return False
        End If

        Return True
    End Function

    ' Sauvegarde dans fichier
    Private Sub SauvegarderFichier()

        Using sw As New StreamWriter(cheminFichier, False)
            For Each m In membres
                sw.WriteLine($"{m.Nom};{m.Prenom};{m.DateNaissance.ToShortDateString()};{m.CIN};{m.Email};{m.Role}")
            Next
        End Using
    End Sub

    ' Chargement depuis fichier
    Private Sub ChargerFichier()
        If File.Exists(cheminFichier) Then
            membres.Clear()
            Using sr As New StreamReader(cheminFichier)
                While sr.Peek <> -1
                    Dim ligne As String = sr.ReadLine()
                    Dim t() As String = ligne.Split(";"c)
                    If t.Length = 6 Then
                        Dim m As New Membre With {
                            .Nom = t(0),
                            .Prenom = t(1),
                            .DateNaissance = Date.Parse(t(2)),
                            .CIN = t(3),
                            .Email = t(4),
                            .Role = t(5)
                        }
                        membres.Add(m)
                    End If
                End While
            End Using
        End If
    End Sub

    ' Rafraîchir affichage
    Private Sub RafraichirListe()
        DataGridView1.DataSource = Nothing
        DataGridView1.DataSource = membres
    End Sub

    ' Effacer champs
    Private Sub EffacerChamps()
        TxtNom.Clear()
        TxtPrenom.Clear()
        TxtCIN.Clear()
        TxtEmail.Clear()
        ComboBoxRole.SelectedIndex = -1
        DateTimePicker1.Value = DateTime.Now
    End Sub

    Private Sub CheckBoxAjout_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxAjout.CheckedChanged
        GroupBoxAjout.Visible = CheckBoxAjout.Checked
    End Sub

    ' ✅ Bouton Retour
    Private Sub BtnRetour_Click(sender As Object, e As EventArgs) Handles BtnRetour.Click
        Dim menu As New acceuil()
        menu.Show()
        Me.Hide()
    End Sub

    Private Sub GroupBoxAjout_Enter(sender As Object, e As EventArgs) Handles GroupBoxAjout.Enter

    End Sub
End Class
