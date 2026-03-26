Public Class Form1
    Private Sub Btnlog_Click(sender As Object, e As EventArgs) Handles Btnlog.Click
        Const validUser As String = "admin"
        Const validPass As String = "level300"

        If String.Equals(TxtUser.Text.Trim(), validUser, StringComparison.Ordinal) AndAlso TxtPass.Text = validPass Then
            ' Credentials correct — open Dashboard, set owner so Dashboard can return to this form on logout
            Dim dash As New Dashboard()
            dash.Owner = Me
            dash.Show()
            Me.Hide()
        Else
            ' Credentials incorrect — notify user
            MessageBox.Show("Invalid Login Credentials", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtPass.Clear()
            TxtUser.Focus()
        End If
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        ' Toggle password masking when checkbox is toggled
        TxtPass.UseSystemPasswordChar = Not CheckBox1.Checked
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
