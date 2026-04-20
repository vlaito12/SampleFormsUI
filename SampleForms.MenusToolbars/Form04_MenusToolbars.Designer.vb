Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form04_MenusToolbars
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
        Me.menuMain = New System.Windows.Forms.MenuStrip()
        Me.miFile = New System.Windows.Forms.ToolStripMenuItem()
        Me.miFileNew = New System.Windows.Forms.ToolStripMenuItem()
        Me.miFileOpen = New System.Windows.Forms.ToolStripMenuItem()
        Me.miHelp = New System.Windows.Forms.ToolStripMenuItem()
        Me.miHelpAbout = New System.Windows.Forms.ToolStripMenuItem()
        Me.toolMain = New System.Windows.Forms.ToolStrip()
        Me.tbNew = New System.Windows.Forms.ToolStripButton()
        Me.tbOpen = New System.Windows.Forms.ToolStripButton()
        Me.statusMain = New System.Windows.Forms.StatusStrip()
        Me.statusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.pnlBody = New System.Windows.Forms.Panel()
        Me.lstEvents = New System.Windows.Forms.ListBox()
        Me.menuMain.SuspendLayout()
        Me.toolMain.SuspendLayout()
        Me.statusMain.SuspendLayout()
        Me.pnlBody.SuspendLayout()
        Me.SuspendLayout()
        '
        'menuMain
        '
        Me.menuMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.miFile, Me.miHelp})
        Me.menuMain.Location = New System.Drawing.Point(0, 0)
        Me.menuMain.Name = "menuMain"
        Me.menuMain.Size = New System.Drawing.Size(640, 24)
        Me.menuMain.TabIndex = 0
        Me.menuMain.Text = "menuMain"
        '
        'miFile
        '
        Me.miFile.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.miFileNew, Me.miFileOpen})
        Me.miFile.Name = "miFile"
        Me.miFile.Size = New System.Drawing.Size(37, 20)
        Me.miFile.Text = "File"
        '
        'miFileNew
        '
        Me.miFileNew.Name = "miFileNew"
        Me.miFileNew.Size = New System.Drawing.Size(103, 22)
        Me.miFileNew.Text = "New"
        '
        'miFileOpen
        '
        Me.miFileOpen.Name = "miFileOpen"
        Me.miFileOpen.Size = New System.Drawing.Size(103, 22)
        Me.miFileOpen.Text = "Open"
        '
        'miHelp
        '
        Me.miHelp.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.miHelpAbout})
        Me.miHelp.Name = "miHelp"
        Me.miHelp.Size = New System.Drawing.Size(44, 20)
        Me.miHelp.Text = "Help"
        '
        'miHelpAbout
        '
        Me.miHelpAbout.Name = "miHelpAbout"
        Me.miHelpAbout.Size = New System.Drawing.Size(107, 22)
        Me.miHelpAbout.Text = "About"
        '
        'toolMain
        '
        Me.toolMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tbNew, Me.tbOpen})
        Me.toolMain.Location = New System.Drawing.Point(0, 24)
        Me.toolMain.Name = "toolMain"
        Me.toolMain.Size = New System.Drawing.Size(640, 25)
        Me.toolMain.TabIndex = 1
        Me.toolMain.Text = "toolMain"
        '
        'tbNew
        '
        Me.tbNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tbNew.Name = "tbNew"
        Me.tbNew.Size = New System.Drawing.Size(35, 22)
        Me.tbNew.Text = "New"
        '
        'tbOpen
        '
        Me.tbOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tbOpen.Name = "tbOpen"
        Me.tbOpen.Size = New System.Drawing.Size(40, 22)
        Me.tbOpen.Text = "Open"
        '
        'statusMain
        '
        Me.statusMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.statusLabel})
        Me.statusMain.Location = New System.Drawing.Point(0, 338)
        Me.statusMain.Name = "statusMain"
        Me.statusMain.Size = New System.Drawing.Size(640, 22)
        Me.statusMain.TabIndex = 2
        '
        'statusLabel
        '
        Me.statusLabel.Name = "statusLabel"
        Me.statusLabel.Size = New System.Drawing.Size(76, 17)
        Me.statusLabel.Text = "Ready to test"
        '
        'pnlBody
        '
        Me.pnlBody.Controls.Add(Me.lstEvents)
        Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBody.Location = New System.Drawing.Point(0, 49)
        Me.pnlBody.Name = "pnlBody"
        Me.pnlBody.Padding = New System.Windows.Forms.Padding(12)
        Me.pnlBody.Size = New System.Drawing.Size(640, 289)
        Me.pnlBody.TabIndex = 3
        '
        'lstEvents
        '
        Me.lstEvents.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lstEvents.FormattingEnabled = True
        Me.lstEvents.Items.AddRange(New Object() {"Application started", "No actions yet"})
        Me.lstEvents.Location = New System.Drawing.Point(12, 12)
        Me.lstEvents.Name = "lstEvents"
        Me.lstEvents.Size = New System.Drawing.Size(616, 265)
        Me.lstEvents.TabIndex = 0
        '
        'Form04_MenusToolbars
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(640, 360)
        Me.Controls.Add(Me.pnlBody)
        Me.Controls.Add(Me.statusMain)
        Me.Controls.Add(Me.toolMain)
        Me.Controls.Add(Me.menuMain)
        Me.MainMenuStrip = Me.menuMain
        Me.Name = "Form04_MenusToolbars"
        Me.Text = "Form04 - Menus Toolbars"
        Me.menuMain.ResumeLayout(False)
        Me.menuMain.PerformLayout()
        Me.toolMain.ResumeLayout(False)
        Me.toolMain.PerformLayout()
        Me.statusMain.ResumeLayout(False)
        Me.statusMain.PerformLayout()
        Me.pnlBody.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents menuMain As MenuStrip
    Friend WithEvents miFile As ToolStripMenuItem
    Friend WithEvents miFileNew As ToolStripMenuItem
    Friend WithEvents miFileOpen As ToolStripMenuItem
    Friend WithEvents miHelp As ToolStripMenuItem
    Friend WithEvents miHelpAbout As ToolStripMenuItem
    Friend WithEvents toolMain As ToolStrip
    Friend WithEvents tbNew As ToolStripButton
    Friend WithEvents tbOpen As ToolStripButton
    Friend WithEvents statusMain As StatusStrip
    Friend WithEvents statusLabel As ToolStripStatusLabel
    Friend WithEvents pnlBody As Panel
    Friend WithEvents lstEvents As ListBox
End Class
