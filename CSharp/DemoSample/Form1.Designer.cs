namespace DemoSample {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.groupFields = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.sftDate1 = new Softelvdm.SftDateNET.SftDate();
            this.label2 = new System.Windows.Forms.Label();
            this.sftDate2 = new Softelvdm.SftDateNET.SftDate();
            this.label3 = new System.Windows.Forms.Label();
            this.sftDate3 = new Softelvdm.SftDateNET.SftDate();
            this.label4 = new System.Windows.Forms.Label();
            this.sftDate4 = new Softelvdm.SftDateNET.SftDate();
            this.label5 = new System.Windows.Forms.Label();
            this.sftDate5 = new Softelvdm.SftDateNET.SftDate();
            this.label6 = new System.Windows.Forms.Label();
            this.sftDate6 = new Softelvdm.SftDateNET.SftDate();
            this.label7 = new System.Windows.Forms.Label();
            this.sftDate7 = new Softelvdm.SftDateNET.SftDate();
            this.label8 = new System.Windows.Forms.Label();
            this.sftDate8 = new Softelvdm.SftDateNET.SftDate();
            this.label9 = new System.Windows.Forms.Label();
            this.sftDate9 = new Softelvdm.SftDateNET.SftDate();
            this.labelFields = new System.Windows.Forms.Label();
            this.groupCalendar = new System.Windows.Forms.GroupBox();
            this.sftCalendar1 = new Softelvdm.SftDateNET.SftCalendar();
            this.labelSelection = new System.Windows.Forms.Label();
            this.groupOptions = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.comboCulture = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.comboDarkMode = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.comboHighContrast = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.comboButtons = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.numericMonths = new System.Windows.Forms.NumericUpDown();
            this.label15 = new System.Windows.Forms.Label();
            this.comboWeekNumbers = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.comboFirstDay = new System.Windows.Forms.ComboBox();
            this.checkTrailing = new System.Windows.Forms.CheckBox();
            this.checkToday = new System.Windows.Forms.CheckBox();
            this.checkClear = new System.Windows.Forms.CheckBox();
            this.checkHolidays = new System.Windows.Forms.CheckBox();
            this.checkWeekends = new System.Windows.Forms.CheckBox();
            this.checkRange = new System.Windows.Forms.CheckBox();
            this.checkDropOnFocus = new System.Windows.Forms.CheckBox();
            this.groupFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate9)).BeginInit();
            this.groupCalendar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sftCalendar1)).BeginInit();
            this.groupOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericMonths)).BeginInit();
            this.SuspendLayout();
            //
            // groupFields
            //
            this.groupFields.Controls.Add(this.label1);
            this.groupFields.Controls.Add(this.sftDate1);
            this.groupFields.Controls.Add(this.label2);
            this.groupFields.Controls.Add(this.sftDate2);
            this.groupFields.Controls.Add(this.label3);
            this.groupFields.Controls.Add(this.sftDate3);
            this.groupFields.Controls.Add(this.label4);
            this.groupFields.Controls.Add(this.sftDate4);
            this.groupFields.Controls.Add(this.label5);
            this.groupFields.Controls.Add(this.sftDate5);
            this.groupFields.Controls.Add(this.label6);
            this.groupFields.Controls.Add(this.sftDate6);
            this.groupFields.Controls.Add(this.label7);
            this.groupFields.Controls.Add(this.sftDate7);
            this.groupFields.Controls.Add(this.label8);
            this.groupFields.Controls.Add(this.sftDate8);
            this.groupFields.Controls.Add(this.label9);
            this.groupFields.Controls.Add(this.sftDate9);
            this.groupFields.Location = new System.Drawing.Point(12, 12);
            this.groupFields.Name = "groupFields";
            this.groupFields.Size = new System.Drawing.Size(420, 404);
            this.groupFields.TabIndex = 0;
            this.groupFields.TabStop = false;
            this.groupFields.Text = "SftDate fields";
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "&Date:";
            //
            // sftDate1
            //
            this.sftDate1.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftDate1.Contents")));
            this.sftDate1.DayFormatting += new Softelvdm.SftDateNET.DayFormattingEventHandler(this.AnyControl_DayFormatting);
            this.sftDate1.Location = new System.Drawing.Point(130, 24);
            this.sftDate1.Name = "sftDate1";
            this.sftDate1.Size = new System.Drawing.Size(274, 22);
            this.sftDate1.TabIndex = 1;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "&Long date:";
            //
            // sftDate2
            //
            this.sftDate2.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftDate2.Contents")));
            this.sftDate2.DayFormatting += new Softelvdm.SftDateNET.DayFormattingEventHandler(this.AnyControl_DayFormatting);
            this.sftDate2.Format = Softelvdm.SftDateNET.DateFormatEnum.LongDate;
            this.sftDate2.Location = new System.Drawing.Point(130, 66);
            this.sftDate2.Name = "sftDate2";
            this.sftDate2.Size = new System.Drawing.Size(274, 22);
            this.sftDate2.TabIndex = 3;
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "&Time (list):";
            //
            // sftDate3
            //
            this.sftDate3.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftDate3.Contents")));
            this.sftDate3.Format = Softelvdm.SftDateNET.DateFormatEnum.ShortTime;
            this.sftDate3.Location = new System.Drawing.Point(130, 108);
            this.sftDate3.Name = "sftDate3";
            this.sftDate3.Size = new System.Drawing.Size(274, 22);
            this.sftDate3.TabIndex = 5;
            this.sftDate3.TimeInterval = System.TimeSpan.Parse("00:15:00");
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 155);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Time (&clock):";
            //
            // sftDate4
            //
            this.sftDate4.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftDate4.Contents")));
            this.sftDate4.Format = Softelvdm.SftDateNET.DateFormatEnum.ShortTime;
            this.sftDate4.Location = new System.Drawing.Point(130, 150);
            this.sftDate4.Name = "sftDate4";
            this.sftDate4.Size = new System.Drawing.Size(274, 22);
            this.sftDate4.TabIndex = 7;
            this.sftDate4.TimeDropDownStyle = Softelvdm.SftDateNET.TimeDropDownStyleEnum.Clock;
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 197);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Date &and time:";
            //
            // sftDate5
            //
            this.sftDate5.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftDate5.Contents")));
            this.sftDate5.DayFormatting += new Softelvdm.SftDateNET.DayFormattingEventHandler(this.AnyControl_DayFormatting);
            this.sftDate5.Format = Softelvdm.SftDateNET.DateFormatEnum.ShortDateTime;
            this.sftDate5.Location = new System.Drawing.Point(130, 192);
            this.sftDate5.Name = "sftDate5";
            this.sftDate5.Size = new System.Drawing.Size(274, 22);
            this.sftDate5.TabIndex = 9;
            //
            // label6
            //
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 239);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "&Range:";
            //
            // sftDate6
            //
            this.sftDate6.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftDate6.Contents")));
            this.sftDate6.DayFormatting += new Softelvdm.SftDateNET.DayFormattingEventHandler(this.AnyControl_DayFormatting);
            this.sftDate6.Location = new System.Drawing.Point(130, 234);
            this.sftDate6.Name = "sftDate6";
            this.sftDate6.SelectionMode = Softelvdm.SftDateNET.SelectionModeEnum.Range;
            this.sftDate6.Size = new System.Drawing.Size(274, 22);
            this.sftDate6.TabIndex = 11;
            //
            // label7
            //
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 281);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "&Optional date:";
            //
            // sftDate7
            //
            this.sftDate7.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftDate7.Contents")));
            this.sftDate7.DayFormatting += new Softelvdm.SftDateNET.DayFormattingEventHandler(this.AnyControl_DayFormatting);
            this.sftDate7.Location = new System.Drawing.Point(130, 276);
            this.sftDate7.Name = "sftDate7";
            this.sftDate7.ShowCheckBox = true;
            this.sftDate7.Size = new System.Drawing.Size(274, 22);
            this.sftDate7.TabIndex = 13;
            //
            // label8
            //
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 323);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(77, 13);
            this.label8.TabIndex = 14;
            this.label8.Text = "&Empty allowed:";
            //
            // sftDate8
            //
            this.sftDate8.AllowEmpty = true;
            this.sftDate8.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftDate8.Contents")));
            this.sftDate8.DayFormatting += new Softelvdm.SftDateNET.DayFormattingEventHandler(this.AnyControl_DayFormatting);
            this.sftDate8.Location = new System.Drawing.Point(130, 318);
            this.sftDate8.Name = "sftDate8";
            this.sftDate8.PlaceholderText = "No date";
            this.sftDate8.ShowClearButton = true;
            this.sftDate8.Size = new System.Drawing.Size(274, 22);
            this.sftDate8.TabIndex = 15;
            //
            // label9
            //
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 365);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(57, 13);
            this.label9.TabIndex = 16;
            this.label9.Text = "&Free-form:";
            //
            // sftDate9
            //
            this.sftDate9.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftDate9.Contents")));
            this.sftDate9.DayFormatting += new Softelvdm.SftDateNET.DayFormattingEventHandler(this.AnyControl_DayFormatting);
            this.sftDate9.EditStyle = Softelvdm.SftDateNET.EditStyleEnum.FreeForm;
            this.sftDate9.Location = new System.Drawing.Point(130, 360);
            this.sftDate9.Name = "sftDate9";
            this.sftDate9.Size = new System.Drawing.Size(274, 22);
            this.sftDate9.TabIndex = 17;
            //
            // labelFields
            //
            this.labelFields.Location = new System.Drawing.Point(12, 426);
            this.labelFields.Name = "labelFields";
            this.labelFields.Size = new System.Drawing.Size(420, 120);
            this.labelFields.TabIndex = 1;
            this.labelFields.Text = "Type into the parts of a field, change a part with the Up and Down keys or the mouse wheel, and open the dropdown with F4 or Alt+Down. In the dropdown of the date and time field, Tab switches between the calendar and the time. The free-form field parses what you type in the selected culture.\r\n\r\nThe options on the right apply to all fields and the calendar.";
            //
            // groupCalendar
            //
            this.groupCalendar.Controls.Add(this.sftCalendar1);
            this.groupCalendar.Controls.Add(this.labelSelection);
            this.groupCalendar.Location = new System.Drawing.Point(444, 12);
            this.groupCalendar.Name = "groupCalendar";
            this.groupCalendar.Size = new System.Drawing.Size(900, 316);
            this.groupCalendar.TabIndex = 2;
            this.groupCalendar.TabStop = false;
            this.groupCalendar.Text = "SftCalendar";
            //
            // sftCalendar1
            //
            this.sftCalendar1.Calendar.MonthsAcross = 2;
            this.sftCalendar1.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftCalendar1.Contents")));
            this.sftCalendar1.DayFormatting += new Softelvdm.SftDateNET.DayFormattingEventHandler(this.AnyControl_DayFormatting);
            this.sftCalendar1.Location = new System.Drawing.Point(12, 24);
            this.sftCalendar1.Name = "sftCalendar1";
            this.sftCalendar1.RangeChanged += new System.EventHandler(this.sftCalendar1_SelectionChanged);
            this.sftCalendar1.TabIndex = 0;
            this.sftCalendar1.ValueChanged += new System.EventHandler(this.sftCalendar1_SelectionChanged);
            //
            // labelSelection
            //
            this.labelSelection.AutoSize = true;
            this.labelSelection.Location = new System.Drawing.Point(12, 290);
            this.labelSelection.Name = "labelSelection";
            this.labelSelection.Size = new System.Drawing.Size(52, 13);
            this.labelSelection.TabIndex = 1;
            this.labelSelection.Text = "Selected:";
            //
            // groupOptions
            //
            this.groupOptions.Controls.Add(this.label10);
            this.groupOptions.Controls.Add(this.comboCulture);
            this.groupOptions.Controls.Add(this.label11);
            this.groupOptions.Controls.Add(this.comboDarkMode);
            this.groupOptions.Controls.Add(this.label12);
            this.groupOptions.Controls.Add(this.comboHighContrast);
            this.groupOptions.Controls.Add(this.label13);
            this.groupOptions.Controls.Add(this.comboButtons);
            this.groupOptions.Controls.Add(this.label14);
            this.groupOptions.Controls.Add(this.numericMonths);
            this.groupOptions.Controls.Add(this.label15);
            this.groupOptions.Controls.Add(this.comboWeekNumbers);
            this.groupOptions.Controls.Add(this.label16);
            this.groupOptions.Controls.Add(this.comboFirstDay);
            this.groupOptions.Controls.Add(this.checkTrailing);
            this.groupOptions.Controls.Add(this.checkToday);
            this.groupOptions.Controls.Add(this.checkClear);
            this.groupOptions.Controls.Add(this.checkHolidays);
            this.groupOptions.Controls.Add(this.checkWeekends);
            this.groupOptions.Controls.Add(this.checkRange);
            this.groupOptions.Controls.Add(this.checkDropOnFocus);
            this.groupOptions.Location = new System.Drawing.Point(444, 336);
            this.groupOptions.Name = "groupOptions";
            this.groupOptions.Size = new System.Drawing.Size(900, 236);
            this.groupOptions.TabIndex = 3;
            this.groupOptions.TabStop = false;
            this.groupOptions.Text = "Options";
            //
            // label10
            //
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(12, 27);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(43, 13);
            this.label10.TabIndex = 0;
            this.label10.Text = "C&ulture:";
            //
            // comboCulture
            //
            this.comboCulture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCulture.FormattingEnabled = true;
            this.comboCulture.Location = new System.Drawing.Point(120, 24);
            this.comboCulture.Name = "comboCulture";
            this.comboCulture.Size = new System.Drawing.Size(220, 21);
            this.comboCulture.TabIndex = 1;
            this.comboCulture.SelectedIndexChanged += new System.EventHandler(this.comboCulture_SelectedIndexChanged);
            //
            // label11
            //
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(12, 57);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(59, 13);
            this.label11.TabIndex = 2;
            this.label11.Text = "Dar&k mode:";
            //
            // comboDarkMode
            //
            this.comboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDarkMode.FormattingEnabled = true;
            this.comboDarkMode.Location = new System.Drawing.Point(120, 54);
            this.comboDarkMode.Name = "comboDarkMode";
            this.comboDarkMode.Size = new System.Drawing.Size(120, 21);
            this.comboDarkMode.TabIndex = 3;
            this.comboDarkMode.SelectedIndexChanged += new System.EventHandler(this.comboDarkMode_SelectedIndexChanged);
            //
            // label12
            //
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(12, 87);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(72, 13);
            this.label12.TabIndex = 4;
            this.label12.Text = "&High contrast:";
            //
            // comboHighContrast
            //
            this.comboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHighContrast.FormattingEnabled = true;
            this.comboHighContrast.Location = new System.Drawing.Point(120, 84);
            this.comboHighContrast.Name = "comboHighContrast";
            this.comboHighContrast.Size = new System.Drawing.Size(120, 21);
            this.comboHighContrast.TabIndex = 5;
            this.comboHighContrast.SelectedIndexChanged += new System.EventHandler(this.comboHighContrast_SelectedIndexChanged);
            //
            // label13
            //
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(12, 117);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(46, 13);
            this.label13.TabIndex = 6;
            this.label13.Text = "&Buttons:";
            //
            // comboButtons
            //
            this.comboButtons.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboButtons.FormattingEnabled = true;
            this.comboButtons.Location = new System.Drawing.Point(120, 114);
            this.comboButtons.Name = "comboButtons";
            this.comboButtons.Size = new System.Drawing.Size(160, 21);
            this.comboButtons.TabIndex = 7;
            this.comboButtons.SelectedIndexChanged += new System.EventHandler(this.comboButtons_SelectedIndexChanged);
            //
            // label14
            //
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(12, 147);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(83, 13);
            this.label14.TabIndex = 8;
            this.label14.Text = "Calendar &months:";
            //
            // numericMonths
            //
            this.numericMonths.Location = new System.Drawing.Point(120, 145);
            this.numericMonths.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            this.numericMonths.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericMonths.Name = "numericMonths";
            this.numericMonths.Size = new System.Drawing.Size(50, 20);
            this.numericMonths.TabIndex = 9;
            this.numericMonths.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numericMonths.ValueChanged += new System.EventHandler(this.numericMonths_ValueChanged);
            //
            // label15
            //
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(12, 177);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(80, 13);
            this.label15.TabIndex = 10;
            this.label15.Text = "&Week numbers:";
            //
            // comboWeekNumbers
            //
            this.comboWeekNumbers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboWeekNumbers.FormattingEnabled = true;
            this.comboWeekNumbers.Location = new System.Drawing.Point(120, 174);
            this.comboWeekNumbers.Name = "comboWeekNumbers";
            this.comboWeekNumbers.Size = new System.Drawing.Size(120, 21);
            this.comboWeekNumbers.TabIndex = 11;
            this.comboWeekNumbers.SelectedIndexChanged += new System.EventHandler(this.comboWeekNumbers_SelectedIndexChanged);
            //
            // label16
            //
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(12, 207);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(98, 13);
            this.label16.TabIndex = 12;
            this.label16.Text = "First da&y of week:";
            //
            // comboFirstDay
            //
            this.comboFirstDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFirstDay.FormattingEnabled = true;
            this.comboFirstDay.Location = new System.Drawing.Point(120, 204);
            this.comboFirstDay.Name = "comboFirstDay";
            this.comboFirstDay.Size = new System.Drawing.Size(120, 21);
            this.comboFirstDay.TabIndex = 13;
            this.comboFirstDay.SelectedIndexChanged += new System.EventHandler(this.comboFirstDay_SelectedIndexChanged);
            //
            // checkTrailing
            //
            this.checkTrailing.AutoSize = true;
            this.checkTrailing.Checked = true;
            this.checkTrailing.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkTrailing.Location = new System.Drawing.Point(370, 26);
            this.checkTrailing.Name = "checkTrailing";
            this.checkTrailing.Size = new System.Drawing.Size(165, 17);
            this.checkTrailing.TabIndex = 14;
            this.checkTrailing.Text = "Days of other months (&trailing)";
            this.checkTrailing.UseVisualStyleBackColor = true;
            this.checkTrailing.CheckedChanged += new System.EventHandler(this.checkTrailing_CheckedChanged);
            //
            // checkToday
            //
            this.checkToday.AutoSize = true;
            this.checkToday.Checked = true;
            this.checkToday.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkToday.Location = new System.Drawing.Point(370, 54);
            this.checkToday.Name = "checkToday";
            this.checkToday.Size = new System.Drawing.Size(91, 17);
            this.checkToday.TabIndex = 15;
            this.checkToday.Text = "Today butto&n";
            this.checkToday.UseVisualStyleBackColor = true;
            this.checkToday.CheckedChanged += new System.EventHandler(this.checkToday_CheckedChanged);
            //
            // checkClear
            //
            this.checkClear.AutoSize = true;
            this.checkClear.Location = new System.Drawing.Point(370, 82);
            this.checkClear.Name = "checkClear";
            this.checkClear.Size = new System.Drawing.Size(86, 17);
            this.checkClear.TabIndex = 16;
            this.checkClear.Text = "Clear button";
            this.checkClear.UseVisualStyleBackColor = true;
            this.checkClear.CheckedChanged += new System.EventHandler(this.checkClear_CheckedChanged);
            //
            // checkHolidays
            //
            this.checkHolidays.AutoSize = true;
            this.checkHolidays.Location = new System.Drawing.Point(370, 110);
            this.checkHolidays.Name = "checkHolidays";
            this.checkHolidays.Size = new System.Drawing.Size(162, 17);
            this.checkHolidays.TabIndex = 17;
            this.checkHolidays.Text = "Holidays (s&pecial dates)";
            this.checkHolidays.UseVisualStyleBackColor = true;
            this.checkHolidays.CheckedChanged += new System.EventHandler(this.checkHolidays_CheckedChanged);
            //
            // checkWeekends
            //
            this.checkWeekends.AutoSize = true;
            this.checkWeekends.Location = new System.Drawing.Point(370, 138);
            this.checkWeekends.Name = "checkWeekends";
            this.checkWeekends.Size = new System.Drawing.Size(214, 17);
            this.checkWeekends.TabIndex = 18;
            this.checkWeekends.Text = "Color weekends (DayFormatting e&vent)";
            this.checkWeekends.UseVisualStyleBackColor = true;
            this.checkWeekends.CheckedChanged += new System.EventHandler(this.checkWeekends_CheckedChanged);
            //
            // checkRange
            //
            this.checkRange.AutoSize = true;
            this.checkRange.Location = new System.Drawing.Point(370, 166);
            this.checkRange.Name = "checkRange";
            this.checkRange.Size = new System.Drawing.Size(162, 17);
            this.checkRange.TabIndex = 19;
            this.checkRange.Text = "Calendar selects a ran&ge";
            this.checkRange.UseVisualStyleBackColor = true;
            this.checkRange.CheckedChanged += new System.EventHandler(this.checkRange_CheckedChanged);
            //
            // checkDropOnFocus
            //
            this.checkDropOnFocus.AutoSize = true;
            this.checkDropOnFocus.Location = new System.Drawing.Point(370, 194);
            this.checkDropOnFocus.Name = "checkDropOnFocus";
            this.checkDropOnFocus.Size = new System.Drawing.Size(196, 17);
            this.checkDropOnFocus.TabIndex = 20;
            this.checkDropOnFocus.Text = "Open the dropdown on focus (&i)";
            this.checkDropOnFocus.UseVisualStyleBackColor = true;
            this.checkDropOnFocus.CheckedChanged += new System.EventHandler(this.checkDropOnFocus_CheckedChanged);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1356, 584);
            this.Controls.Add(this.groupFields);
            this.Controls.Add(this.labelFields);
            this.Controls.Add(this.groupCalendar);
            this.Controls.Add(this.groupOptions);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "SftDate/NET 3.0 - Demo Sample";
            this.groupFields.ResumeLayout(false);
            this.groupFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate9)).EndInit();
            this.groupCalendar.ResumeLayout(false);
            this.groupCalendar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sftCalendar1)).EndInit();
            this.groupOptions.ResumeLayout(false);
            this.groupOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericMonths)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupFields;
        private System.Windows.Forms.Label label1;
        private Softelvdm.SftDateNET.SftDate sftDate1;
        private System.Windows.Forms.Label label2;
        private Softelvdm.SftDateNET.SftDate sftDate2;
        private System.Windows.Forms.Label label3;
        private Softelvdm.SftDateNET.SftDate sftDate3;
        private System.Windows.Forms.Label label4;
        private Softelvdm.SftDateNET.SftDate sftDate4;
        private System.Windows.Forms.Label label5;
        private Softelvdm.SftDateNET.SftDate sftDate5;
        private System.Windows.Forms.Label label6;
        private Softelvdm.SftDateNET.SftDate sftDate6;
        private System.Windows.Forms.Label label7;
        private Softelvdm.SftDateNET.SftDate sftDate7;
        private System.Windows.Forms.Label label8;
        private Softelvdm.SftDateNET.SftDate sftDate8;
        private System.Windows.Forms.Label label9;
        private Softelvdm.SftDateNET.SftDate sftDate9;
        private System.Windows.Forms.Label labelFields;
        private System.Windows.Forms.GroupBox groupCalendar;
        private Softelvdm.SftDateNET.SftCalendar sftCalendar1;
        private System.Windows.Forms.Label labelSelection;
        private System.Windows.Forms.GroupBox groupOptions;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox comboCulture;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox comboDarkMode;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox comboHighContrast;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox comboButtons;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown numericMonths;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox comboWeekNumbers;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox comboFirstDay;
        private System.Windows.Forms.CheckBox checkTrailing;
        private System.Windows.Forms.CheckBox checkToday;
        private System.Windows.Forms.CheckBox checkClear;
        private System.Windows.Forms.CheckBox checkHolidays;
        private System.Windows.Forms.CheckBox checkWeekends;
        private System.Windows.Forms.CheckBox checkRange;
        private System.Windows.Forms.CheckBox checkDropOnFocus;
    }
}
