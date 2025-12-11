<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_activité_sportif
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form_activité_sportif))
        DataGridView1 = New DataGridView()
        Btnrenforcement = New Button()
        Btnccollectifs = New Button()
        Btncardio = New Button()
        Btncfemme = New Button()
        BtnMMA = New Button()
        Btnstretching = New Button()
        Btnyoga = New Button()
        Btncrossfit = New Button()
        Label1 = New Label()
        BtnRetour = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.AllowUserToResizeColumns = False
        DataGridView1.AllowUserToResizeRows = False
        DataGridView1.BackgroundColor = SystemColors.ButtonHighlight
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(3, 12)
        DataGridView1.MultiSelect = False
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect
        DataGridView1.Size = New Size(794, 244)
        DataGridView1.TabIndex = 1
        ' 
        ' Btnrenforcement
        ' 
        Btnrenforcement.Location = New Point(155, 272)
        Btnrenforcement.Name = "Btnrenforcement"
        Btnrenforcement.Size = New Size(119, 56)
        Btnrenforcement.TabIndex = 17
        Btnrenforcement.Text = "Cour Renforcement"
        Btnrenforcement.UseVisualStyleBackColor = True
        ' 
        ' Btnccollectifs
        ' 
        Btnccollectifs.Location = New Point(296, 272)
        Btnccollectifs.Name = "Btnccollectifs"
        Btnccollectifs.Size = New Size(119, 56)
        Btnccollectifs.TabIndex = 18
        Btnccollectifs.Text = "Cour Collectif"
        Btnccollectifs.UseVisualStyleBackColor = True
        ' 
        ' Btncardio
        ' 
        Btncardio.Location = New Point(12, 272)
        Btncardio.Name = "Btncardio"
        Btncardio.Size = New Size(119, 56)
        Btncardio.TabIndex = 19
        Btncardio.Text = "Cour Cardio"
        Btncardio.UseVisualStyleBackColor = True
        ' 
        ' Btncfemme
        ' 
        Btncfemme.Location = New Point(12, 347)
        Btncfemme.Name = "Btncfemme"
        Btncfemme.Size = New Size(119, 55)
        Btncfemme.TabIndex = 20
        Btncfemme.Text = "Cour Dance" & vbCrLf & "(femme unique)"
        Btncfemme.UseVisualStyleBackColor = True
        ' 
        ' BtnMMA
        ' 
        BtnMMA.Location = New Point(431, 272)
        BtnMMA.Name = "BtnMMA"
        BtnMMA.Size = New Size(119, 56)
        BtnMMA.TabIndex = 21
        BtnMMA.Text = "Cour MMA"
        BtnMMA.UseVisualStyleBackColor = True
        ' 
        ' Btnstretching
        ' 
        Btnstretching.Location = New Point(296, 346)
        Btnstretching.Name = "Btnstretching"
        Btnstretching.Size = New Size(119, 56)
        Btnstretching.TabIndex = 22
        Btnstretching.Text = "Cour Stretching"
        Btnstretching.UseVisualStyleBackColor = True
        ' 
        ' Btnyoga
        ' 
        Btnyoga.Location = New Point(155, 347)
        Btnyoga.Name = "Btnyoga"
        Btnyoga.Size = New Size(119, 56)
        Btnyoga.TabIndex = 23
        Btnyoga.Text = "Cour Yoga"
        Btnyoga.UseVisualStyleBackColor = True
        ' 
        ' Btncrossfit
        ' 
        Btncrossfit.Location = New Point(431, 346)
        Btncrossfit.Name = "Btncrossfit"
        Btncrossfit.Size = New Size(119, 56)
        Btncrossfit.TabIndex = 24
        Btncrossfit.Text = "Cour Cross fit"
        Btncrossfit.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(128))
        Label1.ForeColor = Color.Maroon
        Label1.Location = New Point(556, 272)
        Label1.Name = "Label1"
        Label1.Size = New Size(232, 97)
        Label1.TabIndex = 25
        Label1.Text = "Rq: les ""OPEN MAT"" ça veut dire que la salle est ouverte à tous " & vbCrLf & "mais pour les jours au cours de  la semaine elle est ouverte seulement pour les abonnés" & vbCrLf & "."
        ' 
        ' BtnRetour
        ' 
        BtnRetour.Image = CType(resources.GetObject("BtnRetour.Image"), Image)
        BtnRetour.Location = New Point(653, 372)
        BtnRetour.Name = "BtnRetour"
        BtnRetour.Size = New Size(135, 66)
        BtnRetour.TabIndex = 26
        BtnRetour.Text = "Button1"
        BtnRetour.UseVisualStyleBackColor = True
        ' 
        ' Form_activité_sportif
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(BtnRetour)
        Controls.Add(Label1)
        Controls.Add(Btncrossfit)
        Controls.Add(Btnyoga)
        Controls.Add(Btnstretching)
        Controls.Add(BtnMMA)
        Controls.Add(Btncfemme)
        Controls.Add(Btncardio)
        Controls.Add(Btnccollectifs)
        Controls.Add(Btnrenforcement)
        Controls.Add(DataGridView1)
        Name = "Form_activité_sportif"
        Text = "Form4"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Btnrenforcement As Button
    Friend WithEvents Btnccollectifs As Button
    Friend WithEvents Btncardio As Button
    Friend WithEvents Btncfemme As Button
    Friend WithEvents BtnMMA As Button
    Friend WithEvents Btnstretching As Button
    Friend WithEvents Btnyoga As Button
    Friend WithEvents Btncrossfit As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnRetour As Button
End Class
