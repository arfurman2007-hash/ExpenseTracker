Option Strict On
Option Explicit On

''' <summary>Форма ввода данных нового сотрудника («Класс Person»).</summary>
Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Нельзя выбрать дату рождения в будущем
        dtpBirthday.MaxDate = Date.Today
    End Sub

    ''' <summary>Создаёт объект Person по данным формы и показывает запись.</summary>
    Private Sub btnShowRecord_Click(sender As Object, e As EventArgs) Handles btnShowRecord.Click
        Try
            Dim employee As New Person With {
                .FirstName = txtFirstName.Text,
                .LastName = txtLastName.Text
            }
            Dim birthday As Date = dtpBirthday.Value.Date
            MessageBox.Show(employee.FirstName & " " & employee.LastName &
                            " — возраст " & employee.CalculateAge(birthday) & " лет.",
                            "Запись сотрудника", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As ArgumentException
            MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
End Class
