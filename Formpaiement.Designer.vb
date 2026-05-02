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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Formpaiement))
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
        Panel1 = New Panel()
        Label11 = New Label()
        Label25 = New Label()
        Label24 = New Label()
        Label23 = New Label()
        Label22 = New Label()
        Label21 = New Label()
        Label20 = New Label()
        Label19 = New Label()
        Label18 = New Label()
        Label17 = New Label()
        Label16 = New Label()
        Label15 = New Label()
        Label14 = New Label()
        Label13 = New Label()
        Label12 = New Label()
        Danse = New Label()
        Label10 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        BtnRetour = New Button()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Location = New Point(84, 147)
        Label1.Name = "Label1"
        Label1.Size = New Size(45, 23)
        Label1.TabIndex = 0
        Label1.Text = "CIN :"
        ' 
        ' txtCIN
        ' 
        txtCIN.BackColor = Color.PaleTurquoise
        txtCIN.Location = New Point(135, 147)
        txtCIN.Name = "txtCIN"
        txtCIN.Size = New Size(132, 23)
        txtCIN.TabIndex = 1
        ' 
        ' chkDanse
        ' 
        chkDanse.AutoSize = True
        chkDanse.BackColor = Color.Transparent
        chkDanse.Location = New Point(176, 227)
        chkDanse.Name = "chkDanse"
        chkDanse.Size = New Size(58, 19)
        chkDanse.TabIndex = 2
        chkDanse.Text = "Danse"
        chkDanse.UseVisualStyleBackColor = False
        ' 
        ' chkMusculation
        ' 
        chkMusculation.AutoSize = True
        chkMusculation.BackColor = Color.Transparent
        chkMusculation.Location = New Point(176, 273)
        chkMusculation.Name = "chkMusculation"
        chkMusculation.Size = New Size(92, 19)
        chkMusculation.TabIndex = 3
        chkMusculation.Text = "Musculation"
        chkMusculation.UseVisualStyleBackColor = False
        ' 
        ' chkCardio
        ' 
        chkCardio.AutoSize = True
        chkCardio.BackColor = Color.Transparent
        chkCardio.Location = New Point(176, 318)
        chkCardio.Name = "chkCardio"
        chkCardio.Size = New Size(61, 19)
        chkCardio.TabIndex = 4
        chkCardio.Text = "Cardio"
        chkCardio.UseVisualStyleBackColor = False
        ' 
        ' rdbMensuel
        ' 
        rdbMensuel.AutoSize = True
        rdbMensuel.BackColor = Color.Transparent
        rdbMensuel.Location = New Point(278, 203)
        rdbMensuel.Name = "rdbMensuel"
        rdbMensuel.Size = New Size(73, 19)
        rdbMensuel.TabIndex = 5
        rdbMensuel.TabStop = True
        rdbMensuel.Text = " Mensuel"
        rdbMensuel.UseVisualStyleBackColor = False
        ' 
        ' rdb3Mois
        ' 
        rdb3Mois.AutoSize = True
        rdb3Mois.BackColor = Color.Transparent
        rdb3Mois.Location = New Point(278, 249)
        rdb3Mois.Name = "rdb3Mois"
        rdb3Mois.Size = New Size(57, 19)
        rdb3Mois.TabIndex = 6
        rdb3Mois.TabStop = True
        rdb3Mois.Text = "3Mois"
        rdb3Mois.UseVisualStyleBackColor = False
        ' 
        ' rdbAn
        ' 
        rdbAn.AutoSize = True
        rdbAn.BackColor = Color.Transparent
        rdbAn.Location = New Point(278, 335)
        rdbAn.Name = "rdbAn"
        rdbAn.Size = New Size(51, 19)
        rdbAn.TabIndex = 7
        rdbAn.TabStop = True
        rdbAn.Text = "1 AN"
        rdbAn.UseVisualStyleBackColor = False
        ' 
        ' rdb6Mois
        ' 
        rdb6Mois.AutoSize = True
        rdb6Mois.BackColor = Color.Transparent
        rdb6Mois.Location = New Point(278, 294)
        rdb6Mois.Name = "rdb6Mois"
        rdb6Mois.Size = New Size(57, 19)
        rdb6Mois.TabIndex = 8
        rdb6Mois.TabStop = True
        rdb6Mois.Text = "6Mois"
        rdb6Mois.UseVisualStyleBackColor = False
        ' 
        ' btnValider
        ' 
        btnValider.BackColor = Color.Cyan
        btnValider.Location = New Point(192, 405)
        btnValider.Name = "btnValider"
        btnValider.Size = New Size(75, 23)
        btnValider.TabIndex = 9
        btnValider.Text = "Valider"
        btnValider.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Transparent
        Label3.Location = New Point(605, 318)
        Label3.Name = "Label3"
        Label3.Size = New Size(69, 15)
        Label3.TabIndex = 11
        Label3.Text = "Date Debut:"
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Transparent
        Label4.Location = New Point(605, 370)
        Label4.Name = "Label4"
        Label4.Size = New Size(53, 15)
        Label4.TabIndex = 12
        Label4.Text = "Date Fin "
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.Transparent
        Label5.Location = New Point(520, 24)
        Label5.Name = "Label5"
        Label5.Size = New Size(404, 38)
        Label5.TabIndex = 13
        Label5.Text = "GESTION DES ABONNEMENT "
        Label5.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblDateDebut
        ' 
        lblDateDebut.BackColor = Color.PaleTurquoise
        lblDateDebut.BorderStyle = BorderStyle.Fixed3D
        lblDateDebut.Location = New Point(699, 310)
        lblDateDebut.Name = "lblDateDebut"
        lblDateDebut.Size = New Size(214, 23)
        lblDateDebut.TabIndex = 14
        ' 
        ' lblDateFin
        ' 
        lblDateFin.BackColor = Color.PaleTurquoise
        lblDateFin.BorderStyle = BorderStyle.Fixed3D
        lblDateFin.Location = New Point(699, 360)
        lblDateFin.Name = "lblDateFin"
        lblDateFin.Size = New Size(214, 29)
        lblDateFin.TabIndex = 15
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Transparent
        Label2.Location = New Point(605, 262)
        Label2.Name = "Label2"
        Label2.Size = New Size(88, 30)
        Label2.TabIndex = 16
        Label2.Text = "Total :"
        ' 
        ' lblTotal
        ' 
        lblTotal.BackColor = Color.PaleTurquoise
        lblTotal.BorderStyle = BorderStyle.Fixed3D
        lblTotal.Location = New Point(699, 261)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(147, 31)
        lblTotal.TabIndex = 17
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.PowderBlue
        Panel1.BorderStyle = BorderStyle.Fixed3D
        Panel1.Controls.Add(Label11)
        Panel1.Controls.Add(Label25)
        Panel1.Controls.Add(Label24)
        Panel1.Controls.Add(Label23)
        Panel1.Controls.Add(Label22)
        Panel1.Controls.Add(Label21)
        Panel1.Controls.Add(Label20)
        Panel1.Controls.Add(Label19)
        Panel1.Controls.Add(Label18)
        Panel1.Controls.Add(Label17)
        Panel1.Controls.Add(Label16)
        Panel1.Controls.Add(Label15)
        Panel1.Controls.Add(Label14)
        Panel1.Controls.Add(Label13)
        Panel1.Controls.Add(Label12)
        Panel1.Controls.Add(Danse)
        Panel1.Controls.Add(Label10)
        Panel1.Controls.Add(Label9)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(Label7)
        Panel1.Controls.Add(Label6)
        Panel1.Location = New Point(979, 38)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(409, 557)
        Panel1.TabIndex = 18
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(203, 264)
        Label11.Name = "Label11"
        Label11.Size = New Size(42, 15)
        Label11.TabIndex = 20
        Label11.Text = "420 DT"
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Location = New Point(284, 314)
        Label25.Name = "Label25"
        Label25.Size = New Size(42, 15)
        Label25.TabIndex = 19
        Label25.Text = "850 DT"
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Location = New Point(135, 365)
        Label24.Name = "Label24"
        Label24.Size = New Size(42, 15)
        Label24.TabIndex = 18
        Label24.Text = "550 DT"
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Location = New Point(203, 365)
        Label23.Name = "Label23"
        Label23.Size = New Size(48, 15)
        Label23.TabIndex = 17
        Label23.Text = "1500 DT"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(284, 365)
        Label22.Name = "Label22"
        Label22.Size = New Size(48, 15)
        Label22.TabIndex = 16
        Label22.Text = "1300 DT"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(135, 213)
        Label21.Name = "Label21"
        Label21.Size = New Size(36, 15)
        Label21.TabIndex = 15
        Label21.Text = "60 DT"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(203, 213)
        Label20.Name = "Label20"
        Label20.Size = New Size(42, 15)
        Label20.TabIndex = 14
        Label20.Text = "150 DT"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New Point(284, 213)
        Label19.Name = "Label19"
        Label19.Size = New Size(42, 15)
        Label19.TabIndex = 13
        Label19.Text = "180 DT"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New Point(135, 264)
        Label18.Name = "Label18"
        Label18.Size = New Size(42, 15)
        Label18.TabIndex = 12
        Label18.Text = "150 DT"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Location = New Point(203, 264)
        Label17.Name = "Label17"
        Label17.Size = New Size(0, 15)
        Label17.TabIndex = 11
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New Point(284, 262)
        Label16.Name = "Label16"
        Label16.Size = New Size(42, 15)
        Label16.TabIndex = 10
        Label16.Text = "500 DT"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Location = New Point(203, 314)
        Label15.Name = "Label15"
        Label15.Size = New Size(42, 15)
        Label15.TabIndex = 9
        Label15.Text = "800 DT"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(135, 314)
        Label14.Name = "Label14"
        Label14.Size = New Size(42, 15)
        Label14.TabIndex = 8
        Label14.Text = "280 DT"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(284, 174)
        Label13.Name = "Label13"
        Label13.Size = New Size(72, 15)
        Label13.TabIndex = 7
        Label13.Text = "Combo de 3"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(186, 174)
        Label12.Name = "Label12"
        Label12.Size = New Size(72, 15)
        Label12.TabIndex = 6
        Label12.Text = "Combo de 2"
        ' 
        ' Danse
        ' 
        Danse.AutoSize = True
        Danse.Location = New Point(135, 174)
        Danse.Name = "Danse"
        Danse.Size = New Size(39, 15)
        Danse.TabIndex = 5
        Danse.Text = "Danse"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(57, 366)
        Label10.Name = "Label10"
        Label10.Size = New Size(39, 15)
        Label10.TabIndex = 4
        Label10.Text = "1 AN :"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(57, 314)
        Label9.Name = "Label9"
        Label9.Size = New Size(51, 15)
        Label9.TabIndex = 3
        Label9.Text = "6 MOIS :"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(57, 264)
        Label8.Name = "Label8"
        Label8.Size = New Size(51, 15)
        Label8.TabIndex = 2
        Label8.Text = "3 MOIS :"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(57, 213)
        Label7.Name = "Label7"
        Label7.Size = New Size(51, 15)
        Label7.TabIndex = 1
        Label7.Text = "1 MOIS :"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BorderStyle = BorderStyle.Fixed3D
        Label6.Location = New Point(175, 70)
        Label6.Name = "Label6"
        Label6.Size = New Size(66, 17)
        Label6.TabIndex = 0
        Label6.Text = "NOS TARIF"
        ' 
        ' BtnRetour
        ' 
        BtnRetour.Image = CType(resources.GetObject("BtnRetour.Image"), Image)
        BtnRetour.Location = New Point(1662, 780)
        BtnRetour.Name = "BtnRetour"
        BtnRetour.Size = New Size(133, 57)
        BtnRetour.TabIndex = 19
        BtnRetour.Text = "Button1"
        BtnRetour.UseVisualStyleBackColor = True
        ' 
        ' Formpaiement
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.paiement
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1768, 805)
        Controls.Add(BtnRetour)
        Controls.Add(Panel1)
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
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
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
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Danse As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents BtnRetour As Button
End Class
