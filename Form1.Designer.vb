<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        FolderBrowserDialog1 = New FolderBrowserDialog()
        Label1 = New Label()
        Button30 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        Button5 = New Button()
        Button6 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(61, 35)
        Label1.Name = "Label1"
        Label1.Size = New Size(522, 52)
        Label1.TabIndex = 0
        Label1.Text = "Menu Principal - Salle de Sport"
        ' 
        ' Button30
        ' 
        Button30.Location = New Point(103, 111)
        Button30.Name = "Button30"
        Button30.Size = New Size(363, 42)
        Button30.TabIndex = 1
        Button30.Text = "Gestion des Abonnés"
        Button30.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(103, 174)
        Button2.Name = "Button2"
        Button2.Size = New Size(363, 43)
        Button2.TabIndex = 2
        Button2.Text = "Gestion du Personnel"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(103, 234)
        Button3.Name = "Button3"
        Button3.Size = New Size(363, 39)
        Button3.TabIndex = 3
        Button3.Text = "Activités Sportives"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(103, 286)
        Button4.Name = "Button4"
        Button4.Size = New Size(363, 43)
        Button4.TabIndex = 4
        Button4.Text = "Gestion des Plannings"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.Location = New Point(103, 346)
        Button5.Name = "Button5"
        Button5.Size = New Size(363, 45)
        Button5.TabIndex = 5
        Button5.Text = "Abonnements & Paiements"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Button6
        ' 
        Button6.Location = New Point(39, 449)
        Button6.Name = "Button6"
        Button6.Size = New Size(544, 58)
        Button6.TabIndex = 6
        Button6.Text = "Quitter"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonFace
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(610, 531)
        Controls.Add(Button6)
        Controls.Add(Button5)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button30)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "accueil"
        ResumeLayout(False)
    End Sub
    Friend WithEvents FolderBrowserDialog1 As FolderBrowserDialog
    Friend WithEvents Label1 As Label
    Friend WithEvents Button30 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button6 As Button

End Class
