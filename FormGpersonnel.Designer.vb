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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(GestionMembres))
        Label1 = New Label()
        CheckBoxAjout = New CheckBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        TxtRechercheNom = New TextBox()
        TxtRecherchePrenom = New TextBox()
        Label5 = New Label()
        BtnModifier = New Button()
        BtnSupprimer = New Button()
        BtnRechercher = New Button()
        DataGridView1 = New DataGridView()
        GroupBoxAjout = New GroupBox()
        BtnAjouter = New Button()
        ComboBoxRole = New ComboBox()
        DateTimePicker1 = New DateTimePicker()
        Label10 = New Label()
        TxtEmail = New TextBox()
        Label9 = New Label()
        TxtCIN = New TextBox()
        Label8 = New Label()
        TxtPrenom = New TextBox()
        Label7 = New Label()
        TxtNom = New TextBox()
        Label6 = New Label()
        BtnRetour = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBoxAjout.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Location = New Point(491, 21)
        Label1.Name = "Label1"
        Label1.Size = New Size(756, 32)
        Label1.TabIndex = 0
        Label1.Text = "GESTION DES PERSONNELS"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' CheckBoxAjout
        ' 
        CheckBoxAjout.BackColor = Color.Transparent
        CheckBoxAjout.ForeColor = SystemColors.Control
        CheckBoxAjout.Location = New Point(306, 541)
        CheckBoxAjout.Name = "CheckBoxAjout"
        CheckBoxAjout.Size = New Size(134, 50)
        CheckBoxAjout.TabIndex = 1
        CheckBoxAjout.Text = "Ajout"
        CheckBoxAjout.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Transparent
        Label2.Location = New Point(287, 136)
        Label2.Name = "Label2"
        Label2.Size = New Size(110, 24)
        Label2.TabIndex = 2
        Label2.Text = "RECHERCHER PAR :"
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Transparent
        Label3.Location = New Point(449, 165)
        Label3.Name = "Label3"
        Label3.Size = New Size(90, 13)
        Label3.TabIndex = 3
        Label3.Text = "PRENOM"
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Transparent
        Label4.Location = New Point(449, 100)
        Label4.Name = "Label4"
        Label4.Size = New Size(90, 17)
        Label4.TabIndex = 4
        Label4.Text = "NOM"
        ' 
        ' TxtRechercheNom
        ' 
        TxtRechercheNom.BackColor = Color.SeaShell
        TxtRechercheNom.Location = New Point(519, 100)
        TxtRechercheNom.Name = "TxtRechercheNom"
        TxtRechercheNom.Size = New Size(100, 23)
        TxtRechercheNom.TabIndex = 5
        ' 
        ' TxtRecherchePrenom
        ' 
        TxtRecherchePrenom.BackColor = Color.SeaShell
        TxtRecherchePrenom.Location = New Point(519, 162)
        TxtRecherchePrenom.Name = "TxtRecherchePrenom"
        TxtRecherchePrenom.Size = New Size(100, 23)
        TxtRecherchePrenom.TabIndex = 6
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.Transparent
        Label5.Location = New Point(449, 135)
        Label5.Name = "Label5"
        Label5.Size = New Size(26, 13)
        Label5.TabIndex = 7
        Label5.Text = "ET"
        ' 
        ' BtnModifier
        ' 
        BtnModifier.BackColor = Color.SeaShell
        BtnModifier.Location = New Point(975, 88)
        BtnModifier.Name = "BtnModifier"
        BtnModifier.Size = New Size(133, 39)
        BtnModifier.TabIndex = 8
        BtnModifier.Text = "Mettre a jour "
        BtnModifier.UseVisualStyleBackColor = False
        ' 
        ' BtnSupprimer
        ' 
        BtnSupprimer.BackColor = Color.SeaShell
        BtnSupprimer.Location = New Point(975, 151)
        BtnSupprimer.Name = "BtnSupprimer"
        BtnSupprimer.Size = New Size(133, 42)
        BtnSupprimer.TabIndex = 9
        BtnSupprimer.Text = "Supprimer"
        BtnSupprimer.UseVisualStyleBackColor = False
        ' 
        ' BtnRechercher
        ' 
        BtnRechercher.BackColor = Color.SeaShell
        BtnRechercher.Location = New Point(733, 121)
        BtnRechercher.Name = "BtnRechercher"
        BtnRechercher.Size = New Size(133, 39)
        BtnRechercher.TabIndex = 10
        BtnRechercher.Text = "Consulter"
        BtnRechercher.UseVisualStyleBackColor = False
        ' 
        ' DataGridView1
        ' 
        DataGridView1.BackgroundColor = Color.SeaShell
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(491, 207)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(643, 208)
        DataGridView1.TabIndex = 11
        ' 
        ' GroupBoxAjout
        ' 
        GroupBoxAjout.BackColor = Color.Transparent
        GroupBoxAjout.Controls.Add(BtnAjouter)
        GroupBoxAjout.Controls.Add(ComboBoxRole)
        GroupBoxAjout.Controls.Add(DateTimePicker1)
        GroupBoxAjout.Controls.Add(Label10)
        GroupBoxAjout.Controls.Add(TxtEmail)
        GroupBoxAjout.Controls.Add(Label9)
        GroupBoxAjout.Controls.Add(TxtCIN)
        GroupBoxAjout.Controls.Add(Label8)
        GroupBoxAjout.Controls.Add(TxtPrenom)
        GroupBoxAjout.Controls.Add(Label7)
        GroupBoxAjout.Controls.Add(TxtNom)
        GroupBoxAjout.Controls.Add(Label6)
        GroupBoxAjout.ForeColor = Color.SeaShell
        GroupBoxAjout.Location = New Point(638, 465)
        GroupBoxAjout.Name = "GroupBoxAjout"
        GroupBoxAjout.Size = New Size(637, 206)
        GroupBoxAjout.TabIndex = 12
        GroupBoxAjout.TabStop = False
        GroupBoxAjout.Text = "Ajouter un nouveau membre"
        ' 
        ' BtnAjouter
        ' 
        BtnAjouter.BackColor = Color.Transparent
        BtnAjouter.ForeColor = Color.Black
        BtnAjouter.Location = New Point(463, 155)
        BtnAjouter.Name = "BtnAjouter"
        BtnAjouter.Size = New Size(115, 39)
        BtnAjouter.TabIndex = 13
        BtnAjouter.Text = "Ajouter"
        BtnAjouter.UseVisualStyleBackColor = False
        ' 
        ' ComboBoxRole
        ' 
        ComboBoxRole.BackColor = Color.SeaShell
        ComboBoxRole.FormattingEnabled = True
        ComboBoxRole.Location = New Point(457, 104)
        ComboBoxRole.Name = "ComboBoxRole"
        ComboBoxRole.Size = New Size(121, 23)
        ComboBoxRole.TabIndex = 16
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.CalendarTitleBackColor = Color.SeaShell
        DateTimePicker1.Location = New Point(425, 42)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(200, 23)
        DateTimePicker1.TabIndex = 15
        DateTimePicker1.Value = New Date(2025, 12, 9, 0, 0, 0, 0)
        ' 
        ' Label10
        ' 
        Label10.Location = New Point(457, 19)
        Label10.Name = "Label10"
        Label10.Size = New Size(121, 20)
        Label10.TabIndex = 14
        Label10.Text = "DATE NAISSANCE  :"
        ' 
        ' TxtEmail
        ' 
        TxtEmail.BackColor = Color.SeaShell
        TxtEmail.Location = New Point(130, 171)
        TxtEmail.Name = "TxtEmail"
        TxtEmail.Size = New Size(192, 23)
        TxtEmail.TabIndex = 13
        ' 
        ' Label9
        ' 
        Label9.Location = New Point(21, 174)
        Label9.Name = "Label9"
        Label9.Size = New Size(90, 24)
        Label9.TabIndex = 12
        Label9.Text = "EMAIL"
        ' 
        ' TxtCIN
        ' 
        TxtCIN.BackColor = Color.SeaShell
        TxtCIN.Location = New Point(130, 128)
        TxtCIN.Name = "TxtCIN"
        TxtCIN.Size = New Size(192, 23)
        TxtCIN.TabIndex = 11
        ' 
        ' Label8
        ' 
        Label8.Location = New Point(22, 127)
        Label8.Name = "Label8"
        Label8.Size = New Size(90, 24)
        Label8.TabIndex = 10
        Label8.Text = "CIN"
        ' 
        ' TxtPrenom
        ' 
        TxtPrenom.BackColor = Color.SeaShell
        TxtPrenom.Location = New Point(130, 73)
        TxtPrenom.Name = "TxtPrenom"
        TxtPrenom.Size = New Size(192, 23)
        TxtPrenom.TabIndex = 9
        ' 
        ' Label7
        ' 
        Label7.Location = New Point(21, 76)
        Label7.Name = "Label7"
        Label7.Size = New Size(90, 24)
        Label7.TabIndex = 8
        Label7.Text = "PRENOM"
        ' 
        ' TxtNom
        ' 
        TxtNom.BackColor = Color.SeaShell
        TxtNom.Location = New Point(130, 35)
        TxtNom.Name = "TxtNom"
        TxtNom.Size = New Size(192, 23)
        TxtNom.TabIndex = 7
        ' 
        ' Label6
        ' 
        Label6.Location = New Point(21, 34)
        Label6.Name = "Label6"
        Label6.Size = New Size(90, 24)
        Label6.TabIndex = 6
        Label6.Text = "NOM"
        ' 
        ' BtnRetour
        ' 
        BtnRetour.Image = CType(resources.GetObject("BtnRetour.Image"), Image)
        BtnRetour.Location = New Point(1695, 818)
        BtnRetour.Name = "BtnRetour"
        BtnRetour.Size = New Size(126, 46)
        BtnRetour.TabIndex = 20
        BtnRetour.Text = "Button1"
        BtnRetour.UseVisualStyleBackColor = True
        ' 
        ' GestionMembres
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.backpersonnel
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1802, 934)
        Controls.Add(BtnRetour)
        Controls.Add(GroupBoxAjout)
        Controls.Add(DataGridView1)
        Controls.Add(BtnRechercher)
        Controls.Add(BtnSupprimer)
        Controls.Add(BtnModifier)
        Controls.Add(Label5)
        Controls.Add(TxtRecherchePrenom)
        Controls.Add(TxtRechercheNom)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(CheckBoxAjout)
        Controls.Add(Label1)
        DoubleBuffered = True
        Name = "GestionMembres"
        Text = "FormGpersonnel"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        GroupBoxAjout.ResumeLayout(False)
        GroupBoxAjout.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents CheckBoxAjout As CheckBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtRechercheNom As TextBox
    Friend WithEvents TxtRecherchePrenom As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents BtnModifier As Button
    Friend WithEvents BtnSupprimer As Button
    Friend WithEvents BtnRechercher As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents GroupBoxAjout As GroupBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Label10 As Label
    Friend WithEvents TxtEmail As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents TxtCIN As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents TxtPrenom As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents TxtNom As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents BtnAjouter As Button
    Friend WithEvents ComboBoxRole As ComboBox
    Friend WithEvents BtnRetour As Button
End Class
