<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Student_Loans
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Student_Loans))
        lblMessage = New Label()
        btnCalculateRepayment = New Button()
        txtGPA = New TextBox()
        Label7 = New Label()
        TextBox1 = New TextBox()
        Label6 = New Label()
        Label5 = New Label()
        Panel6 = New Panel()
        BindingSource1 = New BindingSource(components)
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        PictureBox2 = New PictureBox()
        Panel3 = New Panel()
        PictureBox1 = New PictureBox()
        Panel2 = New Panel()
        PictureBox3 = New PictureBox()
        Panel4 = New Panel()
        PictureBox4 = New PictureBox()
        Panel5 = New Panel()
        Panel7 = New Panel()
        Panel1 = New Panel()
        txtIncome = New TextBox()
        Label8 = New Label()
        txtLoanAmount = New TextBox()
        Label10 = New Label()
        btnCheckEligibility = New Button()
        Panel6.SuspendLayout()
        CType(BindingSource1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        Panel4.SuspendLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        Panel5.SuspendLayout()
        Panel7.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblMessage
        ' 
        lblMessage.AutoSize = True
        lblMessage.Location = New Point(39, 24)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(0, 25)
        lblMessage.TabIndex = 0
        ' 
        ' btnCalculateRepayment
        ' 
        btnCalculateRepayment.BackColor = SystemColors.GradientInactiveCaption
        btnCalculateRepayment.FlatAppearance.BorderSize = 0
        btnCalculateRepayment.FlatStyle = FlatStyle.Flat
        btnCalculateRepayment.Font = New Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCalculateRepayment.Location = New Point(330, 500)
        btnCalculateRepayment.Name = "btnCalculateRepayment"
        btnCalculateRepayment.Size = New Size(426, 60)
        btnCalculateRepayment.TabIndex = 26
        btnCalculateRepayment.Text = "Calculate Repayment"
        btnCalculateRepayment.UseVisualStyleBackColor = False
        ' 
        ' txtGPA
        ' 
        txtGPA.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        txtGPA.Location = New Point(526, 231)
        txtGPA.Name = "txtGPA"
        txtGPA.Size = New Size(260, 40)
        txtGPA.TabIndex = 20
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        Label7.Location = New Point(344, 231)
        Label7.Name = "Label7"
        Label7.Size = New Size(73, 32)
        Label7.TabIndex = 19
        Label7.Text = "GPA:"
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        TextBox1.Location = New Point(526, 175)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(260, 40)
        TextBox1.TabIndex = 18
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        Label6.Location = New Point(344, 175)
        Label6.Name = "Label6"
        Label6.Size = New Size(189, 32)
        Label6.TabIndex = 17
        Label6.Text = "Student Name:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(55, 31)
        Label5.Name = "Label5"
        Label5.Size = New Size(332, 32)
        Label5.TabIndex = 0
        Label5.Text = "Loan Eligibility & Repayment"
        ' 
        ' Panel6
        ' 
        Panel6.Controls.Add(Label5)
        Panel6.Location = New Point(314, 27)
        Panel6.Name = "Panel6"
        Panel6.Size = New Size(489, 96)
        Panel6.TabIndex = 16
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
        ' Panel3
        ' 
        Panel3.BackColor = SystemColors.GradientInactiveCaption
        Panel3.Controls.Add(Label2)
        Panel3.Controls.Add(PictureBox2)
        Panel3.Location = New Point(-4, 127)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(294, 73)
        Panel3.TabIndex = 15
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
        ' Panel2
        ' 
        Panel2.Controls.Add(Label1)
        Panel2.Controls.Add(PictureBox1)
        Panel2.Location = New Point(3, 21)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(294, 73)
        Panel2.TabIndex = 0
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
        ' Panel4
        ' 
        Panel4.Controls.Add(Label3)
        Panel4.Controls.Add(PictureBox3)
        Panel4.Location = New Point(3, 189)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(294, 73)
        Panel4.TabIndex = 2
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
        ' Panel5
        ' 
        Panel5.Controls.Add(PictureBox4)
        Panel5.Controls.Add(Label4)
        Panel5.Location = New Point(3, 282)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(291, 379)
        Panel5.TabIndex = 3
        ' 
        ' Panel7
        ' 
        Panel7.Controls.Add(lblMessage)
        Panel7.Location = New Point(330, 576)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(441, 83)
        Panel7.TabIndex = 27
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.GradientInactiveCaption
        Panel1.Controls.Add(Panel5)
        Panel1.Controls.Add(Panel4)
        Panel1.Controls.Add(Panel2)
        Panel1.Location = New Point(-4, 17)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(312, 661)
        Panel1.TabIndex = 14
        ' 
        ' txtIncome
        ' 
        txtIncome.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        txtIncome.Location = New Point(632, 289)
        txtIncome.Name = "txtIncome"
        txtIncome.Size = New Size(154, 40)
        txtIncome.TabIndex = 29
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        Label8.Location = New Point(344, 292)
        Label8.Name = "Label8"
        Label8.Size = New Size(282, 32)
        Label8.TabIndex = 28
        Label8.Text = "Family Annual Income:"
        ' 
        ' txtLoanAmount
        ' 
        txtLoanAmount.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        txtLoanAmount.Location = New Point(660, 360)
        txtLoanAmount.Name = "txtLoanAmount"
        txtLoanAmount.Size = New Size(126, 40)
        txtLoanAmount.TabIndex = 31
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        Label10.Location = New Point(344, 368)
        Label10.Name = "Label10"
        Label10.Size = New Size(310, 32)
        Label10.TabIndex = 30
        Label10.Text = "Loan Amount Requested:"
        ' 
        ' btnCheckEligibility
        ' 
        btnCheckEligibility.BackColor = SystemColors.GradientActiveCaption
        btnCheckEligibility.FlatAppearance.BorderSize = 0
        btnCheckEligibility.FlatStyle = FlatStyle.Flat
        btnCheckEligibility.Font = New Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCheckEligibility.Location = New Point(330, 420)
        btnCheckEligibility.Name = "btnCheckEligibility"
        btnCheckEligibility.Size = New Size(426, 60)
        btnCheckEligibility.TabIndex = 32
        btnCheckEligibility.Text = "Check Eligibility"
        btnCheckEligibility.UseVisualStyleBackColor = False
        ' 
        ' Student_Loans
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(798, 695)
        Controls.Add(btnCheckEligibility)
        Controls.Add(txtLoanAmount)
        Controls.Add(Label10)
        Controls.Add(txtIncome)
        Controls.Add(Label8)
        Controls.Add(btnCalculateRepayment)
        Controls.Add(txtGPA)
        Controls.Add(Label7)
        Controls.Add(TextBox1)
        Controls.Add(Label6)
        Controls.Add(Panel6)
        Controls.Add(Panel3)
        Controls.Add(Panel7)
        Controls.Add(Panel1)
        Name = "Student_Loans"
        Text = "Student_Loans"
        Panel6.ResumeLayout(False)
        Panel6.PerformLayout()
        CType(BindingSource1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        Panel7.ResumeLayout(False)
        Panel7.PerformLayout()
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblMessage As Label
    Friend WithEvents btnCalculateRepayment As Button
    Friend WithEvents txtGPA As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Panel6 As Panel
    Friend WithEvents BindingSource1 As BindingSource
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtIncome As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtLoanAmount As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents btnCheckEligibility As Button
End Class
