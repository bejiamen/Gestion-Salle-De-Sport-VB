<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormAbonnés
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormAbonnés))
        BtnModifier = New Button()
        BtnAjouter = New Button()
        BtnSupprimer = New Button()
        TxtNom = New TextBox()
        TxtPrenom = New TextBox()
        TxtDateNaissance = New TextBox()
        TxtCin = New TextBox()
        TxtAdresse = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        TxtTel = New TextBox()
        BtnRechercher = New Button()
        ResultatLabel = New Label()
        DgvAbonnes = New DataGridView()
        Txtsex = New TextBox()
        Label7 = New Label()
        BtnRetour = New Button()
        CType(DgvAbonnes, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' BtnModifier
        ' 
        BtnModifier.BackColor = Color.SeaShell
        BtnModifier.Location = New Point(1117, 68)
        BtnModifier.Name = "BtnModifier"
        BtnModifier.Size = New Size(150, 50)
        BtnModifier.TabIndex = 0
        BtnModifier.Text = "Modifier"
        BtnModifier.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnModifier.UseVisualStyleBackColor = False
        ' 
        ' BtnAjouter
        ' 
        BtnAjouter.BackColor = Color.SeaShell
        BtnAjouter.Location = New Point(936, 68)
        BtnAjouter.Name = "BtnAjouter"
        BtnAjouter.Size = New Size(150, 50)
        BtnAjouter.TabIndex = 1
        BtnAjouter.Text = "Ajouter"
        BtnAjouter.UseVisualStyleBackColor = False
        ' 
        ' BtnSupprimer
        ' 
        BtnSupprimer.BackColor = Color.SeaShell
        BtnSupprimer.Location = New Point(561, 68)
        BtnSupprimer.Name = "BtnSupprimer"
        BtnSupprimer.Size = New Size(150, 50)
        BtnSupprimer.TabIndex = 2
        BtnSupprimer.Text = "Supprimer"
        BtnSupprimer.UseVisualStyleBackColor = False
        ' 
        ' TxtNom
        ' 
        TxtNom.BackColor = Color.SeaShell
        TxtNom.Location = New Point(151, 68)
        TxtNom.Name = "TxtNom"
        TxtNom.Size = New Size(243, 23)
        TxtNom.TabIndex = 3
        ' 
        ' TxtPrenom
        ' 
        TxtPrenom.BackColor = Color.SeaShell
        TxtPrenom.Location = New Point(151, 113)
        TxtPrenom.Name = "TxtPrenom"
        TxtPrenom.Size = New Size(243, 23)
        TxtPrenom.TabIndex = 4
        ' 
        ' TxtDateNaissance
        ' 
        TxtDateNaissance.BackColor = Color.SeaShell
        TxtDateNaissance.Location = New Point(151, 151)
        TxtDateNaissance.Name = "TxtDateNaissance"
        TxtDateNaissance.Size = New Size(243, 23)
        TxtDateNaissance.TabIndex = 5
        ' 
        ' TxtCin
        ' 
        TxtCin.BackColor = Color.SeaShell
        TxtCin.Location = New Point(151, 195)
        TxtCin.Name = "TxtCin"
        TxtCin.Size = New Size(243, 23)
        TxtCin.TabIndex = 6
        ' 
        ' TxtAdresse
        ' 
        TxtAdresse.BackColor = Color.SeaShell
        TxtAdresse.Location = New Point(151, 233)
        TxtAdresse.Name = "TxtAdresse"
        TxtAdresse.Size = New Size(243, 23)
        TxtAdresse.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.SeaShell
        Label1.Location = New Point(45, 68)
        Label1.Name = "Label1"
        Label1.Size = New Size(100, 23)
        Label1.TabIndex = 8
        Label1.Text = "Nom :"
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.SeaShell
        Label2.Location = New Point(45, 113)
        Label2.Name = "Label2"
        Label2.Size = New Size(100, 23)
        Label2.TabIndex = 9
        Label2.Text = "Prénom : "
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.SeaShell
        Label3.Location = New Point(45, 151)
        Label3.Name = "Label3"
        Label3.Size = New Size(100, 23)
        Label3.TabIndex = 10
        Label3.Text = "Date Naiss :"
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.SeaShell
        Label4.Location = New Point(45, 195)
        Label4.Name = "Label4"
        Label4.Size = New Size(100, 23)
        Label4.TabIndex = 11
        Label4.Text = "CIN : "
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.SeaShell
        Label5.Location = New Point(45, 233)
        Label5.Name = "Label5"
        Label5.Size = New Size(100, 23)
        Label5.TabIndex = 12
        Label5.Text = "Adresse : "
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.SeaShell
        Label6.Location = New Point(45, 277)
        Label6.Name = "Label6"
        Label6.Size = New Size(100, 23)
        Label6.TabIndex = 13
        Label6.Text = "Téléphone :"
        ' 
        ' TxtTel
        ' 
        TxtTel.BackColor = Color.SeaShell
        TxtTel.Location = New Point(151, 277)
        TxtTel.Name = "TxtTel"
        TxtTel.Size = New Size(243, 23)
        TxtTel.TabIndex = 14
        ' 
        ' BtnRechercher
        ' 
        BtnRechercher.BackColor = Color.SeaShell
        BtnRechercher.Location = New Point(751, 68)
        BtnRechercher.Name = "BtnRechercher"
        BtnRechercher.Size = New Size(150, 50)
        BtnRechercher.TabIndex = 16
        BtnRechercher.Text = "Recherche"
        BtnRechercher.UseVisualStyleBackColor = False
        ' 
        ' ResultatLabel
        ' 
        ResultatLabel.BackColor = Color.Transparent
        ResultatLabel.BorderStyle = BorderStyle.Fixed3D
        ResultatLabel.Location = New Point(12, 434)
        ResultatLabel.Name = "ResultatLabel"
        ResultatLabel.Size = New Size(405, 130)
        ResultatLabel.TabIndex = 17
        ' 
        ' DgvAbonnes
        ' 
        DgvAbonnes.BackgroundColor = Color.SeaShell
        DgvAbonnes.ClipboardCopyMode = DataGridViewClipboardCopyMode.Disable
        DgvAbonnes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvAbonnes.Location = New Point(561, 167)
        DgvAbonnes.Name = "DgvAbonnes"
        DgvAbonnes.ReadOnly = True
        DgvAbonnes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvAbonnes.Size = New Size(752, 258)
        DgvAbonnes.TabIndex = 18
        ' 
        ' Txtsex
        ' 
        Txtsex.BackColor = Color.SeaShell
        Txtsex.Location = New Point(151, 320)
        Txtsex.Name = "Txtsex"
        Txtsex.Size = New Size(243, 23)
        Txtsex.TabIndex = 19
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.SeaShell
        Label7.Location = New Point(45, 320)
        Label7.Name = "Label7"
        Label7.Size = New Size(100, 23)
        Label7.TabIndex = 20
        Label7.Text = "Sex :"
        ' 
        ' BtnRetour
        ' 
        BtnRetour.Image = CType(resources.GetObject("BtnRetour.Image"), Image)
        BtnRetour.Location = New Point(1645, 785)
        BtnRetour.Name = "BtnRetour"
        BtnRetour.Size = New Size(125, 53)
        BtnRetour.TabIndex = 21
        BtnRetour.Text = "Button1"
        BtnRetour.UseVisualStyleBackColor = True
        ' 
        ' FormAbonnés
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.backabonne
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1782, 908)
        Controls.Add(BtnRetour)
        Controls.Add(Label7)
        Controls.Add(Txtsex)
        Controls.Add(DgvAbonnes)
        Controls.Add(ResultatLabel)
        Controls.Add(BtnRechercher)
        Controls.Add(TxtTel)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(TxtAdresse)
        Controls.Add(TxtCin)
        Controls.Add(TxtDateNaissance)
        Controls.Add(TxtPrenom)
        Controls.Add(TxtNom)
        Controls.Add(BtnSupprimer)
        Controls.Add(BtnAjouter)
        Controls.Add(BtnModifier)
        Name = "FormAbonnés"
        Text = "FormAbonnés"
        CType(DgvAbonnes, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents BtnModifier As Button
    Friend WithEvents BtnAjouter As Button
    Friend WithEvents BtnSupprimer As Button
    Friend WithEvents TxtNom As TextBox
    Friend WithEvents TxtPrenom As TextBox
    Friend WithEvents TxtDateNaissance As TextBox
    Friend WithEvents TxtCin As TextBox
    Friend WithEvents TxtAdresse As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents TxtTel As TextBox
    Friend WithEvents BtnRechercher As Button
    Friend WithEvents ResultatLabel As Label
    Friend WithEvents DgvAbonnes As DataGridView
    Friend WithEvents Txtsex As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents BtnRetour As Button
End Class
