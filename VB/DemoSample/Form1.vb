Imports System.Globalization
Imports Softelvdm.SftDateNET
Imports Softelvdm.SftDateNET.Controls

Public Class Form1

    Private fields() As SftDate

    Public Sub New()
        InitializeComponent()
        fields = New SftDate() {SftDate1, SftDate2, SftDate3, SftDate4, SftDate5, SftDate6, SftDate7, SftDate8, SftDate9}

        ComboCulture.Items.AddRange(New Object() {
            "(Windows setting)",
            "English (United States)",
            "German (Germany)",
            "French (France)",
            "Japanese (Japan), Japanese calendar",
            "Arabic (Saudi Arabia), Hijri calendar",
            "Hebrew (Israel), Hebrew calendar",
            "Thai (Thailand), Buddhist calendar",
            "Persian (Iran), Persian calendar"})
        ComboCulture.SelectedIndex = 0
        FillCombo(ComboDarkMode, GetType(DarkModeEnum), SftCalendar1.DarkMode)
        FillCombo(ComboHighContrast, GetType(HighContrastModeEnum), SftCalendar1.HighContrastMode)
        FillCombo(ComboButtons, GetType(FieldButtonsEnum), SftDate1.Buttons)
        ComboWeekNumbers.Items.AddRange(New Object() {"None", "Culture rule", "ISO 8601"})
        ComboWeekNumbers.SelectedIndex = 0
        FillCombo(ComboFirstDay, GetType(FirstDayOfWeekEnum), SftCalendar1.Calendar.FirstDayOfWeek)
        ShowSelection()
    End Sub

    ' On the .NET Framework, a ComboBox in a container and a NumericUpDown keep their old font when the window moves to a
    ' monitor with another scale. Setting another font and then the inherited one again makes them use the new one.
    Private Sub Form1_DpiChanged(ByVal sender As Object, ByVal e As DpiChangedEventArgs) Handles Me.DpiChanged
        BeginInvoke(New MethodInvoker(
            Sub()
                For Each c As Control In GroupOptions.Controls
                    If Not TypeOf c Is ComboBox AndAlso Not TypeOf c Is NumericUpDown Then Continue For
                    Using other As New Font(Font.FontFamily, Font.Size + 1, Font.Style, Font.Unit)
                        c.Font = other
                        c.Font = Nothing
                    End Using
                Next
            End Sub))
    End Sub

    Private Sub FillCombo(ByVal combo As ComboBox, ByVal enumType As Type, ByVal current As Object)
        For Each value As Object In [Enum].GetValues(enumType)
            combo.Items.Add(value)
        Next
        combo.SelectedItem = current
    End Sub

    ' The options apply to all fields and the calendar; a field's Calendar property defines its dropdown calendar.
    Private Iterator Function AllCalendars() As IEnumerable(Of CalendarClass)
        ' Handles clauses run while InitializeComponent sets the designer values, before the constructor fills fields
        If fields Is Nothing Then Return
        For Each field As SftDate In fields
            Yield field.Calendar
        Next
        Yield SftCalendar1.Calendar
    End Function

    Private Function SelectedCulture() As CultureInfo
        Dim culture As CultureInfo
        Select Case ComboCulture.SelectedIndex
            Case 1
                Return New CultureInfo("en-US")
            Case 2
                Return New CultureInfo("de-DE")
            Case 3
                Return New CultureInfo("fr-FR")
            Case 4
                culture = New CultureInfo("ja-JP")
                culture.DateTimeFormat.Calendar = New JapaneseCalendar()
                Return culture
            Case 5
                Return New CultureInfo("ar-SA")
            Case 6
                culture = New CultureInfo("he-IL")
                culture.DateTimeFormat.Calendar = New HebrewCalendar()
                Return culture
            Case 7
                Return New CultureInfo("th-TH")
            Case 8
                culture = New CultureInfo("fa-IR")
                culture.DateTimeFormat.Calendar = New PersianCalendar()
                Return culture
        End Select
        Return Nothing
    End Function

    Private Sub ComboCulture_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboCulture.SelectedIndexChanged
        If fields Is Nothing Then Return
        Dim culture As CultureInfo = SelectedCulture()
        Dim rtl As RightToLeft = If(culture IsNot Nothing AndAlso culture.TextInfo.IsRightToLeft, RightToLeft.Yes, RightToLeft.No)
        For Each field As SftDate In fields
            field.Culture = culture
            field.RightToLeft = rtl
        Next
        SftCalendar1.Culture = culture
        SftCalendar1.RightToLeft = rtl
        ShowSelection()
    End Sub

    Private Sub ComboDarkMode_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboDarkMode.SelectedIndexChanged
        Dim mode As DarkModeEnum = CType(ComboDarkMode.SelectedItem, DarkModeEnum)
        For Each field As SftDate In fields
            field.DarkMode = mode
        Next
        SftCalendar1.DarkMode = mode
    End Sub

    Private Sub ComboHighContrast_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboHighContrast.SelectedIndexChanged
        Dim mode As HighContrastModeEnum = CType(ComboHighContrast.SelectedItem, HighContrastModeEnum)
        For Each field As SftDate In fields
            field.HighContrastMode = mode
        Next
        SftCalendar1.HighContrastMode = mode
    End Sub

    Private Sub ComboButtons_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboButtons.SelectedIndexChanged
        For Each field As SftDate In fields
            field.Buttons = CType(ComboButtons.SelectedItem, FieldButtonsEnum)
        Next
    End Sub

    Private Sub NumericMonths_ValueChanged(ByVal sender As Object, ByVal e As EventArgs) Handles NumericMonths.ValueChanged
        SftCalendar1.Calendar.MonthsAcross = CInt(NumericMonths.Value)
    End Sub

    Private Sub ComboWeekNumbers_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboWeekNumbers.SelectedIndexChanged
        If fields Is Nothing Then Return
        Dim index As Integer = ComboWeekNumbers.SelectedIndex
        For Each calendar As CalendarClass In AllCalendars()
            calendar.ShowWeekNumbers = index > 0
            calendar.WeekNumberRule = If(index = 2, WeekNumberRuleEnum.Iso8601, WeekNumberRuleEnum.Culture)
        Next
    End Sub

    Private Sub ComboFirstDay_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboFirstDay.SelectedIndexChanged
        For Each calendar As CalendarClass In AllCalendars()
            calendar.FirstDayOfWeek = CType(ComboFirstDay.SelectedItem, FirstDayOfWeekEnum)
        Next
    End Sub

    Private Sub CheckTrailing_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckTrailing.CheckedChanged
        For Each calendar As CalendarClass In AllCalendars()
            calendar.ShowTrailingDates = CheckTrailing.Checked
        Next
    End Sub

    Private Sub CheckToday_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckToday.CheckedChanged
        For Each calendar As CalendarClass In AllCalendars()
            calendar.ShowTodayButton = CheckToday.Checked
        Next
    End Sub

    Private Sub CheckClear_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckClear.CheckedChanged
        For Each calendar As CalendarClass In AllCalendars()
            calendar.ShowClearButton = CheckClear.Checked
        Next
    End Sub

    ' Special dates repeat every year, month or week, and can be bold, colored, disabled or show a tooltip.
    Private Sub CheckHolidays_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckHolidays.CheckedChanged
        Dim year As Integer = DateTime.Today.Year
        Dim monday As DateTime = DateTime.Today.AddDays(-((CInt(DateTime.Today.DayOfWeek) + 6) Mod 7))
        For Each calendar As CalendarClass In AllCalendars()
            calendar.SpecialDates.Clear()
            If CheckHolidays.Checked Then
                Dim day As SpecialDateClass = calendar.SpecialDates.Add(New DateTime(year, 1, 1), RecurrenceEnum.Annually)
                day.Bold = True
                day.ForeColor = Color.Firebrick
                day.ToolTip = "New Year's Day"
                day = calendar.SpecialDates.Add(New DateTime(year, 7, 4), RecurrenceEnum.Annually)
                day.Bold = True
                day.ForeColor = Color.Firebrick
                day.ToolTip = "Independence Day"
                day = calendar.SpecialDates.Add(New DateTime(year, 12, 25), RecurrenceEnum.Annually)
                day.Bold = True
                day.ForeColor = Color.Firebrick
                day.BackColor = Color.MistyRose
                day.ToolTip = "Christmas Day"
                day = calendar.SpecialDates.Add(New DateTime(year, 1, 15), RecurrenceEnum.Monthly)
                day.Bold = False
                day.Enabled = False
                day.ToolTip = "Closed for inventory"
                day = calendar.SpecialDates.Add(monday, RecurrenceEnum.Weekly)
                day.Bold = False
                day.ForeColor = Color.RoyalBlue
                day.ToolTip = "Team meeting"
            End If
        Next
    End Sub

    ' The DayFormatting event can change any day; here weekends without a special date are colored.
    Private Sub AnyControl_DayFormatting(ByVal sender As Object, ByVal e As DayFormattingEventArgs) Handles SftDate1.DayFormatting, SftDate2.DayFormatting, SftDate5.DayFormatting, SftDate6.DayFormatting, SftDate7.DayFormatting, SftDate8.DayFormatting, SftDate9.DayFormatting, SftCalendar1.DayFormatting
        If CheckWeekends.Checked AndAlso e.IsWeekend AndAlso e.SpecialDate Is Nothing Then
            e.ForeColor = Color.IndianRed
        End If
    End Sub

    Private Sub CheckWeekends_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckWeekends.CheckedChanged
        SftCalendar1.RefreshDays()
    End Sub

    Private Sub CheckRange_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckRange.CheckedChanged
        SftCalendar1.SelectionMode = If(CheckRange.Checked, SelectionModeEnum.Range, SelectionModeEnum.Single)
        ShowSelection()
    End Sub

    Private Sub CheckDropOnFocus_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckDropOnFocus.CheckedChanged
        For Each field As SftDate In fields
            field.DropOnFocus = CheckDropOnFocus.Checked
        Next
    End Sub

    Private Sub SftCalendar1_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftCalendar1.ValueChanged, SftCalendar1.RangeChanged
        ShowSelection()
    End Sub

    Private Sub ShowSelection()
        Dim culture As CultureInfo = If(SftCalendar1.Culture, CultureInfo.CurrentCulture)
        Dim text As String
        If SftCalendar1.SelectionMode = SelectionModeEnum.Range Then
            If SftCalendar1.RangeStart.HasValue Then
                Dim last As DateTime = If(SftCalendar1.RangeEnd, SftCalendar1.RangeStart).Value
                text = SftCalendar1.RangeStart.Value.ToString("D", culture) + " - " + last.ToString("D", culture)
            Else
                text = "(none)"
            End If
        Else
            text = If(SftCalendar1.Value.HasValue, SftCalendar1.Value.Value.ToString("D", culture), "(none)")
        End If
        LabelSelection.Text = "Selected: " + text
    End Sub

End Class
