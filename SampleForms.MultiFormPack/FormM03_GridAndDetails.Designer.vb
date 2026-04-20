Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormM03_GridAndDetails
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
        Me.splitMain = New System.Windows.Forms.SplitContainer()
        Me.listItems = New System.Windows.Forms.ListBox()
        Me.tableDetails = New System.Windows.Forms.TableLayoutPanel()
        Me.lblId = New System.Windows.Forms.Label()
        Me.txtId = New System.Windows.Forms.TextBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.txtTitle = New System.Windows.Forms.TextBox()
        CType(Me.splitMain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.splitMain.Panel1.SuspendLayout()
        Me.splitMain.Panel2.SuspendLayout()
        Me.splitMain.SuspendLayout()
        Me.tableDetails.SuspendLayout()
        Me.SuspendLayout()
        '
        'splitMain
        '
        Me.splitMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.splitMain.Location = New System.Drawing.Point(0, 0)
        Me.splitMain.Name = "splitMain"
        '
        'splitMain.Panel1
        '
        Me.splitMain.Panel1.Controls.Add(Me.listItems)
        '
        'splitMain.Panel2
        '
        Me.splitMain.Panel2.Controls.Add(Me.tableDetails)
        Me.splitMain.Size = New System.Drawing.Size(560, 300)
        Me.splitMain.SplitterDistance = 200
        Me.splitMain.TabIndex = 0
        '
        'listItems
        '
        Me.listItems.Dock = System.Windows.Forms.DockStyle.Fill
        Me.listItems.FormattingEnabled = True
        Me.listItems.Location = New System.Drawing.Point(0, 0)
        Me.listItems.Name = "listItems"
        Me.listItems.Size = New System.Drawing.Size(200, 300)
        Me.listItems.TabIndex = 0
        '
        'tableDetails
        '
        Me.tableDetails.ColumnCount = 2
        Me.tableDetails.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80.0!))
        Me.tableDetails.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tableDetails.Controls.Add(Me.lblId, 0, 0)
        Me.tableDetails.Controls.Add(Me.txtId, 1, 0)
        Me.tableDetails.Controls.Add(Me.lblTitle, 0, 1)
        Me.tableDetails.Controls.Add(Me.txtTitle, 1, 1)
        Me.tableDetails.Dock = System.Windows.Forms.DockStyle.Top
        Me.tableDetails.Location = New System.Drawing.Point(0, 0)
        Me.tableDetails.Name = "tableDetails"
        Me.tableDetails.RowCount = 2
        Me.tableDetails.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tableDetails.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tableDetails.Size = New System.Drawing.Size(356, 68)
        Me.tableDetails.TabIndex = 0
        '
        'lblId
        '
        Me.lblId.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblId.AutoSize = True
        Me.lblId.Location = New System.Drawing.Point(3, 10)
        Me.lblId.Name = "lblId"
        Me.lblId.Size = New System.Drawing.Size(19, 13)
        Me.lblId.TabIndex = 0
        Me.lblId.Text = "Id:"
        '
        'txtId
        '
        Me.txtId.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtId.Location = New System.Drawing.Point(83, 7)
        Me.txtId.Name = "txtId"
        Me.txtId.Size = New System.Drawing.Size(270, 20)
        Me.txtId.TabIndex = 1
        '
        'lblTitle
        '
        Me.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Location = New System.Drawing.Point(3, 44)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(30, 13)
        Me.lblTitle.TabIndex = 2
        Me.lblTitle.Text = "Title:"
        '
        'txtTitle
        '
        Me.txtTitle.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTitle.Location = New System.Drawing.Point(83, 41)
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(270, 20)
        Me.txtTitle.TabIndex = 3
        '
        'FormM03_GridAndDetails
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(560, 300)
        Me.Controls.Add(Me.splitMain)
        Me.Name = "FormM03_GridAndDetails"
        Me.Text = "FormM03 - Grid And Details"
        Me.splitMain.Panel1.ResumeLayout(False)
        Me.splitMain.Panel2.ResumeLayout(False)
        CType(Me.splitMain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitMain.ResumeLayout(False)
        Me.tableDetails.ResumeLayout(False)
        Me.tableDetails.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents splitMain As SplitContainer
    Friend WithEvents listItems As ListBox
    Friend WithEvents tableDetails As TableLayoutPanel
    Friend WithEvents lblId As Label
    Friend WithEvents txtId As TextBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents txtTitle As TextBox
End Class
