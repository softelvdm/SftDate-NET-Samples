<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.GroupFields = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SftDate1 = New Softelvdm.SftDateNET.SftDate()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SftDate2 = New Softelvdm.SftDateNET.SftDate()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.SftDate3 = New Softelvdm.SftDateNET.SftDate()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.SftDate4 = New Softelvdm.SftDateNET.SftDate()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.SftDate5 = New Softelvdm.SftDateNET.SftDate()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.SftDate6 = New Softelvdm.SftDateNET.SftDate()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.SftDate7 = New Softelvdm.SftDateNET.SftDate()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.SftDate8 = New Softelvdm.SftDateNET.SftDate()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.SftDate9 = New Softelvdm.SftDateNET.SftDate()
        Me.LabelFields = New System.Windows.Forms.Label()
        Me.GroupCalendar = New System.Windows.Forms.GroupBox()
        Me.SftCalendar1 = New Softelvdm.SftDateNET.SftCalendar()
        Me.LabelSelection = New System.Windows.Forms.Label()
        Me.GroupOptions = New System.Windows.Forms.GroupBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.ComboCulture = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.ComboDarkMode = New System.Windows.Forms.ComboBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.ComboHighContrast = New System.Windows.Forms.ComboBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.ComboButtons = New System.Windows.Forms.ComboBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.NumericMonths = New System.Windows.Forms.NumericUpDown()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.ComboWeekNumbers = New System.Windows.Forms.ComboBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.ComboFirstDay = New System.Windows.Forms.ComboBox()
        Me.CheckTrailing = New System.Windows.Forms.CheckBox()
        Me.CheckToday = New System.Windows.Forms.CheckBox()
        Me.CheckClear = New System.Windows.Forms.CheckBox()
        Me.CheckHolidays = New System.Windows.Forms.CheckBox()
        Me.CheckWeekends = New System.Windows.Forms.CheckBox()
        Me.CheckRange = New System.Windows.Forms.CheckBox()
        Me.CheckDropOnFocus = New System.Windows.Forms.CheckBox()
        Me.GroupFields.SuspendLayout()
        CType(Me.SftDate1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDate2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDate3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDate4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDate5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDate6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDate7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDate8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDate9, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupCalendar.SuspendLayout()
        CType(Me.SftCalendar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupOptions.SuspendLayout()
        CType(Me.NumericMonths, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupFields
        '
        Me.GroupFields.Controls.Add(Me.Label1)
        Me.GroupFields.Controls.Add(Me.SftDate1)
        Me.GroupFields.Controls.Add(Me.Label2)
        Me.GroupFields.Controls.Add(Me.SftDate2)
        Me.GroupFields.Controls.Add(Me.Label3)
        Me.GroupFields.Controls.Add(Me.SftDate3)
        Me.GroupFields.Controls.Add(Me.Label4)
        Me.GroupFields.Controls.Add(Me.SftDate4)
        Me.GroupFields.Controls.Add(Me.Label5)
        Me.GroupFields.Controls.Add(Me.SftDate5)
        Me.GroupFields.Controls.Add(Me.Label6)
        Me.GroupFields.Controls.Add(Me.SftDate6)
        Me.GroupFields.Controls.Add(Me.Label7)
        Me.GroupFields.Controls.Add(Me.SftDate7)
        Me.GroupFields.Controls.Add(Me.Label8)
        Me.GroupFields.Controls.Add(Me.SftDate8)
        Me.GroupFields.Controls.Add(Me.Label9)
        Me.GroupFields.Controls.Add(Me.SftDate9)
        Me.GroupFields.Location = New System.Drawing.Point(12, 12)
        Me.GroupFields.Name = "GroupFields"
        Me.GroupFields.Size = New System.Drawing.Size(420, 404)
        Me.GroupFields.TabIndex = 0
        Me.GroupFields.TabStop = False
        Me.GroupFields.Text = "SftDate fields"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(33, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "&Date:"
        '
        'SftDate1
        '
        Me.SftDate1.Contents = CType(resources.GetObject("SftDate1.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftDate1.Location = New System.Drawing.Point(130, 24)
        Me.SftDate1.Name = "SftDate1"
        Me.SftDate1.Size = New System.Drawing.Size(274, 22)
        Me.SftDate1.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 71)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "&Long date:"
        '
        'SftDate2
        '
        Me.SftDate2.Contents = CType(resources.GetObject("SftDate2.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftDate2.Format = Softelvdm.SftDateNET.DateFormatEnum.LongDate
        Me.SftDate2.Location = New System.Drawing.Point(130, 66)
        Me.SftDate2.Name = "SftDate2"
        Me.SftDate2.Size = New System.Drawing.Size(274, 22)
        Me.SftDate2.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 113)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(55, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "&Time (list):"
        '
        'SftDate3
        '
        Me.SftDate3.Contents = CType(resources.GetObject("SftDate3.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftDate3.Format = Softelvdm.SftDateNET.DateFormatEnum.ShortTime
        Me.SftDate3.Location = New System.Drawing.Point(130, 108)
        Me.SftDate3.Name = "SftDate3"
        Me.SftDate3.Size = New System.Drawing.Size(274, 22)
        Me.SftDate3.TabIndex = 5
        Me.SftDate3.TimeInterval = System.TimeSpan.Parse("00:15:00")
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(12, 155)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(68, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Time (&clock):"
        '
        'SftDate4
        '
        Me.SftDate4.Contents = CType(resources.GetObject("SftDate4.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftDate4.Format = Softelvdm.SftDateNET.DateFormatEnum.ShortTime
        Me.SftDate4.Location = New System.Drawing.Point(130, 150)
        Me.SftDate4.Name = "SftDate4"
        Me.SftDate4.Size = New System.Drawing.Size(274, 22)
        Me.SftDate4.TabIndex = 7
        Me.SftDate4.TimeDropDownStyle = Softelvdm.SftDateNET.TimeDropDownStyleEnum.Clock
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(12, 197)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(75, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Date &and time:"
        '
        'SftDate5
        '
        Me.SftDate5.Contents = CType(resources.GetObject("SftDate5.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftDate5.Format = Softelvdm.SftDateNET.DateFormatEnum.ShortDateTime
        Me.SftDate5.Location = New System.Drawing.Point(130, 192)
        Me.SftDate5.Name = "SftDate5"
        Me.SftDate5.Size = New System.Drawing.Size(274, 22)
        Me.SftDate5.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(12, 239)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(42, 13)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "&Range:"
        '
        'SftDate6
        '
        Me.SftDate6.Contents = CType(resources.GetObject("SftDate6.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftDate6.Location = New System.Drawing.Point(130, 234)
        Me.SftDate6.Name = "SftDate6"
        Me.SftDate6.SelectionMode = Softelvdm.SftDateNET.SelectionModeEnum.Range
        Me.SftDate6.Size = New System.Drawing.Size(274, 22)
        Me.SftDate6.TabIndex = 11
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(12, 281)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(77, 13)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "&Optional date:"
        '
        'SftDate7
        '
        Me.SftDate7.Contents = CType(resources.GetObject("SftDate7.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftDate7.Location = New System.Drawing.Point(130, 276)
        Me.SftDate7.Name = "SftDate7"
        Me.SftDate7.ShowCheckBox = True
        Me.SftDate7.Size = New System.Drawing.Size(274, 22)
        Me.SftDate7.TabIndex = 13
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(12, 323)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(77, 13)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "&Empty allowed:"
        '
        'SftDate8
        '
        Me.SftDate8.AllowEmpty = True
        Me.SftDate8.Contents = CType(resources.GetObject("SftDate8.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftDate8.Location = New System.Drawing.Point(130, 318)
        Me.SftDate8.Name = "SftDate8"
        Me.SftDate8.PlaceholderText = "No date"
        Me.SftDate8.ShowClearButton = True
        Me.SftDate8.Size = New System.Drawing.Size(274, 22)
        Me.SftDate8.TabIndex = 15
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(12, 365)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(57, 13)
        Me.Label9.TabIndex = 16
        Me.Label9.Text = "&Free-form:"
        '
        'SftDate9
        '
        Me.SftDate9.Contents = CType(resources.GetObject("SftDate9.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftDate9.EditStyle = Softelvdm.SftDateNET.EditStyleEnum.FreeForm
        Me.SftDate9.Location = New System.Drawing.Point(130, 360)
        Me.SftDate9.Name = "SftDate9"
        Me.SftDate9.Size = New System.Drawing.Size(274, 22)
        Me.SftDate9.TabIndex = 17
        '
        'LabelFields
        '
        Me.LabelFields.Location = New System.Drawing.Point(12, 426)
        Me.LabelFields.Name = "LabelFields"
        Me.LabelFields.Size = New System.Drawing.Size(420, 120)
        Me.LabelFields.TabIndex = 1
        Me.LabelFields.Text = "Type into the parts of a field, change a part with the Up and Down keys or the mouse wheel, and open the dropdown with F4 or Alt+Down. In the dropdown of the date and time field, Tab switches between the calendar and the time. The free-form field parses what you type in the selected culture." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "The options on the right apply to all fields and the calendar."
        '
        'GroupCalendar
        '
        Me.GroupCalendar.Controls.Add(Me.SftCalendar1)
        Me.GroupCalendar.Controls.Add(Me.LabelSelection)
        Me.GroupCalendar.Location = New System.Drawing.Point(444, 12)
        Me.GroupCalendar.Name = "GroupCalendar"
        Me.GroupCalendar.Size = New System.Drawing.Size(900, 316)
        Me.GroupCalendar.TabIndex = 2
        Me.GroupCalendar.TabStop = False
        Me.GroupCalendar.Text = "SftCalendar"
        '
        'SftCalendar1
        '
        Me.SftCalendar1.Calendar.MonthsAcross = 2
        Me.SftCalendar1.Contents = CType(resources.GetObject("SftCalendar1.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftCalendar1.Location = New System.Drawing.Point(12, 24)
        Me.SftCalendar1.Name = "SftCalendar1"
        Me.SftCalendar1.TabIndex = 0
        '
        'LabelSelection
        '
        Me.LabelSelection.AutoSize = True
        Me.LabelSelection.Location = New System.Drawing.Point(12, 290)
        Me.LabelSelection.Name = "LabelSelection"
        Me.LabelSelection.Size = New System.Drawing.Size(52, 13)
        Me.LabelSelection.TabIndex = 1
        Me.LabelSelection.Text = "Selected:"
        '
        'GroupOptions
        '
        Me.GroupOptions.Controls.Add(Me.Label10)
        Me.GroupOptions.Controls.Add(Me.ComboCulture)
        Me.GroupOptions.Controls.Add(Me.Label11)
        Me.GroupOptions.Controls.Add(Me.ComboDarkMode)
        Me.GroupOptions.Controls.Add(Me.Label12)
        Me.GroupOptions.Controls.Add(Me.ComboHighContrast)
        Me.GroupOptions.Controls.Add(Me.Label13)
        Me.GroupOptions.Controls.Add(Me.ComboButtons)
        Me.GroupOptions.Controls.Add(Me.Label14)
        Me.GroupOptions.Controls.Add(Me.NumericMonths)
        Me.GroupOptions.Controls.Add(Me.Label15)
        Me.GroupOptions.Controls.Add(Me.ComboWeekNumbers)
        Me.GroupOptions.Controls.Add(Me.Label16)
        Me.GroupOptions.Controls.Add(Me.ComboFirstDay)
        Me.GroupOptions.Controls.Add(Me.CheckTrailing)
        Me.GroupOptions.Controls.Add(Me.CheckToday)
        Me.GroupOptions.Controls.Add(Me.CheckClear)
        Me.GroupOptions.Controls.Add(Me.CheckHolidays)
        Me.GroupOptions.Controls.Add(Me.CheckWeekends)
        Me.GroupOptions.Controls.Add(Me.CheckRange)
        Me.GroupOptions.Controls.Add(Me.CheckDropOnFocus)
        Me.GroupOptions.Location = New System.Drawing.Point(444, 336)
        Me.GroupOptions.Name = "GroupOptions"
        Me.GroupOptions.Size = New System.Drawing.Size(900, 236)
        Me.GroupOptions.TabIndex = 3
        Me.GroupOptions.TabStop = False
        Me.GroupOptions.Text = "Options"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(12, 27)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(43, 13)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "C&ulture:"
        '
        'ComboCulture
        '
        Me.ComboCulture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboCulture.FormattingEnabled = True
        Me.ComboCulture.Location = New System.Drawing.Point(120, 24)
        Me.ComboCulture.Name = "ComboCulture"
        Me.ComboCulture.Size = New System.Drawing.Size(220, 21)
        Me.ComboCulture.TabIndex = 1
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(12, 57)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(59, 13)
        Me.Label11.TabIndex = 2
        Me.Label11.Text = "Dar&k mode:"
        '
        'ComboDarkMode
        '
        Me.ComboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboDarkMode.FormattingEnabled = True
        Me.ComboDarkMode.Location = New System.Drawing.Point(120, 54)
        Me.ComboDarkMode.Name = "ComboDarkMode"
        Me.ComboDarkMode.Size = New System.Drawing.Size(120, 21)
        Me.ComboDarkMode.TabIndex = 3
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(12, 87)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(72, 13)
        Me.Label12.TabIndex = 4
        Me.Label12.Text = "&High contrast:"
        '
        'ComboHighContrast
        '
        Me.ComboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboHighContrast.FormattingEnabled = True
        Me.ComboHighContrast.Location = New System.Drawing.Point(120, 84)
        Me.ComboHighContrast.Name = "ComboHighContrast"
        Me.ComboHighContrast.Size = New System.Drawing.Size(120, 21)
        Me.ComboHighContrast.TabIndex = 5
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(12, 117)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(46, 13)
        Me.Label13.TabIndex = 6
        Me.Label13.Text = "&Buttons:"
        '
        'ComboButtons
        '
        Me.ComboButtons.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboButtons.FormattingEnabled = True
        Me.ComboButtons.Location = New System.Drawing.Point(120, 114)
        Me.ComboButtons.Name = "ComboButtons"
        Me.ComboButtons.Size = New System.Drawing.Size(160, 21)
        Me.ComboButtons.TabIndex = 7
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(12, 147)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(83, 13)
        Me.Label14.TabIndex = 8
        Me.Label14.Text = "Calendar &months:"
        '
        'NumericMonths
        '
        Me.NumericMonths.Location = New System.Drawing.Point(120, 145)
        Me.NumericMonths.Maximum = New Decimal(New Integer() {3, 0, 0, 0})
        Me.NumericMonths.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumericMonths.Name = "NumericMonths"
        Me.NumericMonths.Size = New System.Drawing.Size(50, 20)
        Me.NumericMonths.TabIndex = 9
        Me.NumericMonths.Value = New Decimal(New Integer() {2, 0, 0, 0})
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(12, 177)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(80, 13)
        Me.Label15.TabIndex = 10
        Me.Label15.Text = "&Week numbers:"
        '
        'ComboWeekNumbers
        '
        Me.ComboWeekNumbers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboWeekNumbers.FormattingEnabled = True
        Me.ComboWeekNumbers.Location = New System.Drawing.Point(120, 174)
        Me.ComboWeekNumbers.Name = "ComboWeekNumbers"
        Me.ComboWeekNumbers.Size = New System.Drawing.Size(120, 21)
        Me.ComboWeekNumbers.TabIndex = 11
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(12, 207)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(98, 13)
        Me.Label16.TabIndex = 12
        Me.Label16.Text = "First da&y of week:"
        '
        'ComboFirstDay
        '
        Me.ComboFirstDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboFirstDay.FormattingEnabled = True
        Me.ComboFirstDay.Location = New System.Drawing.Point(120, 204)
        Me.ComboFirstDay.Name = "ComboFirstDay"
        Me.ComboFirstDay.Size = New System.Drawing.Size(120, 21)
        Me.ComboFirstDay.TabIndex = 13
        '
        'CheckTrailing
        '
        Me.CheckTrailing.AutoSize = True
        Me.CheckTrailing.Checked = True
        Me.CheckTrailing.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckTrailing.Location = New System.Drawing.Point(370, 26)
        Me.CheckTrailing.Name = "CheckTrailing"
        Me.CheckTrailing.Size = New System.Drawing.Size(165, 17)
        Me.CheckTrailing.TabIndex = 14
        Me.CheckTrailing.Text = "Days of other months (&trailing)"
        Me.CheckTrailing.UseVisualStyleBackColor = True
        '
        'CheckToday
        '
        Me.CheckToday.AutoSize = True
        Me.CheckToday.Checked = True
        Me.CheckToday.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckToday.Location = New System.Drawing.Point(370, 54)
        Me.CheckToday.Name = "CheckToday"
        Me.CheckToday.Size = New System.Drawing.Size(91, 17)
        Me.CheckToday.TabIndex = 15
        Me.CheckToday.Text = "Today butto&n"
        Me.CheckToday.UseVisualStyleBackColor = True
        '
        'CheckClear
        '
        Me.CheckClear.AutoSize = True
        Me.CheckClear.Location = New System.Drawing.Point(370, 82)
        Me.CheckClear.Name = "CheckClear"
        Me.CheckClear.Size = New System.Drawing.Size(86, 17)
        Me.CheckClear.TabIndex = 16
        Me.CheckClear.Text = "Clear button"
        Me.CheckClear.UseVisualStyleBackColor = True
        '
        'CheckHolidays
        '
        Me.CheckHolidays.AutoSize = True
        Me.CheckHolidays.Location = New System.Drawing.Point(370, 110)
        Me.CheckHolidays.Name = "CheckHolidays"
        Me.CheckHolidays.Size = New System.Drawing.Size(162, 17)
        Me.CheckHolidays.TabIndex = 17
        Me.CheckHolidays.Text = "Holidays (s&pecial dates)"
        Me.CheckHolidays.UseVisualStyleBackColor = True
        '
        'CheckWeekends
        '
        Me.CheckWeekends.AutoSize = True
        Me.CheckWeekends.Location = New System.Drawing.Point(370, 138)
        Me.CheckWeekends.Name = "CheckWeekends"
        Me.CheckWeekends.Size = New System.Drawing.Size(214, 17)
        Me.CheckWeekends.TabIndex = 18
        Me.CheckWeekends.Text = "Color weekends (DayFormatting e&vent)"
        Me.CheckWeekends.UseVisualStyleBackColor = True
        '
        'CheckRange
        '
        Me.CheckRange.AutoSize = True
        Me.CheckRange.Location = New System.Drawing.Point(370, 166)
        Me.CheckRange.Name = "CheckRange"
        Me.CheckRange.Size = New System.Drawing.Size(162, 17)
        Me.CheckRange.TabIndex = 19
        Me.CheckRange.Text = "Calendar selects a ran&ge"
        Me.CheckRange.UseVisualStyleBackColor = True
        '
        'CheckDropOnFocus
        '
        Me.CheckDropOnFocus.AutoSize = True
        Me.CheckDropOnFocus.Location = New System.Drawing.Point(370, 194)
        Me.CheckDropOnFocus.Name = "CheckDropOnFocus"
        Me.CheckDropOnFocus.Size = New System.Drawing.Size(196, 17)
        Me.CheckDropOnFocus.TabIndex = 20
        Me.CheckDropOnFocus.Text = "Open the dropdown on focus (&i)"
        Me.CheckDropOnFocus.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1356, 584)
        Me.Controls.Add(Me.GroupFields)
        Me.Controls.Add(Me.LabelFields)
        Me.Controls.Add(Me.GroupCalendar)
        Me.Controls.Add(Me.GroupOptions)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.Text = "SftDate/NET 3.0 - Demo Sample"
        Me.GroupFields.ResumeLayout(False)
        Me.GroupFields.PerformLayout()
        CType(Me.SftDate1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDate2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDate3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDate4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDate5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDate6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDate7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDate8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDate9, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupCalendar.ResumeLayout(False)
        Me.GroupCalendar.PerformLayout()
        CType(Me.SftCalendar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupOptions.ResumeLayout(False)
        Me.GroupOptions.PerformLayout()
        CType(Me.NumericMonths, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupFields As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents SftDate1 As Softelvdm.SftDateNET.SftDate
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents SftDate2 As Softelvdm.SftDateNET.SftDate
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents SftDate3 As Softelvdm.SftDateNET.SftDate
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents SftDate4 As Softelvdm.SftDateNET.SftDate
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents SftDate5 As Softelvdm.SftDateNET.SftDate
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents SftDate6 As Softelvdm.SftDateNET.SftDate
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents SftDate7 As Softelvdm.SftDateNET.SftDate
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents SftDate8 As Softelvdm.SftDateNET.SftDate
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents SftDate9 As Softelvdm.SftDateNET.SftDate
    Friend WithEvents LabelFields As System.Windows.Forms.Label
    Friend WithEvents GroupCalendar As System.Windows.Forms.GroupBox
    Friend WithEvents SftCalendar1 As Softelvdm.SftDateNET.SftCalendar
    Friend WithEvents LabelSelection As System.Windows.Forms.Label
    Friend WithEvents GroupOptions As System.Windows.Forms.GroupBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents ComboCulture As System.Windows.Forms.ComboBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents ComboDarkMode As System.Windows.Forms.ComboBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents ComboHighContrast As System.Windows.Forms.ComboBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents ComboButtons As System.Windows.Forms.ComboBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents NumericMonths As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents ComboWeekNumbers As System.Windows.Forms.ComboBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents ComboFirstDay As System.Windows.Forms.ComboBox
    Friend WithEvents CheckTrailing As System.Windows.Forms.CheckBox
    Friend WithEvents CheckToday As System.Windows.Forms.CheckBox
    Friend WithEvents CheckClear As System.Windows.Forms.CheckBox
    Friend WithEvents CheckHolidays As System.Windows.Forms.CheckBox
    Friend WithEvents CheckWeekends As System.Windows.Forms.CheckBox
    Friend WithEvents CheckRange As System.Windows.Forms.CheckBox
    Friend WithEvents CheckDropOnFocus As System.Windows.Forms.CheckBox

End Class
