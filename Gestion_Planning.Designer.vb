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
        DataGridView1.Location = New Point(386, 57)
        DataGridView1.MultiSelect = False
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect
        DataGridView1.Size = New Size(747, 232)
        DataGridView1.TabIndex = 23
        ' 
        ' BtnRetour
        ' 
        BtnRetour.Image = CType(resources.GetObject("BtnRetour.Image"), Image)
        BtnRetour.Location = New Point(1266, 728)
        BtnRetour.Name = "BtnRetour"
        BtnRetour.Size = New Size(164, 58)
        BtnRetour.TabIndex = 25
        BtnRetour.Text = "Button1"
        BtnRetour.UseVisualStyleBackColor = True
        ' 
        ' BtnModifier
        ' 
        BtnModifier.BackColor = Color.SeaShell
        BtnModifier.Location = New Point(710, 350)
        BtnModifier.Name = "BtnModifier"
        BtnModifier.Size = New Size(150, 50)
        BtnModifier.TabIndex = 26
        BtnModifier.Text = "Modifier"
        BtnModifier.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnModifier.UseVisualStyleBackColor = False
        ' 
        ' txtCours
        ' 
        txtCours.Location = New Point(944, 365)
        txtCours.Name = "txtCours"
        txtCours.Size = New Size(161, 23)
        txtCours.TabIndex = 27
        ' 
        ' Gestion_Planning
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.planing
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1587, 787)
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
End Class
