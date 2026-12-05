Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Me.msUtama = New MenuStrip()
        Me.ssUtama = New StatusStrip()
        Me.lblStatus = New ToolStripStatusLabel()
        Me.mnuFile = New ToolStripMenuItem()
        Me.mnuKeluar = New ToolStripMenuItem()
        Me.mnuDataMaster = New ToolStripMenuItem()
        Me.mnuMahasiswa = New ToolStripMenuItem()
        Me.mnuProdi = New ToolStripMenuItem()
        Me.mnuJendela = New ToolStripMenuItem()
        Me.mnuCascade = New ToolStripMenuItem()
        Me.mnuHorizontal = New ToolStripMenuItem()
        Me.mnuVertical = New ToolStripMenuItem()
        Me.mnuTutupSemua = New ToolStripMenuItem()
        Me.mnuBantuan = New ToolStripMenuItem()
        Me.mnuTentang = New ToolStripMenuItem()
        Me.SuspendLayout()
        Me.msUtama.Name = "msUtama"
        Me.ssUtama.Name = "ssUtama"
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Text = "Aplikasi siap digunakan"
        Me.mnuFile.Name = "mnuFile"
        Me.mnuFile.Text = "File"
        Me.mnuKeluar.Name = "mnuKeluar"
        Me.mnuKeluar.Text = "Keluar"
        Me.mnuDataMaster.Name = "mnuDataMaster"
        Me.mnuDataMaster.Text = "Data Master"
        Me.mnuMahasiswa.Name = "mnuMahasiswa"
        Me.mnuMahasiswa.Text = "Data Mahasiswa"
        Me.mnuProdi.Name = "mnuProdi"
        Me.mnuProdi.Text = "Data Program Studi"
        Me.mnuJendela.Name = "mnuJendela"
        Me.mnuJendela.Text = "Jendela"
        Me.mnuCascade.Name = "mnuCascade"
        Me.mnuCascade.Text = "Cascade"
        Me.mnuHorizontal.Name = "mnuHorizontal"
        Me.mnuHorizontal.Text = "Tile Horizontal"
        Me.mnuVertical.Name = "mnuVertical"
        Me.mnuVertical.Text = "Tile Vertical"
        Me.mnuTutupSemua.Name = "mnuTutupSemua"
        Me.mnuTutupSemua.Text = "Tutup Semua"
        Me.mnuBantuan.Name = "mnuBantuan"
        Me.mnuBantuan.Text = "Bantuan"
        Me.mnuTentang.Name = "mnuTentang"
        Me.mnuTentang.Text = "Tentang Aplikasi"
        Me.mnuFile.DropDownItems.AddRange(New ToolStripItem() {Me.mnuKeluar})
        Me.mnuDataMaster.DropDownItems.AddRange(New ToolStripItem() {Me.mnuMahasiswa, Me.mnuProdi})
        Me.mnuJendela.DropDownItems.AddRange(New ToolStripItem() {Me.mnuCascade, Me.mnuHorizontal, Me.mnuVertical, Me.mnuTutupSemua})
        Me.mnuBantuan.DropDownItems.AddRange(New ToolStripItem() {Me.mnuTentang})
        Me.msUtama.Items.AddRange(New ToolStripItem() {Me.mnuFile, Me.mnuDataMaster, Me.mnuJendela, Me.mnuBantuan})
        Me.mnuMahasiswa.ShortcutKeys = Keys.Control Or Keys.M
        Me.mnuProdi.ShortcutKeys = Keys.Control Or Keys.P
        Me.mnuKeluar.ShortcutKeys = Keys.Control Or Keys.Q
        Me.mnuTentang.ShortcutKeys = Keys.F1
        Me.ssUtama.Items.Add(Me.lblStatus)
        Me.msUtama.Dock = DockStyle.Top
        Me.ssUtama.Dock = DockStyle.Bottom
        Me.IsMdiContainer = True
        Me.Controls.Add(Me.ssUtama)
        Me.Controls.Add(Me.msUtama)
        Me.MainMenuStrip = Me.msUtama
        Me.msUtama.MdiWindowListItem = Me.mnuJendela
        Me.AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(1100, 700)
        Me.Font = New Font("Segoe UI", 10.0F)
        Me.BackColor = Color.FromArgb(245, 247, 249)
        Me.Name = "Form1"
        Me.Text = "Sistem Administrasi Mahasiswa"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.WindowState = FormWindowState.Maximized

        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents msUtama As MenuStrip
    Friend WithEvents ssUtama As StatusStrip
    Friend WithEvents lblStatus As ToolStripStatusLabel
    Friend WithEvents mnuFile As ToolStripMenuItem
    Friend WithEvents mnuKeluar As ToolStripMenuItem
    Friend WithEvents mnuDataMaster As ToolStripMenuItem
    Friend WithEvents mnuMahasiswa As ToolStripMenuItem
    Friend WithEvents mnuProdi As ToolStripMenuItem
    Friend WithEvents mnuJendela As ToolStripMenuItem
    Friend WithEvents mnuCascade As ToolStripMenuItem
    Friend WithEvents mnuHorizontal As ToolStripMenuItem
    Friend WithEvents mnuVertical As ToolStripMenuItem
    Friend WithEvents mnuTutupSemua As ToolStripMenuItem
    Friend WithEvents mnuBantuan As ToolStripMenuItem
    Friend WithEvents mnuTentang As ToolStripMenuItem
End Class
