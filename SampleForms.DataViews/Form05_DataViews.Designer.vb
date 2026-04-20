Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form05_DataViews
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
        Me.splitData = New System.Windows.Forms.SplitContainer()
        Me.dgvOrders = New System.Windows.Forms.DataGridView()
        Me.colOrderId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCustomer = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colAmount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lvSummary = New System.Windows.Forms.ListView()
        Me.colMetric = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colValue = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        CType(Me.splitData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.splitData.Panel1.SuspendLayout()
        Me.splitData.Panel2.SuspendLayout()
        Me.splitData.SuspendLayout()
        CType(Me.dgvOrders, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'splitData
        '
        Me.splitData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.splitData.Location = New System.Drawing.Point(0, 0)
        Me.splitData.Name = "splitData"
        Me.splitData.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'splitData.Panel1
        '
        Me.splitData.Panel1.Controls.Add(Me.dgvOrders)
        '
        'splitData.Panel2
        '
        Me.splitData.Panel2.Controls.Add(Me.lvSummary)
        Me.splitData.Size = New System.Drawing.Size(720, 420)
        Me.splitData.SplitterDistance = 260
        Me.splitData.TabIndex = 0
        '
        'dgvOrders
        '
        Me.dgvOrders.AllowUserToAddRows = False
        Me.dgvOrders.AllowUserToDeleteRows = False
        Me.dgvOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvOrders.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colOrderId, Me.colCustomer, Me.colAmount})
        Me.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvOrders.Location = New System.Drawing.Point(0, 0)
        Me.dgvOrders.MultiSelect = False
        Me.dgvOrders.Name = "dgvOrders"
        Me.dgvOrders.ReadOnly = True
        Me.dgvOrders.RowHeadersVisible = False
        Me.dgvOrders.Size = New System.Drawing.Size(720, 260)
        Me.dgvOrders.TabIndex = 0
        '
        'colOrderId
        '
        Me.colOrderId.HeaderText = "Order Id"
        Me.colOrderId.Name = "colOrderId"
        Me.colOrderId.ReadOnly = True
        '
        'colCustomer
        '
        Me.colCustomer.HeaderText = "Customer"
        Me.colCustomer.Name = "colCustomer"
        Me.colCustomer.ReadOnly = True
        '
        'colAmount
        '
        Me.colAmount.HeaderText = "Amount"
        Me.colAmount.Name = "colAmount"
        Me.colAmount.ReadOnly = True
        '
        'lvSummary
        '
        Me.lvSummary.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colMetric, Me.colValue})
        Me.lvSummary.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lvSummary.FullRowSelect = True
        Me.lvSummary.GridLines = True
        Me.lvSummary.HideSelection = False
        Me.lvSummary.Location = New System.Drawing.Point(0, 0)
        Me.lvSummary.Name = "lvSummary"
        Me.lvSummary.Size = New System.Drawing.Size(720, 156)
        Me.lvSummary.TabIndex = 0
        Me.lvSummary.UseCompatibleStateImageBehavior = False
        Me.lvSummary.View = System.Windows.Forms.View.Details
        '
        'colMetric
        '
        Me.colMetric.Text = "Metric"
        Me.colMetric.Width = 240
        '
        'colValue
        '
        Me.colValue.Text = "Value"
        Me.colValue.Width = 240
        '
        'Form05_DataViews
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(720, 420)
        Me.Controls.Add(Me.splitData)
        Me.Name = "Form05_DataViews"
        Me.Text = "Form05 - Data Views"
        Me.splitData.Panel1.ResumeLayout(False)
        Me.splitData.Panel2.ResumeLayout(False)
        CType(Me.splitData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitData.ResumeLayout(False)
        CType(Me.dgvOrders, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents splitData As SplitContainer
    Friend WithEvents dgvOrders As DataGridView
    Friend WithEvents colOrderId As DataGridViewTextBoxColumn
    Friend WithEvents colCustomer As DataGridViewTextBoxColumn
    Friend WithEvents colAmount As DataGridViewTextBoxColumn
    Friend WithEvents lvSummary As ListView
    Friend WithEvents colMetric As ColumnHeader
    Friend WithEvents colValue As ColumnHeader
End Class
