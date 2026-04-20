Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form06_DeepNesting
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlOuter = New System.Windows.Forms.Panel()
        Me.grpOuter = New System.Windows.Forms.GroupBox()
        Me.tableOuter = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlLeft = New System.Windows.Forms.Panel()
        Me.flpActions = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnA = New System.Windows.Forms.Button()
        Me.btnB = New System.Windows.Forms.Button()
        Me.btnC = New System.Windows.Forms.Button()
        Me.pnlRight = New System.Windows.Forms.Panel()
        Me.tabRight = New System.Windows.Forms.TabControl()
        Me.tabGeneral = New System.Windows.Forms.TabPage()
        Me.tableGeneral = New System.Windows.Forms.TableLayoutPanel()
        Me.lblCode = New System.Windows.Forms.Label()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.tabAdvanced = New System.Windows.Forms.TabPage()
        Me.grpAdvanced = New System.Windows.Forms.GroupBox()
        Me.chkFlag = New System.Windows.Forms.CheckBox()
        Me.pnlOuter.SuspendLayout()
        Me.grpOuter.SuspendLayout()
        Me.tableOuter.SuspendLayout()
        Me.pnlLeft.SuspendLayout()
        Me.flpActions.SuspendLayout()
        Me.pnlRight.SuspendLayout()
        Me.tabRight.SuspendLayout()
        Me.tabGeneral.SuspendLayout()
        Me.tableGeneral.SuspendLayout()
        Me.tabAdvanced.SuspendLayout()
        Me.grpAdvanced.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlOuter
        '
        Me.pnlOuter.Controls.Add(Me.grpOuter)
        Me.pnlOuter.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlOuter.Location = New System.Drawing.Point(0, 0)
        Me.pnlOuter.Name = "pnlOuter"
        Me.pnlOuter.Padding = New System.Windows.Forms.Padding(12)
        Me.pnlOuter.Size = New System.Drawing.Size(800, 460)
        Me.pnlOuter.TabIndex = 0
        '
        'grpOuter
        '
        Me.grpOuter.Controls.Add(Me.tableOuter)
        Me.grpOuter.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpOuter.Location = New System.Drawing.Point(12, 12)
        Me.grpOuter.Name = "grpOuter"
        Me.grpOuter.Padding = New System.Windows.Forms.Padding(8)
        Me.grpOuter.Size = New System.Drawing.Size(776, 436)
        Me.grpOuter.TabIndex = 0
        Me.grpOuter.TabStop = False
        Me.grpOuter.Text = "Nested Layout"
        '
        'tableOuter
        '
        Me.tableOuter.ColumnCount = 2
        Me.tableOuter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200.0!))
        Me.tableOuter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tableOuter.Controls.Add(Me.pnlLeft, 0, 0)
        Me.tableOuter.Controls.Add(Me.pnlRight, 1, 0)
        Me.tableOuter.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tableOuter.Location = New System.Drawing.Point(8, 21)
        Me.tableOuter.Name = "tableOuter"
        Me.tableOuter.RowCount = 1
        Me.tableOuter.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tableOuter.Size = New System.Drawing.Size(760, 407)
        Me.tableOuter.TabIndex = 0
        '
        'pnlLeft
        '
        Me.pnlLeft.Controls.Add(Me.flpActions)
        Me.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlLeft.Location = New System.Drawing.Point(3, 3)
        Me.pnlLeft.Name = "pnlLeft"
        Me.pnlLeft.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlLeft.Size = New System.Drawing.Size(194, 401)
        Me.pnlLeft.TabIndex = 0
        '
        'flpActions
        '
        Me.flpActions.Controls.Add(Me.btnA)
        Me.flpActions.Controls.Add(Me.btnB)
        Me.flpActions.Controls.Add(Me.btnC)
        Me.flpActions.Dock = System.Windows.Forms.DockStyle.Top
        Me.flpActions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flpActions.Location = New System.Drawing.Point(8, 8)
        Me.flpActions.Name = "flpActions"
        Me.flpActions.Size = New System.Drawing.Size(178, 120)
        Me.flpActions.TabIndex = 0
        '
        'btnA
        '
        Me.btnA.Location = New System.Drawing.Point(3, 3)
        Me.btnA.Name = "btnA"
        Me.btnA.Size = New System.Drawing.Size(140, 30)
        Me.btnA.TabIndex = 0
        Me.btnA.Text = "Action A"
        Me.btnA.UseVisualStyleBackColor = True
        '
        'btnB
        '
        Me.btnB.Location = New System.Drawing.Point(3, 39)
        Me.btnB.Name = "btnB"
        Me.btnB.Size = New System.Drawing.Size(140, 30)
        Me.btnB.TabIndex = 1
        Me.btnB.Text = "Action B"
        Me.btnB.UseVisualStyleBackColor = True
        '
        'btnC
        '
        Me.btnC.Location = New System.Drawing.Point(3, 75)
        Me.btnC.Name = "btnC"
        Me.btnC.Size = New System.Drawing.Size(140, 30)
        Me.btnC.TabIndex = 2
        Me.btnC.Text = "Action C"
        Me.btnC.UseVisualStyleBackColor = True
        '
        'pnlRight
        '
        Me.pnlRight.Controls.Add(Me.tabRight)
        Me.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRight.Location = New System.Drawing.Point(203, 3)
        Me.pnlRight.Name = "pnlRight"
        Me.pnlRight.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlRight.Size = New System.Drawing.Size(554, 401)
        Me.pnlRight.TabIndex = 1
        '
        'tabRight
        '
        Me.tabRight.Controls.Add(Me.tabGeneral)
        Me.tabRight.Controls.Add(Me.tabAdvanced)
        Me.tabRight.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabRight.Location = New System.Drawing.Point(8, 8)
        Me.tabRight.Name = "tabRight"
        Me.tabRight.SelectedIndex = 0
        Me.tabRight.Size = New System.Drawing.Size(538, 385)
        Me.tabRight.TabIndex = 0
        '
        'tabGeneral
        '
        Me.tabGeneral.Controls.Add(Me.tableGeneral)
        Me.tabGeneral.Location = New System.Drawing.Point(4, 22)
        Me.tabGeneral.Name = "tabGeneral"
        Me.tabGeneral.Padding = New System.Windows.Forms.Padding(8)
        Me.tabGeneral.Size = New System.Drawing.Size(530, 359)
        Me.tabGeneral.TabIndex = 0
        Me.tabGeneral.Text = "General"
        Me.tabGeneral.UseVisualStyleBackColor = True
        '
        'tableGeneral
        '
        Me.tableGeneral.ColumnCount = 2
        Me.tableGeneral.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90.0!))
        Me.tableGeneral.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tableGeneral.Controls.Add(Me.lblCode, 0, 0)
        Me.tableGeneral.Controls.Add(Me.txtCode, 1, 0)
        Me.tableGeneral.Controls.Add(Me.lblDescription, 0, 1)
        Me.tableGeneral.Controls.Add(Me.txtDescription, 1, 1)
        Me.tableGeneral.Dock = System.Windows.Forms.DockStyle.Top
        Me.tableGeneral.Location = New System.Drawing.Point(8, 8)
        Me.tableGeneral.Name = "tableGeneral"
        Me.tableGeneral.RowCount = 2
        Me.tableGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32.0!))
        Me.tableGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80.0!))
        Me.tableGeneral.Size = New System.Drawing.Size(514, 112)
        Me.tableGeneral.TabIndex = 0
        '
        'lblCode
        '
        Me.lblCode.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblCode.AutoSize = True
        Me.lblCode.Location = New System.Drawing.Point(3, 9)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.Size = New System.Drawing.Size(35, 13)
        Me.lblCode.TabIndex = 0
        Me.lblCode.Text = "Code:"
        '
        'txtCode
        '
        Me.txtCode.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCode.Location = New System.Drawing.Point(93, 6)
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(418, 20)
        Me.txtCode.TabIndex = 1
        '
        'lblDescription
        '
        Me.lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Location = New System.Drawing.Point(3, 49)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(63, 13)
        Me.lblDescription.TabIndex = 2
        Me.lblDescription.Text = "Description:"
        '
        'txtDescription
        '
        Me.txtDescription.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtDescription.Location = New System.Drawing.Point(93, 35)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(418, 74)
        Me.txtDescription.TabIndex = 3
        '
        'tabAdvanced
        '
        Me.tabAdvanced.Controls.Add(Me.grpAdvanced)
        Me.tabAdvanced.Location = New System.Drawing.Point(4, 22)
        Me.tabAdvanced.Name = "tabAdvanced"
        Me.tabAdvanced.Padding = New System.Windows.Forms.Padding(8)
        Me.tabAdvanced.Size = New System.Drawing.Size(530, 359)
        Me.tabAdvanced.TabIndex = 1
        Me.tabAdvanced.Text = "Advanced"
        Me.tabAdvanced.UseVisualStyleBackColor = True
        '
        'grpAdvanced
        '
        Me.grpAdvanced.Controls.Add(Me.chkFlag)
        Me.grpAdvanced.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpAdvanced.Location = New System.Drawing.Point(8, 8)
        Me.grpAdvanced.Name = "grpAdvanced"
        Me.grpAdvanced.Size = New System.Drawing.Size(514, 64)
        Me.grpAdvanced.TabIndex = 0
        Me.grpAdvanced.TabStop = False
        Me.grpAdvanced.Text = "Options"
        '
        'chkFlag
        '
        Me.chkFlag.AutoSize = True
        Me.chkFlag.Location = New System.Drawing.Point(16, 28)
        Me.chkFlag.Name = "chkFlag"
        Me.chkFlag.Size = New System.Drawing.Size(119, 17)
        Me.chkFlag.TabIndex = 0
        Me.chkFlag.Text = "Enable extra checks"
        Me.chkFlag.UseVisualStyleBackColor = True
        '
        'Form06_DeepNesting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 460)
        Me.Controls.Add(Me.pnlOuter)
        Me.Name = "Form06_DeepNesting"
        Me.Text = "Form06 - Deep Nesting"
        Me.pnlOuter.ResumeLayout(False)
        Me.grpOuter.ResumeLayout(False)
        Me.tableOuter.ResumeLayout(False)
        Me.pnlLeft.ResumeLayout(False)
        Me.flpActions.ResumeLayout(False)
        Me.pnlRight.ResumeLayout(False)
        Me.tabRight.ResumeLayout(False)
        Me.tabGeneral.ResumeLayout(False)
        Me.tableGeneral.ResumeLayout(False)
        Me.tableGeneral.PerformLayout()
        Me.tabAdvanced.ResumeLayout(False)
        Me.grpAdvanced.ResumeLayout(False)
        Me.grpAdvanced.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlOuter As Panel
    Friend WithEvents grpOuter As GroupBox
    Friend WithEvents tableOuter As TableLayoutPanel
    Friend WithEvents pnlLeft As Panel
    Friend WithEvents flpActions As FlowLayoutPanel
    Friend WithEvents btnA As Button
    Friend WithEvents btnB As Button
    Friend WithEvents btnC As Button
    Friend WithEvents pnlRight As Panel
    Friend WithEvents tabRight As TabControl
    Friend WithEvents tabGeneral As TabPage
    Friend WithEvents tableGeneral As TableLayoutPanel
    Friend WithEvents lblCode As Label
    Friend WithEvents txtCode As TextBox
    Friend WithEvents lblDescription As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents tabAdvanced As TabPage
    Friend WithEvents grpAdvanced As GroupBox
    Friend WithEvents chkFlag As CheckBox
End Class
