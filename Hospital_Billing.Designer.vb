<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Hospital_Billing
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Hospital_Billing))
        Panel1 = New Panel()
        Panel5 = New Panel()
        PictureBox4 = New PictureBox()
        Label4 = New Label()
        Panel4 = New Panel()
        Label3 = New Label()
        PictureBox3 = New PictureBox()
        Panel2 = New Panel()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        Panel3 = New Panel()
        Label2 = New Label()
        PictureBox2 = New PictureBox()
        BindingSource1 = New BindingSource(components)
        Panel6 = New Panel()
        Label5 = New Label()
        Label6 = New Label()
        txtPatientName = New TextBox()
        Label7 = New Label()
        Label8 = New Label()
        nudDays = New NumericUpDown()
        chkLab = New CheckBox()
        chkXray = New CheckBox()
        chkSurgery = New CheckBox()
        Button1 = New Button()
        Panel7 = New Panel()
        lblDisplayResult = New Label()
        cmbWardType = New ComboBox()
        Panel1.SuspendLayout()
        Panel5.SuspendLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        Panel4.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(BindingSource1, ComponentModel.ISupportInitialize).BeginInit()
        Panel6.SuspendLayout()
        CType(nudDays, ComponentModel.ISupportInitialize).BeginInit()
        Panel7.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.GradientInactiveCaption
        Panel1.Controls.Add(Panel5)
        Panel1.Controls.Add(Panel4)
        Panel1.Controls.Add(Panel2)
        Panel1.Location = New Point(4, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(312, 817)
        Panel1.TabIndex = 0
        ' 
        ' Panel5
        ' 
        Panel5.Controls.Add(PictureBox4)
        Panel5.Controls.Add(Label4)
        Panel5.Location = New Point(8, 282)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(301, 532)
        Panel5.TabIndex = 3
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(-1, -1)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(84, 75)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 0
        PictureBox4.TabStop = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        Label4.Location = New Point(111, 18)
        Label4.Name = "Label4"
        Label4.Size = New Size(97, 32)
        Label4.TabIndex = 4
        Label4.Text = "Logout"
        ' 
        ' Panel4
        ' 
        Panel4.Controls.Add(Label3)
        Panel4.Controls.Add(PictureBox3)
        Panel4.Location = New Point(3, 189)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(294, 73)
        Panel4.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        Label3.Location = New Point(91, 22)
        Label3.Name = "Label3"
        Label3.Size = New Size(181, 32)
        Label3.TabIndex = 3
        Label3.Text = "Student Loans"
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(4, 6)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(84, 64)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 0
        PictureBox3.TabStop = False
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(Label1)
        Panel2.Controls.Add(PictureBox1)
        Panel2.Location = New Point(3, 21)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(294, 73)
        Panel2.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        Label1.Location = New Point(89, 20)
        Label1.Name = "Label1"
        Label1.Size = New Size(140, 32)
        Label1.TabIndex = 1
        Label1.Text = "Dashboard"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(5, 7)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(78, 63)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = SystemColors.GradientInactiveCaption
        Panel3.Controls.Add(Label2)
        Panel3.Controls.Add(PictureBox2)
        Panel3.Location = New Point(4, 112)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(294, 73)
        Panel3.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        Label2.Location = New Point(87, 23)
        Label2.Name = "Label2"
        Label2.Size = New Size(194, 32)
        Label2.TabIndex = 2
        Label2.Text = "Hospital Billing"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(5, 3)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(67, 70)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 0
        PictureBox2.TabStop = False
        ' 
        ' Panel6
        ' 
        Panel6.Controls.Add(Label5)
        Panel6.Location = New Point(322, 12)
        Panel6.Name = "Panel6"
        Panel6.Size = New Size(489, 96)
        Panel6.TabIndex = 2
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(136, 31)
        Label5.Name = "Label5"
        Label5.Size = New Size(180, 32)
        Label5.TabIndex = 0
        Label5.Text = "Patient Billing"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        Label6.Location = New Point(352, 160)
        Label6.Name = "Label6"
        Label6.Size = New Size(181, 32)
        Label6.TabIndex = 3
        Label6.Text = "Patient Name:"
        ' 
        ' txtPatientName
        ' 
        txtPatientName.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        txtPatientName.Location = New Point(534, 160)
        txtPatientName.Name = "txtPatientName"
        txtPatientName.Size = New Size(260, 40)
        txtPatientName.TabIndex = 4
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        Label7.Location = New Point(352, 216)
        Label7.Name = "Label7"
        Label7.Size = New Size(149, 32)
        Label7.TabIndex = 5
        Label7.Text = "Ward Type:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        Label8.Location = New Point(336, 283)
        Label8.Name = "Label8"
        Label8.Size = New Size(197, 32)
        Label8.TabIndex = 7
        Label8.Text = "Days Admitted:"
        ' 
        ' nudDays
        ' 
        nudDays.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        nudDays.Location = New Point(563, 275)
        nudDays.Name = "nudDays"
        nudDays.Size = New Size(131, 40)
        nudDays.TabIndex = 8
        ' 
        ' chkLab
        ' 
        chkLab.AutoSize = True
        chkLab.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        chkLab.Location = New Point(361, 343)
        chkLab.Name = "chkLab"
        chkLab.Size = New Size(287, 36)
        chkLab.TabIndex = 9
        chkLab.Text = "Laboratory test (150)"
        chkLab.UseVisualStyleBackColor = True
        ' 
        ' chkXray
        ' 
        chkXray.AutoSize = True
        chkXray.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        chkXray.Location = New Point(361, 388)
        chkXray.Name = "chkXray"
        chkXray.Size = New Size(177, 36)
        chkXray.TabIndex = 10
        chkXray.Text = "X-Ray (100)"
        chkXray.UseVisualStyleBackColor = True
        ' 
        ' chkSurgery
        ' 
        chkSurgery.AutoSize = True
        chkSurgery.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkSurgery.Location = New Point(361, 434)
        chkSurgery.Name = "chkSurgery"
        chkSurgery.Size = New Size(211, 36)
        chkSurgery.TabIndex = 11
        chkSurgery.Text = "Surgery (1000)"
        chkSurgery.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.BackColor = SystemColors.GradientInactiveCaption
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(338, 485)
        Button1.Name = "Button1"
        Button1.Size = New Size(426, 60)
        Button1.TabIndex = 12
        Button1.Text = "Calculate Bill"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Panel7
        ' 
        Panel7.Controls.Add(lblDisplayResult)
        Panel7.Location = New Point(319, 561)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(492, 258)
        Panel7.TabIndex = 13
        ' 
        ' lblDisplayResult
        ' 
        lblDisplayResult.AutoSize = True
        lblDisplayResult.Font = New Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDisplayResult.Location = New Point(3, 0)
        lblDisplayResult.Name = "lblDisplayResult"
        lblDisplayResult.Size = New Size(0, 45)
        lblDisplayResult.TabIndex = 0
        ' 
        ' cmbWardType
        ' 
        cmbWardType.Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbWardType.FormattingEnabled = True
        cmbWardType.Items.AddRange(New Object() {"General Ward (200 per day)", " Semi-Private (350 per day)", " Private (500 per day)"})
        cmbWardType.Location = New Point(532, 226)
        cmbWardType.Name = "cmbWardType"
        cmbWardType.Size = New Size(262, 38)
        cmbWardType.TabIndex = 14
        ' 
        ' Hospital_Billing
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1067, 814)
        Controls.Add(cmbWardType)
        Controls.Add(Panel7)
        Controls.Add(Button1)
        Controls.Add(chkSurgery)
        Controls.Add(chkXray)
        Controls.Add(chkLab)
        Controls.Add(nudDays)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(txtPatientName)
        Controls.Add(Label6)
        Controls.Add(Panel6)
        Controls.Add(Panel3)
        Controls.Add(Panel1)
        Name = "Hospital_Billing"
        Text = "Hospital_Billing"
        Panel1.ResumeLayout(False)
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(BindingSource1, ComponentModel.ISupportInitialize).EndInit()
        Panel6.ResumeLayout(False)
        Panel6.PerformLayout()
        CType(nudDays, ComponentModel.ISupportInitialize).EndInit()
        Panel7.ResumeLayout(False)
        Panel7.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BindingSource1 As BindingSource
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtPatientName As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents nudDays As NumericUpDown
    Friend WithEvents chkLab As CheckBox
    Friend WithEvents chkXray As CheckBox
    Friend WithEvents chkSurgery As CheckBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Panel7 As Panel
    Friend WithEvents lblDisplayResult As Label
    Friend WithEvents cmbWardType As ComboBox
End Class
