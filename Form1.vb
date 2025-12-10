
Public Class acceuil

    ' BtnAbonnes → Gestion des Abonnés
    Private Sub BtnAbonnes_Click(sender As Object, e As EventArgs) Handles BtnAbonnes.Click
        Dim f As New FormAbonnés()
        f.Show()
        Me.Hide()
    End Sub

    ' BtnPersonnel → Gestion du Personnel
    Private Sub BtnPersonnel_Click(sender As Object, e As EventArgs) Handles BtnPersonnel.Click
        Dim f As New GestionMembres()
        f.Show()
        Me.Hide()
    End Sub

    ' BtnActivites → Activités Sportives
    Private Sub BtnActivites_Click(sender As Object, e As EventArgs) Handles BtnActivites.Click
        Dim f As New Form_activité_sportif()
        f.Show()
        Me.Hide()
    End Sub

    ' BtnPlannings → Gestion des Plannings
    Private Sub BtnPlannings_Click(sender As Object, e As EventArgs) Handles BtnPlannings.Click
        'Dim f As New Form5()
        'f.Show()
        'Me.Hide()
    End Sub

    ' BtnPaiements → Abonnements & Paiements
    Private Sub BtnPaiements_Click(sender As Object, e As EventArgs) Handles BtnPaiements.Click
        Dim f As New Formpaiement()
        f.Show()
        Me.Hide()
    End Sub

    ' BtnQuitter → Quitter l'application proprement
    Private Sub BtnQuitter_Click(sender As Object, e As EventArgs) Handles BtnQuitter.Click
        Application.Exit()
    End Sub

    Private Sub acceuil_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
