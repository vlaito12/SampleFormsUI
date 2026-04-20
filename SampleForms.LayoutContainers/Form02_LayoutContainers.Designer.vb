Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form02_LayoutContainers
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
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.grpFilters = New System.Windows.Forms.GroupBox()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.pnlMain = New System.Windows.Forms.Panel()
        Me.tableMain = New System.Windows.Forms.TableLayoutPanel()
        Me.lblAddress = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.lblCity = New System.Windows.Forms.Label()
        Me.cboCity = New System.Windows.Forms.ComboBox()
        Me.pnlTop.SuspendLayout()
        Me.grpFilters.SuspendLayout()
        Me.pnlMain.SuspendLayout()
        Me.tableMain.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.Controls.Add(Me.grpFilters)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlTop.Size = New System.Drawing.Size(520, 88)
        Me.pnlTop.TabIndex = 0
        '
        'grpFilters
        '
        Me.grpFilters.Controls.Add(Me.btnSearch)
        Me.grpFilters.Controls.Add(Me.lblSearch)
        Me.grpFilters.Controls.Add(Me.txtSearch)
        Me.grpFilters.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpFilters.Location = New System.Drawing.Point(8, 8)
        Me.grpFilters.Name = "grpFilters"
        Me.grpFilters.Size = New System.Drawing.Size(504, 72)
        Me.grpFilters.TabIndex = 0
        Me.grpFilters.TabStop = False
        Me.grpFilters.Text = "Filters"
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(64, 28)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(320, 20)
        Me.txtSearch.TabIndex = 0
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Location = New System.Drawing.Point(16, 31)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(44, 13)
        Me.lblSearch.TabIndex = 1
        Me.lblSearch.Text = "Search:"
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(400, 26)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(88, 23)
        Me.btnSearch.TabIndex = 2
        Me.btnSearch.Text = "Go"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'pnlMain
        '
        Me.pnlMain.Controls.Add(Me.tableMain)
        Me.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMain.Location = New System.Drawing.Point(0, 88)
        Me.pnlMain.Name = "pnlMain"
        Me.pnlMain.Padding = New System.Windows.Forms.Padding(12)
        Me.pnlMain.Size = New System.Drawing.Size(520, 172)
        Me.pnlMain.TabIndex = 1
        '
        'tableMain
        '
        Me.tableMain.ColumnCount = 2
        Me.tableMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80.0!))
        Me.tableMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tableMain.Controls.Add(Me.lblAddress, 0, 0)
        Me.tableMain.Controls.Add(Me.txtAddress, 1, 0)
        Me.tableMain.Controls.Add(Me.lblCity, 0, 1)
        Me.tableMain.Controls.Add(Me.cboCity, 1, 1)
        Me.tableMain.Dock = System.Windows.Forms.DockStyle.Top
        Me.tableMain.Location = New System.Drawing.Point(12, 12)
        Me.tableMain.Name = "tableMain"
        Me.tableMain.RowCount = 2
        Me.tableMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32.0!))
        Me.tableMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32.0!))
        Me.tableMain.Size = New System.Drawing.Size(496, 72)
        Me.tableMain.TabIndex = 0
        '
        'lblAddress
        '
        Me.lblAddress.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblAddress.AutoSize = True
        Me.lblAddress.Location = New System.Drawing.Point(3, 9)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(48, 13)
        Me.lblAddress.TabIndex = 0
        Me.lblAddress.Text = "Address:"
        '
        'txtAddress
        '
        Me.txtAddress.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtAddress.Location = New System.Drawing.Point(83, 6)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(410, 20)
        Me.txtAddress.TabIndex = 1
        '
        'lblCity
        '
        Me.lblCity.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblCity.AutoSize = True
        Me.lblCity.Location = New System.Drawing.Point(3, 41)
        Me.lblCity.Name = "lblCity"
        Me.lblCity.Size = New System.Drawing.Size(27, 13)
        Me.lblCity.TabIndex = 2
        Me.lblCity.Text = "City:"
        '
        'cboCity
        '
        Me.cboCity.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCity.FormattingEnabled = True
        Me.cboCity.Items.AddRange(New Object() {"Rome", "Milan", "Turin", "Naples"})
        Me.cboCity.Location = New System.Drawing.Point(83, 37)
        Me.cboCity.Name = "cboCity"
        Me.cboCity.Size = New System.Drawing.Size(410, 21)
        Me.cboCity.TabIndex = 3
        '
        'Form02_LayoutContainers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(520, 260)
        Me.Controls.Add(Me.pnlMain)
        Me.Controls.Add(Me.pnlTop)
        Me.Name = "Form02_LayoutContainers"
        Me.Text = "Form02 - Layout Containers"
        Me.pnlTop.ResumeLayout(False)
        Me.grpFilters.ResumeLayout(False)
        Me.grpFilters.PerformLayout()
        Me.pnlMain.ResumeLayout(False)
        Me.tableMain.ResumeLayout(False)
        Me.tableMain.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTop As Panel
    Friend WithEvents grpFilters As GroupBox
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents lblSearch As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents pnlMain As Panel
    Friend WithEvents tableMain As TableLayoutPanel
    Friend WithEvents lblAddress As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents lblCity As Label
    Friend WithEvents cboCity As ComboBox
End Class
