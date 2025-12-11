<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class acceuil
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(acceuil))
        FolderBrowserDialog1 = New FolderBrowserDialog()
        Label1 = New Label()
        BtnAbonnes = New Button()
        BtnPersonnel = New Button()
        BtnActivites = New Button()
        BtnPlannings = New Button()
        BtnPaiements = New Button()
        BtnQuitter = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(983, 63)
        Label1.Name = "Label1"
        Label1.Size = New Size(461, 52)
        Label1.TabIndex = 0
        Label1.Text = "Menu Principal - Salle de Sport"
        ' 
        ' BtnAbonnes
        ' 
        BtnAbonnes.BackColor = Color.FromArgb(CByte(255), CByte(224), CByte(192))
        BtnAbonnes.Location = New Point(1052, 151)
        BtnAbonnes.Name = "BtnAbonnes"
        BtnAbonnes.Size = New Size(363, 42)
        BtnAbonnes.TabIndex = 1
        BtnAbonnes.Text = "Gestion des Abonnés"
        BtnAbonnes.UseVisualStyleBackColor = False
        ' 
        ' BtnPersonnel
        ' 
        BtnPersonnel.BackColor = Color.FromArgb(CByte(255), CByte(224), CByte(192))
        BtnPersonnel.Location = New Point(1052, 199)
        BtnPersonnel.Name = "BtnPersonnel"
        BtnPersonnel.Size = New Size(363, 43)
        BtnPersonnel.TabIndex = 2
        BtnPersonnel.Text = "Gestion du Personnel"
        BtnPersonnel.UseVisualStyleBackColor = False
        ' 
        ' BtnActivites
        ' 
        BtnActivites.BackColor = Color.FromArgb(CByte(255), CByte(224), CByte(192))
        BtnActivites.Location = New Point(1052, 248)
        BtnActivites.Name = "BtnActivites"
        BtnActivites.Size = New Size(363, 39)
        BtnActivites.TabIndex = 3
        BtnActivites.Text = "Activités Sportives"
        BtnActivites.UseVisualStyleBackColor = False
        ' 
        ' BtnPlannings
        ' 
        BtnPlannings.BackColor = Color.FromArgb(CByte(255), CByte(224), CByte(192))
        BtnPlannings.Location = New Point(1052, 293)
        BtnPlannings.Name = "BtnPlannings"
        BtnPlannings.Size = New Size(363, 43)
        BtnPlannings.TabIndex = 4
        BtnPlannings.Text = "Gestion des Plannings"
        BtnPlannings.UseVisualStyleBackColor = False
        ' 
        ' BtnPaiements
        ' 
        BtnPaiements.BackColor = Color.FromArgb(CByte(255), CByte(224), CByte(192))
        BtnPaiements.Location = New Point(1052, 342)
        BtnPaiements.Name = "BtnPaiements"
        BtnPaiements.Size = New Size(363, 45)
        BtnPaiements.TabIndex = 5
        BtnPaiements.Text = "Abonnements & Paiements"
        BtnPaiements.UseVisualStyleBackColor = False
        ' 
        ' BtnQuitter
        ' 
        BtnQuitter.BackColor = Color.FromArgb(CByte(255), CByte(224), CByte(192))
        BtnQuitter.Location = New Point(1052, 404)
        BtnQuitter.Name = "BtnQuitter"
        BtnQuitter.Size = New Size(363, 46)
        BtnQuitter.TabIndex = 6
        BtnQuitter.Text = "Quitter"
        BtnQuitter.UseVisualStyleBackColor = False
        ' 
        ' acceuil
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonFace
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1801, 805)
        Controls.Add(BtnQuitter)
        Controls.Add(BtnPaiements)
        Controls.Add(BtnPlannings)
        Controls.Add(BtnActivites)
        Controls.Add(BtnPersonnel)
        Controls.Add(BtnAbonnes)
        Controls.Add(Label1)
        DoubleBuffered = True
        Name = "acceuil"
        Text = "acceuil"
        ResumeLayout(False)
    End Sub
    Friend WithEvents FolderBrowserDialog1 As FolderBrowserDialog
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnAbonnes As Button
    Friend WithEvents BtnPersonnel As Button
    Friend WithEvents BtnActivites As Button
    Friend WithEvents BtnPlannings As Button
    Friend WithEvents BtnPaiements As Button
    Friend WithEvents BtnQuitter As Button

End Class
