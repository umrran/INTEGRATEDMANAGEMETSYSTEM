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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        LblUser = New Label()
        LblPass = New Label()
        Btnlog = New Button()
        TxtUser = New TextBox()
        TxtPass = New TextBox()
        Panel1 = New Panel()
        Label3 = New Label()
        PictureBox1 = New PictureBox()
        Panel2 = New Panel()
        CheckBox1 = New CheckBox()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' LblUser
        ' 
        LblUser.AutoSize = True
        LblUser.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        LblUser.Location = New Point(41, 173)
        LblUser.Name = "LblUser"
        LblUser.Size = New Size(131, 32)
        LblUser.TabIndex = 0
        LblUser.Text = "Username"
        ' 
        ' LblPass
        ' 
        LblPass.AutoSize = True
        LblPass.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        LblPass.Location = New Point(41, 271)
        LblPass.Name = "LblPass"
        LblPass.Size = New Size(127, 32)
        LblPass.TabIndex = 1
        LblPass.Text = "Password"
        ' 
        ' Btnlog
        ' 
        Btnlog.BackColor = SystemColors.Highlight
        Btnlog.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnlog.Location = New Point(148, 174)
        Btnlog.Name = "Btnlog"
        Btnlog.Size = New Size(218, 52)
        Btnlog.TabIndex = 2
        Btnlog.Text = "Login"
        Btnlog.UseVisualStyleBackColor = False
        ' 
        ' TxtUser
        ' 
        TxtUser.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        TxtUser.Location = New Point(246, 173)
        TxtUser.Name = "TxtUser"
        TxtUser.Size = New Size(294, 40)
        TxtUser.TabIndex = 3
        ' 
        ' TxtPass
        ' 
        TxtPass.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        TxtPass.Location = New Point(234, 109)
        TxtPass.Name = "TxtPass"
        TxtPass.Size = New Size(294, 40)
        TxtPass.TabIndex = 4
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.Highlight
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(572, 115)
        Panel1.TabIndex = 5
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(123, 42)
        Label3.Name = "Label3"
        Label3.Size = New Size(89, 32)
        Label3.TabIndex = 1
        Label3.Text = "LOGIN"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(20, 18)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(77, 75)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = SystemColors.GradientActiveCaption
        Panel2.Controls.Add(CheckBox1)
        Panel2.Controls.Add(TxtPass)
        Panel2.Controls.Add(Btnlog)
        Panel2.Location = New Point(12, 159)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(572, 240)
        Panel2.TabIndex = 6
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(418, 157)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(124, 29)
        CheckBox1.TabIndex = 5
        CheckBox1.Text = "CheckBox1"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(612, 450)
        Controls.Add(Panel1)
        Controls.Add(TxtUser)
        Controls.Add(LblPass)
        Controls.Add(LblUser)
        Controls.Add(Panel2)
        Name = "Form1"
        Text = "Form1"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LblUser As Label
    Friend WithEvents LblPass As Label
    Friend WithEvents Btnlog As Button
    Friend WithEvents TxtUser As TextBox
    Friend WithEvents TxtPass As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents CheckBox1 As CheckBox

End Class
