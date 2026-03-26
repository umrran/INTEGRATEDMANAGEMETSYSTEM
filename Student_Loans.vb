Public Class Student_Loans
    ' Left-navigation clicks
    Private Sub Panel2_Click(sender As Object, e As EventArgs) Handles Panel2.Click, PictureBox1.Click, Label1.Click
        ' Open Dashboard
        For Each f As Form In Application.OpenForms
            If TypeOf f Is Dashboard Then
                f.BringToFront()
                Return
            End If
        Next
        Dim d As New Dashboard()
        d.Show()
    End Sub

    Private Sub Panel3_Click(sender As Object, e As EventArgs) Handles Panel3.Click, PictureBox2.Click, Label2.Click
        ' Open Hospital Billing
        For Each f As Form In Application.OpenForms
            If TypeOf f Is Hospital_Billing Then
                f.BringToFront()
                Return
            End If
        Next
        Dim hb As New Hospital_Billing()
        hb.Show()
    End Sub

    Private Sub Panel4_Click(sender As Object, e As EventArgs) Handles Panel4.Click, PictureBox3.Click, Label3.Click
        ' Open Student Loans (current form)
        Me.BringToFront()
    End Sub

    ' Logout (left area)
    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        LogoutHelper.LogoutToLogin(Me)
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
    End Sub

    Private Sub Panel7_Paint(sender As Object, e As PaintEventArgs) Handles Panel7.Paint
    End Sub

    Private Sub btnCheckEligibility_Click(sender As Object, e As EventArgs) Handles btnCheckEligibility.Click
        Try
            ' Get values from textboxes
            Dim gpa As Double = CDbl(txtGPA.Text)
            Dim income As Double = CDbl(txtIncome.Text)

            ' Apply criteria: GPA >= 2.5 AND Income < 40,000
            If gpa >= 2.5 And income < 40000 Then
                lblMessage.Text = "Student is Eligible for the Loan."
                lblMessage.ForeColor = Color.Green
                btnCalculateRepayment.Enabled = True ' Enable the next step
            Else
                lblMessage.Text = "Loan Application Rejected"
                lblMessage.ForeColor = Color.Red
                btnCalculateRepayment.Enabled = False ' Disable repayment if rejected
            End If

        Catch ex As Exception
            MessageBox.Show("Please enter valid numeric values for GPA and Income.")
        End Try

    End Sub

    Private Sub btnCalculateRepayment_Click(sender As Object, e As EventArgs) Handles btnCalculateRepayment.Click
        Try
            ' Define constants and inputs
            Dim P As Double = CDbl(txtLoanAmount.Text) ' Principal
            Dim r As Double = 0.08 / 12               ' Monthly Interest Rate
            Dim n As Integer = 60                     ' Duration in months (5 years)

            ' Amortization Formula: M = (P * r * (1+r)^n) / ((1+r)^n - 1)
            Dim monthlyRepayment As Double = (P * r * Math.Pow(1 + r, n)) / (Math.Pow(1 + r, n) - 1)
            Dim totalRepayment As Double = monthlyRepayment * n

            ' Display Results (Assuming lblMessage or a dedicated label is used)
            lblMessage.Text = $"Monthly Repayment: {monthlyRepayment:C2}" & vbCrLf &
                             $"Total Repayment: {totalRepayment:C2}"

        Catch ex As Exception
            MessageBox.Show("Please enter a valid Loan Amount.")
        End Try
    End Sub


End Class