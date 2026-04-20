Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormM02_FilterPanel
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
        Me.grpFilter = New System.Windows.Forms.GroupBox()
        Me.flowFilter = New System.Windows.Forms.FlowLayoutPanel()
        Me.chkOpen = New System.Windows.Forms.CheckBox()
        Me.chkClosed = New System.Windows.Forms.CheckBox()
        Me.chkPending = New System.Windows.Forms.CheckBox()
        Me.lstResults = New System.Windows.Forms.ListBox()
        Me.grpFilter.SuspendLayout()
        Me.flowFilter.SuspendLayout()
        Me.SuspendLayout()
        '
        'grpFilter
        '
        Me.grpFilter.Controls.Add(Me.flowFilter)
        Me.grpFilter.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpFilter.Location = New System.Drawing.Point(12, 12)
        Me.grpFilter.Name = "grpFilter"
        Me.grpFilter.Size = New System.Drawing.Size(416, 70)
        Me.grpFilter.TabIndex = 0
        Me.grpFilter.TabStop = False
        Me.grpFilter.Text = "Status Filter"
        '
        'flowFilter
        '
        Me.flowFilter.Controls.Add(Me.chkOpen)
        Me.flowFilter.Controls.Add(Me.chkClosed)
        Me.flowFilter.Controls.Add(Me.chkPending)
        Me.flowFilter.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flowFilter.Location = New System.Drawing.Point(3, 16)
        Me.flowFilter.Name = "flowFilter"
        Me.flowFilter.Padding = New System.Windows.Forms.Padding(8)
        Me.flowFilter.Size = New System.Drawing.Size(410, 51)
        Me.flowFilter.TabIndex = 0
        '
        'chkOpen
        '
        Me.chkOpen.AutoSize = True
        Me.chkOpen.Location = New System.Drawing.Point(11, 11)
        Me.chkOpen.Name = "chkOpen"
        Me.chkOpen.Size = New System.Drawing.Size(52, 17)
        Me.chkOpen.TabIndex = 0
        Me.chkOpen.Text = "Open"
        Me.chkOpen.UseVisualStyleBackColor = True
        '
        'chkClosed
        '
        Me.chkClosed.AutoSize = True
        Me.chkClosed.Location = New System.Drawing.Point(69, 11)
        Me.chkClosed.Name = "chkClosed"
        Me.chkClosed.Size = New System.Drawing.Size(58, 17)
        Me.chkClosed.TabIndex = 1
        Me.chkClosed.Text = "Closed"
        Me.chkClosed.UseVisualStyleBackColor = True
        '
        'chkPending
        '
        Me.chkPending.AutoSize = True
        Me.chkPending.Location = New System.Drawing.Point(133, 11)
        Me.chkPending.Name = "chkPending"
        Me.chkPending.Size = New System.Drawing.Size(65, 17)
        Me.chkPending.TabIndex = 2
        Me.chkPending.Text = "Pending"
        Me.chkPending.UseVisualStyleBackColor = True
        '
        'lstResults
        '
        Me.lstResults.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lstResults.FormattingEnabled = True
        Me.lstResults.Location = New System.Drawing.Point(12, 82)
        Me.lstResults.Name = "lstResults"
        Me.lstResults.Size = New System.Drawing.Size(416, 166)
        Me.lstResults.TabIndex = 1
        '
        'FormM02_FilterPanel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(440, 260)
        Me.Controls.Add(Me.lstResults)
        Me.Controls.Add(Me.grpFilter)
        Me.Name = "FormM02_FilterPanel"
        Me.Padding = New System.Windows.Forms.Padding(12)
        Me.Text = "FormM02 - Filter Panel"
        Me.grpFilter.ResumeLayout(False)
        Me.flowFilter.ResumeLayout(False)
        Me.flowFilter.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents grpFilter As GroupBox
    Friend WithEvents flowFilter As FlowLayoutPanel
    Friend WithEvents chkOpen As CheckBox
    Friend WithEvents chkClosed As CheckBox
    Friend WithEvents chkPending As CheckBox
    Friend WithEvents lstResults As ListBox
End Class
