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
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        Button5 = New Button()
        Button6 = New Button()
        Label1 = New Label()
        FolderBrowserDialog1 = New FolderBrowserDialog()
        Button7 = New Button()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(64, 155)
        Button1.Name = "Button1"
        Button1.Size = New Size(117, 59)
        Button1.TabIndex = 0
        Button1.Tag = "btnAbonnes"
        Button1.Text = "Gestion abonnés"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(249, 328)
        Button2.Name = "Button2"
        Button2.Size = New Size(117, 74)
        Button2.TabIndex = 1
        Button2.Tag = "btnAbonnes"
        Button2.Text = "Gestion abonnés"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(64, 328)
        Button3.Name = "Button3"
        Button3.Size = New Size(117, 74)
        Button3.TabIndex = 2
        Button3.Tag = "btnAbonnes"
        Button3.Text = "Gestion abonnés"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(433, 328)
        Button4.Name = "Button4"
        Button4.Size = New Size(117, 74)
        Button4.TabIndex = 3
        Button4.Tag = "btnAbonnes"
        Button4.Text = "Gestion abonnés"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.Location = New Point(433, 155)
        Button5.Name = "Button5"
        Button5.Size = New Size(117, 59)
        Button5.TabIndex = 4
        Button5.Tag = "btnAbonnes"
        Button5.Text = "Gestion abonnés"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Button6
        ' 
        Button6.Location = New Point(249, 155)
        Button6.Name = "Button6"
        Button6.Size = New Size(117, 59)
        Button6.TabIndex = 5
        Button6.Tag = "btnAbonnes"
        Button6.Text = "Gestion abonnés"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Bottom
        Label1.Location = New Point(266, 39)
        Label1.Name = "Label1"
        Label1.Size = New Size(181, 28)
        Label1.TabIndex = 6
        Label1.Text = "JII ATHLETIC"
        ' 
        ' Button7
        ' 
        Button7.Location = New Point(189, 246)
        Button7.Name = "Button7"
        Button7.Size = New Size(75, 23)
        Button7.TabIndex = 7
        Button7.Text = "Button7"
        Button7.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(630, 523)
        Controls.Add(Button7)
        Controls.Add(Label1)
        Controls.Add(Button6)
        Controls.Add(Button5)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Name = "Form1"
        Text = "accueil"
        ResumeLayout(False)
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents FolderBrowserDialog1 As FolderBrowserDialog
    Friend WithEvents Button7 As Button

End Class
