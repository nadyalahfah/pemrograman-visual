<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        lblJudul = New Label()
        lblDeskripsi = New Label()
        gbDurasi = New GroupBox()
        lblWaktu1 = New Label()
        lblStatus = New Label()
        pbWaktu = New ProgressBar()
        lblWaktu = New Label()
        lblKetWaktu = New Label()
        nudDetik = New NumericUpDown()
        lblDetik = New Label()
        nudMenit = New NumericUpDown()
        lblMenit = New Label()
        btnMulai = New Button()
        btnJeda = New Button()
        btnReset = New Button()
        btnKeluar = New Button()
        chkTopMost = New CheckBox()
        lblKetShortcut1 = New Label()
        lblShortcut1 = New Label()
        gbShortcut = New GroupBox()
        lblShortcut2 = New Label()
        lblKetShortcut2 = New Label()
        tmrPresentasi = New Timer(components)
        gbDurasi.SuspendLayout()
        CType(nudDetik, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudMenit, ComponentModel.ISupportInitialize).BeginInit()
        gbShortcut.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(43, 37)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(218, 31)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Presentation Timer"
        ' 
        ' lblDeskripsi
        ' 
        lblDeskripsi.AutoSize = True
        lblDeskripsi.Location = New Point(43, 77)
        lblDeskripsi.Name = "lblDeskripsi"
        lblDeskripsi.Size = New Size(182, 20)
        lblDeskripsi.TabIndex = 1
        lblDeskripsi.Text = "Pengatur Waktu Presentasi"
        ' 
        ' gbDurasi
        ' 
        gbDurasi.Controls.Add(lblWaktu1)
        gbDurasi.Controls.Add(lblStatus)
        gbDurasi.Controls.Add(pbWaktu)
        gbDurasi.Controls.Add(lblWaktu)
        gbDurasi.Controls.Add(lblKetWaktu)
        gbDurasi.Controls.Add(nudDetik)
        gbDurasi.Controls.Add(lblDetik)
        gbDurasi.Controls.Add(nudMenit)
        gbDurasi.Controls.Add(lblMenit)
        gbDurasi.Location = New Point(43, 141)
        gbDurasi.Name = "gbDurasi"
        gbDurasi.Size = New Size(699, 334)
        gbDurasi.TabIndex = 2
        gbDurasi.TabStop = False
        gbDurasi.Text = "Pengaturan Durasi"
        ' 
        ' lblWaktu1
        ' 
        lblWaktu1.AutoSize = True
        lblWaktu1.Font = New Font("Consolas", 37.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWaktu1.Location = New Point(259, 182)
        lblWaktu1.Name = "lblWaktu1"
        lblWaktu1.Size = New Size(207, 74)
        lblWaktu1.TabIndex = 8
        lblWaktu1.Text = "10:00"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(270, 300)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(150, 20)
        lblStatus.TabIndex = 7
        lblStatus.Text = "Timer siap dijalankan"
        ' 
        ' pbWaktu
        ' 
        pbWaktu.Location = New Point(44, 259)
        pbWaktu.Name = "pbWaktu"
        pbWaktu.Size = New Size(615, 29)
        pbWaktu.Style = ProgressBarStyle.Continuous
        pbWaktu.TabIndex = 6
        pbWaktu.Value = 100
        ' 
        ' lblWaktu
        ' 
        lblWaktu.Font = New Font("Consolas", 55.8000031F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWaktu.ForeColor = Color.Coral
        lblWaktu.Location = New Point(259, 231)
        lblWaktu.Name = "lblWaktu"
        lblWaktu.Size = New Size(66, 25)
        lblWaktu.TabIndex = 5
        lblWaktu.Text = "10:00"
        lblWaktu.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblKetWaktu
        ' 
        lblKetWaktu.AutoSize = True
        lblKetWaktu.Location = New Point(44, 160)
        lblKetWaktu.Name = "lblKetWaktu"
        lblKetWaktu.Size = New Size(118, 20)
        lblKetWaktu.TabIndex = 4
        lblKetWaktu.Text = "WAKTU TERSISA"
        ' 
        ' nudDetik
        ' 
        nudDetik.Location = New Point(411, 93)
        nudDetik.Maximum = New Decimal(New Integer() {59, 0, 0, 0})
        nudDetik.Name = "nudDetik"
        nudDetik.Size = New Size(150, 27)
        nudDetik.TabIndex = 3
        nudDetik.TextAlign = HorizontalAlignment.Center
        ' 
        ' lblDetik
        ' 
        lblDetik.AutoSize = True
        lblDetik.Location = New Point(411, 53)
        lblDetik.Name = "lblDetik"
        lblDetik.Size = New Size(44, 20)
        lblDetik.TabIndex = 2
        lblDetik.Text = "Detik"
        ' 
        ' nudMenit
        ' 
        nudMenit.Location = New Point(43, 93)
        nudMenit.Maximum = New Decimal(New Integer() {99, 0, 0, 0})
        nudMenit.Name = "nudMenit"
        nudMenit.Size = New Size(150, 27)
        nudMenit.TabIndex = 1
        nudMenit.TextAlign = HorizontalAlignment.Center
        nudMenit.Value = New Decimal(New Integer() {10, 0, 0, 0})
        ' 
        ' lblMenit
        ' 
        lblMenit.AutoSize = True
        lblMenit.Location = New Point(43, 53)
        lblMenit.Name = "lblMenit"
        lblMenit.Size = New Size(47, 20)
        lblMenit.TabIndex = 0
        lblMenit.Text = "Menit"
        ' 
        ' btnMulai
        ' 
        btnMulai.Location = New Point(39, 499)
        btnMulai.Name = "btnMulai"
        btnMulai.Size = New Size(151, 29)
        btnMulai.TabIndex = 3
        btnMulai.Text = "Mulai"
        btnMulai.UseVisualStyleBackColor = True
        ' 
        ' btnJeda
        ' 
        btnJeda.Enabled = False
        btnJeda.Location = New Point(219, 499)
        btnJeda.Name = "btnJeda"
        btnJeda.Size = New Size(162, 29)
        btnJeda.TabIndex = 4
        btnJeda.Text = "Jeda"
        btnJeda.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(412, 499)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(158, 29)
        btnReset.TabIndex = 5
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnKeluar
        ' 
        btnKeluar.Location = New Point(599, 499)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(143, 29)
        btnKeluar.TabIndex = 6
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = True
        ' 
        ' chkTopMost
        ' 
        chkTopMost.AutoSize = True
        chkTopMost.Location = New Point(58, 551)
        chkTopMost.Name = "chkTopMost"
        chkTopMost.Size = New Size(127, 24)
        chkTopMost.TabIndex = 7
        chkTopMost.Text = "Always on Top"
        chkTopMost.UseVisualStyleBackColor = True
        ' 
        ' lblKetShortcut1
        ' 
        lblKetShortcut1.AutoSize = True
        lblKetShortcut1.Location = New Point(21, 60)
        lblKetShortcut1.Name = "lblKetShortcut1"
        lblKetShortcut1.Size = New Size(117, 25)
        lblKetShortcut1.TabIndex = 9
        lblKetShortcut1.Text = "Mulai / Jeda"
        ' 
        ' lblShortcut1
        ' 
        lblShortcut1.AutoSize = True
        lblShortcut1.Location = New Point(527, 60)
        lblShortcut1.Name = "lblShortcut1"
        lblShortcut1.Size = New Size(123, 25)
        lblShortcut1.TabIndex = 10
        lblShortcut1.Text = "Ctrl + Alt + S"
        ' 
        ' gbShortcut
        ' 
        gbShortcut.Controls.Add(lblKetShortcut1)
        gbShortcut.Controls.Add(lblShortcut2)
        gbShortcut.Controls.Add(lblShortcut1)
        gbShortcut.Controls.Add(lblKetShortcut2)
        gbShortcut.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbShortcut.Location = New Point(52, 603)
        gbShortcut.Name = "gbShortcut"
        gbShortcut.Size = New Size(690, 154)
        gbShortcut.TabIndex = 11
        gbShortcut.TabStop = False
        gbShortcut.Text = "Keyboard Shortcut"
        ' 
        ' lblShortcut2
        ' 
        lblShortcut2.AutoSize = True
        lblShortcut2.Location = New Point(525, 105)
        lblShortcut2.Name = "lblShortcut2"
        lblShortcut2.Size = New Size(125, 25)
        lblShortcut2.TabIndex = 11
        lblShortcut2.Text = "Ctrl + Alt + R"
        ' 
        ' lblKetShortcut2
        ' 
        lblKetShortcut2.AutoSize = True
        lblKetShortcut2.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblKetShortcut2.Location = New Point(21, 105)
        lblKetShortcut2.Name = "lblKetShortcut2"
        lblKetShortcut2.Size = New Size(113, 25)
        lblKetShortcut2.TabIndex = 0
        lblKetShortcut2.Text = "Reset Timer"
        ' 
        ' tmrPresentasi
        ' 
        tmrPresentasi.Interval = 1000
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 841)
        Controls.Add(chkTopMost)
        Controls.Add(btnKeluar)
        Controls.Add(btnReset)
        Controls.Add(btnJeda)
        Controls.Add(btnMulai)
        Controls.Add(gbDurasi)
        Controls.Add(lblDeskripsi)
        Controls.Add(lblJudul)
        Controls.Add(gbShortcut)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Presentation Timer"
        gbDurasi.ResumeLayout(False)
        gbDurasi.PerformLayout()
        CType(nudDetik, ComponentModel.ISupportInitialize).EndInit()
        CType(nudMenit, ComponentModel.ISupportInitialize).EndInit()
        gbShortcut.ResumeLayout(False)
        gbShortcut.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblDeskripsi As Label
    Friend WithEvents gbDurasi As GroupBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents pbWaktu As ProgressBar
    Friend WithEvents lblWaktu As Label
    Friend WithEvents lblKetWaktu As Label
    Friend WithEvents nudDetik As NumericUpDown
    Friend WithEvents lblDetik As Label
    Friend WithEvents nudMenit As NumericUpDown
    Friend WithEvents lblMenit As Label
    Friend WithEvents btnMulai As Button
    Friend WithEvents btnJeda As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnKeluar As Button
    Friend WithEvents chkTopMost As CheckBox
    Friend WithEvents lblKetShortcut1 As Label
    Friend WithEvents lblShortcut1 As Label
    Friend WithEvents gbShortcut As GroupBox
    Friend WithEvents lblShortcut2 As Label
    Friend WithEvents lblKetShortcut2 As Label
    Friend WithEvents tmrPresentasi As Timer
    Friend WithEvents lblWaktu1 As Label

End Class
