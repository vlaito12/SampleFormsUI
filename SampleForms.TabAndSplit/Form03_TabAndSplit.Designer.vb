Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form03_TabAndSplit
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
        Me.treeNavigation = New System.Windows.Forms.TreeView()
        Me.tabsContent = New System.Windows.Forms.TabControl()
        Me.tabDetails = New System.Windows.Forms.TabPage()
        Me.txtDetails = New System.Windows.Forms.TextBox()
        Me.tabSettings = New System.Windows.Forms.TabPage()
        Me.chkEnabled = New System.Windows.Forms.CheckBox()
        CType(Me.splitMain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.splitMain.Panel1.SuspendLayout()
        Me.splitMain.Panel2.SuspendLayout()
        Me.splitMain.SuspendLayout()
        Me.tabsContent.SuspendLayout()
        Me.tabDetails.SuspendLayout()
        Me.tabSettings.SuspendLayout()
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
        Me.splitMain.Panel1.Controls.Add(Me.treeNavigation)
        '
        'splitMain.Panel2
        '
        Me.splitMain.Panel2.Controls.Add(Me.tabsContent)
        Me.splitMain.Size = New System.Drawing.Size(680, 360)
        Me.splitMain.SplitterDistance = 220
        Me.splitMain.TabIndex = 0
        '
        'treeNavigation
        '
        Me.treeNavigation.Dock = System.Windows.Forms.DockStyle.Fill
        Me.treeNavigation.Location = New System.Drawing.Point(0, 0)
        Me.treeNavigation.Name = "treeNavigation"
        Me.treeNavigation.Nodes.AddRange(New System.Windows.Forms.TreeNode() {New System.Windows.Forms.TreeNode("Home"), New System.Windows.Forms.TreeNode("Reports"), New System.Windows.Forms.TreeNode("Settings")})
        Me.treeNavigation.Size = New System.Drawing.Size(220, 360)
        Me.treeNavigation.TabIndex = 0
        '
        'tabsContent
        '
        Me.tabsContent.Controls.Add(Me.tabDetails)
        Me.tabsContent.Controls.Add(Me.tabSettings)
        Me.tabsContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabsContent.Location = New System.Drawing.Point(0, 0)
        Me.tabsContent.Name = "tabsContent"
        Me.tabsContent.SelectedIndex = 0
        Me.tabsContent.Size = New System.Drawing.Size(456, 360)
        Me.tabsContent.TabIndex = 0
        '
        'tabDetails
        '
        Me.tabDetails.Controls.Add(Me.txtDetails)
        Me.tabDetails.Location = New System.Drawing.Point(4, 22)
        Me.tabDetails.Name = "tabDetails"
        Me.tabDetails.Padding = New System.Windows.Forms.Padding(8)
        Me.tabDetails.Size = New System.Drawing.Size(448, 334)
        Me.tabDetails.TabIndex = 0
        Me.tabDetails.Text = "Details"
        Me.tabDetails.UseVisualStyleBackColor = True
        '
        'txtDetails
        '
        Me.txtDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtDetails.Location = New System.Drawing.Point(8, 8)
        Me.txtDetails.Multiline = True
        Me.txtDetails.Name = "txtDetails"
        Me.txtDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDetails.Size = New System.Drawing.Size(432, 318)
        Me.txtDetails.TabIndex = 0
        '
        'tabSettings
        '
        Me.tabSettings.Controls.Add(Me.chkEnabled)
        Me.tabSettings.Location = New System.Drawing.Point(4, 22)
        Me.tabSettings.Name = "tabSettings"
        Me.tabSettings.Padding = New System.Windows.Forms.Padding(8)
        Me.tabSettings.Size = New System.Drawing.Size(448, 334)
        Me.tabSettings.TabIndex = 1
        Me.tabSettings.Text = "Settings"
        Me.tabSettings.UseVisualStyleBackColor = True
        '
        'chkEnabled
        '
        Me.chkEnabled.AutoSize = True
        Me.chkEnabled.Location = New System.Drawing.Point(20, 20)
        Me.chkEnabled.Name = "chkEnabled"
        Me.chkEnabled.Size = New System.Drawing.Size(112, 17)
        Me.chkEnabled.TabIndex = 0
        Me.chkEnabled.Text = "Enable processing"
        Me.chkEnabled.UseVisualStyleBackColor = True
        '
        'Form03_TabAndSplit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(680, 360)
        Me.Controls.Add(Me.splitMain)
        Me.Name = "Form03_TabAndSplit"
        Me.Text = "Form03 - Tab And Split"
        Me.splitMain.Panel1.ResumeLayout(False)
        Me.splitMain.Panel2.ResumeLayout(False)
        CType(Me.splitMain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitMain.ResumeLayout(False)
        Me.tabsContent.ResumeLayout(False)
        Me.tabDetails.ResumeLayout(False)
        Me.tabDetails.PerformLayout()
        Me.tabSettings.ResumeLayout(False)
        Me.tabSettings.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents splitMain As SplitContainer
    Friend WithEvents treeNavigation As TreeView
    Friend WithEvents tabsContent As TabControl
    Friend WithEvents tabDetails As TabPage
    Friend WithEvents txtDetails As TextBox
    Friend WithEvents tabSettings As TabPage
    Friend WithEvents chkEnabled As CheckBox
End Class
