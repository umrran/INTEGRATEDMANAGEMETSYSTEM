Public Class Hospital_Billing
    ' Keep existing paint handlers if designer wired them
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
    End Sub

    Private Sub Panel7_Paint(sender As Object, e As PaintEventArgs) Handles Panel7.Paint
    End Sub

    ' Left-navigation clicks
    Private Sub Panel2_Click(sender As Object, e As EventArgs) Handles Panel2.Click, PictureBox1.Click, Label1.Click
        OpenDashboard()
    End Sub

    Private Sub Panel3_Click(sender As Object, e As EventArgs) Handles Panel3.Click, PictureBox2.Click, Label2.Click
        ' Already in Hospital Billing — bring this form to front
        Me.BringToFront()
    End Sub

    Private Sub Panel4_Click(sender As Object, e As EventArgs) Handles Panel4.Click, PictureBox3.Click, Label3.Click
        OpenStudentLoans()
    End Sub

    ' Logout (left area) — use shared helper
    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        LogoutHelper.LogoutToLogin(Me)
    End Sub

    ' Navigation helpers — reuse open forms if they exist
    Private Sub OpenDashboard()
        For Each f As Form In Application.OpenForms
            If TypeOf f Is Dashboard Then
                f.BringToFront()
                Return
            End If
        Next

        Dim d As New Dashboard()
        d.Show()
    End Sub

    Private Sub OpenStudentLoans()
        For Each f As Form In Application.OpenForms
            If TypeOf f Is Student_Loans Then
                f.BringToFront()
                Return
            End If
        Next

        Dim sl As New Student_Loans()
        sl.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Rates for Ward Types
        Const RATE_GENERAL As Integer = 200
        Const RATE_SEMI_PRIVATE As Integer = 350
        Const RATE_PRIVATE As Integer = 500

        ' Rates for Services
        Const COST_LAB As Integer = 150
        Const COST_XRAY As Integer = 100
        Const COST_SURGERY As Integer = 1000

        ' Tax
        Const VAT_RATE As Double = 0.12


        ' 1. Declare variables
        Dim patientName As String = txtPatientName.Text
        Dim wardRate As Integer = 0
        Dim days As Integer = CInt(nudDays.Value) ' NumericUpDown control
        Dim treatmentCharges As Integer = 0

        ' 2. Determine Ward Rate based on selection
        Select Case cmbWardType.SelectedItem.ToString()
            Case "General Ward (200 per day)"
                wardRate = RATE_GENERAL
            Case "Semi-Private (350 per day)"
                wardRate = RATE_SEMI_PRIVATE
            Case "Private (500 per day)"
                wardRate = RATE_PRIVATE
            Case Else
                MessageBox.Show("Please select a Ward Type")
                Exit Sub
        End Select

        ' 3. Calculate Ward Charges
        Dim wardCharges As Integer = wardRate * days

        ' 4. Calculate Treatment Charges (Optional Services)
        If chkLab.Checked Then treatmentCharges += COST_LAB
        If chkXray.Checked Then treatmentCharges += COST_XRAY
        If chkSurgery.Checked Then treatmentCharges += COST_SURGERY

        ' 5. Apply Business Logic formulas
        Dim subtotal As Double = wardCharges + treatmentCharges
        Dim vatAmount As Double = subtotal * VAT_RATE
        Dim finalBill As Double = subtotal + vatAmount

        ' 6. Display Results
        Dim resultMessage As String = $"Patient: {patientName}" & vbCrLf &
                                 $"Subtotal: {subtotal:C}" & vbCrLf &
                                 $"VAT (12%): {vatAmount:C}" & vbCrLf &
                                 $"Total Bill: {finalBill:C}"

        ' Check for Premium Category requirement
        If finalBill > 5000 Then
            resultMessage &= vbCrLf & "Category: Premium Billing Category"
        End If

        lblDisplayResult.Text = resultMessage



    End Sub

    Private Sub Hospital_Billing_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class