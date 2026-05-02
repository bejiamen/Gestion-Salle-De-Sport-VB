Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Formpaiement
    Private Sub btnValider_Click(sender As Object, e As EventArgs) Handles btnValider.Click
        Dim cin As String = txtCIN.Text.Trim()
        If cin = "" Then
            MessageBox.Show("Veuillez entrer le CIN.")
            Return
        End If

        ' Vérification du CIN dans abonnes.txt
        Dim abonnesPath As String = "abonnes.txt"
        If Not File.Exists(abonnesPath) Then
            MessageBox.Show("Le fichier des abonnés n'existe pas.")
            Return
        End If

        Dim existe As Boolean = False
        For Each ligne In File.ReadAllLines(abonnesPath)
            Dim champs() As String = ligne.Split(";"c)
            If champs.Length >= 4 Then
                Dim cinFichier As String = champs(3).Trim()
                If cinFichier = cin Then
                    existe = True
                    Exit For
                End If
            End If
        Next

        If Not existe Then
            MessageBox.Show("CIN introuvable dans la liste des abonnés.")
            Return
        End If

        ' Activités choisies
        Dim activites As New List(Of String)
        If chkDanse.Checked Then activites.Add("Danse")
        If chkMusculation.Checked Then activites.Add("Musculation")
        If chkCardio.Checked Then activites.Add("Cardio")

        Dim nbActivites As Integer = activites.Count
        Dim total As Integer = 0
        Dim duree As String = ""
        Dim dateDebut As Date = Date.Today
        Dim dateFin As Date

        ' Calcul du tarif et des dates
        If rdbMensuel.Checked Then
            duree = "Mensuel"
            Select Case nbActivites
                Case 1
                    If chkDanse.Checked Then total = 60
                    If chkMusculation.Checked Or chkCardio.Checked Then total = 90
                Case 2
                    total = 150
                Case 3
                    total = 180
            End Select
            dateFin = dateDebut.AddMonths(1)
        ElseIf rdb3Mois.Checked Then
            duree = "3 Mois"
            total = 500
            dateFin = dateDebut.AddMonths(3)
        ElseIf rdb6Mois.Checked Then
            duree = "6 Mois"
            total = 850
            dateFin = dateDebut.AddMonths(6)
        ElseIf rdbAn.Checked Then
            duree = "1 An"
            total = 1300
            dateFin = dateDebut.AddYears(1)
        Else
            MessageBox.Show("Veuillez sélectionner une durée.")
            Return
        End If

        ' Affichage des résultats
        lblTotal.Text = "" & total & " DT"
        lblDateDebut.Text = "" & dateDebut.ToShortDateString()
        lblDateFin.Text = "" & dateFin.ToShortDateString()

        ' Enregistrement dans abonnements.txt
        Dim ligneAbonnement As String = $"{DateTime.Now:dd/MM/yyyy} - CIN:{cin} - {String.Join(", ", activites)} - {duree} - {total} DT - Début:{dateDebut:dd/MM/yyyy} - Fin:{dateFin:dd/MM/yyyy}"
        File.AppendAllText("abonnements.txt", ligneAbonnement & Environment.NewLine)

        MessageBox.Show("Abonnement enregistré avec succès.")
    End Sub

    ' ✅ Bouton Retour
    Private Sub BtnRetour_Click(sender As Object, e As EventArgs) Handles BtnRetour.Click
        Dim menu As New acceuil()
        menu.Show()
        Me.Hide()
    End Sub

    Private Sub Formpaiement_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
