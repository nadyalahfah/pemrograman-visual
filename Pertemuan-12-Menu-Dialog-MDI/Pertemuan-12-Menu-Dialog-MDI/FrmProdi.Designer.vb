Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmProdi
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <Global.System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblJudul = New Label()
        Me.dgvProdi = New DataGridView()
        Me.lblTotal = New Label()
        Me.btnTutup = New Button()
        Me.SuspendLayout()
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Location = New Point(20, 15)
        Me.lblJudul.Size = New Size(500, 40)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Data Program Studi"
        Me.lblJudul.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        Me.lblJudul.ForeColor = Color.FromArgb(36, 75, 102)
        Me.dgvProdi.Name = "dgvProdi"
        Me.dgvProdi.Location = New Point(20, 65)
        Me.dgvProdi.Size = New Size(530, 230)
        Me.dgvProdi.TabIndex = 1
        Me.dgvProdi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvProdi.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.dgvProdi.MultiSelect = False
        Me.dgvProdi.ReadOnly = True
        Me.dgvProdi.AllowUserToAddRows = False
        Me.dgvProdi.AllowUserToDeleteRows = False
        Me.dgvProdi.RowHeadersVisible = False
        Me.dgvProdi.BackgroundColor = Color.White
        Me.dgvProdi.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Location = New Point(20, 310)
        Me.lblTotal.Size = New Size(300, 30)
        Me.lblTotal.TabIndex = 2
        Me.lblTotal.Text = "Total Program Studi: 0"
        Me.lblTotal.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Me.btnTutup.Name = "btnTutup"
        Me.btnTutup.Location = New Point(440, 310)
        Me.btnTutup.Size = New Size(110, 32)
        Me.btnTutup.TabIndex = 3
        Me.btnTutup.Text = "Tutup"
        Me.btnTutup.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Me.btnTutup.BackColor = Color.FromArgb(36, 75, 102)
        Me.btnTutup.ForeColor = Color.White
        Me.btnTutup.FlatStyle = FlatStyle.Flat
        Me.btnTutup.UseVisualStyleBackColor = False

        Me.AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(570, 360)
        Me.Font = New Font("Segoe UI", 10.0F)
        Me.BackColor = Color.FromArgb(245, 247, 249)
        Me.Name = "FrmProdi"
        Me.Text = "Data Program Studi"
        Me.MinimumSize = New Size(350, 240)
        Me.Controls.Add(Me.lblJudul)
        Me.Controls.Add(Me.dgvProdi)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.btnTutup)
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents dgvProdi As DataGridView
    Friend WithEvents lblTotal As Label
    Friend WithEvents btnTutup As Button
End Class
