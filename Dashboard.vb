Public Class Dashboard
    ' Click the Hospital Billing panel, picture or label to open the Hospital_Billing form
    Private Sub Panel2_Click(sender As Object, e As EventArgs) Handles Panel2.Click, PictureBox1.Click, Label2.Click
        OpenHospitalBilling()
    End Sub

    ' Click the Student Loans panel, picture or label to open the Student_Loans form
    Private Sub Panel3_Click(sender As Object, e As EventArgs) Handles Panel3.Click, PictureBox2.Click, Label3.Click
        OpenStudentLoans()
    End Sub

    ' Logout — use shared helper to return to login and close other forms
    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        LogoutHelper.LogoutToLogin(Me)
    End Sub

    Private Sub OpenHospitalBilling()
        ' If already open, bring to front; otherwise create and show a new instance
        For Each f As Form In Application.OpenForms
            If TypeOf f Is Hospital_Billing Then
                f.BringToFront()
                Return
            End If
        Next

        Dim hb As New Hospital_Billing()
        hb.Show()
    End Sub

    Private Sub OpenStudentLoans()
        ' If already open, bring to front; otherwise create and show a new instance
        For Each f As Form In Application.OpenForms
            If TypeOf f Is Student_Loans Then
                f.BringToFront()
                Return
            End If
        Next

        Dim sl As New Student_Loans()
        sl.Show()
    End Sub

    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles Panel4.Paint

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class