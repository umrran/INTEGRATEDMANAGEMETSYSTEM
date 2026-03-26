Public Module LogoutHelper
    ''' <summary>
    ''' Show the login form (Form1) and close all other open forms.
    ''' Call with the current form instance: LogoutHelper.LogoutToLogin(Me)
    ''' </summary>
    Public Sub LogoutToLogin(caller As Form)
        ' Locate existing login form if present
        Dim login As Form1 = Nothing
        For Each f As Form In Application.OpenForms
            If TypeOf f Is Form1 Then
                login = CType(f, Form1)
                Exit For
            End If
        Next

        ' If no login form exists, create one
        If login Is Nothing Then
            login = New Form1()
            login.Show()
        Else
            login.Show()
            login.BringToFront()
        End If

        ' Collect other open forms (we cannot modify the collection while iterating)
        Dim toClose As New List(Of Form)
        For Each f As Form In Application.OpenForms
            If Not Object.ReferenceEquals(f, login) Then
                toClose.Add(f)
            End If
        Next

        ' Close all other forms
        For Each f As Form In toClose
            Try
                f.Close()
            Catch
                ' swallow exceptions to avoid logout-breaking errors
            End Try
        Next
    End Sub
End Module