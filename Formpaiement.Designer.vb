<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Formpaiement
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
        Label1 = New Label()
        txtCIN = New TextBox()
        chkDanse = New CheckBox()
        chkMusculation = New CheckBox()
        chkCardio = New CheckBox()
        rdbMensuel = New RadioButton()
        rdb3Mois = New RadioButton()
        rdbAn = New RadioButton()
        rdb6Mois = New RadioButton()
        btnValider = New Button()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        lblDateDebut = New Label()
        lblDateFin = New Label()
        Label2 = New Label()
        lblTotal = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.Location = New Point(94, 143)
        Label1.Name = "Label1"
        Label1.Size = New Size(76, 24)
        Label1.TabIndex = 0
        Label1.Text = "CIN :"
        ' 
        ' txtCIN
        ' 
        txtCIN.Location = New Point(176, 144)
        txtCIN.Name = "txtCIN"
        txtCIN.Size = New Size(132, 23)
        txtCIN.TabIndex = 1
        ' 
        ' chkDanse
        ' 
        chkDanse.AutoSize = True
        chkDanse.Location = New Point(176, 227)
        chkDanse.Name = "chkDanse"
        chkDanse.Size = New Size(58, 19)
        chkDanse.TabIndex = 2
        chkDanse.Text = "Danse"
        chkDanse.UseVisualStyleBackColor = True
        ' 
        ' chkMusculation
        ' 
        chkMusculation.AutoSize = True
        chkMusculation.Location = New Point(176, 273)
        chkMusculation.Name = "chkMusculation"
        chkMusculation.Size = New Size(92, 19)
        chkMusculation.TabIndex = 3
        chkMusculation.Text = "Musculation"
        chkMusculation.UseVisualStyleBackColor = True
        ' 
        ' chkCardio
        ' 
        chkCardio.AutoSize = True
        chkCardio.Location = New Point(176, 318)
        chkCardio.Name = "chkCardio"
        chkCardio.Size = New Size(61, 19)
        chkCardio.TabIndex = 4
        chkCardio.Text = "Cardio"
        chkCardio.UseVisualStyleBackColor = True
        ' 
        ' rdbMensuel
        ' 
        rdbMensuel.AutoSize = True
        rdbMensuel.Location = New Point(176, 370)
        rdbMensuel.Name = "rdbMensuel"
        rdbMensuel.Size = New Size(73, 19)
        rdbMensuel.TabIndex = 5
        rdbMensuel.TabStop = True
        rdbMensuel.Text = " Mensuel"
        rdbMensuel.UseVisualStyleBackColor = True
        ' 
        ' rdb3Mois
        ' 
        rdb3Mois.AutoSize = True
        rdb3Mois.Location = New Point(176, 416)
        rdb3Mois.Name = "rdb3Mois"
        rdb3Mois.Size = New Size(57, 19)
        rdb3Mois.TabIndex = 6
        rdb3Mois.TabStop = True
        rdb3Mois.Text = "3Mois"
        rdb3Mois.UseVisualStyleBackColor = True
        ' 
        ' rdbAn
        ' 
        rdbAn.AutoSize = True
        rdbAn.Location = New Point(176, 502)
        rdbAn.Name = "rdbAn"
        rdbAn.Size = New Size(51, 19)
        rdbAn.TabIndex = 7
        rdbAn.TabStop = True
        rdbAn.Text = "1 AN"
        rdbAn.UseVisualStyleBackColor = True
        ' 
        ' rdb6Mois
        ' 
        rdb6Mois.AutoSize = True
        rdb6Mois.Location = New Point(176, 461)
        rdb6Mois.Name = "rdb6Mois"
        rdb6Mois.Size = New Size(57, 19)
        rdb6Mois.TabIndex = 8
        rdb6Mois.TabStop = True
        rdb6Mois.Text = "6Mois"
        rdb6Mois.UseVisualStyleBackColor = True
        ' 
        ' btnValider
        ' 
        btnValider.Location = New Point(254, 579)
        btnValider.Name = "btnValider"
        btnValider.Size = New Size(75, 23)
        btnValider.TabIndex = 9
        btnValider.Text = "Valider"
        btnValider.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(468, 296)
        Label3.Name = "Label3"
        Label3.Size = New Size(69, 15)
        Label3.TabIndex = 11
        Label3.Text = "Date Debut:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(468, 349)
        Label4.Name = "Label4"
        Label4.Size = New Size(53, 15)
        Label4.TabIndex = 12
        Label4.Text = "Date Fin "
        ' 
        ' Label5
        ' 
        Label5.Location = New Point(515, 37)
        Label5.Name = "Label5"
        Label5.Size = New Size(270, 38)
        Label5.TabIndex = 13
        Label5.Text = "GESTION DES ABONNEMENT "
        ' 
        ' lblDateDebut
        ' 
        lblDateDebut.BorderStyle = BorderStyle.Fixed3D
        lblDateDebut.Location = New Point(585, 296)
        lblDateDebut.Name = "lblDateDebut"
        lblDateDebut.Size = New Size(214, 23)
        lblDateDebut.TabIndex = 14
        ' 
        ' lblDateFin
        ' 
        lblDateFin.BorderStyle = BorderStyle.Fixed3D
        lblDateFin.Location = New Point(585, 348)
        lblDateFin.Name = "lblDateFin"
        lblDateFin.Size = New Size(214, 29)
        lblDateFin.TabIndex = 15
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(153, 539)
        Label2.Name = "Label2"
        Label2.Size = New Size(39, 15)
        Label2.TabIndex = 16
        Label2.Text = "Total :"
        ' 
        ' lblTotal
        ' 
        lblTotal.BorderStyle = BorderStyle.Fixed3D
        lblTotal.Location = New Point(234, 533)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(147, 31)
        lblTotal.TabIndex = 17
        ' 
        ' Formpaiement
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1190, 635)
        Controls.Add(lblTotal)
        Controls.Add(Label2)
        Controls.Add(lblDateFin)
        Controls.Add(lblDateDebut)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(btnValider)
        Controls.Add(rdb6Mois)
        Controls.Add(rdbAn)
        Controls.Add(rdb3Mois)
        Controls.Add(rdbMensuel)
        Controls.Add(chkCardio)
        Controls.Add(chkMusculation)
        Controls.Add(chkDanse)
        Controls.Add(txtCIN)
        Controls.Add(Label1)
        Name = "Formpaiement"
        Text = "Formpaiement"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtCIN As TextBox
    Friend WithEvents chkDanse As CheckBox
    Friend WithEvents chkMusculation As CheckBox
    Friend WithEvents chkCardio As CheckBox
    Friend WithEvents rdbMensuel As RadioButton
    Friend WithEvents rdb3Mois As RadioButton
    Friend WithEvents rdbAn As RadioButton
    Friend WithEvents rdb6Mois As RadioButton
    Friend WithEvents btnValider As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblDateDebut As Label
    Friend WithEvents lblDateFin As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblTotal As Label
End Class
