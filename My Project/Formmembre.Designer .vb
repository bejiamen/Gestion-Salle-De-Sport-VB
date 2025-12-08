<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GestionMembres
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        DataGridView1 = New DataGridView()
        GroupBoxAjout = New GroupBox()
        ComboBoxRole = New ComboBox()
        Label6 = New Label()
        Label2 = New Label()
        TxtNom = New TextBox()
        Label3 = New Label()
        TxtPrenom = New TextBox()
        BtnAjouter = New Button()
        Label4 = New Label()
        Label5 = New Label()
        DateTimePicker1 = New DateTimePicker()
        TxtEmail = New TextBox()
        TxtCIN = New TextBox()
        CheckBoxAjout = New CheckBox()
        Label1 = New Label()
        BtnModifier = New Button()
        BtnSupprimer = New Button()
        BtnRechercher = New Button()
        TxtRechercheNom = New TextBox()
        TxtRecherchePrenom = New TextBox()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBoxAjout.SuspendLayout()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(44, 184)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(1056, 196)
        DataGridView1.TabIndex = 0
        ' 
        ' GroupBoxAjout
        ' 
        GroupBoxAjout.Controls.Add(ComboBoxRole)
        GroupBoxAjout.Controls.Add(Label6)
        GroupBoxAjout.Controls.Add(Label2)
        GroupBoxAjout.Controls.Add(TxtNom)
        GroupBoxAjout.Controls.Add(Label3)
        GroupBoxAjout.Controls.Add(TxtPrenom)
        GroupBoxAjout.Controls.Add(BtnAjouter)
        GroupBoxAjout.Controls.Add(Label4)
        GroupBoxAjout.Controls.Add(Label5)
        GroupBoxAjout.Controls.Add(DateTimePicker1)
        GroupBoxAjout.Controls.Add(TxtEmail)
        GroupBoxAjout.Controls.Add(TxtCIN)
        GroupBoxAjout.Location = New Point(172, 386)
        GroupBoxAjout.Name = "GroupBoxAjout"
        GroupBoxAjout.Size = New Size(733, 234)
        GroupBoxAjout.TabIndex = 1
        GroupBoxAjout.TabStop = False
        GroupBoxAjout.Text = "GroupBox1"
        ' 
        ' ComboBoxRole
        ' 
        ComboBoxRole.FormattingEnabled = True
        ComboBoxRole.Location = New Point(457, 49)
        ComboBoxRole.Name = "ComboBoxRole"
        ComboBoxRole.Size = New Size(121, 23)
        ComboBoxRole.TabIndex = 14
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(36, 118)
        Label6.Name = "Label6"
        Label6.Size = New Size(106, 15)
        Label6.TabIndex = 13
        Label6.Text = "Date de naisssance"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(42, 33)
        Label2.Name = "Label2"
        Label2.Size = New Size(34, 15)
        Label2.TabIndex = 8
        Label2.Text = "Nom"
        ' 
        ' TxtNom
        ' 
        TxtNom.Location = New Point(148, 25)
        TxtNom.Name = "TxtNom"
        TxtNom.Size = New Size(120, 23)
        TxtNom.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(42, 72)
        Label3.Name = "Label3"
        Label3.Size = New Size(49, 15)
        Label3.TabIndex = 9
        Label3.Text = "Prenom"
        ' 
        ' TxtPrenom
        ' 
        TxtPrenom.Location = New Point(148, 72)
        TxtPrenom.Name = "TxtPrenom"
        TxtPrenom.Size = New Size(120, 23)
        TxtPrenom.TabIndex = 5
        ' 
        ' BtnAjouter
        ' 
        BtnAjouter.Location = New Point(617, 142)
        BtnAjouter.Name = "BtnAjouter"
        BtnAjouter.Size = New Size(75, 23)
        BtnAjouter.TabIndex = 13
        BtnAjouter.Text = "Ajouter"
        BtnAjouter.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(49, 150)
        Label4.Name = "Label4"
        Label4.Size = New Size(27, 15)
        Label4.TabIndex = 10
        Label4.Text = "CIN"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(49, 201)
        Label5.Name = "Label5"
        Label5.Size = New Size(36, 15)
        Label5.TabIndex = 11
        Label5.Text = "Email"
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(148, 112)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(278, 23)
        DateTimePicker1.TabIndex = 12
        DateTimePicker1.Value = New Date(2025, 12, 7, 0, 0, 0, 0)
        ' 
        ' TxtEmail
        ' 
        TxtEmail.Location = New Point(148, 193)
        TxtEmail.Name = "TxtEmail"
        TxtEmail.Size = New Size(278, 23)
        TxtEmail.TabIndex = 7
        ' 
        ' TxtCIN
        ' 
        TxtCIN.Location = New Point(148, 147)
        TxtCIN.Name = "TxtCIN"
        TxtCIN.Size = New Size(278, 23)
        TxtCIN.TabIndex = 6
        ' 
        ' CheckBoxAjout
        ' 
        CheckBoxAjout.AutoSize = True
        CheckBoxAjout.Location = New Point(85, 132)
        CheckBoxAjout.Name = "CheckBoxAjout"
        CheckBoxAjout.Size = New Size(55, 19)
        CheckBoxAjout.TabIndex = 2
        CheckBoxAjout.Text = "Ajout"
        CheckBoxAjout.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.Location = New Point(489, 23)
        Label1.Name = "Label1"
        Label1.Size = New Size(146, 36)
        Label1.TabIndex = 3
        Label1.Text = "Gestion des personnels"
        ' 
        ' BtnModifier
        ' 
        BtnModifier.Location = New Point(824, 61)
        BtnModifier.Name = "BtnModifier"
        BtnModifier.Size = New Size(138, 34)
        BtnModifier.TabIndex = 14
        BtnModifier.Text = "Mettre a jour"
        BtnModifier.UseVisualStyleBackColor = True
        ' 
        ' BtnSupprimer
        ' 
        BtnSupprimer.Location = New Point(824, 128)
        BtnSupprimer.Name = "BtnSupprimer"
        BtnSupprimer.Size = New Size(138, 36)
        BtnSupprimer.TabIndex = 15
        BtnSupprimer.Text = "Supprimer"
        BtnSupprimer.UseVisualStyleBackColor = True
        ' 
        ' BtnRechercher
        ' 
        BtnRechercher.Location = New Point(591, 115)
        BtnRechercher.Name = "BtnRechercher"
        BtnRechercher.Size = New Size(135, 48)
        BtnRechercher.TabIndex = 16
        BtnRechercher.Text = "Consulter"
        BtnRechercher.UseVisualStyleBackColor = True
        ' 
        ' TxtRechercheNom
        ' 
        TxtRechercheNom.Location = New Point(447, 104)
        TxtRechercheNom.Name = "TxtRechercheNom"
        TxtRechercheNom.Size = New Size(100, 23)
        TxtRechercheNom.TabIndex = 17
        ' 
        ' TxtRecherchePrenom
        ' 
        TxtRecherchePrenom.Location = New Point(447, 155)
        TxtRecherchePrenom.Name = "TxtRecherchePrenom"
        TxtRecherchePrenom.Size = New Size(100, 23)
        TxtRecherchePrenom.TabIndex = 18
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(351, 107)
        Label7.Name = "Label7"
        Label7.Size = New Size(34, 15)
        Label7.TabIndex = 19
        Label7.Text = "Nom"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(351, 163)
        Label8.Name = "Label8"
        Label8.Size = New Size(49, 15)
        Label8.TabIndex = 20
        Label8.Text = "Prenom"
        ' 
        ' Label9
        ' 
        Label9.Location = New Point(172, 132)
        Label9.Name = "Label9"
        Label9.Size = New Size(118, 23)
        Label9.TabIndex = 21
        Label9.Text = "Rechercher par :"
        ' 
        ' Label10
        ' 
        Label10.Location = New Point(489, 130)
        Label10.Name = "Label10"
        Label10.Size = New Size(51, 21)
        Label10.TabIndex = 22
        Label10.Text = "ET"
        ' 
        ' GestionMembres
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1138, 632)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(TxtRecherchePrenom)
        Controls.Add(TxtRechercheNom)
        Controls.Add(BtnRechercher)
        Controls.Add(BtnSupprimer)
        Controls.Add(BtnModifier)
        Controls.Add(Label1)
        Controls.Add(CheckBoxAjout)
        Controls.Add(GroupBoxAjout)
        Controls.Add(DataGridView1)
        Name = "GestionMembres"
        Text = "Form2"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        GroupBoxAjout.ResumeLayout(False)
        GroupBoxAjout.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents GroupBoxAjout As GroupBox
    Friend WithEvents CheckBoxAjout As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtNom As TextBox
    Friend WithEvents TxtPrenom As TextBox
    Friend WithEvents TxtCIN As TextBox
    Friend WithEvents TxtEmail As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents BtnAjouter As Button
    Friend WithEvents BtnModifier As Button
    Friend WithEvents BtnSupprimer As Button
    Friend WithEvents BtnRechercher As Button
    Friend WithEvents TxtRechercheNom As TextBox
    Friend WithEvents TxtRecherchePrenom As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents ComboBoxRole As ComboBox
End Class
