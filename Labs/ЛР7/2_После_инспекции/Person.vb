Option Strict On
Option Explicit On

''' <summary>
''' Запись о новом сотруднике: имя, фамилия и расчёт возраста по дате рождения.
''' Версия после инспекции кода (замечания И-1 … И-8 протокола).
''' </summary>
Public Class Person
    Private firstNameValue As String = ""
    Private lastNameValue As String = ""

    ''' <summary>Имя сотрудника. Пустое значение недопустимо.</summary>
    ''' <exception cref="ArgumentException">Имя не заполнено.</exception>
    Public Property FirstName() As String
        Get
            Return firstNameValue
        End Get
        Set(ByVal value As String)
            firstNameValue = ValidateName(value, "Имя")
        End Set
    End Property

    ''' <summary>Фамилия сотрудника. Пустое значение недопустимо.</summary>
    ''' <exception cref="ArgumentException">Фамилия не заполнена.</exception>
    Public Property LastName() As String
        Get
            Return lastNameValue
        End Get
        Set(ByVal value As String)
            lastNameValue = ValidateName(value, "Фамилия")
        End Set
    End Property

    ''' <summary>Вычисляет полное число лет на сегодняшнюю дату.</summary>
    ''' <param name="birthday">Дата рождения.</param>
    Public Function CalculateAge(ByVal birthday As Date) As Integer
        Return CalculateAge(birthday, Date.Today)
    End Function

    ''' <summary>Вычисляет полное число лет на указанную дату (удобно для тестов).</summary>
    ''' <param name="birthday">Дата рождения.</param>
    ''' <param name="onDate">Дата, на которую считается возраст.</param>
    ''' <exception cref="ArgumentOutOfRangeException">Дата рождения позже даты расчёта.</exception>
    Public Function CalculateAge(ByVal birthday As Date, ByVal onDate As Date) As Integer
        If birthday.Date > onDate.Date Then
            Throw New ArgumentOutOfRangeException(NameOf(birthday), "Дата рождения не может быть в будущем.")
        End If
        Dim years As Integer = onDate.Year - birthday.Year
        ' День рождения в текущем году ещё не наступил — год не засчитывается
        If birthday.Date > onDate.Date.AddYears(-years) Then
            years -= 1
        End If
        Return years
    End Function

    Private Shared Function ValidateName(ByVal value As String, ByVal fieldName As String) As String
        If String.IsNullOrWhiteSpace(value) Then
            Throw New ArgumentException("Поле «" & fieldName & "» должно быть заполнено.")
        End If
        Return value.Trim()
    End Function
End Class
