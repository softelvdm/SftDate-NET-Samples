namespace EventViewer {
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
            this.label1 = new System.Windows.Forms.Label();
            this.sftDate1 = new Softelvdm.SftDateNET.SftDate();
            this.label2 = new System.Windows.Forms.Label();
            this.sftDate2 = new Softelvdm.SftDateNET.SftDate();
            this.label3 = new System.Windows.Forms.Label();
            this.sftCalendar1 = new Softelvdm.SftDateNET.SftCalendar();
            this.buttonClear = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnEvent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnValues = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.sftDate1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftCalendar1)).BeginInit();
            this.SuspendLayout();
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "&Appointment (weekdays only):";
            //
            // sftDate1
            //
            this.sftDate1.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftDate1.Contents")));
            this.sftDate1.DropDownClosed += new System.EventHandler(this.sftDate1_DropDownClosed);
            this.sftDate1.DropDownOpened += new System.EventHandler(this.sftDate1_DropDownOpened);
            this.sftDate1.DropDownOpening += new System.ComponentModel.CancelEventHandler(this.sftDate1_DropDownOpening);
            this.sftDate1.Enter += new System.EventHandler(this.sftDate1_Enter);
            this.sftDate1.Format = Softelvdm.SftDateNET.DateFormatEnum.ShortDateTime;
            this.sftDate1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.sftDate1_KeyDown);
            this.sftDate1.Leave += new System.EventHandler(this.sftDate1_Leave);
            this.sftDate1.Location = new System.Drawing.Point(200, 12);
            this.sftDate1.Name = "sftDate1";
            this.sftDate1.Size = new System.Drawing.Size(240, 22);
            this.sftDate1.TabIndex = 1;
            this.sftDate1.ValueChanged += new System.EventHandler(this.sftDate1_ValueChanged);
            this.sftDate1.ValueValidating += new Softelvdm.SftDateNET.ValueValidatingEventHandler(this.sftDate1_ValueValidating);
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "&Due date (type +7, -3 or a date):";
            //
            // sftDate2
            //
            this.sftDate2.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftDate2.Contents")));
            this.sftDate2.DropDownClosed += new System.EventHandler(this.sftDate2_DropDownClosed);
            this.sftDate2.DropDownOpened += new System.EventHandler(this.sftDate2_DropDownOpened);
            this.sftDate2.EditStyle = Softelvdm.SftDateNET.EditStyleEnum.FreeForm;
            this.sftDate2.Enter += new System.EventHandler(this.sftDate2_Enter);
            this.sftDate2.Leave += new System.EventHandler(this.sftDate2_Leave);
            this.sftDate2.Location = new System.Drawing.Point(200, 46);
            this.sftDate2.Name = "sftDate2";
            this.sftDate2.Size = new System.Drawing.Size(240, 22);
            this.sftDate2.TabIndex = 3;
            this.sftDate2.TextParsing += new Softelvdm.SftDateNET.TextParsingEventHandler(this.sftDate2_TextParsing);
            this.sftDate2.ValueChanged += new System.EventHandler(this.sftDate2_ValueChanged);
            this.sftDate2.ValueValidating += new Softelvdm.SftDateNET.ValueValidatingEventHandler(this.sftDate2_ValueValidating);
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(470, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Ca&lendar:";
            //
            // sftCalendar1
            //
            this.sftCalendar1.Calendar.ShowClearButton = true;
            this.sftCalendar1.Calendar.ShowWeekNumbers = true;
            this.sftCalendar1.Contents = ((Softelvdm.SftDateNET.ContentsClass)(resources.GetObject("sftCalendar1.Contents")));
            this.sftCalendar1.ClearClicked += new System.EventHandler(this.sftCalendar1_ClearClicked);
            this.sftCalendar1.DateActivated += new Softelvdm.SftDateNET.DateEventHandler(this.sftCalendar1_DateActivated);
            this.sftCalendar1.DayFormatting += new Softelvdm.SftDateNET.DayFormattingEventHandler(this.sftCalendar1_DayFormatting);
            this.sftCalendar1.DisplayChanged += new System.EventHandler(this.sftCalendar1_DisplayChanged);
            this.sftCalendar1.Enter += new System.EventHandler(this.sftCalendar1_Enter);
            this.sftCalendar1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.sftCalendar1_KeyDown);
            this.sftCalendar1.Leave += new System.EventHandler(this.sftCalendar1_Leave);
            this.sftCalendar1.Location = new System.Drawing.Point(530, 12);
            this.sftCalendar1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sftCalendar1_MouseDown);
            this.sftCalendar1.Name = "sftCalendar1";
            this.sftCalendar1.RangeChanged += new System.EventHandler(this.sftCalendar1_RangeChanged);
            this.sftCalendar1.TabIndex = 5;
            this.sftCalendar1.TodayClicked += new System.EventHandler(this.sftCalendar1_TodayClicked);
            this.sftCalendar1.ValueChanged += new System.EventHandler(this.sftCalendar1_ValueChanged);
            this.sftCalendar1.ViewChanged += new System.EventHandler(this.sftCalendar1_ViewChanged);
            //
            // buttonClear
            //
            this.buttonClear.Location = new System.Drawing.Point(12, 84);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(100, 25);
            this.buttonClear.TabIndex = 6;
            this.buttonClear.Text = "&Clear Events";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            //
            // listView1
            //
            this.listView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnEvent,
            this.columnValues});
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 316);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(876, 272);
            this.listView1.TabIndex = 7;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            //
            // columnEvent
            //
            this.columnEvent.Text = "Event";
            this.columnEvent.Width = 280;
            //
            // columnValues
            //
            this.columnValues.Text = "Event Data";
            this.columnValues.Width = 580;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.sftDate1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.sftDate2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.sftCalendar1);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.listView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "SftDate/NET 3.0 - Event Viewer";
            ((System.ComponentModel.ISupportInitialize)(this.sftDate1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDate2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftCalendar1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private Softelvdm.SftDateNET.SftDate sftDate1;
        private System.Windows.Forms.Label label2;
        private Softelvdm.SftDateNET.SftDate sftDate2;
        private System.Windows.Forms.Label label3;
        private Softelvdm.SftDateNET.SftCalendar sftCalendar1;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnEvent;
        private System.Windows.Forms.ColumnHeader columnValues;
    }
}
