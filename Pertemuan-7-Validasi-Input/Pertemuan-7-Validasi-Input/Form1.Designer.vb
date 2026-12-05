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
        gbMahasiswa = New GroupBox()
        chkPersetujuan = New CheckBox()
        txtAlamat = New TextBox()
        lblAlamat = New Label()
        rbPerempuan = New RadioButton()
        rbLaki = New RadioButton()
        lblGender = New Label()
        cmbProdi = New ComboBox()
        lblProdi = New Label()
        txtUsia = New TextBox()
        lblUsia = New Label()
        txtTelepon = New TextBox()
        lblTelepon = New Label()
        txtEmail = New TextBox()
        lblEmail = New Label()
        txtNama = New TextBox()
        lblNama = New Label()
        txtNIM = New TextBox()
        lblNIM = New Label()
        btnDaftar = New Button()
        btnReset = New Button()
        btnKeluar = New Button()
        gbStatus = New GroupBox()
        lblStatus = New Label()
        epValidasi = New ErrorProvider(components)
        gbMahasiswa.SuspendLayout()
        gbStatus.SuspendLayout()
        CType(epValidasi, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(37, 35)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(267, 31)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Pendaftaran Mahasiswa"
        ' 
        ' lblDeskripsi
        ' 
        lblDeskripsi.AutoSize = True
        lblDeskripsi.Location = New Point(37, 80)
        lblDeskripsi.Name = "lblDeskripsi"
        lblDeskripsi.Size = New Size(216, 20)
        lblDeskripsi.TabIndex = 1
        lblDeskripsi.Text = "Silakan lengkapi data diri Anda"
        ' 
        ' gbMahasiswa
        ' 
        gbMahasiswa.Controls.Add(chkPersetujuan)
        gbMahasiswa.Controls.Add(txtAlamat)
        gbMahasiswa.Controls.Add(lblAlamat)
        gbMahasiswa.Controls.Add(rbPerempuan)
        gbMahasiswa.Controls.Add(rbLaki)
        gbMahasiswa.Controls.Add(lblGender)
        gbMahasiswa.Controls.Add(cmbProdi)
        gbMahasiswa.Controls.Add(lblProdi)
        gbMahasiswa.Controls.Add(txtUsia)
        gbMahasiswa.Controls.Add(lblUsia)
        gbMahasiswa.Controls.Add(txtTelepon)
        gbMahasiswa.Controls.Add(lblTelepon)
        gbMahasiswa.Controls.Add(txtEmail)
        gbMahasiswa.Controls.Add(lblEmail)
        gbMahasiswa.Controls.Add(txtNama)
        gbMahasiswa.Controls.Add(lblNama)
        gbMahasiswa.Controls.Add(txtNIM)
        gbMahasiswa.Controls.Add(lblNIM)
        gbMahasiswa.Location = New Point(37, 133)
        gbMahasiswa.Name = "gbMahasiswa"
        gbMahasiswa.Size = New Size(720, 460)
        gbMahasiswa.TabIndex = 2
        gbMahasiswa.TabStop = False
        gbMahasiswa.Text = "Informasi Mahasiswa"
        ' 
        ' chkPersetujuan
        ' 
        chkPersetujuan.AutoSize = True
        chkPersetujuan.Location = New Point(44, 413)
        chkPersetujuan.Name = "chkPersetujuan"
        chkPersetujuan.Size = New Size(383, 24)
        chkPersetujuan.TabIndex = 17
        chkPersetujuan.Text = "Saya menyatakan bahwa data yang diisi sudah benar."
        chkPersetujuan.UseVisualStyleBackColor = True
        ' 
        ' txtAlamat
        ' 
        txtAlamat.Location = New Point(393, 331)
        txtAlamat.Multiline = True
        txtAlamat.Name = "txtAlamat"
        txtAlamat.Size = New Size(254, 34)
        txtAlamat.TabIndex = 16
        ' 
        ' lblAlamat
        ' 
        lblAlamat.AutoSize = True
        lblAlamat.Location = New Point(393, 301)
        lblAlamat.Name = "lblAlamat"
        lblAlamat.Size = New Size(57, 20)
        lblAlamat.TabIndex = 15
        lblAlamat.Text = "Alamat"
        ' 
        ' rbPerempuan
        ' 
        rbPerempuan.AutoSize = True
        rbPerempuan.Location = New Point(190, 341)
        rbPerempuan.Name = "rbPerempuan"
        rbPerempuan.Size = New Size(104, 24)
        rbPerempuan.TabIndex = 14
        rbPerempuan.TabStop = True
        rbPerempuan.Text = "Perempuan"
        rbPerempuan.UseVisualStyleBackColor = True
        ' 
        ' rbLaki
        ' 
        rbLaki.AutoSize = True
        rbLaki.Location = New Point(44, 341)
        rbLaki.Name = "rbLaki"
        rbLaki.Size = New Size(88, 24)
        rbLaki.TabIndex = 13
        rbLaki.TabStop = True
        rbLaki.Text = "Laki-Laki"
        rbLaki.UseVisualStyleBackColor = True
        ' 
        ' lblGender
        ' 
        lblGender.AutoSize = True
        lblGender.Location = New Point(44, 301)
        lblGender.Name = "lblGender"
        lblGender.Size = New Size(98, 20)
        lblGender.TabIndex = 12
        lblGender.Text = "Jenis Kelamin"
        ' 
        ' cmbProdi
        ' 
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.FormattingEnabled = True
        cmbProdi.Location = New Point(393, 249)
        cmbProdi.Name = "cmbProdi"
        cmbProdi.Size = New Size(254, 28)
        cmbProdi.TabIndex = 11
        ' 
        ' lblProdi
        ' 
        lblProdi.AutoSize = True
        lblProdi.Location = New Point(393, 217)
        lblProdi.Name = "lblProdi"
        lblProdi.Size = New Size(44, 20)
        lblProdi.TabIndex = 10
        lblProdi.Text = "Prodi"
        ' 
        ' txtUsia
        ' 
        txtUsia.Location = New Point(44, 249)
        txtUsia.MaxLength = 2
        txtUsia.Name = "txtUsia"
        txtUsia.Size = New Size(250, 27)
        txtUsia.TabIndex = 9
        ' 
        ' lblUsia
        ' 
        lblUsia.AutoSize = True
        lblUsia.Location = New Point(44, 217)
        lblUsia.Name = "lblUsia"
        lblUsia.Size = New Size(37, 20)
        lblUsia.TabIndex = 8
        lblUsia.Text = "Usia"
        ' 
        ' txtTelepon
        ' 
        txtTelepon.Location = New Point(393, 164)
        txtTelepon.MaxLength = 13
        txtTelepon.Name = "txtTelepon"
        txtTelepon.Size = New Size(254, 27)
        txtTelepon.TabIndex = 7
        ' 
        ' lblTelepon
        ' 
        lblTelepon.AutoSize = True
        lblTelepon.Location = New Point(393, 131)
        lblTelepon.Name = "lblTelepon"
        lblTelepon.Size = New Size(113, 20)
        lblTelepon.TabIndex = 6
        lblTelepon.Text = "Nomor Telepon"
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(44, 164)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(250, 27)
        txtEmail.TabIndex = 5
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Location = New Point(44, 131)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(46, 20)
        lblEmail.TabIndex = 4
        lblEmail.Text = "Email"
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(393, 84)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(254, 27)
        txtNama.TabIndex = 3
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(393, 47)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(109, 20)
        lblNama.TabIndex = 2
        lblNama.Text = "Nama Lengkap"
        ' 
        ' txtNIM
        ' 
        txtNIM.Location = New Point(44, 84)
        txtNIM.MaxLength = 9
        txtNIM.Name = "txtNIM"
        txtNIM.Size = New Size(250, 27)
        txtNIM.TabIndex = 1
        ' 
        ' lblNIM
        ' 
        lblNIM.AutoSize = True
        lblNIM.Location = New Point(44, 47)
        lblNIM.Name = "lblNIM"
        lblNIM.Size = New Size(37, 20)
        lblNIM.TabIndex = 0
        lblNIM.Text = "NIM"
        ' 
        ' btnDaftar
        ' 
        btnDaftar.Location = New Point(39, 615)
        btnDaftar.Name = "btnDaftar"
        btnDaftar.Size = New Size(218, 36)
        btnDaftar.TabIndex = 3
        btnDaftar.Text = "Daftar"
        btnDaftar.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.CausesValidation = False
        btnReset.Location = New Point(292, 615)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(218, 36)
        btnReset.TabIndex = 4
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnKeluar
        ' 
        btnKeluar.CausesValidation = False
        btnKeluar.Location = New Point(539, 615)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(218, 36)
        btnKeluar.TabIndex = 5
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = True
        ' 
        ' gbStatus
        ' 
        gbStatus.Controls.Add(lblStatus)
        gbStatus.Location = New Point(37, 693)
        gbStatus.Name = "gbStatus"
        gbStatus.Size = New Size(720, 105)
        gbStatus.TabIndex = 6
        gbStatus.TabStop = False
        gbStatus.Text = "Status Pendaftaran"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(27, 57)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(213, 20)
        lblStatus.TabIndex = 0
        lblStatus.Text = "Belum ada data yang diproses."
        ' 
        ' epValidasi
        ' 
        epValidasi.BlinkStyle = ErrorBlinkStyle.NeverBlink
        epValidasi.ContainerControl = Me
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoValidate = AutoValidate.EnableAllowFocusChange
        BackColor = SystemColors.Control
        ClientSize = New Size(800, 826)
        Controls.Add(gbStatus)
        Controls.Add(btnKeluar)
        Controls.Add(btnReset)
        Controls.Add(btnDaftar)
        Controls.Add(gbMahasiswa)
        Controls.Add(lblDeskripsi)
        Controls.Add(lblJudul)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form Pendaftaran Mahasiswa"
        gbMahasiswa.ResumeLayout(False)
        gbMahasiswa.PerformLayout()
        gbStatus.ResumeLayout(False)
        gbStatus.PerformLayout()
        CType(epValidasi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblDeskripsi As Label
    Friend WithEvents gbMahasiswa As GroupBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNIM As TextBox
    Friend WithEvents lblNIM As Label
    Friend WithEvents txtTelepon As TextBox
    Friend WithEvents lblTelepon As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents chkPersetujuan As CheckBox
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents lblAlamat As Label
    Friend WithEvents rbPerempuan As RadioButton
    Friend WithEvents rbLaki As RadioButton
    Friend WithEvents lblGender As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents lblProdi As Label
    Friend WithEvents txtUsia As TextBox
    Friend WithEvents lblUsia As Label
    Friend WithEvents btnDaftar As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnKeluar As Button
    Friend WithEvents gbStatus As GroupBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents epValidasi As ErrorProvider

End Class
