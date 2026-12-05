Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMahasiswa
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
        Me.gbMahasiswa = New GroupBox()
        Me.lblNIM = New Label()
        Me.txtNIM = New TextBox()
        Me.lblNama = New Label()
        Me.txtNama = New TextBox()
        Me.lblProdi = New Label()
        Me.cmbProdi = New ComboBox()
        Me.btnTambah = New Button()
        Me.btnHapus = New Button()
        Me.btnReset = New Button()
        Me.btnTutup = New Button()
        Me.dgvMahasiswa = New DataGridView()
        Me.lblTotal = New Label()
        Me.cmsMahasiswa = New ContextMenuStrip(Me.components)
        Me.ctxHapus = New ToolStripMenuItem()
        Me.ctxSalin = New ToolStripMenuItem()
        Me.SuspendLayout()
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Location = New Point(20, 15)
        Me.lblJudul.Size = New Size(500, 40)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Data Mahasiswa"
        Me.lblJudul.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        Me.lblJudul.ForeColor = Color.FromArgb(36, 75, 102)
        Me.gbMahasiswa.Name = "gbMahasiswa"
        Me.gbMahasiswa.Location = New Point(20, 62)
        Me.gbMahasiswa.Size = New Size(650, 150)
        Me.gbMahasiswa.TabIndex = 1
        Me.gbMahasiswa.Text = "Informasi Mahasiswa"
        Me.gbMahasiswa.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblNIM.Name = "lblNIM"
        Me.lblNIM.Location = New Point(15, 25)
        Me.lblNIM.Size = New Size(270, 22)
        Me.lblNIM.TabIndex = 2
        Me.lblNIM.Text = "NIM"
        Me.txtNIM.Name = "txtNIM"
        Me.txtNIM.Location = New Point(15, 50)
        Me.txtNIM.Size = New Size(270, 28)
        Me.txtNIM.TabIndex = 3
        Me.txtNIM.Text = ""
        Me.txtNIM.MaxLength = 9
        Me.lblNama.Name = "lblNama"
        Me.lblNama.Location = New Point(310, 25)
        Me.lblNama.Size = New Size(270, 22)
        Me.lblNama.TabIndex = 4
        Me.lblNama.Text = "Nama Mahasiswa"
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Location = New Point(310, 50)
        Me.txtNama.Size = New Size(300, 28)
        Me.txtNama.TabIndex = 5
        Me.txtNama.Text = ""
        Me.lblProdi.Name = "lblProdi"
        Me.lblProdi.Location = New Point(15, 83)
        Me.lblProdi.Size = New Size(270, 22)
        Me.lblProdi.TabIndex = 6
        Me.lblProdi.Text = "Program Studi"
        Me.cmbProdi.Name = "cmbProdi"
        Me.cmbProdi.Location = New Point(15, 108)
        Me.cmbProdi.Size = New Size(595, 28)
        Me.cmbProdi.TabIndex = 7
        Me.cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cmbProdi.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.Location = New Point(20, 224)
        Me.btnTambah.Size = New Size(110, 34)
        Me.btnTambah.TabIndex = 8
        Me.btnTambah.Text = "Tambah"
        Me.btnTambah.BackColor = Color.FromArgb(36, 75, 102)
        Me.btnTambah.ForeColor = Color.White
        Me.btnTambah.FlatStyle = FlatStyle.Flat
        Me.btnTambah.UseVisualStyleBackColor = False
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Location = New Point(140, 224)
        Me.btnHapus.Size = New Size(110, 34)
        Me.btnHapus.TabIndex = 9
        Me.btnHapus.Text = "Hapus"
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Location = New Point(260, 224)
        Me.btnReset.Size = New Size(110, 34)
        Me.btnReset.TabIndex = 10
        Me.btnReset.Text = "Reset"
        Me.btnTutup.Name = "btnTutup"
        Me.btnTutup.Location = New Point(380, 224)
        Me.btnTutup.Size = New Size(110, 34)
        Me.btnTutup.TabIndex = 11
        Me.btnTutup.Text = "Tutup"
        Me.dgvMahasiswa.Name = "dgvMahasiswa"
        Me.dgvMahasiswa.Location = New Point(20, 270)
        Me.dgvMahasiswa.Size = New Size(650, 180)
        Me.dgvMahasiswa.TabIndex = 12
        Me.dgvMahasiswa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvMahasiswa.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.dgvMahasiswa.MultiSelect = False
        Me.dgvMahasiswa.ReadOnly = True
        Me.dgvMahasiswa.AllowUserToAddRows = False
        Me.dgvMahasiswa.AllowUserToDeleteRows = False
        Me.dgvMahasiswa.RowHeadersVisible = False
        Me.dgvMahasiswa.BackgroundColor = Color.White
        Me.dgvMahasiswa.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Location = New Point(20, 460)
        Me.lblTotal.Size = New Size(450, 25)
        Me.lblTotal.TabIndex = 13
        Me.lblTotal.Text = "Total Mahasiswa: 0"
        Me.lblTotal.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Me.cmsMahasiswa.Name = "cmsMahasiswa"
        Me.ctxHapus.Name = "ctxHapus"
        Me.ctxHapus.Text = "Hapus Data"
        Me.ctxSalin.Name = "ctxSalin"
        Me.ctxSalin.Text = "Salin NIM"
        Me.cmsMahasiswa.Items.AddRange(New ToolStripItem() {Me.ctxHapus, Me.ctxSalin})
        Me.dgvMahasiswa.ContextMenuStrip = Me.cmsMahasiswa
        Me.AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(690, 500)
        Me.Font = New Font("Segoe UI", 10.0F)
        Me.BackColor = Color.FromArgb(245, 247, 249)
        Me.Name = "FrmMahasiswa"
        Me.Text = "Data Mahasiswa"
        Me.MinimumSize = New Size(560, 380)
        Me.Controls.Add(Me.lblJudul)
        Me.Controls.Add(Me.gbMahasiswa)
        Me.gbMahasiswa.Controls.Add(Me.lblNIM)
        Me.gbMahasiswa.Controls.Add(Me.txtNIM)
        Me.gbMahasiswa.Controls.Add(Me.lblNama)
        Me.gbMahasiswa.Controls.Add(Me.txtNama)
        Me.gbMahasiswa.Controls.Add(Me.lblProdi)
        Me.gbMahasiswa.Controls.Add(Me.cmbProdi)
        Me.Controls.Add(Me.btnTambah)
        Me.Controls.Add(Me.btnHapus)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnTutup)
        Me.Controls.Add(Me.dgvMahasiswa)
        Me.Controls.Add(Me.lblTotal)
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents gbMahasiswa As GroupBox
    Friend WithEvents lblNIM As Label
    Friend WithEvents txtNIM As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblProdi As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnTutup As Button
    Friend WithEvents dgvMahasiswa As DataGridView
    Friend WithEvents lblTotal As Label
    Friend WithEvents cmsMahasiswa As ContextMenuStrip
    Friend WithEvents ctxHapus As ToolStripMenuItem
    Friend WithEvents ctxSalin As ToolStripMenuItem
End Class
