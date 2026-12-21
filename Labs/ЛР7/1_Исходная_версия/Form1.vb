Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Employee As New Person
        Dim DOB As Date
        Employee.FirstName = TextBox1.Text
        Employee.LastName = TextBox2.Text
        DOB = DateTimePicker1.Value.Date
        MsgBox(Employee.FirstName & " " & Employee.LastName _
            & " — возраст " & Employee.Age(DOB) & " лет.")
    End Sub
End Class
