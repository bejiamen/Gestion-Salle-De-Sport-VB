<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Gestion_Planning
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Gestion_Planning))
        DataGridView1 = New DataGridView()
        BtnRetour = New Button()
        BtnModifier = New Button()
        txtCours = New TextBox()
        Label1 = New Label()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.AllowUserToResizeColumns = False
        DataGridView1.AllowUserToResizeRows = False
        DataGridView1.BackgroundColor = Color.SeaShell
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(340, 184)
        DataGridView1.MultiSelect = False
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect
        DataGridView1.Size = New Size(799, 271)
        DataGridView1.TabIndex = 23
        ' 
        ' BtnRetour
        ' 
        BtnRetour.Image = CType(resources.GetObject("BtnRetour.Image"), Image)
        BtnRetour.Location = New Point(1640, 796)
        BtnRetour.Name = "BtnRetour"
        BtnRetour.Size = New Size(140, 46)
        BtnRetour.TabIndex = 25
        BtnRetour.Text = "Button1"
        BtnRetour.UseVisualStyleBackColor = True
        ' 
        ' BtnModifier
        ' 
        BtnModifier.BackColor = Color.SeaShell
        BtnModifier.Location = New Point(687, 563)
        BtnModifier.Name = "BtnModifier"
        BtnModifier.Size = New Size(150, 50)
        BtnModifier.TabIndex = 26
        BtnModifier.Text = "Modifier"
        BtnModifier.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnModifier.UseVisualStyleBackColor = False
        ' 
        ' txtCours
        ' 
        txtCours.BackColor = Color.OldLace
        txtCours.Location = New Point(644, 497)
        txtCours.Name = "txtCours"
        txtCours.Size = New Size(239, 23)
        txtCours.TabIndex = 27
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Location = New Point(701, 96)
        Label1.Name = "Label1"
        Label1.Size = New Size(120, 15)
        Label1.TabIndex = 28
        Label1.Text = "GESTION  PLANNING"
        Label1.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Gestion_Planning
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.planing
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1831, 854)
        Controls.Add(Label1)
        Controls.Add(txtCours)
        Controls.Add(BtnModifier)
        Controls.Add(BtnRetour)
        Controls.Add(DataGridView1)
        Name = "Gestion_Planning"
        Text = "Gestion_Planning"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub


    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents BtnRetour As Button
    Friend WithEvents BtnModifier As Button
    Friend WithEvents txtCours As TextBox
    Friend WithEvents Label1 As Label
End Class
