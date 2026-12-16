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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SftDate1 = New Softelvdm.SftDateNET.SftDate()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SftDate2 = New Softelvdm.SftDateNET.SftDate()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.SftCalendar1 = New Softelvdm.SftDateNET.SftCalendar()
        Me.ButtonClear = New System.Windows.Forms.Button()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.ColumnEvent = New System.Windows.Forms.ColumnHeader()
        Me.ColumnValues = New System.Windows.Forms.ColumnHeader()
        CType(Me.SftDate1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDate2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftCalendar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(153, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "&Appointment (weekdays only):"
        '
        'SftDate1
        '
        Me.SftDate1.Contents = CType(resources.GetObject("SftDate1.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftDate1.Format = Softelvdm.SftDateNET.DateFormatEnum.ShortDateTime
        Me.SftDate1.Location = New System.Drawing.Point(200, 12)
        Me.SftDate1.Name = "SftDate1"
        Me.SftDate1.Size = New System.Drawing.Size(240, 22)
        Me.SftDate1.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 51)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(169, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "&Due date (type +7, -3 or a date):"
        '
        'SftDate2
        '
        Me.SftDate2.Contents = CType(resources.GetObject("SftDate2.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftDate2.EditStyle = Softelvdm.SftDateNET.EditStyleEnum.FreeForm
        Me.SftDate2.Location = New System.Drawing.Point(200, 46)
        Me.SftDate2.Name = "SftDate2"
        Me.SftDate2.Size = New System.Drawing.Size(240, 22)
        Me.SftDate2.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(470, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Ca&lendar:"
        '
        'SftCalendar1
        '
        Me.SftCalendar1.Calendar.ShowClearButton = True
        Me.SftCalendar1.Calendar.ShowWeekNumbers = True
        Me.SftCalendar1.Contents = CType(resources.GetObject("SftCalendar1.Contents"), Softelvdm.SftDateNET.ContentsClass)
        Me.SftCalendar1.Location = New System.Drawing.Point(530, 12)
        Me.SftCalendar1.Name = "SftCalendar1"
        Me.SftCalendar1.TabIndex = 5
        '
        'ButtonClear
        '
        Me.ButtonClear.Location = New System.Drawing.Point(12, 84)
        Me.ButtonClear.Name = "ButtonClear"
        Me.ButtonClear.Size = New System.Drawing.Size(100, 25)
        Me.ButtonClear.TabIndex = 6
        Me.ButtonClear.Text = "&Clear Events"
        Me.ButtonClear.UseVisualStyleBackColor = True
        '
        'ListView1
        '
        Me.ListView1.Anchor = CType(((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right)), System.Windows.Forms.AnchorStyles)
        Me.ListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() { Me.ColumnEvent, Me.ColumnValues})
        Me.ListView1.FullRowSelect = True
        Me.ListView1.HideSelection = False
        Me.ListView1.Location = New System.Drawing.Point(12, 316)
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(876, 272)
        Me.ListView1.TabIndex = 7
        Me.ListView1.UseCompatibleStateImageBehavior = False
        Me.ListView1.View = System.Windows.Forms.View.Details
        '
        'ColumnEvent
        '
        Me.ColumnEvent.Text = "Event"
        Me.ColumnEvent.Width = 280
        '
        'ColumnValues
        '
        Me.ColumnValues.Text = "Event Data"
        Me.ColumnValues.Width = 580
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(900, 600)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.SftDate1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.SftDate2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.SftCalendar1)
        Me.Controls.Add(Me.ButtonClear)
        Me.Controls.Add(Me.ListView1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "SftDate/NET 3.0 - Event Viewer"
        CType(Me.SftDate1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDate2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftCalendar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents SftDate1 As Softelvdm.SftDateNET.SftDate
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents SftDate2 As Softelvdm.SftDateNET.SftDate
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents SftCalendar1 As Softelvdm.SftDateNET.SftCalendar
    Friend WithEvents ButtonClear As System.Windows.Forms.Button
    Friend WithEvents ListView1 As System.Windows.Forms.ListView
    Friend WithEvents ColumnEvent As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnValues As System.Windows.Forms.ColumnHeader

End Class
