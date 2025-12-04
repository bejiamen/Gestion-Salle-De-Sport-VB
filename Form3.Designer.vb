<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Labelper = New Label()
        RadioButton4 = New RadioButton()
        RadioButton5 = New RadioButton()
        RadioButton6 = New RadioButton()
        RadioButton7 = New RadioButton()
        RadioButton8 = New RadioButton()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        SuspendLayout()
        ' 
        ' Labelper
        ' 
        Labelper.ImageAlign = ContentAlignment.BottomRight
        Labelper.Location = New Point(238, 24)
        Labelper.Name = "Labelper"
        Labelper.Size = New Size(300, 31)
        Labelper.TabIndex = 0
        Labelper.Text = "GESTION DES PERSONNEL"
        Labelper.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' RadioButton4
        ' 
        RadioButton4.AutoSize = True
        RadioButton4.Location = New Point(12, 78)
        RadioButton4.Name = "RadioButton4"
        RadioButton4.Size = New Size(72, 19)
        RadioButton4.TabIndex = 16
        RadioButton4.TabStop = True
        RadioButton4.Text = "Manager"
        RadioButton4.UseVisualStyleBackColor = True
        ' 
        ' RadioButton5
        ' 
        RadioButton5.AutoSize = True
        RadioButton5.Location = New Point(286, 78)
        RadioButton5.Name = "RadioButton5"
        RadioButton5.Size = New Size(103, 19)
        RadioButton5.TabIndex = 17
        RadioButton5.TabStop = True
        RadioButton5.Text = "Réceptionniste"
        RadioButton5.UseVisualStyleBackColor = True
        ' 
        ' RadioButton6
        ' 
        RadioButton6.AutoSize = True
        RadioButton6.Location = New Point(101, 78)
        RadioButton6.Name = "RadioButton6"
        RadioButton6.Size = New Size(59, 19)
        RadioButton6.TabIndex = 18
        RadioButton6.TabStop = True
        RadioButton6.Text = "Coach"
        RadioButton6.UseVisualStyleBackColor = True
        ' 
        ' RadioButton7
        ' 
        RadioButton7.AutoSize = True
        RadioButton7.Location = New Point(166, 78)
        RadioButton7.Name = "RadioButton7"
        RadioButton7.Size = New Size(98, 19)
        RadioButton7.TabIndex = 19
        RadioButton7.TabStop = True
        RadioButton7.Text = "Nutritionniste"
        RadioButton7.UseVisualStyleBackColor = True
        ' 
        ' RadioButton8
        ' 
        RadioButton8.AutoSize = True
        RadioButton8.Location = New Point(408, 78)
        RadioButton8.Name = "RadioButton8"
        RadioButton8.Size = New Size(82, 19)
        RadioButton8.TabIndex = 20
        RadioButton8.TabStop = True
        RadioButton8.Text = "Technicien"
        RadioButton8.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(547, 68)
        Button2.Name = "Button2"
        Button2.Size = New Size(81, 39)
        Button2.TabIndex = 21
        Button2.Text = "Ajouter"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(656, 35)
        Button3.Name = "Button3"
        Button3.Size = New Size(101, 32)
        Button3.TabIndex = 22
        Button3.Text = "Consulter"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(656, 105)
        Button4.Name = "Button4"
        Button4.Size = New Size(101, 32)
        Button4.TabIndex = 23
        Button4.Text = "Mettre a jour "
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(821, 450)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(RadioButton8)
        Controls.Add(RadioButton7)
        Controls.Add(RadioButton6)
        Controls.Add(RadioButton5)
        Controls.Add(RadioButton4)
        Controls.Add(Labelper)
        Name = "Form3"
        Text = "radio"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Labelper As Label
    Friend WithEvents RadioButton4 As RadioButton
    Friend WithEvents RadioButton5 As RadioButton
    Friend WithEvents RadioButton6 As RadioButton
    Friend WithEvents RadioButton7 As RadioButton
    Friend WithEvents RadioButton8 As RadioButton
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
End Class
